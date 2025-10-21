namespace fin_i_incdeposit
{
    partial class incdeposit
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dw_incdeposit = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.aTabControl1 = new AbsTools.UI.TabControls.ATabControl(this.components);
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dw_depositordertype = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.dw_incdeposit_grid = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dw_reincdeposit = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btn_ordertype = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.aButtonXP2 = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.dw_paidby = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PanelBrandInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoCongenital)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoAllergic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPrvlg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetailPanel)).BeginInit();
            this.DetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MToolbar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoToolBar)).BeginInit();
            this.ExpandoToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl1ExpdoTB)).BeginInit();
            this.pnl1ExpdoTB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnl2ExpdoTB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HeadBar)).BeginInit();
            this.HeadBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AppName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlExit)).BeginInit();
            this.pnlExit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPhisAppLink)).BeginInit();
            this.aTabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ExpandoCongenital
            // 
            this.ExpandoCongenital.Location = new System.Drawing.Point(0, 45);
            // 
            // ExpandoPrvlg
            // 
            this.ExpandoPrvlg.Location = new System.Drawing.Point(0, 135);
            // 
            // DetailPanel
            // 
            this.DetailPanel.Controls.Add(this.aButtonXP2);
            this.DetailPanel.Controls.Add(this.aTabControl1);
            this.DetailPanel.Controls.Add(this.btn_ordertype);
            this.DetailPanel.Controls.Add(this.dw_paidby);
            this.DetailPanel.Controls.Add(this.dw_incdeposit);
            this.DetailPanel.Controls.SetChildIndex(this.dw_incdeposit, 0);
            this.DetailPanel.Controls.SetChildIndex(this.dw_paidby, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btn_ordertype, 0);
            this.DetailPanel.Controls.SetChildIndex(this.aTabControl1, 0);
            this.DetailPanel.Controls.SetChildIndex(this.aButtonXP2, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoTitle, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl2ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl1ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.PanelBrandInfo, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoToolBar, 0);
            // 
            // dw_incdeposit
            // 
            this.dw_incdeposit.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_incdeposit.DataWindowObject = "";
            this.dw_incdeposit.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_incdeposit.keyColumn = null;
            this.dw_incdeposit.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_incdeposit.LibraryList = "";
            this.dw_incdeposit.Location = new System.Drawing.Point(1, 70);
            this.dw_incdeposit.Name = "dw_incdeposit";
            this.dw_incdeposit.PtTypeList = null;
            this.dw_incdeposit.resizeColumn = null;
            this.dw_incdeposit.Size = new System.Drawing.Size(1368, 216);
            this.dw_incdeposit.TabIndex = 23;
            this.dw_incdeposit.Text = "aDataWindow1";
            this.dw_incdeposit.useCalendar = true;
            this.dw_incdeposit.useChangeLang = false;
            this.dw_incdeposit.ItemChanged += new Sybase.DataWindow.ItemChangedEventHandler(this.dw_incdeposit_ItemChanged);
            this.dw_incdeposit.UE_PreItemChanged += new AbsTools.UI.DataWindows.ADataWindow.UEItemChangedEventArgs(this.dw_incdeposit_UE_PreItemChanged);
            this.dw_incdeposit.ButtonClicked += new Sybase.DataWindow.ButtonClickedEventHandler(this.dw_incdeposit_ButtonClicked);
            // 
            // aTabControl1
            // 
            this.aTabControl1.Controls.Add(this.tabPage1);
            this.aTabControl1.Controls.Add(this.tabPage2);
            this.aTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.aTabControl1.Location = new System.Drawing.Point(2, 262);
            this.aTabControl1.Name = "aTabControl1";
            this.aTabControl1.SelectedIndex = 0;
            this.aTabControl1.Size = new System.Drawing.Size(1364, 374);
            this.aTabControl1.TabIndex = 24;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dw_depositordertype);
            this.tabPage1.Controls.Add(this.dw_incdeposit_grid);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1356, 348);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "รายการรับฝากเงิน";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dw_depositordertype
            // 
            this.dw_depositordertype.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_depositordertype.DataWindowObject = "";
            this.dw_depositordertype.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_depositordertype.keyColumn = null;
            this.dw_depositordertype.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_depositordertype.LibraryList = "";
            this.dw_depositordertype.Location = new System.Drawing.Point(1014, 0);
            this.dw_depositordertype.Name = "dw_depositordertype";
            this.dw_depositordertype.PtTypeList = null;
            this.dw_depositordertype.resizeColumn = null;
            this.dw_depositordertype.Size = new System.Drawing.Size(343, 348);
            this.dw_depositordertype.TabIndex = 1;
            this.dw_depositordertype.Text = "aDataWindow1";
            this.dw_depositordertype.useCalendar = true;
            this.dw_depositordertype.useChangeLang = false;
            this.dw_depositordertype.UE_DeleteRow += new System.EventHandler(this.dw_depositordertype_UE_DeleteRow);
            // 
            // dw_incdeposit_grid
            // 
            this.dw_incdeposit_grid.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_incdeposit_grid.DataWindowObject = "";
            this.dw_incdeposit_grid.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_incdeposit_grid.keyColumn = null;
            this.dw_incdeposit_grid.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_incdeposit_grid.LibraryList = "";
            this.dw_incdeposit_grid.Location = new System.Drawing.Point(1, 0);
            this.dw_incdeposit_grid.Name = "dw_incdeposit_grid";
            this.dw_incdeposit_grid.PtTypeList = null;
            this.dw_incdeposit_grid.resizeColumn = null;
            this.dw_incdeposit_grid.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_incdeposit_grid.Size = new System.Drawing.Size(1007, 348);
            this.dw_incdeposit_grid.TabIndex = 0;
            this.dw_incdeposit_grid.Text = "aDataWindow1";
            this.dw_incdeposit_grid.useCalendar = true;
            this.dw_incdeposit_grid.useChangeLang = false;
            this.dw_incdeposit_grid.useHeaderSort = true;
            this.dw_incdeposit_grid.DoubleClick += new System.EventHandler(this.dw_incdeposit_grid_DoubleClick);
            this.dw_incdeposit_grid.UE_DeleteRow += new System.EventHandler(this.dw_incdeposit_grid_UE_DeleteRow);
            this.dw_incdeposit_grid.UE_AddRow += new System.EventHandler(this.dw_incdeposit_grid_UE_AddRow);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dw_reincdeposit);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1356, 348);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "รายการตัดยอดชำระเงิน";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dw_reincdeposit
            // 
            this.dw_reincdeposit.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_reincdeposit.DataWindowObject = "";
            this.dw_reincdeposit.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_reincdeposit.keyColumn = null;
            this.dw_reincdeposit.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_reincdeposit.LibraryList = "";
            this.dw_reincdeposit.Location = new System.Drawing.Point(1, 0);
            this.dw_reincdeposit.Name = "dw_reincdeposit";
            this.dw_reincdeposit.PtTypeList = null;
            this.dw_reincdeposit.resizeColumn = null;
            this.dw_reincdeposit.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_reincdeposit.Size = new System.Drawing.Size(1358, 348);
            this.dw_reincdeposit.TabIndex = 0;
            this.dw_reincdeposit.Text = "aDataWindow1";
            this.dw_reincdeposit.useCalendar = true;
            this.dw_reincdeposit.useChangeLang = false;
            this.dw_reincdeposit.useHeaderSort = true;
            this.dw_reincdeposit.DoubleClick += new System.EventHandler(this.dw_reincdeposit_DoubleClick);
            // 
            // btn_ordertype
            // 
            this.btn_ordertype.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(250)))));
            this.btn_ordertype.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_ordertype.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_ordertype.Enabled = false;
            this.btn_ordertype.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ordertype.Location = new System.Drawing.Point(515, 106);
            this.btn_ordertype.Name = "btn_ordertype";
            this.btn_ordertype.Size = new System.Drawing.Size(100, 26);
            this.btn_ordertype.TabIndex = 25;
            this.btn_ordertype.Text = "รายการค่ารักษา";
            this.btn_ordertype.Text_En = "";
            this.btn_ordertype.TextColor = System.Drawing.Color.Black;
            this.btn_ordertype.Click += new System.EventHandler(this.btn_ordertype_Click);
            // 
            // aButtonXP2
            // 
            this.aButtonXP2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(250)))));
            this.aButtonXP2.DialogResult = System.Windows.Forms.DialogResult.None;
            this.aButtonXP2.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.aButtonXP2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aButtonXP2.Location = new System.Drawing.Point(1164, 75);
            this.aButtonXP2.Name = "aButtonXP2";
            this.aButtonXP2.Size = new System.Drawing.Size(128, 29);
            this.aButtonXP2.TabIndex = 26;
            this.aButtonXP2.Text = "โอนไปใช้ผู้ป่วยใน";
            this.aButtonXP2.Text_En = "";
            this.aButtonXP2.TextColor = System.Drawing.Color.Black;
            this.aButtonXP2.Click += new System.EventHandler(this.aButtonXP2_Click);
            // 
            // dw_paidby
            // 
            this.dw_paidby.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_paidby.DataWindowObject = "";
            this.dw_paidby.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_paidby.keyColumn = null;
            this.dw_paidby.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_paidby.LibraryList = "";
            this.dw_paidby.Location = new System.Drawing.Point(764, 168);
            this.dw_paidby.Name = "dw_paidby";
            this.dw_paidby.popMenuSwitch = "000";
            this.dw_paidby.PtTypeList = null;
            this.dw_paidby.resizeColumn = null;
            this.dw_paidby.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_paidby.Size = new System.Drawing.Size(594, 88);
            this.dw_paidby.TabIndex = 27;
            this.dw_paidby.Text = "aDataWindow1";
            this.dw_paidby.useCalendar = true;
            this.dw_paidby.useChangeLang = false;
            this.dw_paidby.ItemChanged += new Sybase.DataWindow.ItemChangedEventHandler(this.dw_paidby_ItemChanged);
            this.dw_paidby.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_paidby_UE_PreKeyDown);
            this.dw_paidby.UE_AddRow += new System.EventHandler(this.dw_paidby_UE_AddRow);
            // 
            // incdeposit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Name = "incdeposit";
            this.ShowPay = true;
            this.ToolbarSwitch = "11212211";
            this.UseExpando = false;
            this.UE_rmLuPt += new System.EventHandler(this.incdeposit_UE_rmLuPt);
            this.UE_Exit += new System.EventHandler(this.incdeposit_UE_Exit);
            this.UE_PreSave += new System.EventHandler(this.incdeposit_UE_PreSave);
            this.UE_PreNew += new System.EventHandler(this.incdeposit_UE_PreNew);
            this.UE_About += new System.EventHandler(this.incdeposit_UE_About);
            this.UE_Print += new System.EventHandler(this.incdeposit_UE_Print);
            this.UE_Delete += new System.EventHandler(this.incdeposit_UE_Delete);
            this.UE_Preview += new System.EventHandler(this.incdeposit_UE_Preview);
            this.UE_New += new System.EventHandler(this.incdeposit_UE_New);
            this.UE_Save += new System.EventHandler(this.incdeposit_UE_Save);
            this.UE_Init += new System.EventHandler(this.incdeposit_UE_Init);
            this.UE_PreExit += new System.EventHandler(this.incdeposit_UE_PreExit);
            ((System.ComponentModel.ISupportInitialize)(this.PanelBrandInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoCongenital)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoAllergic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPrvlg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetailPanel)).EndInit();
            this.DetailPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MToolbar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoToolBar)).EndInit();
            this.ExpandoToolBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnl1ExpdoTB)).EndInit();
            this.pnl1ExpdoTB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnl2ExpdoTB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HeadBar)).EndInit();
            this.HeadBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AppName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlExit)).EndInit();
            this.pnlExit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ExpandoPhisAppLink)).EndInit();
            this.aTabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_incdeposit;
        private AbsTools.UI.TabControls.ATabControl aTabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private AbsTools.UI.DataWindows.ADataWindow dw_incdeposit_grid;
        private AbsTools.UI.DataWindows.ADataWindow dw_depositordertype;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_ordertype;
        private AbsTools.UI.DataWindows.ADataWindow dw_reincdeposit;
        private AbsTools.UI.ButtonsXP.AButtonXP aButtonXP2;
        private AbsTools.UI.DataWindows.ADataWindow dw_paidby;
    }
}

