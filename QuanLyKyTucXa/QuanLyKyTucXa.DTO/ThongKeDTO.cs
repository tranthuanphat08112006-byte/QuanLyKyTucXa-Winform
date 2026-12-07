using System.Collections.Generic;

namespace QuanLyKyTucXa.DTO
{
    public class ThongKePhongTongQuanDTO
    {
        public int TongSoPhong { get; set; }
        public int TongSoGiuong { get; set; }
        public int SoGiuongDangSuDung { get; set; }
        public int SoGiuongTrong { get; set; }
        public int SoPhongTrong { get; set; }
        public int SoPhongConCho { get; set; }
        public int SoPhongDaDay { get; set; }
        public int SoSinhVienDangLuuTru { get; set; }
        public double TyLeLapDay { get; set; }
    }

    public class DoanhThuThangDTO
    {
        public int Thang { get; set; }
        public string TenThang { get; set; }
        public int SoGiaoDich { get; set; }
        public decimal TongThu { get; set; }
    }

    public class DashboardThongKeDTO
    {
        public int Nam { get; set; }
        public ThongKePhongTongQuanDTO Phong { get; set; }
        public List<DoanhThuThangDTO> DoanhThuTheoThang { get; set; } = new List<DoanhThuThangDTO>();
        public decimal TongDoanhThuNam { get; set; }
        public int TongSoGiaoDich { get; set; }
    }
}
