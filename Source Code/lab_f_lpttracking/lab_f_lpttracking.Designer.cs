namespace lab_f_lpttracking
{
    partial class lab_f_lpttracking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lab_f_lpttracking));
            this.dw_condition = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btn_find = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.dw_grid = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btn_lct = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_dct = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_req = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.aChk_Stk_ln = new AbsTools.UI.CheckBoxs.ACheckBox(this.components);
            this.aLnkPrapp = new AbsTools.UI.LinkLabels.ALinkLabel(this.components);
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
            this.DetailPanel.Controls.Add(this.aChk_Stk_ln);
            this.DetailPanel.Controls.Add(this.btn_req);
            this.DetailPanel.Controls.Add(this.aLnkPrapp);
            this.DetailPanel.Controls.Add(this.btn_dct);
            this.DetailPanel.Controls.Add(this.btn_lct);
            this.DetailPanel.Controls.Add(this.btn_find);
            this.DetailPanel.Controls.Add(this.dw_condition);
            this.DetailPanel.Controls.Add(this.dw_grid);
            this.DetailPanel.Controls.SetChildIndex(this.dw_grid, 0);
            this.DetailPanel.Controls.SetChildIndex(this.dw_condition, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btn_find, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btn_lct, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoToolBar, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl1ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.pnl2ExpdoTB, 0);
            this.DetailPanel.Controls.SetChildIndex(this.ExpandoTitle, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btn_dct, 0);
            this.DetailPanel.Controls.SetChildIndex(this.aLnkPrapp, 0);
            this.DetailPanel.Controls.SetChildIndex(this.btn_req, 0);
            this.DetailPanel.Controls.SetChildIndex(this.aChk_Stk_ln, 0);
            // 
            // dw_condition
            // 
            this.dw_condition.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_condition.DataWindowObject = "";
            this.dw_condition.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_condition.keyColumn = null;
            this.dw_condition.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_condition.LibraryList = "";
            this.dw_condition.Location = new System.Drawing.Point(14, 0);
            this.dw_condition.Name = "dw_condition";
            this.dw_condition.PtTypeList = null;
            this.dw_condition.resizeColumn = null;
            this.dw_condition.Size = new System.Drawing.Size(1343, 101);
            this.dw_condition.TabIndex = 23;
            this.dw_condition.Text = "aDataWindow1";
            this.dw_condition.useCalendar = true;
            this.dw_condition.useChangeLang = false;
            this.dw_condition.ItemChanged += new Sybase.DataWindow.ItemChangedEventHandler(this.dw_condition_ItemChanged);
            this.dw_condition.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_condition_UE_PreKeyDown);
            this.dw_condition.UE_PreItemChanged += new AbsTools.UI.DataWindows.ADataWindow.UEItemChangedEventArgs(this.dw_condition_UE_PreItemChanged);
            // 
            // btn_find
            // 
            this.btn_find.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_find.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_find.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_find.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_find.Location = new System.Drawing.Point(1220, 16);
            this.btn_find.Name = "btn_find";
            this.btn_find.Size = new System.Drawing.Size(118, 40);
            this.btn_find.TabIndex = 24;
            this.btn_find.Text = "§ÈπÀ“";
            this.btn_find.Text_En = "";
            this.btn_find.TextColor = System.Drawing.Color.Black;
            this.btn_find.Click += new System.EventHandler(this.btn_find_Click);
            // 
            // dw_grid
            // 
            this.dw_grid.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_grid.DataWindowObject = "";
            this.dw_grid.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_grid.keyColumn = null;
            this.dw_grid.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_grid.LibraryList = "";
            this.dw_grid.Location = new System.Drawing.Point(13, 102);
            this.dw_grid.Name = "dw_grid";
            this.dw_grid.PtTypeList = null;
            this.dw_grid.resizeColumn = null;
            this.dw_grid.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.Vertical;
            this.dw_grid.Size = new System.Drawing.Size(1344, 534);
            this.dw_grid.TabIndex = 25;
            this.dw_grid.Text = "aDataWindow1";
            this.dw_grid.useCalendar = true;
            this.dw_grid.useChangeLang = false;
            // 
            // btn_lct
            // 
            this.btn_lct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_lct.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_lct.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_lct.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lct.Location = new System.Drawing.Point(548, 22);
            this.btn_lct.Name = "btn_lct";
            this.btn_lct.Size = new System.Drawing.Size(31, 28);
            this.btn_lct.TabIndex = 26;
            this.btn_lct.Text_En = "";
            this.btn_lct.TextColor = System.Drawing.Color.Black;
            this.btn_lct.Click += new System.EventHandler(this.btn_lct_Click);
            // 
            // btn_dct
            // 
            this.btn_dct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_dct.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_dct.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_dct.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_dct.Location = new System.Drawing.Point(548, 52);
            this.btn_dct.Name = "btn_dct";
            this.btn_dct.Size = new System.Drawing.Size(31, 28);
            this.btn_dct.TabIndex = 27;
            this.btn_dct.Text_En = "";
            this.btn_dct.TextColor = System.Drawing.Color.Black;
            this.btn_dct.Click += new System.EventHandler(this.btn_dct_Click);
            // 
            // btn_req
            // 
            this.btn_req.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_req.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_req.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_req.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_req.Location = new System.Drawing.Point(1219, 59);
            this.btn_req.Name = "btn_req";
            this.btn_req.Size = new System.Drawing.Size(119, 27);
            this.btn_req.TabIndex = 28;
            this.btn_req.Text = "¥Ÿ„∫§” —Ëßµ√«®";
            this.btn_req.Text_En = "";
            this.btn_req.TextColor = System.Drawing.Color.Black;
            this.btn_req.Click += new System.EventHandler(this.btn_req_Click);
            // 
            // aChk_Stk_ln
            // 
            this.aChk_Stk_ln.AutoSize = true;
            this.aChk_Stk_ln.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.aChk_Stk_ln.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.aChk_Stk_ln.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.aChk_Stk_ln.Location = new System.Drawing.Point(1068, 74);
            this.aChk_Stk_ln.Name = "aChk_Stk_ln";
            this.aChk_Stk_ln.PrinterName = "";
            this.aChk_Stk_ln.Size = new System.Drawing.Size(137, 25);
            this.aChk_Stk_ln.TabIndex = 77;
            this.aChk_Stk_ln.Text = "æ‘¡æÏ„∫ —Ëßµ√«®";
            this.aChk_Stk_ln.UseVisualStyleBackColor = false;
            this.aChk_Stk_ln.Visible = false;
            // 
            // aLnkPrapp
            // 
            this.aLnkPrapp.AutoSize = true;
            this.aLnkPrapp.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.aLnkPrapp.HashData = ((System.Collections.Hashtable)(resources.GetObject("aLnkPrapp.HashData")));
            this.aLnkPrapp.Location = new System.Drawing.Point(1109, 78);
            this.aLnkPrapp.Name = "aLnkPrapp";
            this.aLnkPrapp.Size = new System.Drawing.Size(153, 21);
            this.aLnkPrapp.TabIndex = 76;
            this.aLnkPrapp.TabStop = true;
            this.aLnkPrapp.Text = "        Not Available.";
            this.aLnkPrapp.Visible = false;
            // 
            // lab_f_lpttracking
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Name = "lab_f_lpttracking";
            this.ToolbarSwitch = "12211211";
            this.UE_About += new System.EventHandler(this.lab_f_lpttracking_UE_About);
            this.UE_New += new System.EventHandler(this.lab_f_lpttracking_UE_New);
            this.UE_Init += new System.EventHandler(this.lab_f_lpttracking_UE_Init);
            ((System.ComponentModel.ISupportInitialize)(this.DetailPanel)).EndInit();
            this.DetailPanel.ResumeLayout(false);
            this.DetailPanel.PerformLayout();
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

        private AbsTools.UI.DataWindows.ADataWindow dw_condition;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_find;
        private AbsTools.UI.DataWindows.ADataWindow dw_grid;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_dct;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_lct;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_req;
        private AbsTools.UI.CheckBoxs.ACheckBox aChk_Stk_ln;
        private AbsTools.UI.LinkLabels.ALinkLabel aLnkPrapp;
    }
}
