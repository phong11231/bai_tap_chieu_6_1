using Bai_Tap.BLL;
using Bai_Tap.Models;

namespace Bai_Tap {
    public partial class Form1 : Form {
        private readonly CandidateBLL candidateBLL = new CandidateBLL();
        private readonly SkillBLL skillBLL = new SkillBLL();
        private int? maDangChon = null;   

        public Form1() {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) {
            Nap_Ky_Nang();
            Hien_View();
        }

    
        private void Nap_Ky_Nang() {
            Check_List_Box_Ky_Nang.DataSource = skillBLL.LayDanhSach();
            Check_List_Box_Ky_Nang.DisplayMember = "SkillName";
            Check_List_Box_Ky_Nang.ValueMember = "SkillNo";
        }


        private void Hien_View() {
            var list = candidateBLL.LayDanhSach().Select((c, i) => new {
                STT = i + 1,
                Cvno = c.Cvno,
                FullName = c.FullName,
                EmailAddress = c.EmailAddress,
                WorkExperienceYear = c.WorkExperienceYear,
                ExpectedSalary = c.ExpectedSalary,
                Ky_Nang = string.Join(", ", c.SkillNos.Select(s => s.SkillName))
            }).ToList();
            Data_Grid_View.DataSource = list;
        }

        private void Data_Binding_Complete(object sender, DataGridViewBindingCompleteEventArgs e) {
            var g = Data_Grid_View.Columns;
            if (g.Contains("STT")) g["STT"].HeaderText = "STT";
            if (g.Contains("Cvno")) g["Cvno"].HeaderText = "Mã CV";
            if (g.Contains("FullName")) g["FullName"].HeaderText = "Họ và Tên";
            if (g.Contains("EmailAddress")) g["EmailAddress"].HeaderText = "Email";
            if (g.Contains("WorkExperienceYear")) g["WorkExperienceYear"].HeaderText = "Số năm KN";
            if (g.Contains("ExpectedSalary")) g["ExpectedSalary"].HeaderText = "Lương mong muốn";
            if (g.Contains("Ky_Nang")) g["Ky_Nang"].HeaderText = "Kỹ năng";
        }

       
        private void Cell_Click(object sender, DataGridViewCellEventArgs e) {
            if (Data_Grid_View.CurrentRow == null) return;
            int cvno = Convert.ToInt32(Data_Grid_View.CurrentRow.Cells["Cvno"].Value);
            var c = candidateBLL.LayTheoMa(cvno);
            if (c == null) return;

            maDangChon = c.Cvno;
            Text_Box_Ho_Ten.Text = c.FullName;
            Text_Box_Email.Text = c.EmailAddress;
            Text_Box_Kinh_Nghiem.Text = c.WorkExperienceYear?.ToString() ?? "";
            Text_Box_Muc_Luong.Text = c.ExpectedSalary?.ToString() ?? "";

          
            var maKyNangCuaUV = c.SkillNos.Select(s => s.SkillNo).ToHashSet();
            for (int i = 0; i < Check_List_Box_Ky_Nang.Items.Count; i++) {
                var sk = (Skill)Check_List_Box_Ky_Nang.Items[i];
                Check_List_Box_Ky_Nang.SetItemChecked(i, maKyNangCuaUV.Contains(sk.SkillNo));
            }
        }

      
        private List<int> Lay_Ky_Nang_Da_Chon() {
            var ds = new List<int>();
            foreach (var item in Check_List_Box_Ky_Nang.CheckedItems)
                ds.Add(((Skill)item).SkillNo);
            return ds;
        }

        private void Reset() {
            maDangChon = null;
            Text_Box_Ho_Ten.Text = "";
            Text_Box_Email.Text = "";
            Text_Box_Kinh_Nghiem.Text = "";
            Text_Box_Muc_Luong.Text = "";
            for (int i = 0; i < Check_List_Box_Ky_Nang.Items.Count; i++)
                Check_List_Box_Ky_Nang.SetItemChecked(i, false);
            Data_Grid_View.ClearSelection();
        }

        private void Btt_Them_Click(object sender, EventArgs e) {
            try {
                candidateBLL.ThemMoi(Text_Box_Ho_Ten.Text, Text_Box_Email.Text,
                    Text_Box_Kinh_Nghiem.Text, Text_Box_Muc_Luong.Text, Lay_Ky_Nang_Da_Chon());
                MessageBox.Show("Thêm thành công", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_View();
                Reset();
            } catch (Exception ex) {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Btt_Cap_Nhat_Click(object sender, EventArgs e) {
            if (maDangChon == null) {
                MessageBox.Show("Vui lòng chọn ứng viên cần cập nhật", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try {
                candidateBLL.CapNhat(maDangChon.Value, Text_Box_Ho_Ten.Text, Text_Box_Email.Text,
                    Text_Box_Kinh_Nghiem.Text, Text_Box_Muc_Luong.Text, Lay_Ky_Nang_Da_Chon());
                MessageBox.Show("Cập nhật thành công", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_View();
                Reset();
            } catch (Exception ex) {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Btt_Xoa_Click(object sender, EventArgs e) {
            if (maDangChon == null) {
                MessageBox.Show("Vui lòng chọn ứng viên cần xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa ứng viên này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            try {
                candidateBLL.Xoa(maDangChon.Value);
                MessageBox.Show("Xóa thành công", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_View();
                Reset();
            } catch (Exception ex) {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Btt_Lam_Moi_Click(object sender, EventArgs e) {
            Reset();
        }

        private void Tim_Ung_Vien_Phu_Hop_Click(object sender, EventArgs e) {
            (new Form_Tim_Ung_Vien()).ShowDialog();
        }
    }
}
