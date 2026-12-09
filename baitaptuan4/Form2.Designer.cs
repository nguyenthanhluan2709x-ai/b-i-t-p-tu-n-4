namespace baitaptuan4
{
    partial class Form2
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
            this.lbl_MSNV = new System.Windows.Forms.Label();
            this.lbl_Ten = new System.Windows.Forms.Label();
            this.lbl_Luong = new System.Windows.Forms.Label();
            this.btn_DongY = new System.Windows.Forms.Button();
            this.btn_BoQua = new System.Windows.Forms.Button();
            this.txt_MSNV = new System.Windows.Forms.TextBox();
            this.txt_Ten = new System.Windows.Forms.TextBox();
            this.txt_Luong = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbl_MSNV
            // 
            this.lbl_MSNV.AutoSize = true;
            this.lbl_MSNV.Location = new System.Drawing.Point(12, 20);
            this.lbl_MSNV.Name = "lbl_MSNV";
            this.lbl_MSNV.Size = new System.Drawing.Size(38, 13);
            this.lbl_MSNV.TabIndex = 0;
            this.lbl_MSNV.Text = "MSNV";
            // 
            // lbl_Ten
            // 
            this.lbl_Ten.AutoSize = true;
            this.lbl_Ten.Location = new System.Drawing.Point(12, 60);
            this.lbl_Ten.Name = "lbl_Ten";
            this.lbl_Ten.Size = new System.Drawing.Size(79, 13);
            this.lbl_Ten.TabIndex = 1;
            this.lbl_Ten.Text = "Tên Nhân Viên";
            // 
            // lbl_Luong
            // 
            this.lbl_Luong.AutoSize = true;
            this.lbl_Luong.Location = new System.Drawing.Point(12, 100);
            this.lbl_Luong.Name = "lbl_Luong";
            this.lbl_Luong.Size = new System.Drawing.Size(54, 13);
            this.lbl_Luong.TabIndex = 2;
            this.lbl_Luong.Text = "Lương CB";
            // 
            // btn_DongY
            // 
            this.btn_DongY.Location = new System.Drawing.Point(97, 126);
            this.btn_DongY.Name = "btn_DongY";
            this.btn_DongY.Size = new System.Drawing.Size(75, 23);
            this.btn_DongY.TabIndex = 3;
            this.btn_DongY.Text = "Đồng Ý";
            this.btn_DongY.UseVisualStyleBackColor = true;
            this.btn_DongY.Click += new System.EventHandler(this.btn_DongY_Click_1);
            // 
            // btn_BoQua
            // 
            this.btn_BoQua.Location = new System.Drawing.Point(225, 126);
            this.btn_BoQua.Name = "btn_BoQua";
            this.btn_BoQua.Size = new System.Drawing.Size(75, 23);
            this.btn_BoQua.TabIndex = 4;
            this.btn_BoQua.Text = "Bỏ Qua";
            this.btn_BoQua.UseVisualStyleBackColor = true;
            this.btn_BoQua.Click += new System.EventHandler(this.btn_BoQua_Click_1);
            // 
            // txt_MSNV
            // 
            this.txt_MSNV.Location = new System.Drawing.Point(74, 17);
            this.txt_MSNV.Name = "txt_MSNV";
            this.txt_MSNV.Size = new System.Drawing.Size(269, 20);
            this.txt_MSNV.TabIndex = 5;
            // 
            // txt_Ten
            // 
            this.txt_Ten.Location = new System.Drawing.Point(97, 57);
            this.txt_Ten.Name = "txt_Ten";
            this.txt_Ten.Size = new System.Drawing.Size(246, 20);
            this.txt_Ten.TabIndex = 6;
            // 
            // txt_Luong
            // 
            this.txt_Luong.Location = new System.Drawing.Point(74, 100);
            this.txt_Luong.Name = "txt_Luong";
            this.txt_Luong.Size = new System.Drawing.Size(269, 20);
            this.txt_Luong.TabIndex = 7;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 152);
            this.Controls.Add(this.txt_Luong);
            this.Controls.Add(this.txt_Ten);
            this.Controls.Add(this.txt_MSNV);
            this.Controls.Add(this.btn_BoQua);
            this.Controls.Add(this.btn_DongY);
            this.Controls.Add(this.lbl_Luong);
            this.Controls.Add(this.lbl_Ten);
            this.Controls.Add(this.lbl_MSNV);
            this.Name = "Form2";
            this.Text = "Nhân Viên";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_MSNV;
        private System.Windows.Forms.Label lbl_Ten;
        private System.Windows.Forms.Label lbl_Luong;
        private System.Windows.Forms.Button btn_DongY;
        private System.Windows.Forms.Button btn_BoQua;
        private System.Windows.Forms.TextBox txt_MSNV;
        private System.Windows.Forms.TextBox txt_Ten;
        private System.Windows.Forms.TextBox txt_Luong;
    }
}