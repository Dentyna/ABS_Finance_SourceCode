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
    public partial class popup_ward : AbsTools.UI.Forms.AForm
    {
        public popup_ward()
        {
            InitializeComponent();
        }

        #region + Define variables ...
        public string PBLName = "17.FIN\\incdeposit\\fin_i_incdeposit.pbl";

        private Sybase.DataWindow.DataWindowFullState _prmFullState;
        private string _wardname;
        private double _ward;

        public double ward
        {
            get { return _ward; }
            set { _ward = value; }
        }
        public string wardname
        {
            get { return _wardname; }
            set { _wardname = value; }
        }
        public Sybase.DataWindow.DataWindowFullState prmFullState
        {
            get { return this._prmFullState; }
            set { this._prmFullState = value; }
        }
        #endregion

        private void popup_ordertype_Load(object sender, EventArgs e)
        {
            RemoteTrans[] rmtTrn = new RemoteTrans[1];
            RemoteDfRet[] rmtRef = new RemoteDfRet[1];

            rmtTrn[0].Name = "dw_filter";
            rmtTrn[0].PBLName = PBLName;

            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_ward"; // รีทีฟ
            rmd.PBLName = PBLName;          
         
            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                rmtRef = this.RemotingLib.SetTrans(rmtTrn);

                this.dw_fill.SetFullState(rmtRef[0].FullState);
                this.dw_1.SetFullState(rmtRet.FullState);
                this.dw_1.useFocusIndicator = true;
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
                    this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 1);
                }
                else { this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 0); }
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (this.dw_1.RowCount > 0)
            {
                _ward = this.dw_1.GetItemDouble(dw_1.CurrentRow, "ward");
                _wardname = this.dw_1.GetItemString(dw_1.CurrentRow, "dspname");
                this.DialogResult = DialogResult.OK;
            }
            else { this.DialogResult = DialogResult.Cancel; }            
        }

        private void btn_srch_Click(object sender, EventArgs e)
        {
            string _exp = "";
            if (!this.dw_fill.IsItemNull(1, "ward"))
            {
                if (_exp == "")
                {
                    _exp = " ward.ward = " + this.dw_fill.GetItemString(1, "ward");
                }
                else { _exp += " and ward.ward = " + this.dw_fill.GetItemString(1, "ward"); }
            }
            if (!this.dw_fill.IsItemNull(1, "name"))
            {
                if (_exp == "")
                {
                    _exp = " ward.dspname like '%" + this.dw_fill.GetItemString(1, "name")+"%'";
                }
                else { _exp += " and ward.dspname like '%" + this.dw_fill.GetItemString(1, "name")+"%'"; }
            }
            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_ward"; // รีทีฟ
            rmd.PBLName = PBLName;
            rmd.Expression = _exp; 

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);

                this.dw_1.SetFullState(rmtRet.FullState);
                this.dw_1.useFocusIndicator = true;
                if (dw_1.RowCount == 0)
                {
                    MsgBox.Show("ไม่พบข้อมูล");
                    return;
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
        }
    }
}