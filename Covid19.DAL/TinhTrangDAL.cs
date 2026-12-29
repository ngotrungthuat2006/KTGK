using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class TinhTrangDAL
    {
        public List<TinhTrang> LayTatCa()
        {
            using var context = new Covid19Context();
            return context.TinhTrangs
                          .AsNoTracking()
                          .OrderBy(t => t.MaTT)
                          .ToList();
        }
    }
}
