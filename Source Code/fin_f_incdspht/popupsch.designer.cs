namespace fin_f_incdspht
{
    partial class popupsch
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
            this.dw_filter = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btn_sch = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.dw_pt = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.btn_ok = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_cancel = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.SuspendLayout();
            // 
            // dw_filter
            // 
            this.dw_filter.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.None;
            this.dw_filter.DataWindowObject = "";
            this.dw_filter.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_filter.keyColumn = null;
            this.dw_filter.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_filter.LibraryList = "";
            this.dw_filter.Location = new System.Drawing.Point(0, 1);
            this.dw_filter.Name = "dw_filter";
            this.dw_filter.PtTypeList = null;
            this.dw_filter.resizeColumn = null;
            this.dw_filter.Size = new System.Drawing.Size(791, 54);
            this.dw_filter.TabIndex = 0;
            this.dw_filter.Text = "aDataWindow1";
            this.dw_filter.useCalendar = true;
            this.dw_filter.useChangeLang = false;
            this.dw_filter.UE_PreKeyDown += new AbsTools.UI.DataWindows.ADataWindow.UEKeyEventArgs(this.dw_filter_UE_PreKeyDown);
            // 
            // btn_sch
            // 
            this.btn_sch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_sch.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_sch.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_sch.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sch.Location = new System.Drawing.Point(599, 12);
            this.btn_sch.Name = "btn_sch";
            this.btn_sch.Size = new System.Drawing.Size(100, 28);
            this.btn_sch.TabIndex = 1;
            this.btn_sch.Text = "ค้นหา";
            this.btn_sch.Text_En = "";
            this.btn_sch.TextColor = System.Drawing.Color.Black;
            this.btn_sch.Click += new System.EventHandler(this.btn_sch_Click);
            // 
            // dw_pt
            // 
            this.dw_pt.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.None;
            this.dw_pt.DataWindowObject = "";
            this.dw_pt.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_pt.keyColumn = null;
            this.dw_pt.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_pt.LibraryList = "";
            this.dw_pt.Location = new System.Drawing.Point(1, 46);
            this.dw_pt.Name = "dw_pt";
            this.dw_pt.PtTypeList = null;
            this.dw_pt.resizeColumn = null;
            this.dw_pt.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.Vertical;
            this.dw_pt.Size = new System.Drawing.Size(803, 288);
            this.dw_pt.TabIndex = 2;
            this.dw_pt.Text = "aDataWindow1";
            this.dw_pt.useCalendar = true;
            this.dw_pt.useChangeLang = false;
            this.dw_pt.DoubleClick += new System.EventHandler(this.dw_pt_DoubleClick);
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_ok.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_ok.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_ok.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.Location = new System.Drawing.Point(288, 348);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(100, 28);
            this.btn_ok.TabIndex = 3;
            this.btn_ok.Text = "ตกลง";
            this.btn_ok.Text_En = "";
            this.btn_ok.TextColor = System.Drawing.Color.Black;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_cancel.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_cancel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.Location = new System.Drawing.Point(397, 348);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(100, 28);
            this.btn_cancel.TabIndex = 4;
            this.btn_cancel.Text = "ยกเลิก";
            this.btn_cancel.Text_En = "";
            this.btn_cancel.TextColor = System.Drawing.Color.Black;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // popupsch
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(803, 390);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.dw_pt);
            this.Controls.Add(this.btn_sch);
            this.Controls.Add(this.dw_filter);
            this.Name = "popupsch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ข้อมูลผู้ป่วย";
            this.Load += new System.EventHandler(this.popup_pt_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_filter;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_sch;
        private AbsTools.UI.DataWindows.ADataWindow dw_pt;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_ok;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_cancel;
    }
}