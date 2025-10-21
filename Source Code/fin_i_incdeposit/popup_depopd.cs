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
    public partial class popup_depopd : AbsTools.UI.Forms.AForm
    {
        public popup_depopd()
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

        private double _AN;
        public double AN
        {
            get { return _AN; }
            set { _AN = value; }
        }
        #endregion

        private void popup_ordertype_Load(object sender, EventArgs e)
        {
            RemoteTrans[] rmtTrn = new RemoteTrans[1];
            RemoteDfRet[] rmtRef = new RemoteDfRet[1];

            rmtTrn[0].Name = "dw_trnipd";
            rmtTrn[0].PBLName = PBLName;

            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_incdeposit_grid_tran"; // รีทีฟ
            rmd.PBLName = PBLName;
            rmd.Expression = "  incdesposit.hn = " + PtInfo.IntHN;
         
            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                rmtRef = this.RemotingLib.SetTrans(rmtTrn);

                this.dw_fill.SetFullState(rmtRef[0].FullState);
                this.dw_1.SetFullState(rmtRet.FullState);
                this.dw_1.useFocusIndicator = true;
                dw_fill.SetItemDate(1, "tranipddate", AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
                dw_fill.setDataDateTime("d_tranipddate");

                if (_AN == 0 && (this.PtInfo.IPtInfo != null && this.PtInfo.IPtInfo.IntAN > 0))
                    _AN = this.PtInfo.IPtInfo.IntAN;
                if (_AN > 0)
                {
                    dw_fill.SetItemDouble(1, "an", _AN);
                    dw_fill.setDataNo("h_an");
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
                    this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 1);
                }
                else { this.dw_1.SetItemDouble(this.dw_1.CurrentRow, "chk", 0); }
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (this.dw_1.RowCount > 0)
            {
                //_ward = this.dw_1.GetItemDouble(dw_1.CurrentRow, "ward");
                //_wardname = this.dw_1.GetItemString(dw_1.CurrentRow, "dspname");

                if (dw_fill.IsItemsNull("an"))
                {
                    return;
                }
                if (dw_1.GetItemDouble(1, "c_chk") > 0)
                {
                    for (int i = 1; i <= dw_1.RowCount; i++)
                    {
                        if (dw_1.GetItemDouble(i, "chk") == 1)
                        {
                            dw_1.SetItemDate(i, "tranipddate", AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
                            dw_1.SetItemDouble(i, "trnipstf", SysInfo.Staff);
                            dw_1.SetItemDouble(i, "an", dw_fill.GetItemDouble(1, "an"));
                        }
                    }


                    RemoteSave[] rmtSav = new RemoteSave[1];
                    ReturnMsg retmsg = new ReturnMsg();

                    rmtSav[0].Changes = dw_1.GetChanges();
                    rmtSav[0].Name = "dw_incdeposit_grid_tran";
                    rmtSav[0].PBLName = PBLName;



                    try
                    {
                        retmsg = this.RemotingLib.SetDataWindowChanges(rmtSav);
                        if (retmsg.MsgStatus == EMsgStatus.OK)
                        {
                            dw_1.ResetUpdateStatus();
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                    catch (Exception ex)
                    {
                        MsgBox.Show(ex.Message);
                        this.DialogResult = DialogResult.Cancel;
                    }
                }
                else
                {
                    return;
                }

              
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
        private void UF_Setdw(ADataStore dw, string Objnm, string ls_where)
        {
            //dw = new ADataStore();
            RemoteDw rmtDw = new RemoteDw();
            RemoteDfRet rmtRef = new RemoteDfRet();

            rmtDw.PBLName = PBLName;
            rmtDw.Name = Objnm;
            rmtDw.Expression = ls_where;
            try
            {
                rmtRef = RemotingLib.GetFullStateDw(rmtDw);
                dw.SetFullState(rmtRef.FullState);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                //st = false;
            }
        }
        
        private void dw_fill_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            string ls_where = "";
            ADataStore ds_unpaidamt = new ADataStore();
            if (e.KeyCode == Keys.Enter)
            {
                if (this.dw_1.GetColumnName() == "h_an" )
                {
                    
                        ls_where = "ipt.hn = " + PtInfo.IntHN + " and ipt.an  = " + dw_1.GetItemDouble(1, "an");
                        UF_Setdw(ds_unpaidamt, "dw_ipt", ls_where);
                        if (ds_unpaidamt.RowCount == 0)
                        {
                            MsgBox.Show("RCPT", 0, "ไม่มีข้อมูลปู้ป่วย  AN:" + dw_1.GetItemString(1, "an"));
                            //  e.Action = ItemChangedAction.RejectAndAllowFocusChange;
                            dw_1.SetItemNull(1, "an");
                            dw_1.setDataNo("h_an");
                        }
                }
            }
        }
    }
}