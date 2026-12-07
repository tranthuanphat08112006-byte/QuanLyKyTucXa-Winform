using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLyKyTucXa.DAL;
using QuanLyKyTucXa.DTO;

namespace QuanLyKyTucXa.BLL
{
    /// <summary>
    /// Nghiệp vụ tổng hợp số liệu thống kê phòng và doanh thu đã thu theo tháng.
    /// </summary>
    public class ThongKeBLL
    {
        private readonly ThongKeDAL thongKeDAL = new ThongKeDAL();

        private static void KiemTraQuyen()
        {
            if (!UserSession.IsLoggedIn)
                throw new UnauthorizedAccessException("Bạn cần đăng nhập để sử dụng module Quản lý thống kê!");
        }

        public List<int> GetDanhSachNam()
        {
            List<int> ds;
            try { ds = thongKeDAL.GetDanhSachNamCoDuLieu(); }
            catch { ds = new List<int>(); }

            if (!ds.Contains(DateTime.Today.Year))
                ds.Add(DateTime.Today.Year);

            return ds.Distinct().OrderByDescending(y => y).ToList();
        }

        public DashboardThongKeDTO GetDashboard(int nam)
        {
            KiemTraQuyen();

            List<DoanhThuThangDTO> theoThang = GetDoanhThuTheoThang(nam);
            return new DashboardThongKeDTO
            {
                Nam = nam,
                Phong = GetThongKePhong(),
                DoanhThuTheoThang = theoThang,
                TongDoanhThuNam = theoThang.Sum(x => x.TongThu),
                TongSoGiaoDich = theoThang.Sum(x => x.SoGiaoDich)
            };
        }

        private ThongKePhongTongQuanDTO GetThongKePhong()
        {
            DateTime homNay = DateTime.Today;
            DataTable dt = thongKeDAL.GetPhongVaSoNguoiDangO(homNay);
            ThongKePhongTongQuanDTO kq = new ThongKePhongTongQuanDTO();

            foreach (DataRow row in dt.Rows)
            {
                int sucChua = Math.Max(0, ToInt(row["SoGiuongToiDa"]));
                int giuongTrongModulePhong = ToInt(row["SoGiuongTrong"]);
                int soNguoiTheoPhong = Math.Max(0, sucChua - giuongTrongModulePhong);
                int soNguoiTheoHopDong = ToInt(row["SoNguoiDangO"]);
                int soNguoi = Math.Max(soNguoiTheoPhong, soNguoiTheoHopDong);

                kq.TongSoPhong++;
                kq.TongSoGiuong += sucChua;

                int dangDung = Math.Min(soNguoi, sucChua);
                kq.SoGiuongDangSuDung += dangDung;

                if (sucChua > 0 && soNguoi <= sucChua)
                {
                    if (soNguoi == 0) kq.SoPhongTrong++;
                    else if (soNguoi < sucChua) kq.SoPhongConCho++;
                    else kq.SoPhongDaDay++;
                }
            }

            kq.SoGiuongTrong = Math.Max(0, kq.TongSoGiuong - kq.SoGiuongDangSuDung);
            kq.TyLeLapDay = kq.TongSoGiuong > 0
                ? Math.Round(kq.SoGiuongDangSuDung * 100.0 / kq.TongSoGiuong, 1)
                : 0;

            int svTheoHopDong = thongKeDAL.CountSinhVienDangLuuTru(homNay);
            kq.SoSinhVienDangLuuTru = Math.Max(svTheoHopDong, kq.SoGiuongDangSuDung);

            return kq;
        }

        private List<DoanhThuThangDTO> GetDoanhThuTheoThang(int nam)
        {
            if (nam < 2000 || nam > 2100)
                throw new ArgumentException("Năm thống kê không hợp lệ!");

            Dictionary<int, DoanhThuThangDTO> map = new Dictionary<int, DoanhThuThangDTO>();
            for (int t = 1; t <= 12; t++)
            {
                map[t] = new DoanhThuThangDTO
                {
                    Thang = t,
                    TenThang = "Tháng " + t,
                    SoGiaoDich = 0,
                    TongThu = 0
                };
            }

            DataTable dt = thongKeDAL.GetDoanhThuTheoThang(nam);
            foreach (DataRow r in dt.Rows)
            {
                int t = ToInt(r["Thang"]);
                if (map.TryGetValue(t, out DoanhThuThangDTO item))
                {
                    item.SoGiaoDich = ToInt(r["SoGiaoDich"]);
                    item.TongThu = ToDecimal(r["TongThu"]);
                }
            }

            return map.Values.OrderBy(x => x.Thang).ToList();
        }

        private static int ToInt(object v)
        {
            return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
        }

        private static decimal ToDecimal(object v)
        {
            return v == null || v == DBNull.Value ? 0 : Convert.ToDecimal(v);
        }
    }
}
