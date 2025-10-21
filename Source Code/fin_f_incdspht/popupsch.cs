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

namespace fin_f_incdspht
{
    public partial class popupsch : AbsTools.UI.Forms.AForm
    {
        public popupsch()
        {
            InitializeComponent();
        }

        #region + Define variables ...
        public string PBLName = "17.FIN\\frecesend\\fin_i_frecesend.pbl";
        DateTime dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
        private decimal _rcptlct;
        private decimal _ptcashrec;
        private decimal _freceno;
        //private string _dspname;
        //private DateTime _brthdate;
        //private double _cardno;
        //private double _age1;
        //private double _male;


        public decimal ptcashrec
        {
            get { return _ptcashrec; }
            set { _ptcashrec = value; }
        }
        public decimal freceno
        {
            get { return _freceno; }
            set { _freceno = value; }
        }

        public decimal rcptlct
        {
            get { return _rcptlct; }
            set { _rcptlct = value; }
        }
        #endregion

        private void QueryDataBase()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(DataBindToDataGrid));
        }

        private void DataBindToDataGrid()
        {
            this.setTrans();
        }

        private void setTrans()
        {
            //string exp = "";

            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_contsch"; // ÃÕ·Õ¿
            rmd.PBLName = PBLName;
            //if (_hn != "")
            //{
            //    rmd.Expression = " pt.hn = '" + _hn + "'";
            //}           
            //if (_dspname != "")
            //{
            //    rmd.Expression = " pt.dspname like '%" + _dspname + "%'";
            //}

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                this.dw_pt.SetFullState(rmtRet.FullState);
                if (this.dw_pt.RowCount == 1)
                {
                    int rr = this.dw_pt.CurrentRow;
                   
                    this.DialogResult = DialogResult.OK;
                }

                this.dw_pt.useFocusIndicator = true;
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }

        private void popup_pt_Load(object sender, EventArgs e)
        {
            RemoteTrans rmt = new RemoteTrans();
            RemoteDfRet rmtrtn = new RemoteDfRet();

            RemoteDw rmtDw = new RemoteDw();
            RemoteDfRet rmtRef = new RemoteDfRet();

            rmt.Name = "dw_contsch";
            rmt.PBLName = this.PBLName;

            rmtDw.Name = "dw_sch";
            rmtDw.Expression = "frecetranfl.cptcash = " + rcptlct + " and  frecetranfl.frecedate = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
            rmtDw.PBLName = this.PBLName;

            try
            {
           
                rmtrtn = RemotingLib.SetTran(rmt);
                rmtRef = RemotingLib.GetFullStateDw(rmtDw);
            }
            catch (Exception Ex)
            { AbsTools.AbsLib.CliLib.ShowCatch(Ex); }
            this.dw_filter.SetFullState(rmtrtn.FullState);
            this.dw_pt.SetFullState(rmtRef.FullState);
            //this.dw_pt.Reset(); 
            this.dw_pt.useFocusIndicator = true;

            dw_filter.SetItemDateTime(1, "startdate", AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
            dw_filter.SetItemDateTime(1, "enddate", AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
            dw_filter.setDataDateTime("d_startdate", "d_enddate");
                       
        }

        private void btn_sch_Click(object sender, EventArgs e)
        {
            this.dw_filter.AcceptText();
            string exp = "";

            exp  =  "frecetranfl.cptcash = " + rcptlct ;

            if (!dw_filter.IsItemNull(1, "startdate"))
            {
                if (exp == "")
                {
                    if (!dw_filter.IsItemNull(1, "enddate"))
                    {
                        exp = "frecetranfl.frecedate >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "startdate"));
                    }
                    else
                    {
                        exp = "frecetranfl.frecedate = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "startdate"));
                    }
                }
                else
                {
                    if (!dw_filter.IsItemNull(1, "enddate"))
                    {
                        exp += " and frecetranfl.frecedate >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "startdate"));
                    }
                    else
                    {
                        exp += " and frecetranfl.frecedate = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "startdate"));
                    }
                }
            }
            if (!dw_filter.IsItemNull(1, "enddate"))
            {
                if (exp == "")
                {
                    exp = "frecetranfl.frecedate <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "enddate"));
                }
                else
                {
                    exp += " and frecetranfl.frecedate <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_filter.GetItemDate(1, "enddate"));
                }
            }


            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_sch"; // ÃÕ·Õ¿
            rmd.PBLName = PBLName;
            rmd.Expression = exp;

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                this.dw_pt.SetFullState(rmtRet.FullState);
                if (this.dw_pt.RowCount == 0)
                {
                    MsgBox.Show("äÁè¾º¢éÍÁÙÅ", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.dw_pt.useFocusIndicator = true;
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (dw_pt.CurrentRow > 0)
            {
                _freceno = dw_pt.GetItemDecimal(dw_pt.CurrentRow, "freceno");
                _ptcashrec = dw_pt.GetItemDecimal(dw_pt.CurrentRow, "ptcashrec");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void dw_pt_DoubleClick(object sender, EventArgs e)
        {
            this.btn_ok_Click(null, null);
        }

        private void dw_filter_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            this.dw_filter.AcceptText();
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    switch (this.dw_filter.GetColumnName())
                    {
                        case "name":
                            this.btn_sch_Click(null, null);

                            break;
                    }
                    break;
            }
        }
    }
}