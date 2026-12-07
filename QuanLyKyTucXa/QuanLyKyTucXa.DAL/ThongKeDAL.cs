using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyKyTucXa.DAL
{
    /// <summary>
    /// Truy vấn dữ liệu thống kê tổng hợp từ Phong, HopDong, HoaDon và LichSuThanhToan.
    /// </summary>
    public class ThongKeDAL
    {
        private readonly DatabaseHelper dbHelper = new DatabaseHelper();

        public ThongKeDAL()
        {
            try { new PhongDAL(); } catch { }
            try { new HoaDonDAL(); } catch { }
        }

        public DataTable GetPhongVaSoNguoiDangO(DateTime ngayThongKe)
        {
            const string query = @"
SELECT
    p.SoGiuongToiDa,
    p.SoGiuongTrong,
    ISNULL(lt.SoNguoiDangO, 0) AS SoNguoiDangO
FROM Phong p
LEFT JOIN (
    SELECT MaPhong, COUNT(DISTINCT MaSV) AS SoNguoiDangO
    FROM HopDong
    WHERE TrangThai = N'Đang hiệu lực'
      AND NgayKetThuc >= @Ngay
    GROUP BY MaPhong
) lt ON lt.MaPhong = p.MaPhong";

            return dbHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayThongKe.Date }
            });
        }

        public int CountSinhVienDangLuuTru(DateTime ngayThongKe)
        {
            const string query = @"
SELECT COUNT(DISTINCT MaSV)
FROM HopDong
WHERE TrangThai = N'Đang hiệu lực' AND NgayKetThuc >= @Ngay";

            object result = dbHelper.ExecuteScalar(query, new[]
            {
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayThongKe.Date }
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public DataTable GetDoanhThuTheoThang(int nam)
        {
            DateTime tuNgay = new DateTime(nam, 1, 1);
            DateTime denNgay = new DateTime(nam + 1, 1, 1);

            const string query = @"
SELECT
    MONTH(NgayThanhToan) AS Thang,
    COUNT(CASE WHEN SoTienThanhToan > 0 THEN 1 END) AS SoGiaoDich,
    ISNULL(SUM(SoTienThanhToan), 0) AS TongThu
FROM LichSuThanhToan
WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @DenNgay
GROUP BY MONTH(NgayThanhToan)
ORDER BY MONTH(NgayThanhToan)";

            return dbHelper.ExecuteQuery(query, new[]
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay }
            });
        }

        public List<int> GetDanhSachNamCoDuLieu()
        {
            const string query = @"
SELECT Nam FROM HoaDon
UNION
SELECT YEAR(NgayThanhToan) FROM LichSuThanhToan
ORDER BY Nam DESC";

            DataTable dt = dbHelper.ExecuteQuery(query);
            List<int> result = new List<int>();
            foreach (DataRow row in dt.Rows)
            {
                if (row[0] != DBNull.Value) result.Add(Convert.ToInt32(row[0]));
            }
            return result;
        }
    }
}
