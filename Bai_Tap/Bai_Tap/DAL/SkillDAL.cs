using Bai_Tap.Models;

namespace Bai_Tap.DAL {
    // Lop truy xuat du lieu Ky nang
    public class SkillDAL {

        public List<Skill> LayDanhSach() {
            using var db = new CandidatesContext();
            return db.Skills.OrderBy(s => s.SkillNo).ToList();
        }
    }
}
