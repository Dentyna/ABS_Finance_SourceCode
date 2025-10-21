using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Collections;
using Sybase.DataWindow;
using AbsTools.SrvCliNmSpace;
using AbsTools.AbsLib;
using AbsTools.UI;
using AbsTools.UI.DataWindows;
using System.Drawing.Printing;
using System.Globalization;



namespace lab_f_lpttracking
{
    public partial class Frm_formreq : AbsTools.UI.Forms.AForm
    {
        private string _strPBLPath_OPD = "02.OPD\\opd_i_exitgrp\\opd_i_exitgrp.pbl";
        private string _strPBLPath_IPD = "05.IPD\\ipd_i_nucfm\\ipd_i_nucfm.pbl";
        private string _strPBLPath = "07.LAB\\lab_f_lpttracking\\lab_f_lpttracking.pbl";
        private string _strPBLPath_DCT = "21.IPAD\\patho_i_dct\\patho_i_dct.pbl";
        Hashtable _HstPrinterPSRslt;
        string printername = "";
        int _RPTFLAG = 0;
        double _HN = 0;       
        DateTime _VSTDATE;
        double _VSTTIME = 0;
        double _CLINICLCT = 0;
        double _DCTREQNO = 0;
        string _DCTREQNO_MORE = "";
        double _STATUS1OR2 = 0;

        public double STATUS1OR2
        {
            get
            {
                return _STATUS1OR2;
            }
            set
            {
                _STATUS1OR2 = value;
            }
        }
        public int RPTFLAG
        {
            get
            {
                return _RPTFLAG;
            }
            set
            {
                _RPTFLAG = value;
            }
        }
        public double HN
        {
            get
            {
                return _HN;
            }
            set
            {
                _HN = value;
            }
        }
        public DateTime VSTDATE
        {
            get
            {
                return _VSTDATE;
            }
            set
            {
                _VSTDATE = value;
            }
        }
        public double VSTTIME
        {
            get
            {
                return _VSTTIME;
            }
            set
            {
                _VSTTIME = value;
            }
        }
        public double CLINICLCT
        {
            get
            {
                return _CLINICLCT;
            }
            set
            {
                _CLINICLCT = value;
            }
        }
        public double DCTREQNO
        {
            get
            {
                return _DCTREQNO;
            }
            set
            {
                _DCTREQNO = value;
            }
        }
        public string DCTREQNO_MORE
        {
            get
            {
                return _DCTREQNO_MORE;
            }
            set
            {
                _DCTREQNO_MORE = value;
            }
        }

        public Frm_formreq()
        {
            InitializeComponent();
        }
        private void QueryDataBase()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(DataBindToDataGrid));
        }

        private void DataBindToDataGrid()
        {
            this.initForm();
        }

        private void initForm()
        {
          //  this.UM_Settrans();
            UM_SetDefaultPrinter();
            this.btn_print.Image = AbsTools.UI.AppImages.GetImage("Button.printer_16x16.png");
            this.btn_picture.Image = AbsTools.UI.AppImages.GetImage("Button.icon_search_16x16.png");
            if (printername == "")
            {
                MsgBox.Show("ไม่สามารถแสดงข้อมูลใบขอตรวจทางพยาธิได้ \r\nกรุณาตั้งค่าเครื่องพิมพ์ :: PATHO-TRACKINGDATA");
                this.DialogResult = DialogResult.OK;
            }
            this.UM_Retrive();
        }
        private void UM_Settrans()
        {
            RemoteTrans[] RmtDw = new RemoteTrans[1];
            RemoteDfRet[] RmtRet = new RemoteDfRet[1];

            if (RPTFLAG == 1) //ผู้ป่วยนอก
            {
                RmtDw[0].Name = "dw_exitq_rpt_patho_departmentpatho";
                RmtDw[0].PBLName = _strPBLPath_OPD;
            }
            else  //ผู้ป่วยใน
            {
                RmtDw[0].Name = "dw_dctorderpatho_rpt01_newform";
                RmtDw[0].PBLName = _strPBLPath_IPD;
            }
            //RmtDw[0].Name = "dw_dctorderpathology_rpt";
            //RmtDw[0].PBLName = _strPBLPath; 

            try
            {
                RmtRet = this.RemotingLib.SetTrans(RmtDw);
                if (RmtRet[0].FullState != null)
                {
                    dw_preview.SetFullState(RmtRet[0].FullState);
                    dw_preview.Reset();
                }

            }
            catch (Exception Ex)
            {
                MsgBox.Show(Ex.Message);
            }

           
        }
        #region SETPRINTER1
        private void UM_SetDefaultPrinter()
        {
            this._HstPrinterPSRslt = new Hashtable();
            this._HstPrinterPSRslt = AbsTools.AbsLib.CliLib.GetPrinter2(this.RemotingLib, SysInfo.ComputerName.ToString(), "PATHO-TRACKINGDATA");
            if ((this._HstPrinterPSRslt.Contains("status")) && (this._HstPrinterPSRslt["status"].ToString() == "ok"))
            {
                this.aChkPrnRslt1.PrinterName = _HstPrinterPSRslt["printernm"].ToString().Trim();
                printername = _HstPrinterPSRslt["printernm"].ToString().Trim();
            }

            this.UM_SetDisplayPrinter(this._HstPrinterPSRslt, this.aChkPrnRslt1, this.aLnkPrRslt1);
        }
        private void UM_SetDisplayPrinter(Hashtable _HstPrinter, AbsTools.UI.CheckBoxs.ACheckBox _chkPrint1, AbsTools.UI.LinkLabels.ALinkLabel _lnkLabel)
        {
            _lnkLabel.BringToFront();
            _lnkLabel.Image = AbsTools.UI.AppImages.GetImage("Button.printer_16x16.png");
            _lnkLabel.ImageAlign = ContentAlignment.MiddleLeft;
            if (_HstPrinter.Contains("display"))
            { _lnkLabel.Text = "      " + _HstPrinter["display"].ToString().Trim(); }
            else
            {
                System.Drawing.Printing.PrintDocument _Deafult = new System.Drawing.Printing.PrintDocument();
                if (_Deafult.PrinterSettings.PrinterName.ToString().Trim() != "")
                {
                    _lnkLabel.Text = "      " + ((_Deafult.PrinterSettings.PrinterName.ToString().Trim().Length > 28) ? _Deafult.PrinterSettings.PrinterName.ToString().Trim().Substring(0, 28) + ".." : _Deafult.PrinterSettings.PrinterName.ToString().Trim());

                    if (_HstPrinter.Contains("status"))
                    { _HstPrinter["status"] = "ok"; }
                    if (_HstPrinter.Contains("printernm"))
                    { _HstPrinter["printernm"] = _Deafult.PrinterSettings.PrinterName.ToString().Trim(); }
                    else
                    { _HstPrinter.Add("printernm", _Deafult.PrinterSettings.PrinterName.ToString().Trim()); }
                }
                else
                { _lnkLabel.Text = "      Not  Available"; }
            }
            if (_HstPrinter.Contains("defaultcheck"))
            { _chkPrint1.Checked = (int.Parse(_HstPrinter["defaultcheck"].ToString()) == 1) ? true : false; }
            else
            { _chkPrint1.Checked = false; }
        }
        #endregion
        private void UM_Retrive()
        {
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
            if (RPTFLAG == 1) //ผู้ป่วยนอก
            {
                if (_CLINICLCT > 0)
                {
                    RemoteDw[] rmtDwTmp = new RemoteDw[1];
                    RemoteDfRet[] rmtRetTmp = new RemoteDfRet[1];


                    rmtDwTmp[0].Name = "dw_exitq_rpt_patho_departmentpatho";
                    rmtDwTmp[0].PBLName = _strPBLPath_OPD;

                    //rmtDwTmp[0].Name = "dw_dctorderpathology_rpt";
                    //rmtDwTmp[0].PBLName = _strPBLPath; 
                    rmtDwTmp[0].RetrievalArguments = new object[] { _HN, _VSTDATE, _VSTTIME, _CLINICLCT };
                    if (_DCTREQNO > 0 && _DCTREQNO_MORE == "")
                    {
                        rmtDwTmp[0].Expression = String.Format("opddctpatho.dctreqno = {0} ", _DCTREQNO);
                    }
                    else
                    {
                        rmtDwTmp[0].Expression = String.Format("opddctpatho.dctreqno in ({0}) ", _DCTREQNO_MORE);
                    }

                    try
                    {
                        rmtRetTmp = this.RemotingLib.GetFullStateDws(rmtDwTmp);

                        if (rmtRetTmp[0].FullState != null)
                        {
                            dw_preview.SetFullState(rmtRetTmp[0].FullState);
                            if (dw_preview.RowCount == 0)
                            {
                                this.DialogResult = DialogResult.OK;
                            }
                            
                        }
                    }
                    catch (Exception Ex)
                    {
                        MsgBox.Show(Ex.Message);
                    }
                }
                else
                {
                    MsgBox.Show("ไม่สามารถดึงข้อมูลได้เนื่องจากข้อมูลไม่ถูกต้อง");
                    this.DialogResult = DialogResult.OK;
                    Close();
                }
            }
            else // ผู้ป่วยใน
            {
                
                RemoteDw[] rmtDwTmp = new RemoteDw[1];
                RemoteDfRet[] rmtRetTmp = new RemoteDfRet[1];


                rmtDwTmp[0].Name = "dw_dctorderpatho_rpt01_newform";

                if (_STATUS1OR2 == 1) // สั่งตรวจหรือชำระเงินแล้วใช้ใบพิพม์จากหน้าแพทย์
                {
                    rmtDwTmp[0].PBLName = _strPBLPath_DCT;
                }
                else // ใช้ใบพิมพ์จากพยาบาล
                {
                    rmtDwTmp[0].PBLName = _strPBLPath_IPD;
                }
                //rmtDwTmp[0].Name = "dw_dctorderpathology_rpt";
                //rmtDwTmp[0].PBLName = _strPBLPath; 
                if (_DCTREQNO > 0 && _DCTREQNO_MORE == "")
                {
                    rmtDwTmp[0].Expression = String.Format("dctorderpatho.hn = {0} and dctorderpatho.dctreqno in ({1}) ", _HN, _DCTREQNO);
                }
                else
                {
                    rmtDwTmp[0].Expression = String.Format("dctorderpatho.hn = {0} and dctorderpatho.dctreqno in ({1}) ", _HN, _DCTREQNO_MORE);
                }

                try
                {
                    rmtRetTmp = this.RemotingLib.GetFullStateDws(rmtDwTmp);

                    if (rmtRetTmp[0].FullState != null)
                    {
                        dw_preview.SetFullState(rmtRetTmp[0].FullState);
                        if (dw_preview.RowCount == 0)
                        {
                            this.DialogResult = DialogResult.OK;
                        }
                    }
                }
                catch (Exception Ex)
                {
                    MsgBox.Show(Ex.Message);
                }                    
                   
            }
            if (dw_preview.RowCount > 0)
            {
                dw_preview.PrintProperties.PrinterName = printername;

                if (this._HstPrinterPSRslt.Contains("printernm"))
                { dw_preview.Modify("DataWindow.Printer='" + this._HstPrinterPSRslt["printernm"].ToString() + "'"); }

                if (this._HstPrinterPSRslt.Contains("copies"))
                { dw_preview.Modify("DataWindow.Print.Copies='" + this._HstPrinterPSRslt["copies"].ToString() + "'"); }

                if (this._HstPrinterPSRslt.Contains("orientation"))
                { dw_preview.Modify("DataWindow.Print.Orientation='" + this._HstPrinterPSRslt["orientation"].ToString() + "'"); }

                if (this._HstPrinterPSRslt.Contains("source"))
                { dw_preview.Modify("DataWindow.Print.Paper.Source='" + this._HstPrinterPSRslt["source"].ToString() + "'"); }

                if (this._HstPrinterPSRslt.Contains("size"))
                { dw_preview.Modify("DataWindow.Print.Paper.Size='" + this._HstPrinterPSRslt["size"].ToString() + "'"); }

                string _phonedct = "";
                if (!dw_preview.IsItemNull(1, "dctorderpathology_phonedct"))
                {
                    this.alb_tel.Text = "เบอร์โทรแพทย์ผู้สั่งตรวจ : " + dw_preview.GetItemString(1, "dctorderpathology_phonedct");
                }
                else
                {
                    this.alb_tel.Text = "เบอร์โทรแพทย์ผู้สั่งตรวจ : -";
                }

            }
            else
            {
                MsgBox.Show("ไม่พบข้อมูล");
                this.DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void Frm_formreq_Load(object sender, EventArgs e)
        {
            this.initForm();
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            if (dw_preview.RowCount > 0)
            {
                dw_preview.Print();
            }
        }

        private void btn_picture_Click(object sender, EventArgs e)
        {
            Frm_orderpic Frm_Pic = new Frm_orderpic();

            Frm_Pic.RemotingLib = this.RemotingLib;
            Frm_Pic.SysInfo = this.SysInfo;
            Frm_Pic.HN = _HN;
            if (_DCTREQNO > 0 && _DCTREQNO_MORE == "")
            {
                Frm_Pic.DCTREQNO = _DCTREQNO.ToString();
            }
            else
            {
                Frm_Pic.DCTREQNO = _DCTREQNO_MORE;
            }
            Frm_Pic.ShowDialog();
            if (Frm_Pic.DialogResult == DialogResult.OK)
            {

            }
        }

    }
}