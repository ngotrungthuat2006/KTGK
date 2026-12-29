using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class BenhNhanHienThiDTO
    {
        public string MaBN { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public string TinhTrang { get; set; } = string.Empty;
        public string F { get; set; } = string.Empty;
    }

    public class ThongKeBenhNhanDTO
    {
        public string MaBN { get; set; } = string.Empty;
        public string TenBN { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
    }

    public class KetQuaCapNhat
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = string.Empty;
        public bool LaLoiThieuThongTin { get; set; }
    }

    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL _benhNhanDAL = new BenhNhanDAL();

        public List<BenhNhan> LayTatCa()
        {
            return _benhNhanDAL.LayTatCa();
        }

        public BenhNhan? TimTheoMa(string maBN)
        {
            if (string.IsNullOrWhiteSpace(maBN))
                return null;
            return _benhNhanDAL.TimTheoMa(maBN.Trim());
        }

        public List<BenhNhanHienThiDTO> LayDanhSachHienThi()
        {
            var danhSach = _benhNhanDAL.LayTatCa();
            var map = danhSach.ToDictionary(b => b.MaBN, StringComparer.OrdinalIgnoreCase);

            return danhSach.Select(bn => new BenhNhanHienThiDTO
            {
                MaBN = bn.MaBN,
                TenBN = bn.TenBN,
                TinhTrang = bn.TinhTrang?.TenTT ?? string.Empty,
                F = TinhF(bn, map)
            }).ToList();
        }

        public string TinhF(BenhNhan bn, Dictionary<string, BenhNhan> map)
        {
            if (string.IsNullOrWhiteSpace(bn.BNTXG))
                return "F0";

            int level = 0;
            var current = bn;
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { current.MaBN };

            while (!string.IsNullOrWhiteSpace(current.BNTXG))
            {
                if (!map.TryGetValue(current.BNTXG.Trim(), out var nguon))
                {
                    return string.Empty;
                }

                if (!visited.Add(nguon.MaBN))
                {
                    return string.Empty;
                }

                level++;
                current = nguon;
            }

            return $"F{level}";
        }

        public KetQuaCapNhat CapNhatHoacThemMoi(string maBN, string tenBN, int maTT, string? ghiChu, string? bntxg)
        {
            string ma = maBN?.Trim() ?? string.Empty;
            string ten = tenBN?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten))
            {
                return new KetQuaCapNhat
                {
                    ThanhCong = false,
                    ThongBao = "Vui lòng nhập đầy đủ thông tin bệnh nhân!",
                    LaLoiThieuThongTin = true
                };
            }

            if (ma.Length != 6)
            {
                return new KetQuaCapNhat
                {
                    ThanhCong = false,
                    ThongBao = "Mã bệnh nhân phải có 6 kí tự!"
                };
            }

            string? nguonLay = string.IsNullOrWhiteSpace(bntxg) ? null : bntxg.Trim();
            if (string.Equals(nguonLay, ma, StringComparison.OrdinalIgnoreCase))
            {
                return new KetQuaCapNhat
                {
                    ThanhCong = false,
                    ThongBao = "Bệnh nhân không thể tự lây nhiễm từ chính mình!"
                };
            }

            var entity = new BenhNhan
            {
                MaBN = ma,
                TenBN = ten,
                MaTT = maTT,
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim(),
                BNTXG = nguonLay
            };

            if (_benhNhanDAL.TonTai(ma))
            {
                _benhNhanDAL.CapNhat(entity);
            }
            else
            {
                _benhNhanDAL.Them(entity);
            }

            return new KetQuaCapNhat
            {
                ThanhCong = true,
                ThongBao = "Cập nhật dữ liệu thành công!"
            };
        }

        public List<ThongKeBenhNhanDTO> LayDuLieuThongKeTheoTinhTrang(int maTT)
        {
            var danhSach = _benhNhanDAL.LayTheoTinhTrang(maTT);
            return danhSach.Select(b => new ThongKeBenhNhanDTO
            {
                MaBN = b.MaBN,
                TenBN = b.TenBN,
                GhiChu = b.GhiChu ?? string.Empty
            }).ToList();
        }
    }
}
