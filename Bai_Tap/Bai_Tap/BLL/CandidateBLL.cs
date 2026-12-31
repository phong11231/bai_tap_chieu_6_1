using Bai_Tap.DAL;
using Bai_Tap.Models;

namespace Bai_Tap.BLL {
    // Lop xu ly nghiep vu Ung vien (validate roi goi DAL)
    public class CandidateBLL {
        private readonly CandidateDAL candidateDAL = new CandidateDAL();

        public List<Candidate> LayDanhSach() => candidateDAL.LayDanhSach();
        public Candidate? LayTheoMa(int cvno) => candidateDAL.LayTheoMa(cvno);

        // Kiem tra & chuyen doi du lieu nhap. Loi -> throw Exception
        private void ValidateDuLieu(string hoTen, string email, string kinhNghiemText,
                                    string mucLuongText, List<int> skills,
                                    out int? kinhNghiem, out decimal? mucLuong) {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Vui lòng nhập họ tên ứng viên");
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Vui lòng nhập email");
            if (!email.Contains("@") || !email.Contains("."))
                throw new Exception("Email không hợp lệ");
            if (skills == null || skills.Count == 0)
                throw new Exception("Vui lòng chọn ít nhất 1 kỹ năng");

            // Kinh nghiem: de trong -> null; co nhap -> phai la so nguyen >= 0
            kinhNghiem = null;
            if (!string.IsNullOrWhiteSpace(kinhNghiemText)) {
                if (!int.TryParse(kinhNghiemText.Trim(), out int kn) || kn < 0)
                    throw new Exception("Số năm kinh nghiệm phải là số nguyên không âm");
                kinhNghiem = kn;
            }

            // Muc luong: de trong -> null; co nhap -> phai la so >= 0
            mucLuong = null;
            if (!string.IsNullOrWhiteSpace(mucLuongText)) {
                if (!decimal.TryParse(mucLuongText.Trim(), out decimal ml) || ml < 0)
                    throw new Exception("Mức lương mong muốn phải là số không âm");
                mucLuong = ml;
            }
        }

        public void ThemMoi(string hoTen, string email, string kinhNghiemText,
                            string mucLuongText, List<int> skills) {
            ValidateDuLieu(hoTen, email, kinhNghiemText, mucLuongText, skills,
                           out int? kn, out decimal? ml);
            if (candidateDAL.KiemTraTrungEmail(email.Trim()))
                throw new Exception("Email đã tồn tại!");

            var c = new Candidate {
                FullName = hoTen.Trim(),
                EmailAddress = email.Trim(),
                WorkExperienceYear = kn,
                ExpectedSalary = ml
            };
            candidateDAL.ThemMoi(c, skills);
        }

        public void CapNhat(int cvno, string hoTen, string email, string kinhNghiemText,
                            string mucLuongText, List<int> skills) {
            ValidateDuLieu(hoTen, email, kinhNghiemText, mucLuongText, skills,
                           out int? kn, out decimal? ml);
            if (candidateDAL.KiemTraTrungEmail(email.Trim(), cvno))
                throw new Exception("Email đã tồn tại ở ứng viên khác!");

            var c = new Candidate {
                Cvno = cvno,
                FullName = hoTen.Trim(),
                EmailAddress = email.Trim(),
                WorkExperienceYear = kn,
                ExpectedSalary = ml
            };
            candidateDAL.CapNhat(c, skills);
        }

        public void Xoa(int cvno) => candidateDAL.Xoa(cvno);

        // Tim ung vien phu hop voi 1 cong viec
        public List<Candidate> TimUngVienPhuHop(Job job) {
            if (job == null) throw new Exception("Vui lòng chọn vị trí ứng tuyển");
            return candidateDAL.TimUngVienPhuHop(job.RequiredSkillId,
                                                 job.RequiredExperience,
                                                 job.RequiredMaxSalary);
        }
    }
}
