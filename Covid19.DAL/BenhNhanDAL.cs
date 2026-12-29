using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        public List<BenhNhan> LayTatCa()
        {
            using var context = new Covid19Context();
            return context.BenhNhans
                          .AsNoTracking()
                          .Include(b => b.TinhTrang)
                          .ToList();
        }

        public BenhNhan? TimTheoMa(string maBN)
        {
            using var context = new Covid19Context();
            return context.BenhNhans
                          .AsNoTracking()
                          .Include(b => b.TinhTrang)
                          .FirstOrDefault(b => b.MaBN == maBN);
        }

        public bool TonTai(string maBN)
        {
            using var context = new Covid19Context();
            return context.BenhNhans.Any(b => b.MaBN == maBN);
        }

        public void Them(BenhNhan bn)
        {
            using var context = new Covid19Context();
            context.BenhNhans.Add(bn);
            context.SaveChanges();
        }

        public void CapNhat(BenhNhan bn)
        {
            using var context = new Covid19Context();
            var existing = context.BenhNhans.Find(bn.MaBN);
            if (existing != null)
            {
                existing.TenBN = bn.TenBN;
                existing.MaTT = bn.MaTT;
                existing.GhiChu = bn.GhiChu;
                existing.BNTXG = bn.BNTXG;
                context.SaveChanges();
            }
        }

        public List<BenhNhan> LayTheoTinhTrang(int maTT)
        {
            using var context = new Covid19Context();
            return context.BenhNhans
                          .AsNoTracking()
                          .Include(b => b.TinhTrang)
                          .Where(b => b.MaTT == maTT)
                          .ToList();
        }
    }
}
