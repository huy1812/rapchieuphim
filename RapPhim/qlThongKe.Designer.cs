namespace RapPhim
{
    partial class qlThongKe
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.thongKeTQ2 = new RapPhim.ThongKeTQ();
            this.tkKhachHang2 = new RapPhim.tkKhachHang();
            this.tkPhim2 = new RapPhim.tkPhim();
            this.tkSanPham2 = new RapPhim.tkSanPham();
            this.panel5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(30, 18);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 35);
            this.button1.TabIndex = 8;
            this.button1.Text = "Tổng quát";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(187, 18);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(160, 35);
            this.button2.TabIndex = 9;
            this.button2.Text = "Khách hàng";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(357, 18);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(160, 35);
            this.button3.TabIndex = 10;
            this.button3.Text = "Phim";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(528, 18);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(160, 35);
            this.button4.TabIndex = 11;
            this.button4.Text = "Sản Phẩm";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.button1);
            this.panel5.Controls.Add(this.button4);
            this.panel5.Controls.Add(this.button2);
            this.panel5.Controls.Add(this.button3);
            this.panel5.Location = new System.Drawing.Point(71, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(843, 74);
            this.panel5.TabIndex = 12;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.thongKeTQ2);
            this.panel1.Controls.Add(this.tkKhachHang2);
            this.panel1.Controls.Add(this.tkPhim2);
            this.panel1.Controls.Add(this.tkSanPham2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(978, 643);
            this.panel1.TabIndex = 13;
            // 
            // thongKeTQ2
            // 
            this.thongKeTQ2.BackColor = System.Drawing.Color.SeaShell;
            this.thongKeTQ2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thongKeTQ2.Location = new System.Drawing.Point(0, 0);
            this.thongKeTQ2.Name = "thongKeTQ2";
            this.thongKeTQ2.Size = new System.Drawing.Size(978, 643);
            this.thongKeTQ2.TabIndex = 3;
            this.thongKeTQ2.Load += new System.EventHandler(this.thongKeTQ2_Load);
            // 
            // tkKhachHang2
            // 
            this.tkKhachHang2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tkKhachHang2.ImeMode = System.Windows.Forms.ImeMode.On;
            this.tkKhachHang2.Location = new System.Drawing.Point(0, 0);
            this.tkKhachHang2.Name = "tkKhachHang2";
            this.tkKhachHang2.Size = new System.Drawing.Size(978, 643);
            this.tkKhachHang2.TabIndex = 2;
            this.tkKhachHang2.Load += new System.EventHandler(this.tkKhachHang2_Load);
            // 
            // tkPhim2
            // 
            this.tkPhim2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tkPhim2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tkPhim2.Location = new System.Drawing.Point(0, 0);
            this.tkPhim2.Name = "tkPhim2";
            this.tkPhim2.Size = new System.Drawing.Size(978, 643);
            this.tkPhim2.TabIndex = 1;
            this.tkPhim2.Load += new System.EventHandler(this.tkPhim2_Load);
            // 
            // tkSanPham2
            // 
            this.tkSanPham2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tkSanPham2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tkSanPham2.Location = new System.Drawing.Point(0, 0);
            this.tkSanPham2.Name = "tkSanPham2";
            this.tkSanPham2.Size = new System.Drawing.Size(978, 643);
            this.tkSanPham2.TabIndex = 0;
            this.tkSanPham2.Load += new System.EventHandler(this.tkSanPham2_Load);
            // 
            // qlThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel5);
            this.Name = "qlThongKe";
            this.Size = new System.Drawing.Size(978, 723);
            this.panel5.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel1;
        private tkPhim tkPhim2;
        private tkSanPham tkSanPham2;
        private ThongKeTQ thongKeTQ2;
        private tkKhachHang tkKhachHang2;
    }
}
