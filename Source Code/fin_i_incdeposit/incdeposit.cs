using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Sybase.DataWindow;
using AbsTools.CliNmSpace;
using AbsTools.SrvCliNmSpace;
using AbsTools.AbsLib;
using AbsTools.UI;
using AbsTools.UI.DataWindows;
using System.Threading;
namespace fin_i_incdeposit
{
    public partial class incdeposit : AbsTools.UI.ABSUserControlLupt
    {
        public incdeposit()
        {
            InitializeComponent();
        }

        #region + Define variables ...
        private Thread InitThread;
        private string PBLName = "17.FIN\\incdeposit\\fin_i_incdeposit.pbl";
        DateTime dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
        int dCurrTime = AbsTools.AbsLib.SrvCliLib.ToIntTime(SrvCliLib.ToExtD(SrvCliLib.GetCurDate(), "%0H:%0M:%0s"));
        double _rcptlct = 0;
        string _rcptlctnm = "";
        private Sybase.DataWindow.DataWindowFullState _prmFullState;
        private double _rcptlct1;
        private string _macaddr;
        private string _rcptlctname;
        private string _wardname;
        private double _ward;
        private double  chkchq = 0;
        private double chkcoopy = 0;
        private double icsndlct = 0;
        private double rcptlct = 0;
        Hashtable _HstPrinterRCPT;

        private ADataStore ds_dctorderdeposit;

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
        public string rcptlctname
        {
            get { return _rcptlctname; }
            set { _rcptlctname = value; }
        }
        public string macaddr
        {
            get { return _macaddr; }
            set { _macaddr = value; }
        }
        public double rcptlct1
        {
            get { return _rcptlct1; }
            set { _rcptlct1 = value; }
        }
        public Sybase.DataWindow.DataWindowFullState prmFullState
        {
            get { return this._prmFullState; }
            set { this._prmFullState = value; }
        }

        #endregion

        private void QueryInit()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(InitFrom));
        }

        private void InitFrom()
        {
            //if (Uf_CHKLCT() == false)
            //{
            //    return;
            //}
            chkcoopy = 0;
            uf_setTran();

            if (this._FormParams.Contains("CALLFORM") && this._FormParams.Contains("HN"))
            {
                if (this.PtInfo == null) { this.PtInfo = new PtInfo(); }
                this.PtInfo.IntHN = int.Parse(this._FormParams["HN"].ToString());

                if (_FormParams.Contains("AN") == false) this.UseLuPt = EUseLuPt.UseWithNonActiveAN;
                else this.UseLuPt = EUseLuPt.UseWithListNowAN;
                if (this._FormParams.Contains("AN"))
                {
                    if (this.PtInfo.IPtInfo == null) { this.PtInfo.IPtInfo = new IPtInfo(); }
                    this.PtInfo.IPtInfo.IntAN = int.Parse(this._FormParams["AN"].ToString());
                }
                //   this.RefreshOpt(RefreshOption.RefreshRetreive);
                this.RefreshOpt(AbsTools.CliNmSpace.RefreshOption.RefreshRetreive);
            }
            
        }

        private void US_SwitchObject(string ColumnName, Boolean Close)
        {
            if (Close == false)
            {
                this.dw_incdeposit.Modify(ColumnName + ".Protect = '1'");
                this.dw_incdeposit.Modify(ColumnName + ".Background.Color='13620953'");
            }
            else
            {
                this.dw_incdeposit.Modify(ColumnName + ".Protect = '0'");
                this.dw_incdeposit.Modify(ColumnName + ".Background.Color='15924223'");
            }
        }

        private Boolean Uf_CHKLCT()
        {
            Boolean st = false;
            RemoteDw[] rmtTran = new RemoteDw[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];
            ADataStore computername = new ADataStore();

            rmtTran[0].Name = "dw_hostid";  //dw_computername
            rmtTran[0].PBLName = PBLName;
            rmtTran[0].Expression = "hostid.hostid = '" + this.AMDIParent.envMachine.MacAddress + "' and hostid.lct = "+this.SysInfo.Lct;

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDws(rmtTran);
                if (rmtRet[0].FullState != null)
                {
                    computername.SetFullState(rmtRet[0].FullState);
                    if (computername.CurrentRow == 0)
                    {
                        MsgBox.Show("RCPT", 5);
                        //this.OnUE_Exit(this, new EventArgs());
                        st = false;
                        
                    }
                    else
                    {
                        if (computername.RowCount > 1)
                        {
                            popup_hostid popup = new popup_hostid();
                            popup.BackColor = this.BackColor;
                            popup.ShowInTaskbar = false;
                            popup.RemotingLib = this.RemotingLib;
                            popup.PtInfo = this.PtInfo;
                            popup.macaddr = this.AMDIParent.envMachine.MacAddress;
                            DialogResult diaReslt;
                            diaReslt = popup.ShowDialog();
                            if (diaReslt == DialogResult.OK)   // เช็คว่า เป็น OK หรือ ไม่
                            {
                                _rcptlct = popup.rcptlct1;
                                _rcptlctnm = popup.rcptlctname;
                                 
                                st = true;

                            }
                            else
                            {
                                //this.OnUE_Exit(this, new EventArgs());
                                st = false;
                                
                            }
                        }
                        else
                        {
                            if (!computername.IsItemNull(1, "lct"))
                            {
                                _rcptlct = computername.GetItemDouble(1, "lct");
                                _rcptlctnm = computername.GetItemString(1, "rcptlctnm");
                                //this.dw_incdeposit.SetItemDouble(1, "lct", _rcptlct);
                                //this.dw_incdeposit.SetItemString(1, "rcptlctnm", _rcptlctnm);

                                st = true;
                            }
                            else
                            {
                                MsgBox.Show("RCPT", 5);
                                //this.OnUE_Exit(this, new EventArgs());
                                st = false;
                              
                            }
                        }
                        if (computername.RowCount > 0)
                        {
                            if (computername.IsItemNull(1, "rcptlct") == false)
                            {
                                rcptlct = computername.GetItemDouble(1, "rcptlct");
                            }
                            if (computername.IsItemNull(1, "icsndlct") == false)
                            {
                                icsndlct = computername.GetItemDouble(1, "icsndlct");
                            }
                        }
                       
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
            return st;
        }

        private void uf_setTran()
        {
            dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
            dCurrTime = AbsTools.AbsLib.SrvCliLib.ToIntTime(SrvCliLib.ToExtD(SrvCliLib.GetCurDate(), "%0H:%0M:%0s"));
            aTabControl1.SelectedTab = tabPage2;
            aTabControl1.SelectedTab = tabPage1;

            ds_dctorderdeposit = new ADataStore();

            if (this.dw_incdeposit.DWO != null)
            {            

                dw_incdeposit.Reset();
                dw_paidby.Reset();
                dw_incdeposit.InsertRow(0);
                this.dw_depositordertype.Reset();
                this.dw_incdeposit_grid.Reset();
                this.dw_reincdeposit.Reset();
                this.dw_incdeposit.SetItemDateTime(1, "depositdate", dGetCurdate.Date);
                this.dw_incdeposit.SetItemDouble(1, "deposittime", dCurrTime);
                this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime");
                this.dw_incdeposit.SetItemDouble(1, "firststf", SysInfo.Staff);
                this.dw_incdeposit.SetItemString(1, "firstnm", SysInfo.DspName);
                this.dw_incdeposit.SetItemDouble(1, "rcptlct", _rcptlct);
                this.dw_incdeposit.SetItemString(1, "rcptlctnm", _rcptlctnm);
                this.dw_incdeposit_grid.popMenuSwitch = "100";
                this.dw_reincdeposit.popMenuSwitch = "001";

                US_SwitchObject("deposittype", true);
                US_SwitchObject("refdeposit", true);
                US_SwitchObject("dscp", true);
                US_SwitchObject("ward", false);
                US_SwitchObject("depositamt", true);
                this.dw_incdeposit.Modify("lctflag.Protect= '0'");
                this.dw_incdeposit.Modify("paidtype.Protect= '0'");
                this.dw_incdeposit.Modify("chk.Protect= '0'");
                this.btn_ordertype.Enabled = false;
            }
            else
            {
               
                RemoteTrans[] rmtTrn = new RemoteTrans[5];
                RemoteDfRet[] rmtRef = new RemoteDfRet[5];

                rmtTrn[0].Name = "dw_incdeposit";
                rmtTrn[0].PBLName = PBLName;

                rmtTrn[1].Name = "dw_incdeposit_grid";
                rmtTrn[1].PBLName = PBLName;

                rmtTrn[2].Name = "dw_depositordertype";
                rmtTrn[2].PBLName = PBLName;

                rmtTrn[3].Name = "dw_reincdeposit_grid";
                rmtTrn[3].PBLName = PBLName;

                rmtTrn[4].Name = "dw_desppaidby";
                rmtTrn[4].PBLName = PBLName;

                try
                {
                    rmtRef = this.RemotingLib.SetTrans(rmtTrn);
                }
                catch (Exception ex)
                {
                    MsgBox.Show(ex.Message);
                }
                if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef)) { return; }
                this.dw_incdeposit.SetFullState(rmtRef[0].FullState);
                this.dw_incdeposit_grid.SetFullState(rmtRef[1].FullState);
                this.dw_depositordertype.SetFullState(rmtRef[2].FullState);
                this.dw_reincdeposit.SetFullState(rmtRef[3].FullState);
                dw_paidby.SetFullState(rmtRef[4].FullState);
                this.dw_incdeposit_grid.useFocusIndicator = true;
                this.dw_reincdeposit.useFocusIndicator = true;
                this.dw_incdeposit_grid.Reset();
                this.dw_depositordertype.Reset();
                this.dw_reincdeposit.Reset();
                
                this.dw_incdeposit.SetItemDateTime(1, "depositdate", dGetCurdate.Date);
                this.dw_incdeposit.SetItemDouble(1, "deposittime", dCurrTime);
                this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime");
                this.dw_incdeposit.SetItemDouble(1, "firststf", SysInfo.Staff);
                this.dw_incdeposit.SetItemString(1, "firstnm", SysInfo.DspName);
                this.dw_incdeposit.SetItemDouble(1, "rcptlct", _rcptlct);
                this.dw_incdeposit.SetItemString(1, "rcptlctnm", _rcptlctnm);
                this.dw_incdeposit_grid.popMenuSwitch = "100";
                //this.dw_incdeposit.Image = AbsTools.UI.AppImages.GetBitmap("Button.icon_search_16x16.png");
               
            }
            dw_paidby.Enabled = false;
            dw_incdeposit.Enabled = false;
            this.dw_incdeposit.Modify("chk.Protect= '1'");
            this.dw_incdeposit.Modify("DataWindow.ReadOnly = No");
            
            this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);
        }

        private bool uf_timetype()
        {
            bool flag = false;
            SrvCliLib.GetCurDate();
            RemoteDw[] rmtDW = new RemoteDw[1];
            RemoteDfRet[] rmtret = new RemoteDfRet[1];
            ADataStore ds = new ADataStore();
            rmtDW[0].Name = "dw_rcptshift_grid";
            rmtDW[0].PBLName = this.PBLName;
            rmtDW[0].Expression = string.Concat(new object[] { " rcptshift.closedate is null and  rcptshift.rcptlct = ", base.SysInfo.Lct, " and rcptshift.shiftdate =(select max(rcptshift.shiftdate) from rcptshift where rcptshift.rcptlct =", base.SysInfo.Lct, ")" });
            try
            {
                rmtret = base.RemotingLib.GetFullStateDws(rmtDW);
                if (rmtret[0].FullState == null)
                {
                    return flag;
                }
                ds.SetFullState(rmtret[0].FullState);
                if (ds.CurrentRow == 0)
                {
                    base.MsgBox.Show("RCPT", 43);
                    return false;
                }
                //this._shiftdate1 = store.GetItemDateTime(1, "shiftdate");
                return true;
            }
            catch (Exception exception)
            {
                base.MsgBox.Show(exception.Message);
            }
            return flag;
        }



        private void incdeposit_UE_Init(object sender, EventArgs e)
        {
            this.UseLuPt = AbsTools.CliNmSpace.EUseLuPt.UseWithListNowAN;
            //this.UseLuPt = AbsTools.CliNmSpace.EUseLuPt.UseNormal;

            //ChkLct();
            //if (_rcptlct == 0)
            //{
             this.UF_GetRcptlct();
            //}

             //if (Uf_CHKLCT() == false)
             //{
             //    this.OnUE_Exit(this, new EventArgs());
             //    return;
             //}

            this.SysInfo.RcptLct = (double)_rcptlct;
            if (_rcptlct == 0)
            {
                MsgBox.Show("RCPT", 5);
                this.OnUE_Exit(this, new EventArgs());
                return;
            }

            else if (this.uf_timetype())
            {




                UM_SetPrinterRCPT();
                if (_HstPrinterRCPT["printernm"] == null)
                {
                    this.MsgBox.Show("MNSTDD", 0, "ยังไม่ได้ตั้งค่าเครื่องพิมพ์  ICRCPT-DEPOSIT");
                    this.OnUE_Exit(this, new EventArgs());
                    return;
                }


                InitThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryInit));
                InitThread.IsBackground = true;
                InitThread.Name = "InitThread";
                InitThread.Start();
            }
            else
            {
                this.OnUE_Exit(this, new EventArgs());
                return;
            }
        }
        
        private bool UF_GetRcptlct()
        {
            bool result = true;

            rcptlct = 0;
            //rcptnm = "";


            RemoteDw rmtdw = new RemoteDw();
            rmtdw.PBLName = "17.FIN\\fin_i_insinc\\fin_i_insinc.pbl";
            rmtdw.Name = "dw_rcptlct_select2";




            if (this.SysInfo.RcptLct == 0)
                rmtdw.Expression = " trim(upper(compconfig.computername)) = '" + this.SysInfo.ComputerName.ToUpper().Trim() + "' and compconfig.lct = " + this.SysInfo.Lct;
            else
                rmtdw.Expression = " trim(upper(compconfig.computername)) = '" + this.SysInfo.ComputerName.ToUpper().Trim() + "' and compconfig.lct = " + this.SysInfo.RcptLct;

            rmtdw.Expression += " and nvl(rcptlctconf.ctrlrcpt,0) <> 1";

            RemoteDfRet rmtret = new RemoteDfRet();
            rmtret = this.RemotingLib.GetFullStateDw(rmtdw);

            ADataStore ds = new ADataStore();
            ds.SetFullState(rmtret.FullState);






            if (ds.RowCount != 1)
            {

                this.UF_GetCompConfig();


            }
            else
            {
                if (!ds.IsItemNull(1, "rcptlct"))
                {
                    rcptlct = ds.GetItemDouble(1, "rcptlct");
                    _rcptlct = rcptlct;
                }

                if (!ds.IsItemNull(1, "rcptlct_dspname"))
                {
                  _rcptlctnm = ds.GetItemString(1, "rcptlct_dspname");
                  _rcptlctname = _rcptlctnm;
                }


                this.SysInfo.FinLct = (long)ds.GetItemDecimal(1, "finlct");
                this.SysInfo.RcptLct = rcptlct;
                this.AMDIParent.SysInfo.RcptLct = rcptlct;
            }




            return result;
        }
        private bool UF_GetCompConfig()
        {
            bool result = false;

            Hashtable hst = new Hashtable();
            hst = AbsTools.AbsLib.CliLib.GetCompConfig(this.RemotingLib, "RCPTLCT", this.SysInfo.ComputerName, this.SysInfo.Staff);
            if (hst["status"].ToString() == "ok")
            {

                RemoteDw rmtdw = new RemoteDw();
                rmtdw.PBLName = "17.FIN\\fin_i_insinc\\fin_i_insinc.pbl";
                rmtdw.Name = "dw_rcptlct_select2";
                rmtdw.Expression = " trim(upper(compconfig.computername)) = '" + this.SysInfo.ComputerName.ToUpper().Trim() + "' and compconfig.lct = " + Convert.ToInt64(hst["lct"]);

                rmtdw.Expression += " and nvl(rcptlctconf.ctrlrcpt,0) <> 1";


                RemoteDfRet rmtret = new RemoteDfRet();
                rmtret = this.RemotingLib.GetFullStateDw(rmtdw);
                ADataStore ds = new ADataStore();

                ds.SetFullState(rmtret.FullState);

                if (ds.RowCount > 0)
                {


                    if (!ds.IsItemNull(1, "rcptlct"))
                    {
                        rcptlct = ds.GetItemDouble(1, "rcptlct");
                        _rcptlct = rcptlct;
                    }


                    if (!ds.IsItemNull(1, "rcptlct_dspname"))
                    {
                        _rcptlctnm = ds.GetItemString(1, "rcptlct_dspname");
                        _rcptlctname = _rcptlctnm;
                    }


                    this.SysInfo.FinLct = (long)ds.GetItemDecimal(1, "finlct");
                    this.SysInfo.RcptLct = (double)rcptlct;
                    this.AMDIParent.SysInfo.RcptLct = (double)rcptlct;
                    result = true;
                }
                // this.dw_1.SetItemString(1, "rcptlct_dspname", hst["dspname"].ToString());

            }

            return result;
        }


        private void incdeposit_UE_New(object sender, EventArgs e)
        {
            this.uf_setTran();
        }

        private void incdeposit_UE_About(object sender, EventArgs e)
        {
            this.CallAbout();
        }

        private void incdeposit_UE_PreExit(object sender, EventArgs e)
        {
            //this.dw_incdeposit.AcceptText();
            if (dw_incdeposit.ModifiedCount > 0 && this.dw_incdeposit.isModified)
            {
                if (MsgBox.Show("RCPT", 16) == DialogResult.Yes)
                {
                    this.OnUE_Save(this, new EventArgs());
                    //this.Complete = true;
                }
                else
                {
                    this.Complete = true;
                }
            }
        }

        private void incdeposit_UE_PreNew(object sender, EventArgs e)
        {
            this.dw_incdeposit.AcceptText();
            if (dw_incdeposit.ModifiedCount > 0 && this.dw_incdeposit.isModified)
            {
                if (MsgBox.Show("RCPT", 16) == DialogResult.Yes)
                {
                    this.OnUE_Save(this, new EventArgs());
                    //this.Complete = true;
                }
                else
                {
                    this.Complete = true;
                }
            }
        }

        private void incdeposit_UE_Exit(object sender, EventArgs e)
        {
            if (this.dw_incdeposit.IsFullState && this.dw_incdeposit_grid.IsFullState && this.dw_depositordertype.IsFullState)
            {
                this.dw_incdeposit.Reset();
                this.dw_incdeposit_grid.Reset();
                this.dw_depositordertype.Reset();
            }
        }

        private void incdeposit_UE_rmLuPt(object sender, EventArgs e)
        {
            //if (this.PtInfo != null && this.PtInfo.IntHN != 0 && PtInfo.CancelDate == DateTime.MinValue)
            {
                RemoteDfRet[] rmtRef = new RemoteDfRet[3];
                RemoteDw[] rmtDw = new RemoteDw[3];

                rmtDw[0].Name = "dw_incdeposit_grid";
                rmtDw[0].PBLName = PBLName;
                rmtDw[0].Expression = " incdesposit.hn = " + this.PtInfo.IntHN;
              

                rmtDw[1].Name = "dw_reincdeposit_grid";
                rmtDw[1].PBLName = PBLName;


                rmtDw[2].Name = "dw_dctorderdeposit";
                rmtDw[2].PBLName = PBLName;
                rmtDw[2].Expression = "dctorderdeposit.hn = -789";
              
                if (this.PtInfo.IPtInfo != null)
                {
                    rmtDw[0].Expression = " incdesposit.an = " + this.PtInfo.IPtInfo.IntAN + " and incdesposit.hn = " + this.PtInfo.IntHN;
                    rmtDw[1].Expression = " incdesposit.an = " + this.PtInfo.IPtInfo.IntAN + " and incdesposit.hn = " + this.PtInfo.IntHN;
                }
                else
                {
                    rmtDw[0].Expression = " incdesposit.an is null and incdesposit.hn = " + this.PtInfo.IntHN;
                    rmtDw[1].Expression = " incdesposit.an is null and incdesposit.hn = " + this.PtInfo.IntHN;
                }
                              

                try
                {
                    rmtRef = RemotingLib.GetFullStateDws(rmtDw);
                }
                catch (Exception ex)
                {
                    MsgBox.Show(ex.Message);
                }
                if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef)) { return; }
                this.dw_incdeposit_grid.SetRedrawOff();
                this.dw_reincdeposit.SetRedrawOff();
                this.dw_incdeposit_grid.SetFullState(rmtRef[0].FullState);
                this.dw_reincdeposit.SetFullState(rmtRef[1].FullState);

                ds_dctorderdeposit = new ADataStore();
                ds_dctorderdeposit.SetFullState(rmtRef[2].FullState);

                this.dw_incdeposit_grid.useFocusIndicator = true;
                this.dw_reincdeposit.useFocusIndicator = true;
                this.dw_incdeposit_grid.SetRedrawOn();
                this.dw_reincdeposit.SetRedrawOn();
                this.dw_incdeposit.SetItemDouble(1, "hn", this.PtInfo.IntHN);
                
                if (this.PtInfo.IPtInfo != null)
                {
                    if (this.PtInfo.IPtInfo.IntAN != 0)
                    {
                        this.dw_incdeposit.SetItemDouble(1, "an", this.PtInfo.IPtInfo.IntAN);
                        this.dw_incdeposit.SetItemDouble(1, "ward", this.PtInfo.IPtInfo.Ward);
                        this.dw_incdeposit.SetItemDouble(1, "lctflag", 2);
                    }
                }
                this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);
                //this.dw_depositordertype.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);
                dw_incdeposit.Enabled = true;
            }
            if (PtInfo.IPtInfo == null)
            {
                string sql = "select 1 from ipt where hn = " + this.PtInfo.IntHN + " and canceldate is null and dchdate is null and an > 58000000 ";
                RemoteDfRet rmtret = new RemoteDfRet();
                rmtret = this.RemotingLib.GetRunTimeDataWindow(sql, FlagNonQuery.Retrieve);
                if (rmtret.RowCount > 0)
                {
                    aButtonXP2.Enabled = true;
                }
                else
                {

                    aButtonXP2.Enabled = false;
                }
            }
            else
            {
                aButtonXP2.Enabled = true;
            }
        }

        private void incdeposit_UE_PreSave(object sender, EventArgs e)
        {
            if (this.uf_timetype() == false)
            {
                this.Complete = false;
                return;
            }

             dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
             dCurrTime = AbsTools.AbsLib.SrvCliLib.ToIntTime(SrvCliLib.ToExtD(SrvCliLib.GetCurDate(), "%0H:%0M:%0s"));
            this.Complete = true;
            this.dw_incdeposit.AcceptText();
            this.dw_depositordertype.AcceptText();
            this.dw_paidby.AcceptText();

            if (this.dw_incdeposit.IsItemsNull("deposittype"))
            {
                this.Complete = false;
                return;
            }
            else
            {
                if (this.dw_incdeposit.GetItemDouble(1, "deposittype") == 3)
                {
                    if(this.dw_depositordertype.RowCount == 0)
                    {
                        MsgBox.Show("กรุณาเลือกรายการค่ารักษา", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.btn_ordertype.Focus();
                        this.Complete = false;
                        return;
                    }
                }
            }
            if (this.dw_incdeposit.GetItemDouble(1, "lctflag") == 1)
            {
                if (this.dw_incdeposit.IsItemsNull("ward"))
                {
                    this.Complete = false;
                    return;
                }
            }

            if (this.dw_incdeposit.IsItemNull(1, "depositamt") || this.dw_incdeposit.GetItemDouble(1, "depositamt") <= 0)
            {
                MsgBox.Show("กรุณาระบุจำนวนเงิน", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Complete = false;
                return;
            }

            //if (dw_incdeposit.IsItemNull(1, "an"))
            //{
            //    dw_incdeposit.SetItemDouble(1, "opdflag", 1);
            //}


            string msg = "";
            if (dw_incdeposit.GetItemDouble(1, "paidtype") == 2)
            {

                if (this.dw_paidby.IsItemNull(1, "chqno"))
                    msg += "\r\n-เลขที่บัตรเครดิต";
                if (this.dw_paidby.IsItemNull(1, "chqdate"))
                    msg += "\r\n-วันที่หมดอายุ";
                if (this.dw_paidby.IsItemNull(1, "bank"))
                        msg += "\r\n-ธนาคาร";
                if (this.dw_paidby.IsItemNull(1, "cardtype"))
                    msg += "\r\n-ประเภทบัตร";
                if (this.dw_paidby.IsItemNull(1, "rcvamt"))
                    msg += "\r\n-จำนวนเงิน";

            }

            if (dw_incdeposit.GetItemDouble(1, "paidtype") == 3)
            {

                if (this.dw_paidby.IsItemNull(1, "chqno"))
                    msg += "\r\n-เลขที่เช็ค";
                if (this.dw_paidby.IsItemNull(1, "chqdate"))
                    msg += "\r\n-วันที่เช็ค";
                if (this.dw_paidby.IsItemNull(1, "bank"))
                    msg += "\r\n-ธนาคาร";
                if (this.dw_paidby.IsItemNull(1, "rcvamt"))
                    msg += "\r\n-จำนวนเงิน";

            }

            
            /*if (dw_incdeposit.GetItemDouble(1, "paidtype") == 4)
            {

                if (this.dw_paidby.IsItemNull(1, "chqno"))
                    msg += "\r\n-เลขที่บัญชี";
                if (this.dw_paidby.IsItemNull(1, "chqdate"))
                    msg += "\r\n-วันที่โอน";
                if (this.dw_paidby.IsItemNull(1, "bank"))
                    msg += "\r\n-ธนาคาร";
                if (this.dw_paidby.IsItemNull(1, "rcvamt"))
                    msg += "\r\n-จำนวนเงิน";

            }*/

            if (dw_incdeposit.GetItemDouble(1, "paidtype") == 1 || dw_incdeposit.GetItemDouble(1, "paidtype") == 4)
            {

                this.dw_paidby.Reset();

            }

            if (msg != "")
            {
                chkchq = 0;
                this.Complete = false;

                MsgBox.Show("MNSTDD", 0, "กรุณาระบุ " + msg);
                return;

            }

            

            if (dw_incdeposit.GetItemDouble(1, "paidtype") == 2 || dw_incdeposit.GetItemDouble(1, "paidtype") == 3 /*|| dw_incdeposit.GetItemDouble(1, "paidtype") == 4*/)
            {
                if (dw_paidby.RowCount > 0)
                {
                    for (int i = 1; i <= dw_paidby.RowCount; i++)
                    {
                        dw_paidby.SetItemDouble(i, "itemno", i);
                        if (dw_paidby.GetRowStatus(i, DataBuffer.Primary) == RowStatus.NewAndModified)
                        {

                            this.dw_paidby.SetItemDouble(i, "firststf", SysInfo.Staff);
                            this.dw_paidby.SetItemDateTime(i, "firstdate", dGetCurdate);
                            this.dw_paidby.SetItemDouble(i, "laststf", SysInfo.Staff);
                            this.dw_paidby.SetItemDateTime(i, "lastdate", dGetCurdate);
                        }
                        else
                        {
                            this.dw_paidby.SetItemDouble(i, "laststf", SysInfo.Staff);
                            this.dw_paidby.SetItemDateTime(i, "lastdate", dGetCurdate);
                        }


                        chkchq = 1;
                    }
                }
                
            }

            if (this.dw_incdeposit.IsItemsNull("depositamt"))
            {
                this.Complete = false;
                return;
            }
            else 
            {
                if (this.dw_incdeposit.GetItemDouble(1, "depositamt") == 0)
                {
                    MsgBox.Show("กรุณาป้อนข้อมูล 'จำนวนเงิน'","",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    this.Complete = false;
                    return;
                    
                }
            }
            if (this.dw_incdeposit.IsItemsNull("lctflag"))
            {
                this.Complete = false;
                return;
            }
            else 
            {
                if (this.dw_incdeposit.GetItemDouble(1, "lctflag") == 1)
                {
                    if (this.dw_incdeposit.IsItemsNull("ward"))
                    {
                        this.Complete = false;
                        return;
                    }
                }
            }
            if (this.dw_incdeposit.IsItemsNull("paidtype"))
            {
                this.Complete = false;
                return;
            }
            if (!this.dw_incdeposit.IsItemNull(1, "chk") && this.dw_incdeposit.GetItemDouble(1, "chk") == 1)
            {

                if (this.dw_incdeposit.IsItemsNull("cancelremark"))
                {
                    this.Complete = false;
                    return;
                }

                if (ds_dctorderdeposit != null && ds_dctorderdeposit.RowCount > 0)
                {
                    for (int ii = 1; ii <= ds_dctorderdeposit.RowCount; ii++)
                    {
                        ds_dctorderdeposit.SetItemNull(ii, "depositno");
                        ds_dctorderdeposit.SetItemDouble(ii, "status", 1);

                        ds_dctorderdeposit.SetItemDateTime(ii, "lastdate", dGetCurdate);
                        ds_dctorderdeposit.SetItemDouble(ii, "laststf", this.SysInfo.Staff);
                    }
                }


            }
            else
            {
                if (ds_dctorderdeposit != null && ds_dctorderdeposit.RowCount > 0)
                {
                    for (int ii = 1; ii <= ds_dctorderdeposit.RowCount; ii++)
                    {

                        if (ds_dctorderdeposit.GetItemDouble(ii, "status") == 1)
                        {
                            ds_dctorderdeposit.SetItemDouble(ii, "status", 2);
                            ds_dctorderdeposit.SetItemDateTime(ii, "lastdate", dGetCurdate);
                            ds_dctorderdeposit.SetItemDouble(ii, "laststf", this.SysInfo.Staff);
                        }
                    }
                }

            }

            //if (dw_incdeposit.IsItemNull(1, "refdeposit") == false)
            //{
            //    this.dw_incdeposit.SetItemString(1, "refdepositno", dw_incdeposit.GetItemString(1, "refdeposit"));
            //    //this.dw_incdeposit.SetItemString(1, "refdepositno", dw_incdeposit.GetItemString(1, "refdeposit"));

            //}
            if (this.dw_incdeposit.GetRowStatus(1, DataBuffer.Primary) == RowStatus.NewAndModified)
            {
                //this.dw_incdeposit.SetItemDouble(1, "hn", this.PtInfo.IntHN);
                this.dw_incdeposit.SetItemDouble(1, "firststf", SysInfo.Staff);
                this.dw_incdeposit.SetItemDateTime(1, "firstdate", dGetCurdate);
                this.dw_incdeposit.SetItemDouble(1, "refdefpositstf", SysInfo.Staff);
                this.dw_incdeposit.SetItemString(1, "computername", SysInfo.ComputerName);
                this.dw_incdeposit.SetItemDouble(1, "computerlct", SysInfo.ComputerLct);
                if (PtInfo.IPtInfo != null && PtInfo.IPtInfo.IntAN != 0)
                {
                    dw_incdeposit.SetItemDouble(1, "an", PtInfo.IPtInfo.IntAN);
                }

                if (rcptlct != 0)
                {
                    dw_incdeposit.SetItemDouble(1, "lctsend", rcptlct);
                }

                if (icsndlct != 0)
                {
                    dw_incdeposit.SetItemDouble(1, "lctretcashsend", icsndlct);
                }
            }
            this.dw_incdeposit.SetItemDouble(1, "laststf", SysInfo.Staff);
            this.dw_incdeposit.SetItemDateTime(1, "lastdate", dGetCurdate);

            int _row = this.dw_depositordertype.RowCount;
            for (int ii = _row; ii >= 1; ii--)
            {
                if (this.dw_depositordertype.GetRowStatus(ii, DataBuffer.Primary) == RowStatus.NewAndModified)
                {
                    if (!this.dw_incdeposit.IsItemNull(1, "dispositno"))
                    {
                        this.dw_depositordertype.SetItemDouble(ii, "depositno", this.dw_incdeposit.GetItemDouble(1, "dispositno"));
                    }
                    this.dw_depositordertype.SetItemDouble(ii, "firststf", SysInfo.Staff);
                    this.dw_depositordertype.SetItemDateTime(ii, "firstdate", dGetCurdate);
                    
                }
                this.dw_depositordertype.SetItemDouble(ii, "laststf", SysInfo.Staff);
                this.dw_depositordertype.SetItemDateTime(ii, "lastdate", dGetCurdate); 
                             
            }
        }

        private void incdeposit_UE_Save(object sender, EventArgs e)
        {
            if (this.dw_incdeposit.IsItemNull(1, "dispositno"))
            {
                chkcoopy = 1;
                uf_saveGen();
            }
            else 

            {
                chkcoopy = 0;
                uf_save(); 
            }
        }

        private void uf_saveGen()
        {
            RemoteSaveGenNo rmtSaveGen = new RemoteSaveGenNo();
            ReturnMsgNo retMsgNo = new ReturnMsgNo();

            rmtSaveGen.rmtGen = new RemoteGenNo[1];
            rmtSaveGen.rmtGen[0].TableName = "INCDEPOSITNO";
            rmtSaveGen.rmtGen[0].nLength = 7;
            rmtSaveGen.rmtGen[0].YearSel = YearType.BuddhaYear;
            rmtSaveGen.rmtGen[0].genTyp = GenType.General;
            rmtSaveGen.rmtGen[0].ConCatKeyColumn = EConCat.NoConCatKeyColumn;

            if (chkchq == 0)
            {
                rmtSaveGen.rmtGen[0].DwSetGen = new DwSetGenNo[3];

                rmtSaveGen.rmtGen[0].DwSetGen[0].DwName = "dw_incdeposit";
                rmtSaveGen.rmtGen[0].DwSetGen[0].ColName = "dispositno";

                rmtSaveGen.rmtGen[0].DwSetGen[1].DwName = "dw_depositordertype";
                rmtSaveGen.rmtGen[0].DwSetGen[1].ColName = "depositno";

                rmtSaveGen.rmtGen[0].DwSetGen[2].DwName = "dw_dctorderdeposit";
                rmtSaveGen.rmtGen[0].DwSetGen[2].ColName = "depositno";


                rmtSaveGen.rmtSave = new RemoteSave[3];
                rmtSaveGen.rmtSave[0].Name = "dw_incdeposit";
                rmtSaveGen.rmtSave[0].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[0].Changes = this.dw_incdeposit.GetChanges();
                rmtSaveGen.rmtSave[0].IsGen = true;

                rmtSaveGen.rmtSave[1].Name = "dw_depositordertype";
                rmtSaveGen.rmtSave[1].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[1].Changes = this.dw_depositordertype.GetChanges();
                rmtSaveGen.rmtSave[1].IsGen = true;

                rmtSaveGen.rmtSave[2].Name = "dw_dctorderdeposit";
                rmtSaveGen.rmtSave[2].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[2].Changes = this.ds_dctorderdeposit.GetChanges();
                rmtSaveGen.rmtSave[2].IsGen = true;
            }
            else
            {
                rmtSaveGen.rmtGen[0].DwSetGen = new DwSetGenNo[4];

                rmtSaveGen.rmtGen[0].DwSetGen[0].DwName = "dw_incdeposit";
                rmtSaveGen.rmtGen[0].DwSetGen[0].ColName = "dispositno";

                rmtSaveGen.rmtGen[0].DwSetGen[1].DwName = "dw_depositordertype";
                rmtSaveGen.rmtGen[0].DwSetGen[1].ColName = "depositno";

                rmtSaveGen.rmtGen[0].DwSetGen[2].DwName = "dw_desppaidby";
                rmtSaveGen.rmtGen[0].DwSetGen[2].ColName = "depositno";

                rmtSaveGen.rmtGen[0].DwSetGen[3].DwName = "dw_dctorderdeposit";
                rmtSaveGen.rmtGen[0].DwSetGen[3].ColName = "depositno";

                rmtSaveGen.rmtSave = new RemoteSave[4];
                rmtSaveGen.rmtSave[0].Name = "dw_incdeposit";
                rmtSaveGen.rmtSave[0].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[0].Changes = this.dw_incdeposit.GetChanges();
                rmtSaveGen.rmtSave[0].IsGen = true;

                rmtSaveGen.rmtSave[1].Name = "dw_depositordertype";
                rmtSaveGen.rmtSave[1].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[1].Changes = this.dw_depositordertype.GetChanges();
                rmtSaveGen.rmtSave[1].IsGen = true;

                rmtSaveGen.rmtSave[2].Name = "dw_desppaidby";
                rmtSaveGen.rmtSave[2].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[2].Changes = this.dw_paidby.GetChanges();
                rmtSaveGen.rmtSave[2].IsGen = true;

                rmtSaveGen.rmtSave[3].Name = "dw_dctorderdeposit";
                rmtSaveGen.rmtSave[3].PBLName = this.PBLName;
                rmtSaveGen.rmtSave[3].Changes = this.ds_dctorderdeposit.GetChanges();
                rmtSaveGen.rmtSave[3].IsGen = true;
            }

            try
            {
                retMsgNo = this.RemotingLib.SetDataWindowsChangeGenNo(rmtSaveGen);
                if (retMsgNo.MsgStatus == EMsgStatus.OK)
                {
                    MsgBox.Show("RCPT", 3);

                    this.dw_incdeposit.SetItemDecimal(1, "dispositno", Convert.ToDecimal(retMsgNo.GenNo["INCDEPOSITNO"]));

                    for (int ii = 1; ii <= ds_dctorderdeposit.RowCount;ii++ )
                    {
                        this.ds_dctorderdeposit.SetItemDecimal(ii, "depositno", Convert.ToDecimal(retMsgNo.GenNo["INCDEPOSITNO"]));
                    }

                    this.dw_incdeposit.ResetUpdateStatus();
                    this.dw_depositordertype.ResetUpdateStatus();
                    this.dw_paidby.ResetUpdateStatus();
                    this.ds_dctorderdeposit.ResetUpdateStatus();
                    dw_paidby.Reset();
                }
                else
                {
                    MsgBox.Show("RCPT", 4, retMsgNo.MsgText);
                }
                chkcoopy = 1;
                this.OnUE_Print(null, null);
                chkcoopy = 0;
                this.OnUE_Print(null, null);
                
                //this.OnUE_New(null, null);
                this.UM_settran();
            }
            catch (Exception emeg)
            {
                MsgBox.Show(emeg.Message);
            }
        }

        private void uf_save()
        {
            //this.Complete = true;
            this.dw_incdeposit.AcceptText();
            this.dw_depositordertype.AcceptText();
            RemoteSave[] rmtdw = new RemoteSave[2];
            ReturnMsg rmtms = new ReturnMsg();

            if (chkchq == 0)
            {
                rmtdw = new RemoteSave[3];
                rmtdw[0].Name = "dw_incdeposit";
                rmtdw[0].PBLName = this.PBLName;
                rmtdw[0].Changes = this.dw_incdeposit.GetChanges();

                rmtdw[1].Name = "dw_depositordertype";
                rmtdw[1].PBLName = this.PBLName;
                rmtdw[1].Changes = this.dw_depositordertype.GetChanges();

                rmtdw[2].Name = "dw_dctorderdeposit";
                rmtdw[2].PBLName = this.PBLName;
                rmtdw[2].Changes = this.ds_dctorderdeposit.GetChanges();
            }
            else
            {
                 rmtdw = new RemoteSave[4];
                rmtdw[0].Name = "dw_incdeposit";
                rmtdw[0].PBLName = this.PBLName;
                rmtdw[0].Changes = this.dw_incdeposit.GetChanges();

                rmtdw[1].Name = "dw_depositordertype";
                rmtdw[1].PBLName = this.PBLName;
                rmtdw[1].Changes = this.dw_depositordertype.GetChanges();
                
                rmtdw[2].Name = "dw_desppaidby";
                rmtdw[2].PBLName = this.PBLName;
                rmtdw[2].Changes = this.dw_paidby.GetChanges();

                rmtdw[3].Name = "dw_dctorderdeposit";
                rmtdw[3].PBLName = this.PBLName;
                rmtdw[3].Changes = this.ds_dctorderdeposit.GetChanges();
            }

            try
            {
                rmtms = this.RemotingLib.SetDataWindowChanges(rmtdw);
                if (rmtms.MsgStatus != EMsgStatus.OK)
                {
                    MsgBox.Show("MNSTDD", 2, rmtms.MsgText);
                    //this.Complete = false;
                    return;
                }
                MsgBox.Show("MNSTDD", 1);
            }
            catch (Exception err)
            {
                MsgBox.Show(err.Message);
                //this.Complete = false;
                throw err;
            }
            dw_paidby.Reset();
            this.dw_incdeposit.ResetUpdateStatus();
            this.dw_depositordertype.ResetUpdateStatus();
            this.dw_paidby.ResetUpdateStatus();
            this.ds_dctorderdeposit.ResetUpdateStatus();

            if (!this.dw_incdeposit.IsItemNull(1, "canceldate"))
            {
                this.OnUE_Print(null, null);
            }
            this.UM_settran();
            //this.OnUE_New(null, null);
            //this.uf_setTran();
        }

        private void btn_ordertype_Click(object sender, EventArgs e)
        {
            ADataStore _Dst = new ADataStore();

            popup_ordertype popup = new popup_ordertype();
            popup.BackColor = this.BackColor;
            popup.ShowInTaskbar = false;
            popup.RemotingLib = this.RemotingLib;
            popup.PtInfo = this.PtInfo;
            if (this.dw_depositordertype != null)
                popup.DFS = this.dw_depositordertype.GetFullState();
            DialogResult diaReslt;
            diaReslt = popup.ShowDialog();

            if (diaReslt == DialogResult.OK)   // เช็คว่า เป็น OK หรือ ไม่
            {
                for (int ii = this.dw_depositordertype.RowCount; ii > 0; ii--)
                {
                    dw_depositordertype.DeleteRow(ii);
                }
                _Dst.SetFullState(popup.prmFullState);
                if (_Dst.RowCount > 0)
                {

                    bool isPatho = false;
                    for (int ii = 1; ii <= _Dst.RowCount; ii++)
                    {
                        int _find1 = this.dw_depositordertype.FindRow("ordertype = " + _Dst.GetItemDouble(ii, "ordertype"), 1, this.dw_depositordertype.RowCount);
                        if (_find1 == 0)
                        {
                            int rr = this.dw_depositordertype.InsertRow(0);
                            this.dw_depositordertype.SetItemDouble(rr, "ordertype", _Dst.GetItemDouble(ii, "ordertype"));
                            this.dw_depositordertype.SetItemString(rr, "name", _Dst.GetItemString(ii, "name"));

                            if (_Dst.GetItemDouble(ii, "ordertype") == 34)
                            {
                                isPatho = true;
                            }
                        }
                    }

                    if (isPatho && this.PtInfo != null)
                    {
                        popup_dctorderdeposit frm = new popup_dctorderdeposit();
                        frm.SysInfo = this.SysInfo;
                        frm.PtInfo = this.PtInfo;
                        frm.HptProp = this.HptProp;
                        frm.RemotingLib = this.RemotingLib;
                        frm.StartPosition = FormStartPosition.CenterScreen;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            ds_dctorderdeposit.SetFullState(frm.DFS);
                            ds_dctorderdeposit.SetFilter("chk = 1");
                            ds_dctorderdeposit.Filter();

                            if (ds_dctorderdeposit.RowCount > 0)
                            {
                                if (!ds_dctorderdeposit.IsItemNull(1, "sum_incamt"))
                                {
                                    this.dw_incdeposit.SetItemDouble(1, "depositamt", ds_dctorderdeposit.GetItemDouble(1, "sum_incamt"));
                                }
                            }

                           
                        }
                        frm.Dispose();
                    }
                }
            }
        }

        private void dw_incdeposit_grid_DoubleClick(object sender, EventArgs e)
        {
            if (this.dw_incdeposit_grid.RowCount > 0)
            {
                int row = this.dw_incdeposit_grid.CurrentRow;
                this.dw_incdeposit.SetRedrawOff();
                this.dw_depositordertype.SetRedrawOff();

                RemoteDfRet[] rmtRef1 = new RemoteDfRet[4];
                RemoteDw[] rmtDw = new RemoteDw[4];

                rmtDw[0].Name = "dw_incdeposit";
                rmtDw[0].PBLName = PBLName;
                rmtDw[0].Expression = "  incdesposit.dispositno = " + this.dw_incdeposit_grid.GetItemDouble(row, "dispositno");

                rmtDw[1].Name = "dw_depositordertype";
                rmtDw[1].PBLName = PBLName;
                rmtDw[1].Expression = "  depositordertype.depositno = " + this.dw_incdeposit_grid.GetItemDouble(row, "dispositno");

                rmtDw[2].Name = "dw_desppaidby";
                rmtDw[2].PBLName = PBLName;
                rmtDw[2].Expression = "  depositpaidby.depositno = " + this.dw_incdeposit_grid.GetItemDouble(row, "dispositno");

                rmtDw[3].Name = "dw_dctorderdeposit";
                rmtDw[3].PBLName = PBLName;
                rmtDw[3].Expression = "  dctorderdeposit.depositno = " + this.dw_incdeposit_grid.GetItemDouble(row, "dispositno");

                try
                {
                    rmtRef1 = RemotingLib.GetFullStateDws(rmtDw);
                }
                catch (Exception ex)
                {
                    MsgBox.Show(ex.Message);
                }
                if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef1)) { return; }
              
                this.dw_incdeposit.SetFullState(rmtRef1[0].FullState);
                this.dw_depositordertype.SetFullState(rmtRef1[1].FullState);
                this.dw_paidby.SetFullState(rmtRef1[2].FullState);

                ds_dctorderdeposit.SetFullState(rmtRef1[3].FullState);

                if (dw_incdeposit.IsItemNull(1, "canceldate") == true)
                {
                    dw_paidby.Enabled = false;
                }
                else
                {
                    dw_paidby.Enabled = false;
                }
                
                this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime", "d_canceldate");
                this.dw_incdeposit_grid.popMenuSwitch = "100";
                this.dw_depositordertype.popMenuSwitch = "001";

                if (_rcptlct == this.dw_incdeposit_grid.GetItemDouble(row, "rcptlct"))
                {
                    if (this.dw_incdeposit_grid.GetItemDouble(row, "c_amt") > 0)
                    {
                        if (this.dw_incdeposit.IsItemNull(1, "canceldate") == true)
                        {
                            if (!this.dw_incdeposit.IsItemNull(1, "cashsendno") && this.dw_incdeposit.GetItemDouble(1, "cashsendno") > 0)
                            {
                                US_SwitchObject("depositamt", false);
                                US_SwitchObject("deposittype", false);
                                US_SwitchObject("refdeposit", false);
                                US_SwitchObject("dscp", false);
                                MsgBox.Show("นำส่งเงินแล้ว", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.btn_ordertype.Enabled = false;
                                this.dw_incdeposit.Modify("DataWindow.ReadOnly = Yes");
                                this.Complete = false;
                            }
                            else
                            {
                                if (this.dw_incdeposit.GetItemDouble(1, "deposittype") == 3)
                                {
                                    this.btn_ordertype.Enabled = true;
                                }
                                else { this.btn_ordertype.Enabled = false; }

                                US_SwitchObject("depositamt", true);
                                US_SwitchObject("deposittype", true);
                                US_SwitchObject("refdeposit", true);
                                US_SwitchObject("dscp", true);
                                this.dw_incdeposit.Modify("DataWindow.ReadOnly = No");

                               
                            }
                        }
                        else
                        {
                            this.btn_ordertype.Enabled = false;
                            US_SwitchObject("depositamt", false);
                            US_SwitchObject("deposittype", false);
                            US_SwitchObject("refdeposit", false);
                            US_SwitchObject("dscp", false);
                            this.dw_incdeposit.SetItemDouble(1, "chk", 1);
                            this.dw_incdeposit.Modify("DataWindow.ReadOnly = Yes");
                            this.dw_depositordertype.popMenuSwitch = "000";
                        }

                    }
                    else
                    {
                        US_SwitchObject("depositamt", false);
                        US_SwitchObject("deposittype", false);
                        US_SwitchObject("refdeposit", false);
                        US_SwitchObject("dscp", false);
                        MsgBox.Show("ไม่มียอดเงินคงเหลือ", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.btn_ordertype.Enabled = false;
                        this.dw_incdeposit.Modify("DataWindow.ReadOnly = Yes");
                        this.dw_depositordertype.popMenuSwitch = "000";
                        this.Complete = false;
                       
                    }
                }
                else 
                {
                    US_SwitchObject("depositamt", false);
                    US_SwitchObject("deposittype", false);
                    US_SwitchObject("refdeposit", false);
                    US_SwitchObject("dscp", false);
                    MsgBox.Show("จุดเก็บเงินไม่ตรงกัน", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.btn_ordertype.Enabled = false;
                    this.dw_incdeposit.Modify("DataWindow.ReadOnly = Yes");
                    this.Complete = false;
                }

            this.dw_incdeposit.SetRedrawOn();
            this.dw_depositordertype.SetRedrawOn();
            this.dw_incdeposit_grid.SetRedrawOn();
            chkcoopy = 0;
            this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);               
            }
        }

        private void dw_incdeposit_grid_UE_AddRow(object sender, EventArgs e)
        {
            dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
            dCurrTime = AbsTools.AbsLib.SrvCliLib.ToIntTime(SrvCliLib.ToExtD(SrvCliLib.GetCurDate(), "%0H:%0M:%0s"));
            if (this.dw_incdeposit_grid.RowCount > 0)
            {
                RemoteTrans[] rmtTrn = new RemoteTrans[2];
                RemoteDfRet[] rmtRef = new RemoteDfRet[2];

                rmtTrn[0].Name = "dw_incdeposit";
                rmtTrn[0].PBLName = PBLName;

                rmtTrn[1].Name = "dw_depositordertype";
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
                this.dw_incdeposit.SetRedrawOff();
                this.dw_depositordertype.SetRedrawOff();
                this.dw_incdeposit.SetFullState(rmtRef[0].FullState);
                this.dw_depositordertype.SetFullState(rmtRef[1].FullState);

                this.dw_incdeposit.SetItemDouble(1, "hn", this.PtInfo.IntHN);
                if (this.PtInfo.IPtInfo != null)
                {
                    if (this.PtInfo.IPtInfo.IntHN != 0)
                    {
                        this.dw_incdeposit.SetItemDouble(1, "an", this.PtInfo.IPtInfo.IntAN);
                        this.dw_incdeposit.SetItemDouble(1, "ward", this.PtInfo.IPtInfo.Ward);
                        this.dw_incdeposit.SetItemDouble(1, "lctflag", 2);
                    }
                }
                this.dw_incdeposit.SetItemDateTime(1, "depositdate", dGetCurdate.Date);
                this.dw_incdeposit.SetItemDouble(1, "deposittime", dCurrTime);
                this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime");
                this.dw_incdeposit.SetItemDouble(1, "firststf", SysInfo.Staff);
                this.dw_incdeposit.SetItemString(1, "firstnm", SysInfo.DspName);
                this.dw_incdeposit.SetItemDouble(1, "rcptlct", _rcptlct);
                this.dw_incdeposit.SetItemString(1, "rcptlctnm", _rcptlctnm);
                this.dw_incdeposit_grid.popMenuSwitch = "100";
                this.btn_ordertype.Enabled = false;

                this.dw_depositordertype.Reset();
                this.dw_incdeposit.SetRedrawOn();
                this.dw_depositordertype.SetRedrawOn();
                this.dw_incdeposit.Modify("chk.Protect= '1'");
                this.dw_incdeposit.Modify("DataWindow.ReadOnly = No");
                this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);

                ds_dctorderdeposit.Reset();
            }
        }

        private void dw_depositordertype_UE_DeleteRow(object sender, EventArgs e)
        {
            if (this.dw_depositordertype.RowCount > 0)
            {               
                this.dw_depositordertype.DeleteRow(this.dw_depositordertype.CurrentRow);
            }       
        }

        private void dw_incdeposit_UE_PreItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            this.dw_incdeposit.AcceptText();
            if (e.ColumnName == "deposittype")
            {               
                if (e.Data != "")
                {                   
                    if (e.Data == "3")
                    {
                        this.btn_ordertype.Enabled = true;
                    }
                    else { this.btn_ordertype.Enabled = false; }
                }
            }

            if (e.ColumnName == "chk")
            {
                if (e.Data == "1")
                {
                    US_SwitchObject("cancelremark", true);
                    this.dw_incdeposit.SetItemDouble(1, "cancelstf", SysInfo.Staff);
                    this.dw_incdeposit.SetItemDateTime(1, "canceldate", dGetCurdate);
                    this.dw_incdeposit.setDataDateTime("d_canceldate");
                    this.dw_incdeposit.SetItemDouble(1, "chk", 1);
                }
                else 
                { 
                    US_SwitchObject("cancelremark", false);
                    this.dw_incdeposit.SetItemNull(1, "cancelstf");
                    this.dw_incdeposit.SetItemNull(1, "canceldate");
                    this.dw_incdeposit.SetItemNull(1, "cancelremark");
                    this.dw_incdeposit.setDataDateTime("d_canceldate");
                    this.dw_incdeposit.SetItemDouble(1, "chk", 0);
                }
            }
            if (e.ColumnName == "lctflag")
            {
                if (e.Data == "2")
                {
 
                }
            }

            if (e.ColumnName == "paidtype")
            {
                if (e.Data == "2")
                {
                    dw_paidby.Enabled = true;
                }
            }
        }

        private void incdeposit_UE_Preview(object sender, EventArgs e)
        {
           // UM_SetPrinterRCPT();
            if (this.dw_incdeposit_grid.RowCount > 0)
            {
                bool is_cancel = false;

                if (!this.dw_incdeposit_grid.IsItemNull(this.dw_incdeposit_grid.CurrentRow, "dispositno"))
                {
                    RemoteDw rmtDw = new RemoteDw();
                    RemoteDfRet rmtRet = new RemoteDfRet();
                    if (dw_incdeposit.IsItemNull(1, "canceldate") == false)
                    {

                        rmtDw.Name = "dw_incdeposit_rpt_cancel";
                        is_cancel = true;
                    }
                    else
                    {
                        chkcoopy = 0;

                        rmtDw.Name = "dw_incdeposit_rpt";

                        //if (chkcoopy == 1)
                        //{
                        //    rmtDw.Name = "dw_incdeposit_rpt";
                        //}
                        //else
                        //{
                        //    rmtDw.Name = "dw_incdeposit_rpt_copy";
                        //}
                    }
                    //rmtDw.Name = "dw_incdeposit_rpt";
                    rmtDw.PBLName = PBLName;
                    rmtDw.Expression = "incdesposit.dispositno = " + this.dw_incdeposit_grid.GetItemDouble(this.dw_incdeposit_grid.CurrentRow, "dispositno");
                    if (!this.dw_incdeposit_grid.IsItemNull(this.dw_incdeposit_grid.CurrentRow, "an"))
                    {
                        rmtDw.Expression = rmtDw.Expression + " and ipt.an = " + this.dw_incdeposit_grid.GetItemDouble(this.dw_incdeposit_grid.CurrentRow, "an");
                    }
                    //rmtDw.RetrievalArguments = new object[] { batch_1 };
                    rmtRet = this.RemotingLib.GetFullStateDw(rmtDw);

                    ADataStore ds = new ADataStore();
                    ds.SetFullState(rmtRet.FullState);

                    if (is_cancel == false)
                    {
                        ds.Modify("t_copy.Visible='1'");
                    }

                    if (this._HstPrinterRCPT.Contains("printernm"))
                    { ds.Modify("DataWindow.Printer='" + this._HstPrinterRCPT["printernm"].ToString() + "'"); }
                    if (ds.RowCount > 0)
                    {
                        AMDIParent.OpenReport(ds.GetFullState());
                    }
                }
            }
        }

        private void UM_settran()
        {
            dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();

            RemoteDfRet[] rmtRef = new RemoteDfRet[3];
            RemoteDw[] rmtDw = new RemoteDw[3];

            rmtDw[0].Name = "dw_incdeposit_grid";
            rmtDw[0].PBLName = PBLName;
            rmtDw[0].Expression = "incdesposit.hn = " + this.PtInfo.IntHN;

            rmtDw[1].Name = "dw_reincdeposit_grid";
            rmtDw[1].PBLName = PBLName;
            rmtDw[1].Expression = "incdesposit.hn = " + this.PtInfo.IntHN;

            rmtDw[2].Name = "dw_dctorderdeposit";
            rmtDw[2].PBLName = PBLName;
            rmtDw[2].Expression = "dctorderdeposit.hn = -789";

            RemoteTrans[] rmtTrn = new RemoteTrans[2];
            RemoteDfRet[] rmtRef1 = new RemoteDfRet[2];

            rmtTrn[0].Name = "dw_incdeposit";
            rmtTrn[0].PBLName = PBLName;

            rmtTrn[1].Name = "dw_depositordertype";
            rmtTrn[1].PBLName = PBLName;

            try
            {
                rmtRef1 = this.RemotingLib.SetTrans(rmtTrn);
                rmtRef = RemotingLib.GetFullStateDws(rmtDw);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
            if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef)) { return; }
            this.dw_incdeposit.SetRedrawOff();
            this.dw_incdeposit_grid.SetRedrawOff();
            this.dw_depositordertype.SetRedrawOff();
            this.dw_incdeposit_grid.SetFullState(rmtRef[0].FullState);
            this.dw_reincdeposit.SetFullState(rmtRef[1].FullState);
            this.dw_incdeposit.SetFullState(rmtRef1[0].FullState);
            this.dw_depositordertype.SetFullState(rmtRef1[1].FullState);
            this.dw_incdeposit_grid.useFocusIndicator = true;

            this.dw_incdeposit.SetItemDouble(1, "hn", this.PtInfo.IntHN);
            this.dw_incdeposit.SetItemDateTime(1, "depositdate", dGetCurdate.Date);
            this.dw_incdeposit.SetItemDouble(1, "deposittime", dCurrTime);
            this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime");
            this.dw_incdeposit.SetItemDouble(1, "firststf", SysInfo.Staff);
            this.dw_incdeposit.SetItemString(1, "firstnm", SysInfo.DspName);
            this.dw_incdeposit.SetItemDouble(1, "rcptlct", _rcptlct);
            this.dw_incdeposit.SetItemString(1, "rcptlctnm", _rcptlctnm);
            this.dw_depositordertype.Reset();
            this.dw_incdeposit_grid.popMenuSwitch = "100";
            this.btn_ordertype.Enabled = false;

            this.dw_incdeposit.SetRedrawOn();
            this.dw_incdeposit_grid.SetRedrawOn();
            this.dw_depositordertype.SetRedrawOn();
            this.dw_incdeposit.Modify("chk.Protect= '1'");
            US_SwitchObject("depositamt", true);
            US_SwitchObject("deposittype", true);
            US_SwitchObject("refdeposit", true);
            US_SwitchObject("dscp", true);
            this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);

            this.ds_dctorderdeposit.SetFullState(rmtRef[2].FullState);

        }

        private void dw_incdeposit_grid_UE_DeleteRow(object sender, EventArgs e)
        {
           
        }

        private void incdeposit_UE_Delete(object sender, EventArgs e)
        {
            if (this.dw_incdeposit.IsItemNull(1, "returndate"))
            {
                US_SwitchObject("cancelremark", true);
                this.dw_incdeposit.SetItemDouble(1, "cancelstf", SysInfo.Staff);
                this.dw_incdeposit.SetItemDateTime(1, "canceldate", dGetCurdate);
                this.dw_incdeposit.setDataDateTime("d_canceldate");
                this.dw_incdeposit.SetItemDouble(1, "chk", 1);
                //this.dw_incdeposit.SetItemDouble(1, "cancelstf", SysInfo.Staff);
                //this.dw_incdeposit.SetItemDateTime(1, "canceldate",dGetCurdate);
            }
            else 
            {
                MsgBox.Show("ไม่สามารถยกเลิกรายการนี้ได้", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); //ทำการตัดยอดชำระแล้ว 
                return;
            }
        }

        private void dw_reincdeposit_DoubleClick(object sender, EventArgs e)
        {
            //if (this.dw_reincdeposit.RowCount > 0)
            //{
            //    int row = this.dw_reincdeposit.CurrentRow;
            //    //this.btn_hn.Enabled = true;

            //    RemoteDfRet[] rmtRef1 = new RemoteDfRet[1];
            //    RemoteDw[] rmtDw = new RemoteDw[1];

            //    rmtDw[0].Name = "dw_incdeposit";
            //    rmtDw[0].PBLName = PBLName;
            //    rmtDw[0].Expression = "  incdesposit.dispositno = " + this.dw_reincdeposit.GetItemDouble(row, "dispositno");
            
            //    try
            //    {
            //        rmtRef1 = RemotingLib.GetFullStateDws(rmtDw);
            //    }
            //    catch (Exception ex)
            //    {
            //        MsgBox.Show(ex.Message);
            //    }
            //    if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRef1)) { return; }
            //    this.dw_incdeposit.SetRedrawOff();               
            //    this.dw_incdeposit.SetFullState(rmtRef1[0].FullState);

            //    this.dw_incdeposit.setDataDateTime("d_depositdate", "t_deposittime", "d_canceldate");
            //    this.dw_incdeposit_grid.popMenuSwitch = "100";
            //    this.dw_depositordertype.popMenuSwitch = "001";
            //    if (this.dw_incdeposit.GetItemDouble(1, "deposittype") != 1)
            //    {
            //        this.btn_ordertype.Enabled = true;
            //    }
            //    else { this.btn_ordertype.Enabled = false; }

            //    if (!this.dw_incdeposit.IsItemNull(1, "refdefpositstf"))
            //    {
            //        if (this.dw_incdeposit.IsItemNull(1, "returnamt") == true)
            //        {
            //            if (this.dw_incdeposit.GetItemDouble(1, "refdefpositstf") != SysInfo.Staff)
            //            {
            //                US_SwitchObject("deposittype", false);
            //                US_SwitchObject("refdeposit", false);
            //                US_SwitchObject("dscp", false);
            //                US_SwitchObject("ward", false);
            //                US_SwitchObject("depositamt", false);
            //                this.dw_incdeposit.Modify("lctflag.Protect= '1'");
            //                this.dw_incdeposit.Modify("paidtype.Protect= '1'");
            //                this.btn_ordertype.Enabled = false;
            //            }
            //            else
            //            {
            //                US_SwitchObject("deposittype", true);
            //                US_SwitchObject("refdeposit", true);
            //                US_SwitchObject("dscp", true);
            //                US_SwitchObject("ward", true);
            //                US_SwitchObject("depositamt", true);
            //                this.dw_incdeposit.Modify("lctflag.Protect= '0'");
            //                this.dw_incdeposit.Modify("paidtype.Protect= '0'");
            //                this.btn_ordertype.Enabled = true;
            //            }
            //            this.dw_incdeposit.Modify("chk.Protect= '0'");
            //        }
            //        else
            //        {
            //            US_SwitchObject("deposittype", false);
            //            US_SwitchObject("refdeposit", false);
            //            US_SwitchObject("dscp", false);
            //            US_SwitchObject("ward", false);
            //            US_SwitchObject("depositamt", false);
            //            this.dw_incdeposit.Modify("lctflag.Protect= '1'");
            //            this.dw_incdeposit.Modify("paidtype.Protect= '1'");
            //            this.btn_ordertype.Enabled = false;
            //            this.dw_incdeposit.Modify("chk.Protect= '1'");
            //        }
            //    }
            //    this.dw_incdeposit.SetRedrawOn();
            //    this.dw_incdeposit_grid.SetRedrawOn();
            //    this.dw_incdeposit.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);
            //    //this.dw_incdeposit.SetItemDouble(1, "lctflag", this.dw_incdeposit_grid.GetItemDouble(this.dw_incdeposit_grid.CurrentRow, "lctflag"));
            //}
        }
        private void UM_SetPrinterRCPT()
        {
            this._HstPrinterRCPT = new Hashtable();
            this._HstPrinterRCPT = AbsTools.AbsLib.CliLib.GetPrinter(this.RemotingLib, AbsTools.AbsLib.SrvCliLib.GetEnvMachine().MacAddress.ToString(), "ICRCPT-DEPOSIT");

            if (_HstPrinterRCPT["printernm"] == null)
            {
                this._HstPrinterRCPT = AbsTools.AbsLib.CliLib.GetPrinter2(this.RemotingLib, this.SysInfo.ComputerName, "ICRCPT-DEPOSIT");
            }

            //this._HstPrinterRCPT = AbsTools.AbsLib.CliLib.GetPrinter(this.RemotingLib, this.AMDIParent.envMachine.MacAddress.ToString() + "-ICRCPT-RCPT");

            //this.UM_SetDisplayPrinter(this._HstPrinterRCPT, this.lnkRCPT);
        }

        private void incdeposit_UE_Print(object sender, EventArgs e)
        {
            
            if (!this.dw_incdeposit.IsItemNull(1, "dispositno"))
            {
                RemoteDw rmtDw = new RemoteDw();
                RemoteDfRet rmtRet = new RemoteDfRet();

                bool is_cancel = false;

                if (dw_incdeposit.IsItemNull(1, "canceldate") == false)
                {
                    is_cancel = true;
                    rmtDw.Name = "dw_incdeposit_rpt_cancel";
                }
                else
                {
                    rmtDw.Name = "dw_incdeposit_rpt";

                    //if (chkcoopy == 1)
                    //{
                    //    rmtDw.Name = "dw_incdeposit_rpt";
                    //}
                    //else
                    //{
                    //    rmtDw.Name = "dw_incdeposit_rpt_copy"; 
                    //}
                }
                rmtDw.PBLName = PBLName;
                rmtDw.Expression = "incdesposit.dispositno = " + this.dw_incdeposit.GetItemDouble(1, "dispositno");
                //rmtDw.RetrievalArguments = new object[] { batch_1 };
                rmtRet = this.RemotingLib.GetFullStateDw(rmtDw);

                ADataStore ds = new ADataStore();
                ds.SetFullState(rmtRet.FullState);

                if (is_cancel == false && chkcoopy == 0)
                {
                    ds.Modify("t_copy.Visible = '1'");
                }

                if (ds.CurrentRow > 0)
                {
                    if (this._HstPrinterRCPT.Contains("printernm"))
                    { ds.Modify("DataWindow.Printer='" + this._HstPrinterRCPT["printernm"].ToString() + "'"); }
                    ds.Print();
                    //AMDIParent.OpenReport(rmtRet.FullState);
                }
            }
        }

        private void dw_incdeposit_ButtonClicked(object sender, ButtonClickedEventArgs e)
        {
            popup_ward popup = new popup_ward();
            popup.BackColor = this.BackColor;
            popup.ShowInTaskbar = false;
            popup.RemotingLib = this.RemotingLib;
            popup.PtInfo = this.PtInfo;
            DialogResult diaReslt;
            diaReslt = popup.ShowDialog();

            if (diaReslt == DialogResult.OK)   // เช็คว่า เป็น OK หรือ ไม่
            {
                this.dw_incdeposit.SetItemDouble(1, "ward", popup.ward);
            }
        }

        private void aButtonXP2_Click(object sender, EventArgs e)
        {
            double an = 0;
            if (this.PtInfo.IPtInfo == null)
            {
                string sql = "select an from ipt where hn = " + this.PtInfo.IntHN + " and canceldate is null and dchdate is null and an > 58000000 ";
                RemoteDfRet rmtret = new RemoteDfRet();
                rmtret = this.RemotingLib.GetRunTimeDataWindow(sql, FlagNonQuery.Retrieve);
                if (rmtret.RowCount > 0)
                {
                    ADataStore ds = new ADataStore();
                    ds.SetFullState(rmtret.FullState);
                    an = ds.GetItemDouble(1, 1);
                }
            }

            popup_depopd popup = new popup_depopd();
            popup.BackColor = this.BackColor;
            popup.ShowInTaskbar = false;
            popup.RemotingLib = this.RemotingLib;
            popup.PtInfo = this.PtInfo;
            popup.SysInfo = this.SysInfo;
            if (an > 0)
                popup.AN = an;
            //popup.ordercode = ordercode;
            //popup.donatetype = donatetype;
            DialogResult diaReslt;
           
            if (PtInfo.IntHN != 0)
            {
                diaReslt = popup.ShowDialog();
                if (diaReslt == DialogResult.OK)   // เช็คว่า เป็น OK หรือ ไม่
                {


                }
            }
        }

        private void dw_paidby_UE_AddRow(object sender, EventArgs e)
        {
            dw_paidby.InsertRow();
        }

        private void dw_paidby_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            
                if (dw_paidby.CurrentRow > 0)
                {
                    if (e.ColumnName == "rcvamt")
                    {
                        dw_incdeposit.SetItemDouble(1, "depositamt", dw_paidby.GetItemDouble(1, "c_rcvamt"));
                    }
                }
        }

        private void dw_paidby_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            dw_paidby.AcceptText();
            if (dw_paidby.GetColumnName() == "rcvamt")
            {
                dw_incdeposit.SetItemDouble(1, "depositamt", dw_paidby.GetItemDouble(1, "c_rcvamt"));
            }
            //if (dw_paidby.CurrentRow > 0)
            //{
            //    dw_incdeposit.SetItemDouble(1, "depositamt", dw_paidby.GetItemDouble(1, "c_rcvamt"));
            //}
        }

        private void dw_incdeposit_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            if (e.ColumnName == "paidtype")
            {
                if (e.Data == "2" || e.Data == "3" /*|| e.Data == "4"*/)
                {
                    if (dw_incdeposit.IsItemNull(1, "dispositno") == true)
                    {
                        if (dw_paidby.RowCount == 0)
                        {
                            dw_paidby.InsertRow(0);
                        }

                     
                            this.dw_paidby.SetItemDouble(1, "flag", Convert.ToDouble(e.Data));

                        }
                    dw_paidby.Enabled = true;
                }
                else dw_paidby.Enabled = false;
            }
        }

      

    }
}