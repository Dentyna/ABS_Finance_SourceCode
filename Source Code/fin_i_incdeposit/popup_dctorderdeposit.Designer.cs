namespace fin_i_incdeposit
{
    partial class popup_dctorderdeposit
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
            this.btn_cancel = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_ok = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.SuspendLayout();
            // 
            // dw_1
            // 
            this.dw_1.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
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
            this.dw_1.ScrollBars = Sybase.DataWindow.DataWindowScrollBars.VerticalAndHorizontalSplit;
            this.dw_1.Size = new System.Drawing.Size(945, 348);
            this.dw_1.TabIndex = 1;
            this.dw_1.Text = "aDataWindow1";
            this.dw_1.useCalendar = true;
            this.dw_1.useChangeLang = false;
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_cancel.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_cancel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.Location = new System.Drawing.Point(474, 356);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(100, 28);
            this.btn_cancel.TabIndex = 4;
            this.btn_cancel.Text = "Â¡àÅÔ¡";
            this.btn_cancel.Text_En = "";
            this.btn_cancel.TextColor = System.Drawing.Color.Black;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_ok.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_ok.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_ok.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.Location = new System.Drawing.Point(355, 356);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(100, 28);
            this.btn_ok.TabIndex = 3;
            this.btn_ok.Text = "µ¡Å§";
            this.btn_ok.Text_En = "";
            this.btn_ok.TextColor = System.Drawing.Color.Black;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // popup_dctorderdeposit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 395);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_ok);
            this.Controls.Add(this.dw_1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "popup_dctorderdeposit";
            this.Text = "¤ÓÊÑè§½Ò¡à§Ô¹¢Í§á¾·Âì";
            this.Load += new System.EventHandler(this.popup_dctorderdeposit_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.DataWindows.ADataWindow dw_1;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_cancel;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_ok;
    }
}