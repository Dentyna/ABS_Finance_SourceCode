using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Sybase.DataWindow;
using AbsTools.SrvCliNmSpace;
using AbsTools.AbsLib;
using AbsTools.UI;
using System.Threading;
using AbsTools.UI.DataWindows;
using System.Collections;

namespace fin_i_incdeposit
{
    public partial class popup_ordertype : AbsTools.UI.Forms.AForm
    {
        public popup_ordertype()
        {
            InitializeComponent();
        }

        #region + Define variables ...
        public string PBLName = "17.FIN\\incdeposit\\fin_i_incdeposit.pbl";

        private Sybase.DataWindow.DataWindowFullState _prmFullState;

        public Sybase.DataWindow.DataWindowFullState prmFullState
        {
            get { return this._prmFullState; }
            set { this._prmFullState = value; }
        }

        private Sybase.DataWindow.DataWindowFullState _DFS;
        public Sybase.DataWindow.DataWindowFullState DFS
        {

            set { this._DFS = value; }
        }
        #endregion

        private void popup_ordertype_Load(object sender, EventArgs e)
        {
            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_ordertype"; // รีทีฟ
            rmd.PBLName = PBLName;
            //rmd.Expression = " ordertype.ordertype in(21,17)";
         
            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                this.dw_1.SetFullState(rmtRet.FullState);
                this.dw_1.useFocusIndicator = true;


                if (_DFS != null)
                { 
                    ADataStore ds = new ADataStore();
                    ds.SetFullState(_DFS);
                    if (ds.RowCount > 0 && this.dw_1.RowCount > 0)
                    {
                        for (int ii = 1; ii <= ds.RowCount; ii++)
                        {
                            if (!ds.IsItemNull(ii, "ordertype"))
                            {
                                int frow = this.dw_1.FindRow("ordertype = " + ds.GetItemDouble(ii, "ordertype"), 1, this.dw_1.RowCount);
                                if (frow > 0)
                                    this.dw_1.SetItemDouble(frow, "chk", 1);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }

        private void dw_1_UE_PreItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            this.dw_1.AcceptText();
            if (e.ColumnName == "chk")
            {
                if (e.Data == "1")
                {
                    for (int ii = 1; ii <= this.dw_1.RowCount; ii++)
                    {
                        if (ii != e.RowNumber)
                        {
                            this.dw_1.SetItemDouble(ii, "chk", 0);
                        }
                    }
                    this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 1);
                }
                else { this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 0); }
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            int row = this.dw_1.RowCount;
            for (int jj = row; jj >= 1; jj--)
            {
                if (this.dw_1.GetItemDouble(jj, "chk") == 0)
                {
                    this.dw_1.DeleteRow(jj);
                }
            }
            if (this.dw_1.RowCount > 0)
            {
                _prmFullState = dw_1.GetFullState();
                this.DialogResult = DialogResult.OK;
            }
            else 
            {
                MsgBox.Show("เลือกอย่างน้อย 1 รายการ");
                this.popup_ordertype_Load(this, new EventArgs());
                return;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}