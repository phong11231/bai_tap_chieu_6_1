namespace Bai_Tap {
    partial class Form1 {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            Menu_Strip = new MenuStrip();
            Chuc_Nang = new ToolStripMenuItem();
            Tim_Ung_Vien_Phu_Hop = new ToolStripMenuItem();
            Header = new Label();
            Label_Ho_Ten = new Label();
            Label_Email = new Label();
            Label_Kinh_Nghiem = new Label();
            Label_Muc_Luong = new Label();
            Label_Ky_Nang = new Label();
            Text_Box_Ho_Ten = new TextBox();
            Text_Box_Email = new TextBox();
            Text_Box_Kinh_Nghiem = new TextBox();
            Text_Box_Muc_Luong = new TextBox();
            Check_List_Box_Ky_Nang = new CheckedListBox();
            Btt_Them = new Button();
            Btt_Cap_Nhat = new Button();
            Btt_Xoa = new Button();
            Btt_Lam_Moi = new Button();
            Data_Grid_View = new DataGridView();
            Menu_Strip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Menu_Strip
            // 
            Menu_Strip.ImageScalingSize = new Size(20, 20);
            Menu_Strip.Items.AddRange(new ToolStripItem[] { Chuc_Nang });
            Menu_Strip.Location = new Point(0, 0);
            Menu_Strip.Name = "Menu_Strip";
            Menu_Strip.Size = new Size(1120, 28);
            Menu_Strip.TabIndex = 0;
            // 
            // Chuc_Nang
            // 
            Chuc_Nang.DropDownItems.AddRange(new ToolStripItem[] { Tim_Ung_Vien_Phu_Hop });
            Chuc_Nang.Name = "Chuc_Nang";
            Chuc_Nang.Size = new Size(93, 24);
            Chuc_Nang.Text = "Chức năng";
            // 
            // Tim_Ung_Vien_Phu_Hop
            // 
            Tim_Ung_Vien_Phu_Hop.Name = "Tim_Ung_Vien_Phu_Hop";
            Tim_Ung_Vien_Phu_Hop.ShortcutKeys = Keys.Control | Keys.F;
            Tim_Ung_Vien_Phu_Hop.Size = new Size(286, 26);
            Tim_Ung_Vien_Phu_Hop.Text = "Tìm ứng viên phù hợp";
            Tim_Ung_Vien_Phu_Hop.Click += Tim_Ung_Vien_Phu_Hop_Click;
            // 
            // Header
            // 
            Header.AutoSize = true;
            Header.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            Header.Location = new Point(20, 36);
            Header.Name = "Header";
            Header.Size = new Size(518, 37);
            Header.TabIndex = 16;
            Header.Text = "QUẢN LÝ THÔNG TIN HỒ SƠ ỨNG VIÊN";
            // 
            // Label_Ho_Ten
            // 
            Label_Ho_Ten.AutoSize = true;
            Label_Ho_Ten.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Ho_Ten.Location = new Point(20, 90);
            Label_Ho_Ten.Name = "Label_Ho_Ten";
            Label_Ho_Ten.Size = new Size(144, 23);
            Label_Ho_Ten.TabIndex = 15;
            Label_Ho_Ten.Text = "Họ tên ứng viên:";
            // 
            // Label_Email
            // 
            Label_Email.AutoSize = true;
            Label_Email.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Email.Location = new Point(20, 150);
            Label_Email.Name = "Label_Email";
            Label_Email.Size = new Size(59, 23);
            Label_Email.TabIndex = 14;
            Label_Email.Text = "Email:";
            // 
            // Label_Kinh_Nghiem
            // 
            Label_Kinh_Nghiem.AutoSize = true;
            Label_Kinh_Nghiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Kinh_Nghiem.Location = new Point(20, 210);
            Label_Kinh_Nghiem.Name = "Label_Kinh_Nghiem";
            Label_Kinh_Nghiem.Size = new Size(181, 23);
            Label_Kinh_Nghiem.TabIndex = 13;
            Label_Kinh_Nghiem.Text = "Số năm kinh nghiệm:";
            // 
            // Label_Muc_Luong
            // 
            Label_Muc_Luong.AutoSize = true;
            Label_Muc_Luong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Muc_Luong.Location = new Point(240, 210);
            Label_Muc_Luong.Name = "Label_Muc_Luong";
            Label_Muc_Luong.Size = new Size(206, 23);
            Label_Muc_Luong.TabIndex = 12;
            Label_Muc_Luong.Text = "Mức lương mong muốn:";
            // 
            // Label_Ky_Nang
            // 
            Label_Ky_Nang.AutoSize = true;
            Label_Ky_Nang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Ky_Nang.Location = new Point(20, 270);
            Label_Ky_Nang.Name = "Label_Ky_Nang";
            Label_Ky_Nang.Size = new Size(80, 23);
            Label_Ky_Nang.TabIndex = 11;
            Label_Ky_Nang.Text = "Kỹ năng:";
            // 
            // Text_Box_Ho_Ten
            // 
            Text_Box_Ho_Ten.Font = new Font("Segoe UI", 10F);
            Text_Box_Ho_Ten.Location = new Point(20, 112);
            Text_Box_Ho_Ten.Name = "Text_Box_Ho_Ten";
            Text_Box_Ho_Ten.Size = new Size(400, 30);
            Text_Box_Ho_Ten.TabIndex = 1;
            // 
            // Text_Box_Email
            // 
            Text_Box_Email.Font = new Font("Segoe UI", 10F);
            Text_Box_Email.Location = new Point(20, 172);
            Text_Box_Email.Name = "Text_Box_Email";
            Text_Box_Email.Size = new Size(400, 30);
            Text_Box_Email.TabIndex = 2;
            // 
            // Text_Box_Kinh_Nghiem
            // 
            Text_Box_Kinh_Nghiem.Font = new Font("Segoe UI", 10F);
            Text_Box_Kinh_Nghiem.Location = new Point(20, 232);
            Text_Box_Kinh_Nghiem.Name = "Text_Box_Kinh_Nghiem";
            Text_Box_Kinh_Nghiem.Size = new Size(180, 30);
            Text_Box_Kinh_Nghiem.TabIndex = 3;
            // 
            // Text_Box_Muc_Luong
            // 
            Text_Box_Muc_Luong.Font = new Font("Segoe UI", 10F);
            Text_Box_Muc_Luong.Location = new Point(240, 232);
            Text_Box_Muc_Luong.Name = "Text_Box_Muc_Luong";
            Text_Box_Muc_Luong.Size = new Size(204, 30);
            Text_Box_Muc_Luong.TabIndex = 4;
            // 
            // Check_List_Box_Ky_Nang
            // 
            Check_List_Box_Ky_Nang.CheckOnClick = true;
            Check_List_Box_Ky_Nang.Font = new Font("Segoe UI", 10F);
            Check_List_Box_Ky_Nang.FormattingEnabled = true;
            Check_List_Box_Ky_Nang.Location = new Point(20, 292);
            Check_List_Box_Ky_Nang.Name = "Check_List_Box_Ky_Nang";
            Check_List_Box_Ky_Nang.Size = new Size(400, 179);
            Check_List_Box_Ky_Nang.TabIndex = 5;
            // 
            // Btt_Them
            // 
            Btt_Them.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btt_Them.Location = new Point(20, 490);
            Btt_Them.Name = "Btt_Them";
            Btt_Them.Size = new Size(92, 40);
            Btt_Them.TabIndex = 6;
            Btt_Them.Text = "Thêm";
            Btt_Them.UseVisualStyleBackColor = true;
            Btt_Them.Click += Btt_Them_Click;
            // 
            // Btt_Cap_Nhat
            // 
            Btt_Cap_Nhat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btt_Cap_Nhat.Location = new Point(122, 490);
            Btt_Cap_Nhat.Name = "Btt_Cap_Nhat";
            Btt_Cap_Nhat.Size = new Size(92, 40);
            Btt_Cap_Nhat.TabIndex = 7;
            Btt_Cap_Nhat.Text = "Cập nhật";
            Btt_Cap_Nhat.UseVisualStyleBackColor = true;
            Btt_Cap_Nhat.Click += Btt_Cap_Nhat_Click;
            // 
            // Btt_Xoa
            // 
            Btt_Xoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btt_Xoa.Location = new Point(224, 490);
            Btt_Xoa.Name = "Btt_Xoa";
            Btt_Xoa.Size = new Size(92, 40);
            Btt_Xoa.TabIndex = 8;
            Btt_Xoa.Text = "Xóa";
            Btt_Xoa.UseVisualStyleBackColor = true;
            Btt_Xoa.Click += Btt_Xoa_Click;
            // 
            // Btt_Lam_Moi
            // 
            Btt_Lam_Moi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btt_Lam_Moi.Location = new Point(326, 490);
            Btt_Lam_Moi.Name = "Btt_Lam_Moi";
            Btt_Lam_Moi.Size = new Size(94, 40);
            Btt_Lam_Moi.TabIndex = 9;
            Btt_Lam_Moi.Text = "Làm mới";
            Btt_Lam_Moi.UseVisualStyleBackColor = true;
            Btt_Lam_Moi.Click += Btt_Lam_Moi_Click;
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.AllowUserToAddRows = false;
            Data_Grid_View.AllowUserToDeleteRows = false;
            Data_Grid_View.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(450, 90);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.ReadOnly = true;
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Data_Grid_View.Size = new Size(650, 440);
            Data_Grid_View.TabIndex = 10;
            Data_Grid_View.CellClick += Cell_Click;
            Data_Grid_View.DataBindingComplete += Data_Binding_Complete;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 560);
            Controls.Add(Data_Grid_View);
            Controls.Add(Btt_Lam_Moi);
            Controls.Add(Btt_Xoa);
            Controls.Add(Btt_Cap_Nhat);
            Controls.Add(Btt_Them);
            Controls.Add(Check_List_Box_Ky_Nang);
            Controls.Add(Label_Ky_Nang);
            Controls.Add(Text_Box_Muc_Luong);
            Controls.Add(Label_Muc_Luong);
            Controls.Add(Text_Box_Kinh_Nghiem);
            Controls.Add(Label_Kinh_Nghiem);
            Controls.Add(Text_Box_Email);
            Controls.Add(Label_Email);
            Controls.Add(Text_Box_Ho_Ten);
            Controls.Add(Label_Ho_Ten);
            Controls.Add(Header);
            Controls.Add(Menu_Strip);
            MainMenuStrip = Menu_Strip;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Thông Tin Ứng Tuyển";
            Load += Form1_Load;
            Menu_Strip.ResumeLayout(false);
            Menu_Strip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip Menu_Strip;
        private ToolStripMenuItem Chuc_Nang;
        private ToolStripMenuItem Tim_Ung_Vien_Phu_Hop;
        private Label Header;
        private Label Label_Ho_Ten;
        private Label Label_Email;
        private Label Label_Kinh_Nghiem;
        private Label Label_Muc_Luong;
        private Label Label_Ky_Nang;
        private TextBox Text_Box_Ho_Ten;
        private TextBox Text_Box_Email;
        private TextBox Text_Box_Kinh_Nghiem;
        private TextBox Text_Box_Muc_Luong;
        private CheckedListBox Check_List_Box_Ky_Nang;
        private Button Btt_Them;
        private Button Btt_Cap_Nhat;
        private Button Btt_Xoa;
        private Button Btt_Lam_Moi;
        private DataGridView Data_Grid_View;
    }
}
