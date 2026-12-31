using Bai_Tap.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai_Tap.DAL {
    // Lop truy xuat du lieu Ung vien (CRUD thuan, khong validate)
    public class CandidateDAL {

        public List<Candidate> LayDanhSach() {
            using var db = new CandidatesContext();
            return db.Candidates
                     .Include(c => c.SkillNos)     // keo theo ky nang (quan he nhieu-nhieu)
                     .OrderBy(c => c.Cvno)
                     .ToList();
        }

        public Candidate? LayTheoMa(int cvno) {
            using var db = new CandidatesContext();
            return db.Candidates
                     .Include(c => c.SkillNos)
                     .FirstOrDefault(c => c.Cvno == cvno);
        }

        // Kiem tra trung email (bo qua chinh ung vien dang sua)
        public bool KiemTraTrungEmail(string email, int? maLoaiTru = null) {
            using var db = new CandidatesContext();
            return db.Candidates.Any(c => c.EmailAddress == email
                                       && (maLoaiTru == null || c.Cvno != maLoaiTru));
        }

        public void ThemMoi(Candidate c, List<int> skillNos) {
            using var db = new CandidatesContext();
            // gan cac ky nang duoc chon
            c.SkillNos = db.Skills.Where(s => skillNos.Contains(s.SkillNo)).ToList();
            db.Candidates.Add(c);
            db.SaveChanges();
        }

        public void CapNhat(Candidate c, List<int> skillNos) {
            using var db = new CandidatesContext();
            var existing = db.Candidates
                             .Include(x => x.SkillNos)
                             .FirstOrDefault(x => x.Cvno == c.Cvno);
            if (existing == null) throw new Exception("Không tìm thấy ứng viên để cập nhật");

            existing.FullName = c.FullName;
            existing.EmailAddress = c.EmailAddress;
            existing.WorkExperienceYear = c.WorkExperienceYear;
            existing.ExpectedSalary = c.ExpectedSalary;

            // cap nhat lai danh sach ky nang: bo het cu -> gan lai moi
            existing.SkillNos.Clear();
            var skills = db.Skills.Where(s => skillNos.Contains(s.SkillNo)).ToList();
            foreach (var s in skills) existing.SkillNos.Add(s);

            db.SaveChanges();
        }

        public void Xoa(int cvno) {
            using var db = new CandidatesContext();
            var c = db.Candidates.FirstOrDefault(x => x.Cvno == cvno);
            if (c == null) return;
            db.Candidates.Remove(c);   // CandidateSkill tu xoa theo (ON DELETE CASCADE)
            db.SaveChanges();
        }

        // Tim ung vien thoa: CO ky nang yeu cau + kinh nghiem >= yeu cau + luong mong muon <= muc toi da
        public List<Candidate> TimUngVienPhuHop(int requiredSkillId, int requiredExp, decimal requiredMaxSalary) {
            using var db = new CandidatesContext();
            return db.Candidates
                     .Include(c => c.SkillNos)
                     .Where(c => c.SkillNos.Any(s => s.SkillNo == requiredSkillId)
                              && c.WorkExperienceYear != null && c.WorkExperienceYear >= requiredExp
                              && c.ExpectedSalary != null && c.ExpectedSalary <= requiredMaxSalary)
                     .OrderBy(c => c.Cvno)
                     .ToList();
        }
    }
}
