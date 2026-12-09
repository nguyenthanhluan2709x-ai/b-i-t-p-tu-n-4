namespace baitaptuan4
{
    partial class Form1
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
            this.lvw_Contacts = new System.Windows.Forms.ListView();
            this.col_msnv = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_Ten = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_Luong = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btn_Them = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Dong = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lvw_Contacts
            // 
            this.lvw_Contacts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_msnv,
            this.col_Ten,
            this.col_Luong});
            this.lvw_Contacts.HideSelection = false;
            this.lvw_Contacts.Location = new System.Drawing.Point(12, 12);
            this.lvw_Contacts.Name = "lvw_Contacts";
            this.lvw_Contacts.Size = new System.Drawing.Size(444, 264);
            this.lvw_Contacts.TabIndex = 0;
            this.lvw_Contacts.UseCompatibleStateImageBehavior = false;
            this.lvw_Contacts.View = System.Windows.Forms.View.Details;
            // 
            // col_msnv
            // 
            this.col_msnv.Text = "MSNV";
            this.col_msnv.Width = 120;
            // 
            // col_Ten
            // 
            this.col_Ten.Text = "Tên NV";
            this.col_Ten.Width = 120;
            // 
            // col_Luong
            // 
            this.col_Luong.Text = "Lương CB";
            this.col_Luong.Width = 200;
            // 
            // btn_Them
            // 
            this.btn_Them.Location = new System.Drawing.Point(462, 12);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(75, 23);
            this.btn_Them.TabIndex = 1;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.Location = new System.Drawing.Point(462, 41);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(75, 23);
            this.btn_Xoa.TabIndex = 2;
            this.btn_Xoa.Text = "Xóa";
            this.btn_Xoa.UseVisualStyleBackColor = true;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.Location = new System.Drawing.Point(462, 70);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(75, 23);
            this.btn_Sua.TabIndex = 3;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_Dong
            // 
            this.btn_Dong.Location = new System.Drawing.Point(462, 99);
            this.btn_Dong.Name = "btn_Dong";
            this.btn_Dong.Size = new System.Drawing.Size(75, 23);
            this.btn_Dong.TabIndex = 4;
            this.btn_Dong.Text = "Đóng";
            this.btn_Dong.UseVisualStyleBackColor = true;
            this.btn_Dong.Click += new System.EventHandler(this.btn_Dong_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 286);
            this.Controls.Add(this.btn_Dong);
            this.Controls.Add(this.btn_Sua);
            this.Controls.Add(this.btn_Xoa);
            this.Controls.Add(this.btn_Them);
            this.Controls.Add(this.lvw_Contacts);
            this.Name = "Form1";
            this.Text = "List View";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lvw_Contacts;
        private System.Windows.Forms.ColumnHeader col_msnv;
        private System.Windows.Forms.ColumnHeader col_Ten;
        private System.Windows.Forms.ColumnHeader col_Luong;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Dong;
    }
}

