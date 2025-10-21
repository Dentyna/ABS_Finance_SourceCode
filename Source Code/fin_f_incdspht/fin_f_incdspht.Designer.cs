namespace fin_f_incdspht
{
    partial class incdspht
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
            this.dw_frcmain = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.dw_frcsend = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btnsch = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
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
            this.SuspendLayout();
            // 
            // DetailPanel
            // 
            this.DetailPanel.Controls.Add(this.dw_frcsend);
            this.DetailPanel.Controls.Add(this.btnsch);
            this.DetailPanel.Controls.Add(this.dw_frcmain);
            this.DetailPanel.Controls.SetChildIndex(this.dw_frcmain, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btnsch, 0);
            this.DetailPanel.Controls.SetChildIndex(this.dw_frcsend, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl2ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoTitle, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoToolBar, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl1ExpdoTB, 0);
            // 
            // ExpandoTitle
            // 
            this.ExpandoTitle.Size = new System.Drawing.Size(215, 26);
            // 
            // dw_frcmain
            // 
            this.dw_frcmain.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.None;
            this.dw_frcmain.DataWindowObject = "";
            this.dw_frcmain.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_frcmain.keyColumn = null;
            this.dw_frcmain.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_frcmain.LibraryList = "";
            this.dw_frcmain.Location = new System.Drawing.Point(0, -1);
            this.dw_frcmain.Name = "dw_frcmain";
            this.dw_frcmain.PtTypeList = null;
            this.dw_frcmain.resizeColumn = null;
            this.dw_frcmain.Size = new System.Drawing.Size(1366, 135);
            this.dw_frcmain.TabIndex = 25;
            this.dw_frcmain.Text = "dw_frcmain";
            this.dw_frcmain.useCalendar = true;
            this.dw_frcmain.useChangeLang = false;
            this.dw_frcmain.ItemChanged += new Sybase.DataWindow.ItemChangedEventHandler(this.dw_frcmain_ItemChanged);
            this.dw_frcmain.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_frcmain_UE_PreKeyDown);
            // 
            // dw_frcsend
            // 
            this.dw_frcsend.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_frcsend.DataWindowObject = "";
            this.dw_frcsend.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_frcsend.keyColumn = null;
            this.dw_frcsend.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_frcsend.LibraryList = "";
            this.dw_frcsend.Location = new System.Drawing.Point(0, 131);
            this.dw_frcsend.Name = "dw_frcsend";
            this.dw_frcsend.PtTypeList = null;
            this.dw_frcsend.resizeColumn = null;
            this.dw_frcsend.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_frcsend.Size = new System.Drawing.Size(1366, 505);
            this.dw_frcsend.TabIndex = 26;
            this.dw_frcsend.Text = "aDataWindow2";
            this.dw_frcsend.useCalendar = true;
            this.dw_frcsend.useChangeLang = false;
            // 
            // btnsch
            // 
            this.btnsch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btnsch.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnsch.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btnsch.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsch.Location = new System.Drawing.Point(945, 26);
            this.btnsch.Name = "btnsch";
            this.btnsch.Size = new System.Drawing.Size(96, 59);
            this.btnsch.TabIndex = 30;
            this.btnsch.Text = "ค้นหา";
            this.btnsch.Text_En = "";
            this.btnsch.TextColor = System.Drawing.Color.Black;
            this.btnsch.Click += new System.EventHandler(this.btnsch_Click);
            // 
            // incdspht
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Name = "incdspht";
            this.ToolbarSwitch = "1221121";
            this.UseExpando = false;
            this.UE_Exit += new System.EventHandler(this.rcptlctconf_UE_Exit);
            this.UE_PreNew += new System.EventHandler(this.rcptlctconf_UE_PreNew);
            this.UE_About += new System.EventHandler(this.fin_f_incdspht_UE_About);
            this.UE_Print += new System.EventHandler(this.frecsendchk_UE_Print);
            this.UE_Preview += new System.EventHandler(this.frecrcv_UE_Preview);
            this.UE_New += new System.EventHandler(this.fin_f_incdspht_UE_New);
            this.UE_Init += new System.EventHandler(this.fin_f_incdspht_UE_Init);
            this.UE_PreExit += new System.EventHandler(this.rcptlctconf_UE_PreExit);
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
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_frcmain;
        private AbsTools.UI.DataWindows.ADataWindow dw_frcsend;
        private AbsTools.UI.ButtonsXP.AButtonXP btnsch;
    }
}
