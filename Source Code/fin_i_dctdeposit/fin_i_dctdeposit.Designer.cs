namespace fin_i_dctdeposit
{
    partial class fin_i_dctdeposit
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dw_1 = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.dw_2 = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PanelBrandSrch)).BeginInit();
            this.PanelBrandSrch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DetailPanel)).BeginInit();
            this.DetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MToolbar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoToolBar)).BeginInit();
            this.ExpandoToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl1ExpdoTB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl2ExpdoTB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HeadBar)).BeginInit();
            this.HeadBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlExit)).BeginInit();
            this.pnlExit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPhisAppLink)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AppName)).BeginInit();
            this.AppName.SuspendLayout();
            this.SuspendLayout();
            // 
            // DetailPanel
            // 
            this.DetailPanel.Controls.Add(this.dw_2);
            this.DetailPanel.Controls.Add(this.dw_1);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoToolBar, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl2ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl1ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoTitle, 0);
            this.DetailPanel.Controls.SetChildIndex(this.dw_1, 0);
            this.DetailPanel.Controls.SetChildIndex(this.dw_2, 0);
            // 
            // dw_1
            // 
            this.BalloonMisc.SetBalloonText(this.dw_1, null);
            this.dw_1.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.None;
            this.dw_1.DataWindowObject = "";
            this.dw_1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dw_1.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_1.keyColumn = null;
            this.dw_1.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_1.LibraryList = "";
            this.dw_1.Location = new System.Drawing.Point(0, 0);
            this.dw_1.Name = "dw_1";
            this.dw_1.PtTypeList = null;
            this.dw_1.resizeColumn = null;
            this.dw_1.Size = new System.Drawing.Size(1366, 140);
            this.dw_1.TabIndex = 24;
            this.dw_1.Text = "aDataWindow1";
            this.dw_1.useCalendar = true;
            this.dw_1.useChangeLang = false;
            this.dw_1.ItemChanged += new Sybase.DataWindow.ItemChangedEventHandler(this.dw_1_ItemChanged);
            this.dw_1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dw_1_KeyDown);
            // 
            // dw_2
            // 
            this.BalloonMisc.SetBalloonText(this.dw_2, null);
            this.dw_2.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.None;
            this.dw_2.DataWindowObject = "";
            this.dw_2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dw_2.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_2.keyColumn = null;
            this.dw_2.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_2.LibraryList = "";
            this.dw_2.Location = new System.Drawing.Point(0, 140);
            this.dw_2.Name = "dw_2";
            this.dw_2.PtTypeList = null;
            this.dw_2.resizeColumn = null;
            this.dw_2.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_2.Size = new System.Drawing.Size(1366, 499);
            this.dw_2.TabIndex = 25;
            this.dw_2.Text = "aDataWindow1";
            this.dw_2.useCalendar = true;
            this.dw_2.useChangeLang = false;
            this.dw_2.DoubleClick += new System.EventHandler(this.dw_2_DoubleClick);
            this.dw_2.ButtonClicked += new Sybase.DataWindow.ButtonClickedEventHandler(this.dw_2_ButtonClicked);
            // 
            // fin_i_dctdeposit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BalloonMisc.SetBalloonText(this, null);
            this.Name = "fin_i_dctdeposit";
            this.UE_Print += new System.EventHandler(this.fin_i_iptrgtq_UE_Print);
            this.UE_Preview += new System.EventHandler(this.fin_i_dctdeposit_UE_Preview);
            this.UE_New += new System.EventHandler(this.fin_i_iptrgtq_UE_New);
            this.UE_Find += new System.EventHandler(this.fin_i_iptrgtq_UE_Find);
            this.UE_Init += new System.EventHandler(this.fin_i_iptrgtq_UE_Init);
            ((System.ComponentModel.ISupportInitialize)(this.PanelBrandSrch)).EndInit();
            this.PanelBrandSrch.ResumeLayout(false);
            this.PanelBrandSrch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DetailPanel)).EndInit();
            this.DetailPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MToolbar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoToolBar)).EndInit();
            this.ExpandoToolBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl1ExpdoTB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl2ExpdoTB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HeadBar)).EndInit();
            this.HeadBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlExit)).EndInit();
            this.pnlExit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPhisAppLink)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AppName)).EndInit();
            this.AppName.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_1;
        private AbsTools.UI.DataWindows.ADataWindow dw_2;
    }
}
