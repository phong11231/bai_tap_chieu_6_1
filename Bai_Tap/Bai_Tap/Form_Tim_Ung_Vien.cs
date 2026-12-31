using System.Text;
using Bai_Tap.BLL;
using Bai_Tap.Models;

namespace Bai_Tap {
    public partial class Form_Tim_Ung_Vien : Form {
        private readonly JobBLL jobBLL = new JobBLL();
        private readonly CandidateBLL candidateBLL = new CandidateBLL();

        public Form_Tim_Ung_Vien() {
            InitializeComponent();
        }

        private void Form_Tim_Ung_Vien_Load(object sender, EventArgs e) {        
            Combo_Box_Vi_Tri.DataSource = jobBLL.LayDanhSach();
            Combo_Box_Vi_Tri.DisplayMember = "JobTitle";
            Combo_Box_Vi_Tri.ValueMember = "JobId";
        }

        private void Combo_Box_Vi_Tri_SelectedIndexChanged(object sender, EventArgs e) {
            if (Combo_Box_Vi_Tri.SelectedItem is not Job job) return;
            try {
                Text_Box_Ky_Nang.Text = job.RequiredSkill?.SkillName ?? "";
                Text_Box_Kinh_Nghiem.Text = job.RequiredExperience.ToString();
                Text_Box_Muc_Luong.Text = job.RequiredMaxSalary.ToString();

                var list = candidateBLL.TimUngVienPhuHop(job).Select((c, i) => new {
                    STT = i + 1,
                    Cvno = c.Cvno,
                    FullName = c.FullName,
                    EmailAddress = c.EmailAddress,
                    WorkExperienceYear = c.WorkExperienceYear,
                    ExpectedSalary = c.ExpectedSalary
                }).ToList();
                Data_Grid_View.DataSource = list;
            } catch (Exception ex) {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Data_Binding_Complete(object sender, DataGridViewBindingCompleteEventArgs e) {
            var g = Data_Grid_View.Columns;
            if (g.Contains("STT")) g["STT"].HeaderText = "STT";
            if (g.Contains("Cvno")) g["Cvno"].HeaderText = "Mã CV";
            if (g.Contains("FullName")) g["FullName"].HeaderText = "Họ và Tên";
            if (g.Contains("EmailAddress")) g["EmailAddress"].HeaderText = "Email";
            if (g.Contains("WorkExperienceYear")) g["WorkExperienceYear"].HeaderText = "Số năm KN";
            if (g.Contains("ExpectedSalary")) g["ExpectedSalary"].HeaderText = "Lương mong muốn";
        }

        private void Btt_Export_Click(object sender, EventArgs e) {
            if (Data_Grid_View.Rows.Count == 0) {
                MessageBox.Show("Không có ứng viên để xuất", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var sfd = new SaveFileDialog {
                Filter = "CSV (*.csv)|*.csv",
                FileName = "UngVienPhuHop.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try {
                var cols = Data_Grid_View.Columns.Cast<DataGridViewColumn>()
                                                 .Where(c => c.Visible).ToList();
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", cols.Select(c => BocChuoi(c.HeaderText))));
                foreach (DataGridViewRow row in Data_Grid_View.Rows) {
                    if (row.IsNewRow) continue;
                    sb.AppendLine(string.Join(",",
                        cols.Select(c => BocChuoi(row.Cells[c.Index].Value?.ToString() ?? ""))));
                }
                System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất file thành công:\n" + sfd.FileName, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private static string BocChuoi(string s) {
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
