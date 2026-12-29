using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class TinhTrangBLL
    {
        private readonly TinhTrangDAL _tinhTrangDAL = new TinhTrangDAL();

        public List<TinhTrang> LayTatCa()
        {
            return _tinhTrangDAL.LayTatCa();
        }
    }
}
