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
    public partial class popup_hostid : AbsTools.UI.Forms.AForm
    {
        public popup_hostid()
        {
            InitializeComponent();
        }
        public string PBLName = "17.FIN\\incdeposit\\fin_i_incdeposit.pbl";
        private double _rcptlct1;
        private string _macaddr;
        private string _rcptlctname;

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

        private void popup_hostid_Load(object sender, EventArgs e)
        {
            RemoteDw rmd = new RemoteDw();
            RemoteDfRet rmtRet = new RemoteDfRet();

            rmd.Name = "dw_hostid"; // �շտ
            rmd.PBLName = PBLName;
            rmd.Expression = " hostid.hostid = '" + _macaddr + "'";

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDw(rmd);
                this.dw_1.SetFullState(rmtRet.FullState);
                this.dw_1.useFocusIndicator = true;
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            this.dw_1_DoubleClick(this, new EventArgs());
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void dw_1_DoubleClick(object sender, EventArgs e)
        {
            if (this.dw_1.RowCount > 0)
            {
                rcptlct1 = this.dw_1.GetItemDouble(this.dw_1.CurrentRow, "lct");
                rcptlctname = this.dw_1.GetItemString(this.dw_1.CurrentRow, "rcptlctnm");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
    }
}