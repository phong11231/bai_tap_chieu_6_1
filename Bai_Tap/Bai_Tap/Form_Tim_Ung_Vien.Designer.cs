namespace Bai_Tap {
    partial class Form_Tim_Ung_Vien {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent() {
            Header = new Label();
            Label_Vi_Tri = new Label();
            Combo_Box_Vi_Tri = new ComboBox();
            Label_Ky_Nang = new Label();
            Text_Box_Ky_Nang = new TextBox();
            Label_Kinh_Nghiem = new Label();
            Text_Box_Kinh_Nghiem = new TextBox();
            Label_Muc_Luong = new Label();
            Text_Box_Muc_Luong = new TextBox();
            Label_Ung_Vien = new Label();
            Data_Grid_View = new DataGridView();
            Btt_Export = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            //
            // Header
            //
            Header.AutoSize = true;
            Header.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            Header.Location = new Point(20, 18);
            Header.Name = "Header";
            Header.Size = new Size(372, 30);
            Header.Text = "TÌM ỨNG VIÊN PHÙ HỢP VỚI CÔNG VIỆC";
            //
            // Label_Vi_Tri
            //
            Label_Vi_Tri.AutoSize = true;
            Label_Vi_Tri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Vi_Tri.Location = new Point(20, 66);
            Label_Vi_Tri.Name = "Label_Vi_Tri";
            Label_Vi_Tri.Size = new Size(117, 19);
            Label_Vi_Tri.Text = "Vị trí ứng tuyển:";
            //
            // Combo_Box_Vi_Tri
            //
            Combo_Box_Vi_Tri.DropDownStyle = ComboBoxStyle.DropDownList;
            Combo_Box_Vi_Tri.Font = new Font("Segoe UI", 10F);
            Combo_Box_Vi_Tri.Location = new Point(150, 63);
            Combo_Box_Vi_Tri.Name = "Combo_Box_Vi_Tri";
            Combo_Box_Vi_Tri.Size = new Size(420, 25);
            Combo_Box_Vi_Tri.TabIndex = 0;
            Combo_Box_Vi_Tri.SelectedIndexChanged += Combo_Box_Vi_Tri_SelectedIndexChanged;
            //
            // Label_Ky_Nang
            //
            Label_Ky_Nang.AutoSize = true;
            Label_Ky_Nang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Ky_Nang.Location = new Point(20, 110);
            Label_Ky_Nang.Name = "Label_Ky_Nang";
            Label_Ky_Nang.Size = new Size(133, 19);
            Label_Ky_Nang.Text = "Kỹ năng yêu cầu:";
            //
            // Text_Box_Ky_Nang
            //
            Text_Box_Ky_Nang.Font = new Font("Segoe UI", 10F);
            Text_Box_Ky_Nang.Location = new Point(200, 107);
            Text_Box_Ky_Nang.Name = "Text_Box_Ky_Nang";
            Text_Box_Ky_Nang.ReadOnly = true;
            Text_Box_Ky_Nang.Size = new Size(370, 25);
            Text_Box_Ky_Nang.TabIndex = 1;
            //
            // Label_Kinh_Nghiem
            //
            Label_Kinh_Nghiem.AutoSize = true;
            Label_Kinh_Nghiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Kinh_Nghiem.Location = new Point(20, 145);
            Label_Kinh_Nghiem.Name = "Label_Kinh_Nghiem";
            Label_Kinh_Nghiem.Size = new Size(170, 19);
            Label_Kinh_Nghiem.Text = "Số năm kinh nghiệm:";
            //
            // Text_Box_Kinh_Nghiem
            //
            Text_Box_Kinh_Nghiem.Font = new Font("Segoe UI", 10F);
            Text_Box_Kinh_Nghiem.Location = new Point(200, 142);
            Text_Box_Kinh_Nghiem.Name = "Text_Box_Kinh_Nghiem";
            Text_Box_Kinh_Nghiem.ReadOnly = true;
            Text_Box_Kinh_Nghiem.Size = new Size(150, 25);
            Text_Box_Kinh_Nghiem.TabIndex = 2;
            //
            // Label_Muc_Luong
            //
            Label_Muc_Luong.AutoSize = true;
            Label_Muc_Luong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Muc_Luong.Location = new Point(20, 180);
            Label_Muc_Luong.Name = "Label_Muc_Luong";
            Label_Muc_Luong.Size = new Size(146, 19);
            Label_Muc_Luong.Text = "Mức lương tối đa:";
            //
            // Text_Box_Muc_Luong
            //
            Text_Box_Muc_Luong.Font = new Font("Segoe UI", 10F);
            Text_Box_Muc_Luong.Location = new Point(200, 177);
            Text_Box_Muc_Luong.Name = "Text_Box_Muc_Luong";
            Text_Box_Muc_Luong.ReadOnly = true;
            Text_Box_Muc_Luong.Size = new Size(150, 25);
            Text_Box_Muc_Luong.TabIndex = 3;
            //
            // Label_Ung_Vien
            //
            Label_Ung_Vien.AutoSize = true;
            Label_Ung_Vien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_Ung_Vien.Location = new Point(20, 220);
            Label_Ung_Vien.Name = "Label_Ung_Vien";
            Label_Ung_Vien.Size = new Size(144, 19);
            Label_Ung_Vien.Text = "Ứng viên phù hợp:";
            //
            // Data_Grid_View
            //
            Data_Grid_View.AllowUserToAddRows = false;
            Data_Grid_View.AllowUserToDeleteRows = false;
            Data_Grid_View.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(20, 245);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.ReadOnly = true;
            Data_Grid_View.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Data_Grid_View.Size = new Size(850, 260);
            Data_Grid_View.TabIndex = 4;
            Data_Grid_View.DataBindingComplete += Data_Binding_Complete;
            //
            // Btt_Export
            //
            Btt_Export.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btt_Export.Location = new Point(740, 515);
            Btt_Export.Name = "Btt_Export";
            Btt_Export.Size = new Size(130, 40);
            Btt_Export.TabIndex = 5;
            Btt_Export.Text = "Export";
            Btt_Export.UseVisualStyleBackColor = true;
            Btt_Export.Click += Btt_Export_Click;
            //
            // Form_Tim_Ung_Vien
            //
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 570);
            Controls.Add(Btt_Export);
            Controls.Add(Data_Grid_View);
            Controls.Add(Label_Ung_Vien);
            Controls.Add(Text_Box_Muc_Luong);
            Controls.Add(Label_Muc_Luong);
            Controls.Add(Text_Box_Kinh_Nghiem);
            Controls.Add(Label_Kinh_Nghiem);
            Controls.Add(Text_Box_Ky_Nang);
            Controls.Add(Label_Ky_Nang);
            Controls.Add(Combo_Box_Vi_Tri);
            Controls.Add(Label_Vi_Tri);
            Controls.Add(Header);
            Name = "Form_Tim_Ung_Vien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tìm Ứng Viên Phù Hợp";
            Load += Form_Tim_Ung_Vien_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Header;
        private Label Label_Vi_Tri;
        private ComboBox Combo_Box_Vi_Tri;
        private Label Label_Ky_Nang;
        private TextBox Text_Box_Ky_Nang;
        private Label Label_Kinh_Nghiem;
        private TextBox Text_Box_Kinh_Nghiem;
        private Label Label_Muc_Luong;
        private TextBox Text_Box_Muc_Luong;
        private Label Label_Ung_Vien;
        private DataGridView Data_Grid_View;
        private Button Btt_Export;
    }
}
