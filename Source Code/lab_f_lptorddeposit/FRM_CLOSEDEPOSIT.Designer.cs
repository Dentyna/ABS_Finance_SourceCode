namespace lab_f_lptorddeposit
{
    partial class FRM_CLOSEDEPOSIT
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
            this.btn_cancel = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.btn_ok = new AbsTools.UI.ButtonsXP.AButtonXP(this.components);
            this.dw_dctorderdeposit_upd = new AbsTools.UI.DataWindows.ADataWindow(this.components);
            this.SuspendLayout();
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_cancel.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_cancel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.Location = new System.Drawing.Point(305, 155);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(89, 28);
            this.btn_cancel.TabIndex = 4;
            this.btn_cancel.Text = "ยกเลิก";
            this.btn_cancel.Text_En = "";
            this.btn_cancel.TextColor = System.Drawing.Color.Red;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(243)))));
            this.btn_ok.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_ok.EGUIStyleXP = AbsTools.UI.EGUIStyleXP.Blue;
            this.btn_ok.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.Location = new System.Drawing.Point(209, 155);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(87, 28);
            this.btn_ok.TabIndex = 3;
            this.btn_ok.Text = "ตกลง";
            this.btn_ok.Text_En = "";
            this.btn_ok.TextColor = System.Drawing.Color.Green;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // dw_dctorderdeposit_upd
            // 
            this.dw_dctorderdeposit_upd.BorderStyle = Sybase.DataWindow.DataWindowBorderStyle.FixedSingle;
            this.dw_dctorderdeposit_upd.DataWindowObject = "";
            this.dw_dctorderdeposit_upd.dwType = AbsTools.CliNmSpace.EDwType.Freeform;
            this.dw_dctorderdeposit_upd.keyColumn = null;
            this.dw_dctorderdeposit_upd.Lang = AbsTools.SrvCliNmSpace.PhisLang.TH;
            this.dw_dctorderdeposit_upd.LibraryList = "";
            this.dw_dctorderdeposit_upd.Location = new System.Drawing.Point(1, 3);
            this.dw_dctorderdeposit_upd.Name = "dw_dctorderdeposit_upd";
            this.dw_dctorderdeposit_upd.PtTypeList = null;
            this.dw_dctorderdeposit_upd.resizeColumn = null;
            this.dw_dctorderdeposit_upd.Size = new System.Drawing.Size(614, 146);
            this.dw_dctorderdeposit_upd.TabIndex = 5;
            this.dw_dctorderdeposit_upd.useCalendar = true;
            this.dw_dctorderdeposit_upd.useChangeLang = false;
            // 
            // FRM_CLOSEDEPOSIT
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(623, 190);
            this.Controls.Add(this.dw_dctorderdeposit_upd);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_ok);
            this.Name = "FRM_CLOSEDEPOSIT";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "กรุณา ระบุสาเหตุนการแจ้งยกเลิกการใช้เงินฝาก";
            this.Load += new System.EventHandler(this.FRM_CLOSEDEPOSIT_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AbsTools.UI.ButtonsXP.AButtonXP btn_cancel;
        private AbsTools.UI.ButtonsXP.AButtonXP btn_ok;
        private AbsTools.UI.DataWindows.ADataWindow dw_dctorderdeposit_upd;
    }
}