namespace lab_f_lpttracking
{
    partial class Frm_formreq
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_formreq));
            this.btn_close = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_print = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.dw_preview = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.aChkPrnRslt1 = new AbsTools.UI.CheckBoxs.ACheckBox(this.components);
            this.aLnkPrRslt1 = new AbsTools.UI.LinkLabels.ALinkLabel(this.components);
            this.btn_picture = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.alb_tel = new AbsTools.UI.Labels.ALabel(this.components);
            this.SuspendLayout();
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_close.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_close.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_close.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Location = new System.Drawing.Point(779, 660);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(97, 28);
            this.btn_close.TabIndex = 34;
            this.btn_close.Text = "Close";
            this.btn_close.Text_En = "";
            this.btn_close.TextColor = System.Drawing.Color.Red;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_print
            // 
            this.btn_print.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_print.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_print.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_print.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_print.Location = new System.Drawing.Point(670, 661);
            this.btn_print.Name = "btn_print";
            this.btn_print.Size = new System.Drawing.Size(97, 28);
            this.btn_print.TabIndex = 33;
            this.btn_print.Text = "Print";
            this.btn_print.Text_En = "";
            this.btn_print.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // dw_preview
            // 
            this.dw_preview.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_preview.DataWindowObject = "";
            this.dw_preview.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_preview.keyColumn = null;
            this.dw_preview.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_preview.LibraryList = "";
            this.dw_preview.Location = new System.Drawing.Point(2, 0);
            this.dw_preview.Name = "dw_preview";
            this.dw_preview.PtTypeList = null;
            this.dw_preview.resizeColumn = null;
            this.dw_preview.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.Vertical;
            this.dw_preview.Size = new System.Drawing.Size(882, 656);
            this.dw_preview.TabIndex = 35;
            this.dw_preview.Text = "aDataWindow1";
            this.dw_preview.useCalendar = true;
            this.dw_preview.useChangeLang = false;
            // 
            // aChkPrnRslt1
            // 
            this.aChkPrnRslt1.AutoSize = true;
            this.aChkPrnRslt1.Location = new System.Drawing.Point(513, 662);
            this.aChkPrnRslt1.Name = "aChkPrnRslt1";
            this.aChkPrnRslt1.PrinterName = "";
            this.aChkPrnRslt1.Size = new System.Drawing.Size(15, 14);
            this.aChkPrnRslt1.TabIndex = 36;
            this.aChkPrnRslt1.UseVisualStyleBackColor = true;
            this.aChkPrnRslt1.Visible = false;
            // 
            // aLnkPrRslt1
            // 
            this.aLnkPrRslt1.AutoSize = true;
            this.aLnkPrRslt1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.aLnkPrRslt1.HashData = ((System.Collections.Hashtable)(resources.GetObject("aLnkPrRslt1.HashData")));
            this.aLnkPrRslt1.Location = new System.Drawing.Point(529, 662);
            this.aLnkPrRslt1.Name = "aLnkPrRslt1";
            this.aLnkPrRslt1.Size = new System.Drawing.Size(90, 16);
            this.aLnkPrRslt1.TabIndex = 37;
            this.aLnkPrRslt1.TabStop = true;
            this.aLnkPrRslt1.Text = "พิมพ์ Sticker ";
            this.aLnkPrRslt1.Visible = false;
            // 
            // btn_picture
            // 
            this.btn_picture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_picture.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_picture.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_picture.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_picture.Location = new System.Drawing.Point(4, 662);
            this.btn_picture.Name = "btn_picture";
            this.btn_picture.Size = new System.Drawing.Size(97, 28);
            this.btn_picture.TabIndex = 38;
            this.btn_picture.Text = "ดูรูปภาพ";
            this.btn_picture.Text_En = "";
            this.btn_picture.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btn_picture.Click += new System.EventHandler(this.btn_picture_Click);
            // 
            // alb_tel
            // 
            this.alb_tel.AutoSize = true;
            this.alb_tel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alb_tel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.alb_tel.Location = new System.Drawing.Point(107, 670);
            this.alb_tel.Name = "alb_tel";
            this.alb_tel.Size = new System.Drawing.Size(138, 14);
            this.alb_tel.TabIndex = 44;
            this.alb_tel.Text = "เบอร์โทรแพทย์ผู้สั่งตรวจ : ";
            this.alb_tel.Text_En = "";
            // 
            // Frm_formreq
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(882, 693);
            this.ControlBox = false;
            this.Controls.Add(this.alb_tel);
            this.Controls.Add(this.btn_picture);
            this.Controls.Add(this.aChkPrnRslt1);
            this.Controls.Add(this.aLnkPrRslt1);
            this.Controls.Add(this.dw_preview);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_print);
            this.Name = "Frm_formreq";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "แบบฟอร์มใบนำส่งสิ่งส่งตรวจ";
            this.Load += new System.EventHandler(this.Frm_formreq_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AbsTools.UI.ButtonsXP.AButtonXP btn_close;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_print;
        private AbsTools.UI.DataWindows.ADataWindow dw_preview;
        private AbsTools.UI.CheckBoxs.ACheckBox aChkPrnRslt1;
        private AbsTools.UI.LinkLabels.ALinkLabel aLnkPrRslt1;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_picture;
        private AbsTools.UI.Labels.ALabel alb_tel;

    }
}