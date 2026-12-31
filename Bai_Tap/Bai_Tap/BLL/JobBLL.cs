using Bai_Tap.DAL;
using Bai_Tap.Models;

namespace Bai_Tap.BLL {
    // Lop xu ly nghiep vu Cong viec
    public class JobBLL {
        private readonly JobDAL jobDAL = new JobDAL();

        public List<Job> LayDanhSach() => jobDAL.LayDanhSach();
        public Job? LayTheoMa(int jobId) => jobDAL.LayTheoMa(jobId);
    }
}
