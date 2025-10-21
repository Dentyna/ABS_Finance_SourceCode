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
using AbsTools.CliNmSpace;
using System.Threading;
using AbsTools.UI.DataWindows;
using System.Collections;


namespace lab_f_lpttracking
{
    public partial class lab_f_lpttracking : AbsTools.UI.ABSUserControl
    {
        System.Threading.Thread UpdateThread;
        Hashtable _HstPrinter = new Hashtable();
        private string _strPBLPath = "07.LAB\\lab_f_lpttracking\\lab_f_lpttracking.pbl";
       

        string _lptgrpTmp = "";
        double _SysInfoLct = 0;
        string _SysInfoLctNm = "";

        public lab_f_lpttracking()
        {
            InitializeComponent();
        }
        private void QueryDataBase()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(DataBindToDataGrid));
        }

        private void lab_f_lpttracking_UE_Init(object sender, EventArgs e)
        {
            UpdateThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryDataBase));
            UpdateThread.IsBackground = true;
            UpdateThread.Name = "UpdateThread";
            UpdateThread.Start();
        }
        private void DataBindToDataGrid()
        {

            this.btn_find.Image = AbsTools.UI.AppImages.GetImage("Button.icon_search_16x16.png");
            this.btn_dct.Image = AbsTools.UI.AppImages.GetImage("Button.icon_search_16x16.png");
            this.btn_lct.Image = AbsTools.UI.AppImages.GetImage("Button.icon_search_16x16.png");

            UM_SetTrans();
            UM_SetSysLct();
            
        }
          private void UM_SetSysLct()
        {
            Hashtable _open;

            _open = AbsTools.AbsLib.CliLib.GetCompConfig(this.RemotingLib, "LABLCT", this.SysInfo.ComputerName, this.SysInfo.Staff);

            if (_open.Contains("status") && _open["status"].ToString() == "ok")
            {
                ADataStore _DstChkLct2 = new ADataStore();
                RemoteDfRet _rmtChkLct2 = new RemoteDfRet();
                string _Sql2 = " select lablocate,hcode,var from lablocate where lablocate = " + int.Parse(_open["lct"].ToString()) + " and speclab = 1";

                try
                {
                    _rmtChkLct2 = this.RemotingLib.GetRunTimeDataWindow(_Sql2, FlagNonQuery.Retrieve);
                    _DstChkLct2.SetFullState(_rmtChkLct2.FullState);
                }
                catch (Exception ex) { AbsTools.AbsLib.CliLib.ShowCatch(ex); }
                if (_DstChkLct2.RowCount > 0)
                {
                    this._SysInfoLct = int.Parse(_open["lct"].ToString());
                    this._SysInfoLctNm = _open["dspname"].ToString();                  
                 
                }
                else
                {
                    this._SysInfoLct = -999;
                    
                }
            }
            else
            {
                this._SysInfoLct = -999;
            }
            if (_SysInfoLct > 0 )
            {
                DataWindowChild dwcLabLocate = dw_condition.GetChild("lablocate");
                DataWindowChild dwcLptGrp = dw_condition.GetChild("lptgrp");
                int findrow = dwcLabLocate.FindRow("lablocate = " + _SysInfoLct, 1, dwcLabLocate.RowCount);

                if (findrow > 0)
                {
                    dwcLptGrp.SetFilter("");
                    dwcLptGrp.Filter();
                    dwcLptGrp.SetFilter("lptlocate = " + _SysInfoLct);
                    dwcLptGrp.Filter();
                    if (dwcLptGrp.RowCount > 0)
                    {
                        _lptgrpTmp = "";
                        for (int rowLptgrp = 1; rowLptgrp <= dwcLptGrp.RowCount; rowLptgrp++)
                        {
                            if (_lptgrpTmp == "")
                            {
                                _lptgrpTmp = Convert.ToString(dwcLptGrp.GetItemDouble(rowLptgrp, "lptgrp"));
                            }
                            else
                            {
                                _lptgrpTmp = _lptgrpTmp + ", " + Convert.ToString(dwcLptGrp.GetItemDouble(rowLptgrp, "lptgrp"));
                            }

                        }
                    }
                }
            }
            this.btn_find_Click(null, null);
       
        }
        private void UM_SetTrans()
        {

            RemoteTrans[] RmtDw = new RemoteTrans[2];
            RemoteDfRet[] RmtRet = new RemoteDfRet[2];

            RmtDw[0].Name = "dw_condition";
            RmtDw[0].PBLName = _strPBLPath;

            RmtDw[1].Name = "dw_grid";
            RmtDw[1].PBLName = _strPBLPath;

            try
            {
                RmtRet = this.RemotingLib.SetTrans(RmtDw);

                if (RmtRet[0].FullState != null)
                {
                    dw_condition.SetFullState(RmtRet[0].FullState);
                    dw_condition.Reset();
                    dw_condition.InsertRow(0);
                    dw_condition.SetItemDate(1, "sreqdate", AbsTools.AbsLib.SrvCliLib.GetCurDate());
                    dw_condition.SetItemDate(1, "ereqdate", AbsTools.AbsLib.SrvCliLib.GetCurDate());
                    dw_condition.setDataDateTime("d_sreqdate", "d_ereqdate");                   
                }
                
                if (RmtRet[1].FullState != null)
                {
                    dw_grid.SetFullState(RmtRet[1].FullState);
                    dw_grid.Reset();
                    dw_grid.useFocusIndicator = true;
                }
              
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
        }

        private void btn_find_Click(object sender, EventArgs e)
        {
            dw_condition.AcceptText();
            string _sqlWhere = "";
                
            
            if (dw_condition.IsItemNull(1, "sreqdate"))
            {
                MsgBox.Show("MNSTDD", 0, "กรุณาระบุ วันที่สั่งตรวจ");
                dw_condition.SetColumn("d_sreqdate"); dw_condition.Focus();
            }
            else if (dw_condition.IsItemNull(1, "ereqdate"))
            {
                MsgBox.Show("MNSTDD", 0, "กรุณาระบุ ถึงวันที่");
                dw_condition.SetColumn("d_ereqdate"); dw_condition.Focus();
            }
       
            if (!dw_condition.IsItemNull(1, "hn"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.HN = " + dw_condition.GetItemDouble(1, "hn");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.HN = " + dw_condition.GetItemDouble(1, "hn");
                }
            }
            if (!dw_condition.IsItemNull(1, "an"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.AN = " + dw_condition.GetItemDouble(1, "an");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.AN = " + dw_condition.GetItemDouble(1, "an");
                }
            }
            if (!dw_condition.IsItemNull(1, "status") && dw_condition.GetItemDouble(1, "status") > 0)
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.STATUS = " + dw_condition.GetItemDouble(1, "status");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.STATUS = " + dw_condition.GetItemDouble(1, "status");
                }
            }
            if (!dw_condition.IsItemNull(1, "lct"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.LCT = " + dw_condition.GetItemDouble(1, "lct");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.LCT = " + dw_condition.GetItemDouble(1, "lct");
                }
            }
            if (!dw_condition.IsItemNull(1, "dct"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.DCT = " + dw_condition.GetItemDouble(1, "dct");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.DCT = " + dw_condition.GetItemDouble(1, "dct");
                }
            }
            if (!dw_condition.IsItemNull(1, "opdipd") && (dw_condition.GetItemDouble(1, "opdipd") == 1 || dw_condition.GetItemDouble(1, "opdipd") == 2))
            {
                string opdipd_tmp = "";
                if (dw_condition.GetItemDouble(1, "opdipd") == 1)
                {
                    opdipd_tmp = "OPD";
                }
                else
                {
                    opdipd_tmp = "IPD";
                }
                if (_sqlWhere == "")
                {
                    _sqlWhere = " LPTTRACKINGLIST.OPDIPD = '" + opdipd_tmp + "'";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and LPTTRACKINGLIST.OPDIPD = '" + opdipd_tmp + "'";
                }
            }
            if (!dw_condition.IsItemNull(1, "sreqdate") && !dw_condition.IsItemNull(1, "ereqdate"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = "  ( LPTTRACKINGLIST.REQDATE >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "sreqdate")) + " and LPTTRACKINGLIST.REQDATE <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "ereqdate")) + ")";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and  ( LPTTRACKINGLIST.REQDATE >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "sreqdate")) + " and LPTTRACKINGLIST.REQDATE <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "ereqdate")) + ")";
                }
            }

            if (this._SysInfoLct > 0 && _lptgrpTmp != "")
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = "LPTTRACKINGLIST.LPTGRP IN ( "+_lptgrpTmp+")";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " AND LPTTRACKINGLIST.LPTGRP IN ( "+_lptgrpTmp+")";
                }
            }

            RemoteDw[] rmtDw = new RemoteDw[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];

            rmtDw[0].Name = "dw_grid";
            rmtDw[0].PBLName = _strPBLPath;
            rmtDw[0].Expression = _sqlWhere;

            dw_grid.Reset();
            try
            {
                rmtRet = this.RemotingLib.GetFullStateDws(rmtDw);
                if (rmtRet[0].FullState != null)
                {
                    dw_grid.SetFullState(rmtRet[0].FullState);
                    dw_grid.useFocusIndicator = true;
                }
                else
                {
                    MsgBox.Show("ไม่พบข้อมูลที่ต้องการค้นหา ตามเงื่อนไขที่ระบุ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }       
        private void lab_f_lpttracking_UE_About(object sender, EventArgs e)
        {
            CallAbout();
        }

        private void lab_f_lpttracking_UE_New(object sender, EventArgs e)
        {
            UM_SetTrans();
        }

        private void dw_condition_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            dw_condition.AcceptText();
        }

        private void dw_condition_UE_PreItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            dw_condition.AcceptText();
        }

        private void dw_condition_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            dw_condition.AcceptText();
            switch (e.ColumnName)
            {
                case "lctnm":
                    if (e.Data != null)
                    {
                        GetPopDropDownLct(dw_condition, e.Data);
                        e.Action = ItemChangedAction.RejectAndAllowFocusChange;
                    }
                    break;

                case "dctnm":
                    if (e.Data != null)
                    {
                        GetPopDropDownDct(dw_condition, e.Data);
                        e.Action = ItemChangedAction.RejectAndAllowFocusChange;
                    }
                    break;
            }

        }

        private void btn_lct_Click(object sender, EventArgs e)
        {
            GetPopDropDownLct(dw_condition, "");
            dw_condition.AcceptText();
        }
        private void GetPopDropDownLct(ADataWindow dw, string strKeyword)
        {
            Hashtable _HstLct = new Hashtable();
            _HstLct = AbsTools.AbsLib.CliLib.GetPopDropDown(this.RemotingLib, _strPBLPath, "dddw_lct", "lptrfrlct.lptrfrlct", "lptrfrlct.dspname", strKeyword.Trim());

            if (_HstLct.Contains("status") && _HstLct["status"].ToString() == "ok")
            {
                if (_HstLct.Contains("dspname"))
                {
                    dw.SetItemString(dw.CurrentRow, "lctnm", _HstLct["dspname"].ToString());

                }
                if (_HstLct.Contains("lptrfrlct"))
                {
                    dw.SetItemDouble(dw.CurrentRow, "lct", double.Parse(_HstLct["lptrfrlct"].ToString()));
                }
            }
            else
            {
                dw.SetItemNull(dw.CurrentRow, "lctnm");
                dw.SetItemNull(dw.CurrentRow, "lct");
            }
        }
        private void btn_dct_Click(object sender, EventArgs e)
        {
            GetPopDropDownDct(dw_condition, "");
            dw_condition.AcceptText();
        }
        private void GetPopDropDownDct(ADataWindow dw, string strKeyword)
        {
            Hashtable _HstDct = new Hashtable();
            _HstDct = AbsTools.AbsLib.CliLib.GetPopDropDown(this.RemotingLib, _strPBLPath, "dddw_dct", "(string)dct.hcode", "dct.dspname", strKeyword.Trim());

            if (_HstDct.Contains("status") && _HstDct["status"].ToString() == "ok")
            {
                if (_HstDct.Contains("dspname"))
                {   
                    dw.SetItemString(dw.CurrentRow, "dctnm", _HstDct["dspname"].ToString());

                }
                if (_HstDct.Contains("dct"))
                {
                    dw.SetItemDouble(dw.CurrentRow, "dct", double.Parse(_HstDct["dct"].ToString()));
                }
            }
            else
            {
                dw.SetItemNull(dw.CurrentRow, "dctnm");
                dw.SetItemNull(dw.CurrentRow, "dct");
            }
        }

        private void btn_req_Click(object sender, EventArgs e)
        {
            if (dw_grid.RowCount == 0)
            {
                return;
            }
            //โหลด รูป -----------------
            ReturnMsg _RtnMsg = new ReturnMsg();
            string _url = this.HptProp["URLLOGIN"].ToString();

            if (_url == string.Empty || _url == "")
            {
                MsgBox.Show("MNSTDD", 0, "ไม่พบ HptProp[URLLOGIN]");
            }
            if (!System.IO.File.Exists("C:\\TMP\\LogoChulaSmall.jpg"))
            {
                _RtnMsg = AbsTools.AbsLib.CliLib.DownloadFileServer(this.HptProp["URLLOGIN"].ToString(), "C:\\TMP\\", "LogoChulaSmall.jpg");
                if (_RtnMsg.MsgStatus != EMsgStatus.OK)
                {
                    MsgBox.Show("LogoChulaSmall.jpg" + _RtnMsg.MsgText);
                }
            }
            else
            {
                System.IO.File.Delete("C:\\TMP\\LogoChulaSmall.jpg");
                _RtnMsg = AbsTools.AbsLib.CliLib.DownloadFileServer(this.HptProp["URLLOGIN"].ToString(), "C:\\TMP\\", "LogoChulaSmall.jpg");
                if (_RtnMsg.MsgStatus != EMsgStatus.OK)
                {
                    MsgBox.Show("LogoChulaSmall.jpg" + _RtnMsg.MsgText);
                }
            }
            //-------------------------

            dw_grid.AcceptText();
            double dctreqno = 0;
            if (!dw_grid.IsItemNull(dw_grid.CurrentRow, "dctreqno")) // ผู้ป่วยนอก
            {
                dctreqno = dw_grid.GetItemDouble(dw_grid.CurrentRow, "dctreqno");


                if (dw_grid.IsItemNull(dw_grid.CurrentRow, "an")) // ผู้ป่วยนอก
                {
                    Frm_formreq FrmRequest = new Frm_formreq();

                    FrmRequest.HptProp = this.HptProp;
                    FrmRequest.RemotingLib = this.RemotingLib;
                    FrmRequest.SysInfo = this.SysInfo;
                    FrmRequest.RPTFLAG = 1; //1=ผู้ป่วยนอก , 2= ผู้ป่วยใน
                    dw_grid.AcceptText();

                    FrmRequest.VSTDATE = dw_grid.GetItemDate(dw_grid.CurrentRow, "vstdate");
                    FrmRequest.VSTTIME = dw_grid.GetItemDouble(dw_grid.CurrentRow, "vsttime");
                    FrmRequest.CLINICLCT = dw_grid.GetItemDouble(dw_grid.CurrentRow, "cliniclct");
                    FrmRequest.DCTREQNO = dctreqno;
                   
                    FrmRequest.HN = dw_grid.GetItemDouble(dw_grid.CurrentRow, "hn");
                    FrmRequest.ShowDialog();
                    if (FrmRequest.DialogResult == DialogResult.OK)
                    {

                    }

                }
                else
                {
                    Frm_formreq FrmRequest = new Frm_formreq();
                    FrmRequest.HptProp = this.HptProp;
                    FrmRequest.RemotingLib = this.RemotingLib;
                    FrmRequest.SysInfo = this.SysInfo;
                    FrmRequest.RPTFLAG = 2; //1=ผู้ป่วยนอก , 2= ผู้ป่วยใน
                    if (!dw_grid.IsItemNull(dw_grid.CurrentRow, "status") && (dw_grid.GetItemDouble(dw_grid.CurrentRow, "status") == 1 || dw_grid.GetItemDouble(dw_grid.CurrentRow, "status") == 2))
                    {
                        FrmRequest.STATUS1OR2 = 1; //ยังเป็นคำสั่งตรวจและคิดเงินแล้ว ** รอพยาบาลรับคำสั่งแพทย์
                    }
                    FrmRequest.DCTREQNO = dctreqno;
                    FrmRequest.HN = dw_grid.GetItemDouble(dw_grid.CurrentRow, "hn");

                    FrmRequest.ShowDialog();
                    if (FrmRequest.DialogResult == DialogResult.OK)
                    {

                    }
                }
            }
            else
            {
                MsgBox.Show("ไม่ใช่การสั่งตรวจรูปแบบใหม่ไม่สามารถดูใบคำสั่งตรวจได้");
            }
            
        }           
    }
}
