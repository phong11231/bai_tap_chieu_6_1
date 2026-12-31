using Bai_Tap.DAL;
using Bai_Tap.Models;

namespace Bai_Tap.BLL {
    // Lop xu ly nghiep vu Ky nang
    public class SkillBLL {
        private readonly SkillDAL skillDAL = new SkillDAL();

        public List<Skill> LayDanhSach() => skillDAL.LayDanhSach();
    }
}
