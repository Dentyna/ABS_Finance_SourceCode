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



namespace lab_f_lptorddeposit
{
    public partial class lab_f_lptorddeposit : AbsTools.UI.ABSUserControl
    {
        System.Threading.Thread UpdateThread;
  
        private string _strPBLPath = "07.LAB\\lab_f_lptorddeposit\\lab_f_lptorddeposit.pbl";
        Hashtable _HstPrinter;
        string _Printernm = "";

        public lab_f_lptorddeposit()
        {
            InitializeComponent();
        }
        private void QueryDataBase()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(DataBindToDataGrid));
        }

        private void lab_f_lptorddeposit_UE_Init(object sender, EventArgs e)
        {
            UpdateThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryDataBase));
            UpdateThread.IsBackground = true;
            UpdateThread.Name = "UpdateThread";
            UpdateThread.Start();
        }
        private void UM_SetDefaultPrinter()
        {

            this._HstPrinter = new Hashtable();
            this._HstPrinter = AbsTools.AbsLib.CliLib.GetPrinter2(this.RemotingLib, SysInfo.ComputerName, "PATHO-DEPOSIT-FORM");
            if ((this._HstPrinter.Contains("status")) && (this._HstPrinter["status"].ToString() == "ok"))
            {
                this.aChk_Print.PrinterName = _HstPrinter["printernm"].ToString().Trim();
                _Printernm = _HstPrinter["printernm"].ToString().Trim();
            }
            this.UM_SetDisplayPrinter(this._HstPrinter, this.aChk_Print, this.aLnkPrint);
        }
        private void UM_SetDisplayPrinter(Hashtable _HstPrinter, AbsTools.UI.CheckBoxs.ACheckBox _chkPrint, AbsTools.UI.LinkLabels.ALinkLabel _lnkLabel)
        {
            _lnkLabel.BringToFront();
            _lnkLabel.Image = AbsTools.UI.AppImages.GetImage("Button.printer_16x16.png");
            _lnkLabel.ImageAlign = ContentAlignment.MiddleLeft;
            if (_HstPrinter.Contains("display"))
            {
                _lnkLabel.Text = "      " + _HstPrinter["display"].ToString().Trim();
            }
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
            { _chkPrint.Checked = (int.Parse(_HstPrinter["defaultcheck"].ToString()) == 1) ? true : false; }
            else
            { _chkPrint.Checked = false; }
        }
        private void DataBindToDataGrid()
        {

            this.btn_find.Image = AbsTools.UI.AppImages.GetImage("Button.icon_search_16x16.png");
            UM_SetDefaultPrinter();
            UM_SetTrans();
        }
        private void UM_SetTrans()
        {

            RemoteTrans[] RmtDw = new RemoteTrans[3];
            RemoteDfRet[] RmtRet = new RemoteDfRet[3];

            RmtDw[0].Name = "dw_condition";
            RmtDw[0].PBLName = _strPBLPath;

            RmtDw[1].Name = "dw_dctorderdeposit";
            RmtDw[1].PBLName = _strPBLPath;

            RmtDw[2].Name = "dw_dctorderdeposit_rpt";
            RmtDw[2].PBLName = _strPBLPath;

            try
            {
                RmtRet = this.RemotingLib.SetTrans(RmtDw);

                if (RmtRet[0].FullState != null)
                {
                    dw_condition.SetFullState(RmtRet[0].FullState);
                    dw_condition.Reset();
                    dw_condition.InsertRow(0);
                    dw_condition.SetItemDate(1, "fdepositdate", AbsTools.AbsLib.SrvCliLib.GetCurDate().AddDays(-3));
                    dw_condition.SetItemDate(1, "ldepositdate", AbsTools.AbsLib.SrvCliLib.GetCurDate());
                    dw_condition.setDataDateTime("d_fdepositdate", "d_ldepositdate");
                }

                if (RmtRet[1].FullState != null)
                {
                    dw_dctorderdeposit.SetFullState(RmtRet[1].FullState);
                    dw_dctorderdeposit.Reset();
                    dw_dctorderdeposit.useFocusIndicator = true;
                }
                if (RmtRet[2].FullState != null)
                {
                    dw_dctorderdeposit_rpt.SetFullState(RmtRet[2].FullState);
                    dw_dctorderdeposit_rpt.Reset();
                }
                this.btn_find_Click(null, null);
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
            if (dw_condition.IsItemNull(1, "hn") && (dw_condition.IsItemNull(1, "an")))
            {
                if (dw_condition.IsItemNull(1, "fdepositdate"))
                {
                    MsgBox.Show("MNSTDD", 0, "กรุณาระบุ วันที่สั่งตรวจ");
                    dw_condition.SetColumn("d_fdepositdate"); dw_condition.Focus();
                    return;
                }
                else if (dw_condition.IsItemNull(1, "ldepositdate"))
                {
                    MsgBox.Show("MNSTDD", 0, "กรุณาระบุ ถึงวันที่");
                    dw_condition.SetColumn("d_ldepositdate"); dw_condition.Focus();
                    return;
                }
            }

            if (!dw_condition.IsItemNull(1, "hn"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " DCTORDERDEPOSIT.HN = " + dw_condition.GetItemDouble(1, "hn");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.HN = " + dw_condition.GetItemDouble(1, "hn");
                }
            }

            if (!dw_condition.IsItemNull(1, "depositonly") && dw_condition.GetItemDouble(1, "depositonly") == 1) //สั่งฝากเงินอย่างเดียว
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " DCTORDERDEPOSIT.REQFROM IS NULL";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.REQFROM IS NULL";
                }
            }
            else if (!dw_condition.IsItemNull(1, "depositonly") && dw_condition.GetItemDouble(1, "depositonly") == 2) //สั่งฝากเงินพร้อมการสั่งตรวจ
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " DCTORDERDEPOSIT.REQFROM IS NOT NULL";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.REQFROM IS NOT NULL";
                }
            }

            if (!dw_condition.IsItemNull(1, "status"))
            {
                if (dw_condition.GetItemDouble(1, "status") == 1) //คำสั่งฝากเงิน
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " (DCTORDERDEPOSIT.STATUS = 1 and DCTORDERDEPOSIT.EXCEPTDEPOSIT is null )";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and (DCTORDERDEPOSIT.STATUS = 1 and DCTORDERDEPOSIT.EXCEPTDEPOSIT is null  )";
                    }
                }
                if (dw_condition.GetItemDouble(1, "status") == 2) //การเงินรับฝากเงินแล้ว / การเงินยกเว้นฝากเงิน
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " (DCTORDERDEPOSIT.STATUS = 2 or DCTORDERDEPOSIT.EXCEPTDEPOSIT = 1 )";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and (DCTORDERDEPOSIT.STATUS = 2 or  DCTORDERDEPOSIT.EXCEPTDEPOSIT = 1)";
                    }
                }
                if (dw_condition.GetItemDouble(1, "status") == 3) //ยกเลิกคำสั่ง
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " (DCTORDERDEPOSIT.STATUS = 3)";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and (DCTORDERDEPOSIT.STATUS = 3)";
                    }
                }
                if (dw_condition.GetItemDouble(1, "status") == 4) //พยาธิแจ้งไม่ใช้ยอดเงินฝากแล้ว
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " (DCTORDERDEPOSIT.STATUS = 4)";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and (DCTORDERDEPOSIT.STATUS = 4)";
                    }                  
                }
                if (dw_condition.GetItemDouble(1, "status") == 5)  //แจ้งพยาธิแพทย์แล้ว
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " (DCTORDERDEPOSIT.SENDTOPATHOLOGIST = 1)";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and (DCTORDERDEPOSIT.SENDTOPATHOLOGIST = 1)";
                    }
                }
            }

            if (!dw_condition.IsItemNull(1, "opdipd") && (dw_condition.GetItemDouble(1, "opdipd") == 1 || dw_condition.GetItemDouble(1, "opdipd") == 2))
            {               
                if (dw_condition.GetItemDouble(1, "opdipd") == 1)
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " DCTORDERDEPOSIT.AN IS NULL";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.AN IS NULL";
                    }
                }
                else if (dw_condition.GetItemDouble(1, "opdipd") == 2)
                {
                    if (_sqlWhere == "")
                    {
                        _sqlWhere = " DCTORDERDEPOSIT.AN IS NOT NULL";
                    }
                    else
                    {
                        _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.AN IS NOT NULL";
                    }
                }
            }
           
            if (!dw_condition.IsItemNull(1, "an"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = " DCTORDERDEPOSIT.AN = " + dw_condition.GetItemDouble(1, "an");
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and DCTORDERDEPOSIT.AN= " + dw_condition.GetItemDouble(1, "an");
                }
            }
            if (!dw_condition.IsItemNull(1, "fdepositdate") && !dw_condition.IsItemNull(1, "ldepositdate"))
            {
                if (_sqlWhere == "")
                {
                    _sqlWhere = "  ( trunc(DCTORDERDEPOSIT.FIRSTDATE) >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "fdepositdate")) + " and trunc(DCTORDERDEPOSIT.FIRSTDATE) <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "ldepositdate")) + ")";
                }
                else
                {
                    _sqlWhere = _sqlWhere + " and  ( trunc(DCTORDERDEPOSIT.FIRSTDATE) >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "fdepositdate")) + " and trunc(DCTORDERDEPOSIT.FIRSTDATE) <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_condition.GetItemDateTime(1, "ldepositdate")) + ")";
                }
            }

            RemoteDw[] rmtDw = new RemoteDw[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];

            rmtDw[0].Name = "dw_dctorderdeposit";
            rmtDw[0].PBLName = _strPBLPath;
            rmtDw[0].Expression = _sqlWhere;

         //  dw_dctorderdeposit.Reset();
            try
            {
                rmtRet = this.RemotingLib.GetFullStateDws(rmtDw);
                if (rmtRet[0].FullState != null)
                {
                    dw_dctorderdeposit.SetFullState(rmtRet[0].FullState);
                    dw_dctorderdeposit.useFocusIndicator = true;
                    if (dw_dctorderdeposit.RowCount == 0)
                    {

                        MsgBox.Show("ไม่พบข้อมูลที่ต้องการค้นหา ตามเงื่อนไขที่ระบุ");
                    }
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

        private void lab_f_lptorddeposit_UE_About(object sender, EventArgs e)
        {
            CallAbout();
        }

        private void lab_f_lptorddeposit_UE_New(object sender, EventArgs e)
        {
            UM_SetTrans();
        }

        private void dw_dctorderdeposit_Click(object sender, EventArgs e)
        {
            dw_dctorderdeposit.AcceptText();

            if (dw_dctorderdeposit.RowCount > 0)
            {
                string btn = dw_dctorderdeposit.ObjectUnderMouse.Gob.Name;

                if (btn == "btn_sendtopathologist") //บันทึกรับแจ้งแพทย์
                {
                    if (MsgBox.Show("ต้องการบันทึกรับแจ้งเรื่องไปยัง พยาธิแพทย์ ใช่หรือไม่", "คำเตือน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        double depositordno = 0;
                        string depositcode = "";
                        depositordno = dw_dctorderdeposit.GetItemDouble(dw_dctorderdeposit.CurrentRow, "depositordno");
                        depositcode = dw_dctorderdeposit.GetItemString(dw_dctorderdeposit.CurrentRow, "depositcode");
                        DateTime _curdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
                        string sql = "";
                        sql = "";
                        sql = "update dctorderdeposit set sendtopathologist = 1 , sendtopathologistby =  " + SysInfo.Staff + ", sendtopathologistdate =  " + AbsTools.AbsLib.CliLib.ToFilterDateTimeFormat(_curdate);
                        sql += " , laststf = " + SysInfo.Staff + " , lastdate = " + AbsTools.AbsLib.CliLib.ToFilterDateTimeFormat(_curdate);
                        sql += " where depositordno = " + depositordno + " and depositcode = '" + depositcode + "'";

                        ReturnMsg rtnmag_update = new ReturnMsg();

                        try
                        {
                            rtnmag_update = this.RemotingLib.ExecNonQuery(sql);
                            if (rtnmag_update.MsgStatus == EMsgStatus.OK)
                            {
                                MsgBox.Show("บันทึกรับแจ้งแพทย์เรียบร้อยแล้ว");
                                this.btn_find_Click(null, null);
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }                    }
                }
                else if (btn == "btn_cancel") //บันทึกยกเลิกการใช้เงินฝาก
                {

                    FRM_CLOSEDEPOSIT frm = new FRM_CLOSEDEPOSIT(this.RemotingLib, this.SysInfo);
                    frm.RemotingLib = this.RemotingLib;
                    frm.DEPOSIT_HN = dw_dctorderdeposit.GetItemDouble(dw_dctorderdeposit.CurrentRow, "hn");
                    frm.DEPOSIT_DEPOSITORDNO = dw_dctorderdeposit.GetItemDouble(dw_dctorderdeposit.CurrentRow, "depositordno");
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                    }
                    this.btn_find_Click(null, null);
                    frm.Dispose();
                }
            }

        }

        private void lab_f_lptorddeposit_UE_Preview(object sender, EventArgs e)
        {
            this.UM_Print("preview");            
        }

        private void lab_f_lptorddeposit_UE_Print(object sender, EventArgs e)
        {
            this.UM_Print("print");
        }
        private void UM_Print(string prmPrint)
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

            if (_Printernm == "")
            {
                MsgBox.Show("ไม่สามารถพิมพ์/ดูตัวอย่างใบคำสั่งฝากเงินได้\r\nกรุณาติดต่อฝ่ายเทคโนโลยีสารสนเทศเพื่อตั้งค่าเครื่องพิมพ์ :: PATHO-DEPOSIT-FORM");
                return;
            }
            if (dw_dctorderdeposit.FindRow("chkprint =1", 1, dw_dctorderdeposit.RowCount) <= 0)
            {
                MsgBox.Show("กรุณาเลือกข้อมูลคำสั่งฝากเงินที่ต้องการพิมพ์หรือดูตัวอย่างใบคำสั่งฝากเงิน");
                return;
            }
            else
            {
                string DEPOSITORDNO = "";
                for (int ii = 1; ii <= dw_dctorderdeposit.RowCount ; ii++)
                {
                    if (dw_dctorderdeposit.GetItemDouble(ii, "chkprint") == 1)
                    {
                        if (DEPOSITORDNO == "")
                        {
                            DEPOSITORDNO = dw_dctorderdeposit.GetItemDouble(ii, "depositordno").ToString();
                        }
                        else 
                        {
                            DEPOSITORDNO = DEPOSITORDNO + "," + dw_dctorderdeposit.GetItemDouble(ii, "depositordno"); 
                        }
                    }
                }
                string _sqlWhere = "";
                _sqlWhere = " dctorderdeposit.depositordno in (" + DEPOSITORDNO + ")";
                RemoteDw[] rmtDw = new RemoteDw[1];
                RemoteDfRet[] rmtRet = new RemoteDfRet[1];

                rmtDw[0].Name = "dw_dctorderdeposit_rpt";
                rmtDw[0].PBLName = _strPBLPath;
                rmtDw[0].Expression = _sqlWhere;

                try
                {
                    rmtRet = this.RemotingLib.GetFullStateDws(rmtDw);
                    if (rmtRet[0].FullState != null)
                    {
                        dw_dctorderdeposit_rpt.SetFullState(rmtRet[0].FullState);

                        if (dw_dctorderdeposit_rpt.RowCount > 0)
                        {
                            if (this._HstPrinter.Contains("printernm"))
                            { dw_dctorderdeposit_rpt.Modify("DataWindow.Printer='" + this._HstPrinter["printernm"].ToString() + "'"); }

                            if (this._HstPrinter.Contains("copies"))
                            { dw_dctorderdeposit_rpt.Modify("DataWindow.Print.Copies='" + this._HstPrinter["copies"].ToString() + "'"); }

                            if (this._HstPrinter.Contains("orientation"))
                            { dw_dctorderdeposit_rpt.Modify("DataWindow.Print.Orientation='" + this._HstPrinter["orientation"].ToString() + "'"); }

                            if (this._HstPrinter.Contains("source"))
                            { dw_dctorderdeposit_rpt.Modify("DataWindow.Print.Paper.Source='" + this._HstPrinter["source"].ToString() + "'"); }

                            if (this._HstPrinter.Contains("size"))
                            { dw_dctorderdeposit_rpt.Modify("DataWindow.Print.Paper.Size='" + this._HstPrinter["size"].ToString() + "'"); }

                         
                            switch (prmPrint)
                            {
                                case "preview":

                                    this.AMDIParent.OpenReport(dw_dctorderdeposit_rpt.GetFullState());
                                    break;

                                case "print":
                                    dw_dctorderdeposit_rpt.Print();
                                    break;
                            }
                        }
                    }
                    else
                    {
                       
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }
    }
}
