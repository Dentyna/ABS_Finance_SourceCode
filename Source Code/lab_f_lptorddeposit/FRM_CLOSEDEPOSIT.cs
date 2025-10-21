using System;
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
using AbsTools.CliNmSpace;


namespace lab_f_lptorddeposit
{
    public partial class FRM_CLOSEDEPOSIT : AbsTools.UI.Forms.AForm
    {
        private Thread UpdateThread;
        private string _strPBLPath = "07.LAB\\lab_f_lptorddeposit\\lab_f_lptorddeposit.pbl";
        private double _DEPOSIT_HN;
        private double _DEPOSIT_DEPOSITORDNO;

        public double DEPOSIT_HN
        {
            get { return _DEPOSIT_HN; }
            set { _DEPOSIT_HN = value; }
        }

        public double DEPOSIT_DEPOSITORDNO
        {
            get { return _DEPOSIT_DEPOSITORDNO; }
            set { _DEPOSIT_DEPOSITORDNO = value; }
        }
        public FRM_CLOSEDEPOSIT()
        {
            InitializeComponent();
        }      

        public FRM_CLOSEDEPOSIT(IMstRmtInterface RemotingLib, AbsTools.CliNmSpace.SysInfo sysinfo)
        {
            InitializeComponent();
            this.SysInfo = sysinfo;
            this.RemotingLib = RemotingLib;
        }

        private void QueryDataBase()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(DataBindToDataGrid));
        }

        private void DataBindToDataGrid()
        {
            this.initForm();
        }       


        private void FRM_CLOSEDEPOSIT_Load(object sender, EventArgs e)
        {
            UpdateThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryDataBase));
            UpdateThread.IsBackground = true;
            UpdateThread.Name = "UpdateThread";
            UpdateThread.Start();           
        }
        private void initForm()
        {
            this.btn_ok.Image = AppImages.GetImage("Button.icon_ok_16x16.png");
            this.btn_cancel.Image = AbsTools.UI.AppImages.GetImage("Button.icon_close_16x16.png");

            UM_Settrans();

        }

        private void UM_Settrans()
        {
            RemoteTrans[] rmtDwTrana = new RemoteTrans[1];
            RemoteDfRet[] rmtRetTran = new RemoteDfRet[1];

            rmtDwTrana[0].Name = "dw_dctorderdeposit_upd";
            rmtDwTrana[0].PBLName = _strPBLPath;

            try
            {
                rmtRetTran = this.RemotingLib.SetTrans(rmtDwTrana);
                if (rmtRetTran[0].FullState != null)
                {
                    dw_dctorderdeposit_upd.SetFullState(rmtRetTran[0].FullState);
                    dw_dctorderdeposit_upd.Reset();
                }      
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            string _sqlWhere = "";
            _sqlWhere = " dctorderdeposit.hn =" + _DEPOSIT_HN + " and dctorderdeposit.depositordno = " + _DEPOSIT_DEPOSITORDNO;
            RemoteDw[] rmtDw = new RemoteDw[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];

            rmtDw[0].Name = "dw_dctorderdeposit_upd";
            rmtDw[0].PBLName = _strPBLPath;
            rmtDw[0].Expression = _sqlWhere;  

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDws(rmtDw);
                if (rmtRet[0].FullState != null)
                {
                    dw_dctorderdeposit_upd.SetFullState(rmtRet[0].FullState);
                    
                    if (dw_dctorderdeposit_upd.RowCount == 0)
                    {
                       // MsgBox.Show("ไม่พบข้อมูล");
                        this.DialogResult = DialogResult.Cancel;
                    }
                }
                else
                {
                  //  MsgBox.Show("ไม่พบข้อมูล");
                    this.DialogResult = DialogResult.Cancel;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            DateTime _Curdate = SrvCliLib.GetCurDate();
            dw_dctorderdeposit_upd.AcceptText();
            if (dw_dctorderdeposit_upd.IsItemNull(1, "lptcauseccdeposit"))
            {
                MsgBox.Show("MNSTDD", 0, "กรุณาระบุ สาเหตุที่แจ้งการยกเลิกการใช้เงินฝาก");
                dw_dctorderdeposit_upd.SetColumn("lptcauseccdeposit");
                dw_dctorderdeposit_upd.Focus();
            }
            else if (dw_dctorderdeposit_upd.GetItemDouble(1, "lptcauseccdeposit") == 99 && dw_dctorderdeposit_upd.IsItemNull(1, "lptcauseccdepositoth"))
            {
                MsgBox.Show("MNSTDD", 0, "กรุณาระบุ สาเหตุที่ยกเลิก อื่นๆ ระบุ ");
                dw_dctorderdeposit_upd.SetColumn("lptcauseccdepositoth");
                dw_dctorderdeposit_upd.Focus();
            }
            else
            {
                dw_dctorderdeposit_upd.SetItemDouble(1, "status", 4);
                dw_dctorderdeposit_upd.SetItemDouble(1, "staffpathcc", SysInfo.Staff);
                dw_dctorderdeposit_upd.SetItemDateTime(1, "pathccdate", _Curdate);
                //dw_dctorderdeposit_upd.SetItemDateTime(1, "lastdate", _Curdate);
                //dw_dctorderdeposit_upd.SetItemDouble(1, "laststf", SysInfo.Staff);

                dw_dctorderdeposit_upd.AcceptText();

                RemoteSave[] rmtSave;
                rmtSave = new RemoteSave[1];
                rmtSave[0].Name = "dw_dctorderdeposit_upd";
                rmtSave[0].PBLName = _strPBLPath;
                rmtSave[0].Changes = this.dw_dctorderdeposit_upd.GetChanges();

                ReturnMsg Msg = new ReturnMsg();
                try
                {
                    Msg = this.RemotingLib.SetDataWindowChanges(rmtSave);

                    if (Msg.MsgStatus == EMsgStatus.OK)
                    {
                        MsgBox.Show("MNSTDD", 1);// บันทึกเรียบร้อยแล๊ววว                    
                        dw_dctorderdeposit_upd.ResetUpdateStatus();
                        this.DialogResult = DialogResult.OK;                    
                    }
                    else
                    {
                        MsgBox.Show("บันทึกข้อมูลผิดพลาด");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }                
            }
            
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}