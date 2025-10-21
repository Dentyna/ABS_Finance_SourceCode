namespace fin_f_incdspht
{
    partial class plcsch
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
            this.dw_1 = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.dw_sdt = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btnsch = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.SuspendLayout();
            // 
            // dw_1
            // 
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
            this.dw_1.Size = new System.Drawing.Size(426, 56);
            this.dw_1.TabIndex = 0;
            this.dw_1.Text = "aDataWindow1";
            this.dw_1.useCalendar = true;
            this.dw_1.useChangeLang = false;
            this.dw_1.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_1_UE_PreKeyDown);
            this.dw_1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dw_1_KeyDown);
            // 
            // dw_sdt
            // 
            this.dw_sdt.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_sdt.DataWindowObject = "";
            this.dw_sdt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dw_sdt.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_sdt.keyColumn = null;
            this.dw_sdt.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_sdt.LibraryList = "";
            this.dw_sdt.Location = new System.Drawing.Point(0, 56);
            this.dw_sdt.Name = "dw_sdt";
            this.dw_sdt.PtTypeList = null;
            this.dw_sdt.resizeColumn = null;
            this.dw_sdt.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.Vertical;
            this.dw_sdt.Size = new System.Drawing.Size(426, 417);
            this.dw_sdt.TabIndex = 1;
            this.dw_sdt.Text = "aDataWindow1";
            this.dw_sdt.useCalendar = true;
            this.dw_sdt.useChangeLang = false;
            this.dw_sdt.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_sdt_UE_PreKeyDown);
            this.dw_sdt.DoubleClick += new System.EventHandler(this.dw_sdt_DoubleClick);
            // 
            // btnsch
            // 
            this.btnsch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btnsch.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnsch.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btnsch.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsch.Location = new System.Drawing.Point(384, 13);
            this.btnsch.Name = "btnsch";
            this.btnsch.Size = new System.Drawing.Size(34, 28);
            this.btnsch.TabIndex = 2;
            this.btnsch.Text_En = "";
            this.btnsch.TextColor = System.Drawing.Color.Black;
            this.btnsch.Click += new System.EventHandler(this.btnsch_Click);
            // 
            // plcsch
            // 
            this.ClientSize = new System.Drawing.Size(426, 473);
            this.Controls.Add(this.btnsch);
            this.Controls.Add(this.dw_sdt);
            this.Controls.Add(this.dw_1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "plcsch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ค้นหา";
            this.Load += new System.EventHandler(this.plcsch_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_1;
        private AbsTools.UI.DataWindows.ADataWindow dw_sdt;
        private AbsTools.UI.ButtonsXP.AButtonXP btnsch;
    }
}
