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
using Microsoft.VisualBasic;
//using AbsTools.SrvCliNmSpace;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace lab_f_lpttracking
{
    public partial class Frm_orderpic : AbsTools.UI.Forms.AForm
    {
        ImageList photoList = new ImageList();
        private Thread UpdateThread;
        private string _strPBLPath = "07.LAB\\lab_f_lpttracking\\lab_f_lpttracking.pbl";
        private double _HN = 0;
        private string _DCTREQNO = "";

        public enmRecordStatus enmREC = enmRecordStatus.New;
        private Hashtable _HstPhisENV;
        public CultureInfo ci = new CultureInfo("th-TH", false);
        //public Hashtable addImages = new Hashtable();
        public ImageList addImages = new ImageList();
        public ADataStore _dst_tmpPic = new ADataStore();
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

        public string DCTREQNO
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

        public enum enmRecordStatus
        {
            New,
            Edit
        };

        private void Frm_orderpic_Load(object sender, EventArgs e)
        {
            UpdateThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryDataBase));
            UpdateThread.IsBackground = true;
            UpdateThread.Name = "UpdateThread";
            UpdateThread.Start();
        }


        public Frm_orderpic()
        {
            InitializeComponent();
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

        private void UM_GetPhisEnv()
        {
            this._HstPhisENV = new Hashtable();
            string _SQL = String.Format("select " +
                " phisenv.var, phisenv.val from phisenv where upper(phisenv.section)= 'LPTORDERPIC' and var = 'PICDRAWING'");

            DataStore _dstPhisEnv = new DataStore();
            RemoteDfRet _rmtPhisEnv = new RemoteDfRet();
            _rmtPhisEnv = this.RemotingLib.GetRunTimeDataWindow(_SQL, FlagNonQuery.Retrieve);
            _dstPhisEnv.SetFullState(_rmtPhisEnv.FullState);
            if (_dstPhisEnv.RowCount > 0)
            {
                for (int ii = 1; ii <= _dstPhisEnv.RowCount; ii++)
                {
                    if (!_dstPhisEnv.IsItemNull(ii, _dstPhisEnv.Describe("#2.name")))
                    {
                        this._HstPhisENV.Add(_dstPhisEnv.GetItemString(ii, _dstPhisEnv.Describe("#1.name")).ToString().ToLower(), _dstPhisEnv.GetItemString(ii, _dstPhisEnv.Describe("#2.name")).ToString().Trim());
                    }
                }
            }
            _dstPhisEnv.Dispose();
        }

        private void initForm()
        {

            this.btnOK.Image = AppImages.GetImage("Button.icon_ok_16x16.png");


            imageList1.TransparentColor = Color.Blue;
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(256, 192);
            //imageList1.ImageSize = new Size(480, 360);

            UM_setTrans();
            UM_GetPhisEnv();
            um_Retrieve(_HN, _DCTREQNO);


        }



        private void ShowPicture()
        {
            //dataGridView1.Rows.Clear();
           

            //foreach (clsImgObj imgObj in ImgObjs.Values)
            //{
            //    int row1 = dataGridView1.Rows.Add();
            //    dataGridView1.Rows[row1].Cells[0].Value = imgObj.container;
            //    dataGridView1.Rows[row1].Cells[1].Value = this.imageList1.Images[imgObj.key];
            //    dataGridView1.Rows[row1].Cells[2].Value = imgObj.key;
            //}
        }


        private void UM_setTrans()
        {
            this.addImages.Images.Clear();
            ImgObjs.Clear();
            imageList1.Images.Clear();

            RemoteTrans[] rmtDw = new RemoteTrans[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];

            rmtDw[0].Name = "dw_dctorderpathologyinfo_pic";
            rmtDw[0].PBLName = _strPBLPath;

            try
            {
                rmtRet = this.RemotingLib.SetTrans(rmtDw);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            dw_dctorderpathologyinfo_pic.SetFullState(rmtRet[0].FullState);

            dw_dctorderpathologyinfo_pic.Reset();
            enmREC = enmRecordStatus.New;

        }



        private void um_Retrieve(double _hn, string _dctreqno)
        {
            RemoteDw[] RmtDw = new RemoteDw[1];
            RemoteDfRet[] RmtRet = new RemoteDfRet[1];

            RmtDw[0].Name = "dw_dctorderpathologyinfo_pic";
            RmtDw[0].PBLName = _strPBLPath;
            RmtDw[0].Expression = String.Format("hn = {0} and dctreqno in ({1})", _hn, _dctreqno);

            try
            {
                RmtRet = this.RemotingLib.GetFullStateDws(RmtDw);
                if (RmtRet[0].FullState != null)
                {
                    this.dw_dctorderpathologyinfo_pic.SetFullState(RmtRet[0].FullState);

                    if (dw_dctorderpathologyinfo_pic.RowCount > 0)
                    {
                        enmREC = enmRecordStatus.Edit;
                        ImgObjs.Clear();
                        //imgobjSelected = null;
                        imageList1.Images.Clear();


                        if ((this.dw_dctorderpathologyinfo_pic.IsFullState == true) && (this.dw_dctorderpathologyinfo_pic.RowCount > 0))
                        {
                            //dw_pctfnd.SetItemDouble(1, "disable_pctgrp", 1);
                            for (int i = 1; i <= this.dw_dctorderpathologyinfo_pic.RowCount; i++)
                            {
                                clsImgObj ImgObj = new clsImgObj();
                                ImgObj.Status = RowStatus.NotModified;
                                if (!this.dw_dctorderpathologyinfo_pic.IsItemNull(i, "dctreqno")) { ImgObj.dctreqno = this.dw_dctorderpathologyinfo_pic.GetItemDouble(i, "dctreqno"); } else { continue; }
                                if (!this.dw_dctorderpathologyinfo_pic.IsItemNull(i, "container")) { ImgObj.container = this.dw_dctorderpathologyinfo_pic.GetItemDouble(i, "container"); } else { continue; }
                                if (!this.dw_dctorderpathologyinfo_pic.IsItemNull(i, "picindex")) { ImgObj.key = this.dw_dctorderpathologyinfo_pic.GetItemString(i, "picindex"); } else { continue; }

                                ImgObjs.Add(ImgObj.key, ImgObj);
                            }
                            dataGridView1.Rows.Clear();
                            um_downloadPIC();

                            ShowPicture();
                        }
                    }
                    else
                    {
                        MsgBox.Show("ไม่มีรูปภาพเพิ่มเติม");
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception Ex)
            {
                MsgBox.Show(Ex.Message);
            }
        }




        private Hashtable ImgObjs = new Hashtable();
        class clsImgObj
        {
            public string key;
            public double dctreqno;
            public double container;
            public CultureInfo ci = new CultureInfo("th-TH", false);
            public Sybase.DataWindow.RowStatus Status = RowStatus.New;
            public clsImgObj()
            {

            }

        }



        private bool um_downloadPIC()
        {
            

          
            foreach (clsImgObj imgObj in ImgObjs.Values)
            {

                if (imgObj.Status != RowStatus.NotModified) { continue; }
                try
                {

                    //if (dw_templatedoc.RowCount > 0 && dw_templatedoc.CurrentRow > 0)
                    //{
                    System.Net.WebClient _Wc = new System.Net.WebClient();
                    /////////////////////////////////////////////////////////////////////////////
                    if (!this._HstPhisENV.Contains("picdrawing")) { continue; }
                    string keywd = (this._HstPhisENV["picdrawing"].ToString().Contains("//")) ? "/" : "\\";
                    string URLPath = this._HstPhisENV["picdrawing"].ToString();// +this.SysInfo.Staff.ToString() + keywd; 
                    //////////////////////////////////////////////////////////////////////////////////                    
                    string FileName = imgObj.key;
                    string URLFileName = FileName;
                    string URLFullPath = URLPath + "/25" + imgObj.dctreqno.ToString().Substring(0, 2) + "/" + imgObj.dctreqno.ToString() + "/" + URLFileName;
                    string tempPath = System.IO.Path.GetTempPath();
                    string strFileTmp = "tmpOrderPatho_Pic" + URLFileName.ToString();
                    string strFullPathFileTmp = tempPath + strFileTmp;

                    try
                    {
                        _Wc.DownloadFile(URLFullPath, strFullPathFileTmp);
                        //System.Diagnostics.Process.Start(_Spf.FileName);
                    }
                    catch (Exception ex)
                    {
                        AbsTools.AbsLib.CliLib.ShowCatch(ex); //ไม่มี Template Doc
                        return false;
                    }

                    if (File.Exists(strFullPathFileTmp))
                    {

                        try
                        {
                            using (FileStream stream = new FileStream(strFullPathFileTmp, FileMode.Open, FileAccess.Read))
                            {

                                Bitmap bitmap = new Bitmap(stream);
                                this.imageList1.Images.Add(imgObj.key, (Image)bitmap.Clone());
                                int row1 = dataGridView1.Rows.Add();
                                dataGridView1.Rows[row1].Cells[0].Value = imgObj.container;
                                dataGridView1.Rows[row1].Cells[1].Value = (Image)bitmap.Clone();
                                dataGridView1.Rows[row1].Cells[2].Value = imgObj.key;

                                //this.lsvShow.Items.Add(imgObj.key, "", imgObj.key); //(imgObj.key, imgObj.PctName, imgObj.key);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error!");

                        }
                        File.Delete(strFullPathFileTmp);
                    }
                    else
                    {
                        //imgObj.strFullPathFileTmp = "";
                    }
                }
                catch (Exception ex)
                {
                    AbsTools.AbsLib.CliLib.ShowCatch(ex);
                    return false;
                }
            }

            return true;
        }




        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}