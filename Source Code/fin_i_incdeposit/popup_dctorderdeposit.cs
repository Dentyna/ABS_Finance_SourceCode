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
    public partial class popup_dctorderdeposit : AbsTools.UI.Forms.AForm
    {

        #region + Define variables ...
        public string PBLName = "17.FIN\\incdeposit\\fin_i_incdeposit.pbl";

        private Sybase.DataWindow.DataWindowFullState _DFS;



        public Sybase.DataWindow.DataWindowFullState DFS
        {
            get { return this._DFS; }
            set { this._DFS = value; }
        }
        #endregion

        public popup_dctorderdeposit()
        {
            InitializeComponent();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            this.dw_1.AcceptText();
            this._DFS = this.dw_1.GetFullState();

            this.DialogResult = DialogResult.OK;
        }

        private void popup_dctorderdeposit_Load(object sender, EventArgs e)
        {
            RemoteDw rmtdw = new RemoteDw();
            RemoteDfRet rmtret = new RemoteDfRet();

            rmtdw.Name = "dw_dctorderdeposit";
            rmtdw.PBLName = PBLName;
            rmtdw.Expression = "dctorderdeposit.hn = " + this.PtInfo.IntHN + " and dctorderdeposit.status = 1 ";
            if (this.PtInfo.IPtInfo != null && this.PtInfo.IPtInfo.IntAN > 0)
            {
                rmtdw.Expression += " and dctorderdeposit.an = " + this.PtInfo.IPtInfo.IntAN;
            }
            else
            {
                rmtdw.Expression += " and dctorderdeposit.an is null ";
            }

          

            try
            {
                rmtret = this.RemotingLib.GetFullStateDw(rmtdw);

                this.dw_1.SetFullState(rmtret.FullState);
                this.dw_1.useFocusIndicator = true;
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
                return;
            }
        }
    }
}