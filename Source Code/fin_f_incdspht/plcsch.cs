using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AbsTools.UI;
using AbsTools.UI.DataWindows;
using AbsTools.SrvCliNmSpace;
using Sybase.DataWindow;
using AbsTools.AbsLib;

namespace fin_f_incdspht
{
    public partial class plcsch : AbsTools.UI.Forms.AForm
    {
        public plcsch()
        {
            InitializeComponent();
        }


        private Sybase.DataWindow.DataWindowFullState _dwfullstate;
        Hashtable _RItem = new Hashtable();
        private string PBLName = "17.FIN\\rcpt\\rcptlct\\fin_i_rcptlct.pbl";
        private string _Dwnm ;
        private int _st, _lct;
        private string ls_where = "";
        private string _lstype;


        #region property ....

        public Sybase.DataWindow.DataWindowFullState dwfullstate
        {
            get { return _dwfullstate; }
            set { _dwfullstate = value; }
        }

        public int st
        {
            get { return _st; }
            set { _st = value; }
        }
        public string lstype
        {
            get { return _lstype; }
            set { _lstype = value; }
        }

        public string Dwnm
        {
            get { return _Dwnm; }
            set { _Dwnm = value; }
        }

        public int lct
        {
            get { return _lct; }
            set { _lct = value; }
        }
        public Hashtable RItem
        {
            get { return _RItem; }
            set { _RItem = value; }
        }

        #endregion

        private void uf_SetTran()
        {
            RemoteTrans[] rmtTrn = new RemoteTrans[2];
            RemoteDfRet[] rmtRef = new RemoteDfRet[2];

            rmtTrn[0].Name = "dw_helpsch";
            rmtTrn[0].PBLName = PBLName;

            rmtTrn[1].Name = Dwnm;
            rmtTrn[1].PBLName = PBLName;

            try
            {
                rmtRef = this.RemotingLib.SetTrans(rmtTrn);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
            if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef)) { return; }
            dw_1.SetFullState(rmtRef[0].FullState);
            dw_sdt.SetFullState(rmtRef[1].FullState);
            dw_sdt.Reset();

        }

        private void uf_SetRetiev(  string exp)
        {
            //ls_where = "";
            //if (dw_1.IsItemNull(1, "name") == false)
            //{
            //    if (dw_1.GetItemString(1, "name").Trim() == "*" || dw_1.GetItemString(1, "name").Trim() == "%")
            //    {
            //        ls_where = "";
            //    }
            //    else
            //    {
            //        ls_where = dw_1.GetItemString(1, "name");

            //        ls_where = lstype + " like '" + ls_where + "%'";
            //    }

            //}
            //else
            //{
            //    ls_where = "";
            //}


            RemoteDw rmtDw = new RemoteDw();
            RemoteDfRet rmtRef = new RemoteDfRet();

            rmtDw.Name = _Dwnm;
            rmtDw.PBLName = PBLName;
            rmtDw.Expression = exp;
            try
            {
                rmtRef = this.RemotingLib.GetFullStateDw(rmtDw);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }

            if (rmtRef.FullState != null)
            {
                if (rmtRef.RowCount > 0)
                {
                    dw_sdt.SetFullState(rmtRef.FullState);
                    dw_sdt.Focus();
                }
                else
                {
                    MsgBox.Show("MNSTDD", 14, "ที่ค้นหา");
                    return;
                }
            }
        }

        private void uf_ok()
        {
            RItem = new Hashtable();
            if (dw_sdt.RowCount > 0)
            {
                RItem.Add("lct", dw_sdt.GetItemDouble(dw_sdt.CurrentRow, "c_lct").ToString());
                DialogResult = DialogResult.OK;
            }
            else
            {
                DialogResult = DialogResult.Cancel;
            }
        }



        private void plcsch_Load(object sender, EventArgs e)
        {
            
            uf_SetTran();
            btnsch.Image = AbsTools.UI.AppImages.GetBitmap("Button.icon_search_16x16.png");
            AbsTools.AbsLib.CliLib.ChangeKeyboardMode(AbsTools.CliNmSpace.KeyboardModes.TH);
            dw_sdt.useHeaderSort = true;
        }



        private void btnsch_Click(object sender, EventArgs e)
        {
            ls_where = "";
            if (dw_1.IsItemNull(1, "name") == false)
            {
                if (dw_1.GetItemString(1, "name").Trim() == "*" || dw_1.GetItemString(1, "name").Trim() == "%")
                {
                    ls_where = "";
                }
                else
                {
                    ls_where = dw_1.GetItemString(1, "name");

                    ls_where = lstype + " like '%" + ls_where + "%'";
                }

            }
            else
            {
                ls_where = "";
            }
            uf_SetRetiev(ls_where);
        }

        private void dw_1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //dw_1.AcceptText();
                //this.btnsch_Click(sender ,e);
            }
        }

        private void dw_1_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            dw_1.AcceptText();
            this.btnsch_Click(sender, e);
        }

        private void dw_sdt_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) uf_ok();
        }

        private void dw_sdt_DoubleClick(object sender, EventArgs e)
        {
            if (this.dw_sdt.ObjectUnderMouse.RowNumber == 0)
            {
                return;
            }
            else
            {
                uf_ok();
            }
        }

    }
}

