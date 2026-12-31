using Bai_Tap.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai_Tap.DAL {
    // Lop truy xuat du lieu Cong viec (Job)
    public class JobDAL {

        public List<Job> LayDanhSach() {
            using var db = new CandidatesContext();
            return db.Jobs
                     .Include(j => j.RequiredSkill)   // keo theo ky nang yeu cau
                     .OrderBy(j => j.JobId)
                     .ToList();
        }

        public Job? LayTheoMa(int jobId) {
            using var db = new CandidatesContext();
            return db.Jobs
                     .Include(j => j.RequiredSkill)
                     .FirstOrDefault(j => j.JobId == jobId);
        }
    }
}
