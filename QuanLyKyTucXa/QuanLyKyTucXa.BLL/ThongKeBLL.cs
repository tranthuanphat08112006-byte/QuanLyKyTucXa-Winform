using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLyKyTucXa.DAL;
using QuanLyKyTucXa.DTO;

namespace QuanLyKyTucXa.BLL
{
    /// <summary>
    /// Nghiệp vụ module Quản lý thống kê.
    /// Tổng hợp dữ liệu thật từ 4 module: Sinh viên, Phòng, Lưu trú (Hợp đồng), Dịch vụ &amp; Tài chính.
    /// </summary>
    public class ThongKeBLL
    {
        public const string TT_TRONG = "Trống";
        public const string TT_CON_CHO = "Còn chỗ";
        public const string TT_DA_DAY = "Đã đầy";
        public const string TT_BAT_THUONG = "Bất thường";

        private readonly ThongKeDAL thongKeDAL = new ThongKeDAL();

        private static void KiemTraQuyen()
        {
            // Hệ thống phân quyền hiện tại: Admin + NhanVien đều được dùng module nghiệp vụ,
            // chỉ module Tài khoản giới hạn Admin. Thống kê yêu cầu đã đăng nhập.
            if (!UserSession.IsLoggedIn)
                throw new UnauthorizedAccessException("Bạn cần đăng nhập để sử dụng module Quản lý thống kê!");
        }

        // =====================================================================
        // 1. THỐNG KÊ TÌNH TRẠNG PHÒNG
        // =====================================================================

        public ThongKePhongTongQuanDTO GetThongKePhong()
        {
            return GetThongKePhong(DateTime.Today);
        }

        public ThongKePhongTongQuanDTO GetThongKePhong(DateTime ngayThongKe)
        {
            KiemTraQuyen();
            DataTable dt = thongKeDAL.GetPhongVaSoNguoiDangO(ngayThongKe);
            ThongKePhongTongQuanDTO kq = new ThongKePhongTongQuanDTO();
            int soPhongLechBoDem = 0;

            foreach (DataRow row in dt.Rows)
            {
                int sucChua = ToInt(row["SoGiuongToiDa"]);
                int giuongTrongModulePhong = ToInt(row["SoGiuongTrong"]);
                int soNguoiTheoPhong = Math.Max(0, sucChua - giuongTrongModulePhong);
                int soNguoiTheoHopDong = ToInt(row["SoNguoiDangO"]);

                // Kết hợp dữ liệu từ cả module Quản lý Phòng (SoGiuongToiDa - SoGiuongTrong)
                // và module Quản lý Lưu trú (HopDong đang hiệu lực):
                // Nếu phòng đã được khai báo số người đang ở trực tiếp tại module Phòng hoặc qua Hợp đồng,
                // lấy giá trị thực tế lớn hơn để đồng bộ số liệu giữa hai module.
                int soNguoi = Math.Max(soNguoiTheoPhong, soNguoiTheoHopDong);

                ThongKePhongChiTietDTO ct = new ThongKePhongChiTietDTO
                {
                    MaPhong = Convert.ToString(row["MaPhong"]),
                    TenPhong = Convert.ToString(row["TenPhong"]),
                    TenKhu = Convert.ToString(row["TenKhu"]),
                    LoaiPhong = Convert.ToString(row["LoaiPhong"]),
                    TinhTrangVanHanh = Convert.ToString(row["TrangThaiPhong"]),
                    SucChua = sucChua,
                    SoNguoiDangO = soNguoi,
                    SoNguoiTheoModulePhong = soNguoiTheoPhong
                };

                List<string> ghiChu = new List<string>();
                if (sucChua <= 0)
                {
                    ct.TrangThai = TT_BAT_THUONG;
                    ct.SoGiuongTrong = 0;
                    ghiChu.Add($"Sức chứa không hợp lệ ({sucChua})");
                }
                else if (soNguoi > sucChua)
                {
                    ct.TrangThai = TT_BAT_THUONG;
                    ct.SoGiuongTrong = 0;
                    ghiChu.Add($"Số người đang ở ({soNguoi}) vượt sức chứa ({sucChua})");
                }
                else
                {
                    ct.SoGiuongTrong = sucChua - soNguoi;
                    ct.TrangThai = soNguoi == 0 ? TT_TRONG : (soNguoi < sucChua ? TT_CON_CHO : TT_DA_DAY);
                }

                if (sucChua > 0 && soNguoiTheoPhong != soNguoiTheoHopDong)
                {
                    soPhongLechBoDem++;
                    ghiChu.Add($"Phòng: {soNguoiTheoPhong} SV | Hợp đồng: {soNguoiTheoHopDong} SV");
                }

                ct.GhiChuBatThuong = string.Join("; ", ghiChu);
                ct.TyLeLapDay = sucChua > 0 ? Math.Round(Math.Min(soNguoi, sucChua) * 100.0 / sucChua, 1) : 0;
                kq.ChiTiet.Add(ct);
            }

            kq.TongSoPhong = kq.ChiTiet.Count;
            kq.TongSoGiuong = kq.ChiTiet.Sum(p => Math.Max(0, p.SucChua));
            kq.SoGiuongDangSuDung = kq.ChiTiet.Sum(p => Math.Min(p.SoNguoiDangO, Math.Max(0, p.SucChua)));
            kq.SoGiuongTrong = kq.TongSoGiuong - kq.SoGiuongDangSuDung;
            kq.SoPhongTrong = kq.ChiTiet.Count(p => p.TrangThai == TT_TRONG);
            kq.SoPhongConCho = kq.ChiTiet.Count(p => p.TrangThai == TT_CON_CHO);
            kq.SoPhongDaDay = kq.ChiTiet.Count(p => p.TrangThai == TT_DA_DAY);
            kq.SoPhongBatThuong = kq.ChiTiet.Count(p => p.TrangThai == TT_BAT_THUONG);
            kq.TyLeLapDay = kq.TongSoGiuong > 0 ? Math.Round(kq.SoGiuongDangSuDung * 100.0 / kq.TongSoGiuong, 1) : 0;
            int svTheoHopDong = thongKeDAL.CountSinhVienDangLuuTru(ngayThongKe);
            kq.SoSinhVienDangLuuTru = Math.Max(svTheoHopDong, kq.SoGiuongDangSuDung);

            // ---- Cảnh báo dữ liệu bất thường ----
            if (kq.SoPhongBatThuong > 0)
            {
                int vuot = kq.ChiTiet.Where(p => p.SucChua > 0 && p.SoNguoiDangO > p.SucChua).Sum(p => p.SoNguoiDangO - p.SucChua);
                kq.CanhBao.Add($"Có {kq.SoPhongBatThuong} phòng dữ liệu bất thường (sức chứa không hợp lệ hoặc vượt sức chứa" +
                               (vuot > 0 ? $", tổng {vuot} sinh viên vượt sức chứa không được tính vào giường đang dùng" : "") + ").");
            }
            if (soPhongLechBoDem > 0)
                kq.CanhBao.Add($"Lưu ý: Có {soPhongLechBoDem} phòng đã khai báo số người ở trực tiếp tại module Phòng nhưng chưa lập đủ Hợp đồng lưu trú tương ứng.");

            DataTable dtTrung = thongKeDAL.GetSinhVienTrungHopDongHieuLuc(ngayThongKe);
            if (dtTrung.Rows.Count > 0)
            {
                List<string> ds = dtTrung.AsEnumerable().Take(5)
                    .Select(r => $"{r["MaSV"]} ({r["DanhSachPhong"]})").ToList();
                kq.CanhBao.Add($"Có {dtTrung.Rows.Count} sinh viên đồng thời có nhiều hợp đồng đang hiệu lực: {string.Join(", ", ds)}" +
                               (dtTrung.Rows.Count > 5 ? "..." : "") + ". Tổng số sinh viên lưu trú chỉ đếm 1 lần/sinh viên.");
            }

            int hdQuaHan = thongKeDAL.CountHopDongQuaHanChuaCapNhat(ngayThongKe);
            if (hdQuaHan > 0)
                kq.CanhBao.Add($"Có {hdQuaHan} hợp đồng đã quá ngày kết thúc nhưng vẫn ở trạng thái 'Đang hiệu lực' (không được tính là đang lưu trú). Hãy chạy cập nhật hợp đồng hết hạn trong module Hợp đồng.");

            return kq;
        }

        // =====================================================================
        // 2. BÁO CÁO DOANH THU THEO THÁNG / QUÝ
        // =====================================================================

        public List<int> GetDanhSachNam()
        {
            List<int> ds;
            try { ds = thongKeDAL.GetDanhSachNamCoDuLieu(); }
            catch { ds = new List<int>(); }
            if (!ds.Contains(DateTime.Today.Year)) ds.Add(DateTime.Today.Year);
            return ds.Distinct().OrderByDescending(y => y).ToList();
        }

        /// <summary>
        /// Báo cáo doanh thu thực nhận trong năm, giới hạn từ tháng đến tháng.
        /// - Nguồn: LichSuThanhToan (mỗi dòng = 1 giao dịch thu tiền thành công).
        /// - Kỳ ghi nhận: theo NgayThanhToan.
        /// - Phân loại nguồn thu: phân bổ số tiền của từng phiếu thu theo tỷ trọng
        ///   TienPhong / TienDien / TienNuoc / TienDichVuKhac của hóa đơn gốc.
        /// </summary>
        public BaoCaoDoanhThuDTO GetBaoCaoDoanhThu(int nam, int tuThang = 1, int denThang = 12)
        {
            KiemTraQuyen();
            if (nam < 2000 || nam > 2100)
                throw new ArgumentException("Năm thống kê không hợp lệ!");
            if (tuThang < 1 || tuThang > 12 || denThang < 1 || denThang > 12)
                throw new ArgumentException("Tháng thống kê phải nằm trong khoảng 1 - 12!");
            if (tuThang > denThang)
                throw new ArgumentException("Tháng bắt đầu không được lớn hơn tháng kết thúc!");

            DateTime tuNgay = new DateTime(nam, tuThang, 1);
            DateTime denNgay = new DateTime(nam, denThang, 1).AddMonths(1);

            DataTable dtThu = thongKeDAL.GetPhieuThuTrongKhoang(tuNgay, denNgay);
            DataTable dtPhatSinh = thongKeDAL.GetPhatSinhVaConNoTheoThang(nam);

            // Khởi tạo 12 tháng
            Dictionary<int, DoanhThuKyDTO> thang = new Dictionary<int, DoanhThuKyDTO>();
            for (int t = tuThang; t <= denThang; t++)
            {
                thang[t] = new DoanhThuKyDTO { Nam = nam, Ky = t, TenKy = "Tháng " + t };
            }

            int soGiaoDichAm = 0;
            foreach (DataRow r in dtThu.Rows)
            {
                DateTime ngay = Convert.ToDateTime(r["NgayThanhToan"]);
                DoanhThuKyDTO ky;
                if (!thang.TryGetValue(ngay.Month, out ky)) continue;

                decimal soTien = ToDecimal(r["SoTienThanhToan"]);
                decimal[] coCau = CoCauHoaDon(r);
                decimal[] phanBo = PhanBoTheoTyTrong(soTien, coCau);

                ky.ThuTienPhong += phanBo[LoaiPhi.Phong];
                ky.ThuTienDien += phanBo[LoaiPhi.Dien];
                ky.ThuTienNuoc += phanBo[LoaiPhi.Nuoc];
                ky.ThuDichVuKhac += phanBo[LoaiPhi.Khac];
                ky.TongThu += soTien;
                if (soTien > 0) ky.SoGiaoDich++;
                else soGiaoDichAm++;
            }

            foreach (DataRow r in dtPhatSinh.Rows)
            {
                int t = ToInt(r["Thang"]);
                DoanhThuKyDTO ky;
                if (!thang.TryGetValue(t, out ky)) continue;
                ky.PhatSinh = ToDecimal(r["PhatSinh"]);
                ky.ConPhaiThu = ToDecimal(r["ConPhaiThu"]);
            }

            BaoCaoDoanhThuDTO bc = new BaoCaoDoanhThuDTO
            {
                Nam = nam,
                TuThang = tuThang,
                DenThang = denThang,
                TheoThang = thang.Values.OrderBy(k => k.Ky).ToList()
            };
            TinhTangTruong(bc.TheoThang);

            // Theo quý (chỉ các tháng nằm trong khoảng lọc)
            for (int q = 1; q <= 4; q++)
            {
                List<DoanhThuKyDTO> cacThang = bc.TheoThang.Where(k => (k.Ky - 1) / 3 + 1 == q).ToList();
                if (cacThang.Count == 0) continue;
                bc.TheoQuy.Add(new DoanhThuKyDTO
                {
                    Nam = nam,
                    Ky = q,
                    TenKy = "Quý " + SoLaMa(q),
                    SoGiaoDich = cacThang.Sum(k => k.SoGiaoDich),
                    ThuTienPhong = cacThang.Sum(k => k.ThuTienPhong),
                    ThuTienDien = cacThang.Sum(k => k.ThuTienDien),
                    ThuTienNuoc = cacThang.Sum(k => k.ThuTienNuoc),
                    ThuDichVuKhac = cacThang.Sum(k => k.ThuDichVuKhac),
                    TongThu = cacThang.Sum(k => k.TongThu),
                    PhatSinh = cacThang.Sum(k => k.PhatSinh),
                    ConPhaiThu = cacThang.Sum(k => k.ConPhaiThu)
                });
            }
            TinhTangTruong(bc.TheoQuy);

            bc.TongDoanhThu = bc.TheoThang.Sum(k => k.TongThu);
            bc.DoanhThuTienPhong = bc.TheoThang.Sum(k => k.ThuTienPhong);
            bc.DoanhThuDien = bc.TheoThang.Sum(k => k.ThuTienDien);
            bc.DoanhThuNuoc = bc.TheoThang.Sum(k => k.ThuTienNuoc);
            bc.DoanhThuDichVu = bc.DoanhThuDien + bc.DoanhThuNuoc;
            bc.DoanhThuKhac = bc.TheoThang.Sum(k => k.ThuDichVuKhac);
            bc.SoGiaoDichThanhCong = bc.TheoThang.Sum(k => k.SoGiaoDich);
            bc.TongPhatSinh = bc.TheoThang.Sum(k => k.PhatSinh);
            bc.TongConPhaiThu = bc.TheoThang.Sum(k => k.ConPhaiThu);

            // Trung bình theo số tháng đã diễn ra trong khoảng lọc (không chia cho các tháng tương lai)
            int thangCuoiDaQua = denThang;
            if (nam == DateTime.Today.Year) thangCuoiDaQua = Math.Min(denThang, DateTime.Today.Month);
            else if (nam > DateTime.Today.Year) thangCuoiDaQua = tuThang - 1;
            int soThangTinh = Math.Max(0, thangCuoiDaQua - tuThang + 1);
            bc.DoanhThuTrungBinhThang = soThangTinh > 0 ? Math.Round(bc.TongDoanhThu / soThangTinh, 0) : 0;

            List<DoanhThuKyDTO> thangDaQua = bc.TheoThang.Where(k => k.Ky <= thangCuoiDaQua).ToList();
            if (bc.TongDoanhThu != 0 && thangDaQua.Count > 0)
            {
                bc.ThangCaoNhat = thangDaQua.OrderByDescending(k => k.TongThu).ThenBy(k => k.Ky).First();
                bc.ThangThapNhat = thangDaQua.OrderBy(k => k.TongThu).ThenBy(k => k.Ky).First();
            }

            // Cảnh báo sai lệch dữ liệu tài chính
            if (soGiaoDichAm > 0)
                bc.CanhBao.Add($"Có {soGiaoDichAm} phiếu thu có số tiền ≤ 0 (điều chỉnh/hoàn tiền) đã được trừ vào doanh thu và không tính là giao dịch thành công.");
            try
            {
                DataTable dtLech = thongKeDAL.GetHoaDonLechThanhToan();
                if (dtLech.Rows.Count > 0)
                {
                    bc.CanhBao.Add($"Có {dtLech.Rows.Count} hóa đơn có 'Đã thanh toán' không khớp tổng phiếu thu (VD: HĐ #{dtLech.Rows[0]["MaHoaDon"]}). " +
                                   "Doanh thu thực nhận chỉ tính theo phiếu thu có ngày thanh toán.");
                }
            }
            catch { }

            return bc;
        }

        // =====================================================================
        // 3. DASHBOARD
        // =====================================================================

        public DashboardThongKeDTO GetDashboard(int nam)
        {
            KiemTraQuyen();
            return new DashboardThongKeDTO
            {
                Phong = GetThongKePhong(),
                DoanhThu = GetBaoCaoDoanhThu(nam, 1, 12)
            };
        }

        // =====================================================================
        // HÀM HỖ TRỢ TÍNH TOÁN
        // =====================================================================

        /// <summary>
        /// Cơ cấu khoản thu của hóa đơn [Phòng, Điện, Nước, Khác].
        /// Nếu TongTien lớn hơn tổng các thành phần, phần chênh lệch được tính vào "Khác".
        /// Nếu không có thành phần nào, toàn bộ được tính vào "Khác".
        /// </summary>
        private static decimal[] CoCauHoaDon(DataRow r)
        {
            decimal phong = Math.Max(0, ToDecimal(r["TienPhong"]));
            decimal dien = Math.Max(0, ToDecimal(r["TienDien"]));
            decimal nuoc = Math.Max(0, ToDecimal(r["TienNuoc"]));
            decimal khac = Math.Max(0, ToDecimal(r["TienDichVuKhac"]));
            decimal tong = ToDecimal(r["TongTien"]);
            decimal chenh = tong - (phong + dien + nuoc + khac);
            if (chenh > 0) khac += chenh;
            if (phong + dien + nuoc + khac <= 0) khac = 1; // trọng số mặc định
            return new[] { phong, dien, nuoc, khac };
        }

        /// <summary>
        /// Phân bổ một số tiền (VNĐ, số nguyên) theo tỷ trọng bằng phương pháp phần dư lớn nhất.
        /// Đảm bảo: tổng các phần = số tiền gốc (không lệch 1 đồng) và mỗi phần không vượt trọng số
        /// khi số tiền &lt;= tổng trọng số.
        /// </summary>
        public static decimal[] PhanBoTheoTyTrong(decimal soTien, decimal[] trongSo)
        {
            int n = trongSo.Length;
            decimal[] kq = new decimal[n];
            if (n == 0) return kq;

            bool am = soTien < 0;
            decimal tong = Math.Round(Math.Abs(soTien), 0, MidpointRounding.AwayFromZero);
            decimal W = trongSo.Sum(w => Math.Max(0, w));
            if (tong == 0) return kq;
            if (W <= 0)
            {
                kq[n - 1] = am ? -tong : tong;
                return kq;
            }

            decimal[] du = new decimal[n];
            decimal daChia = 0;
            for (int i = 0; i < n; i++)
            {
                decimal raw = tong * Math.Max(0, trongSo[i]) / W;
                kq[i] = Math.Floor(raw);
                du[i] = raw - kq[i];
                daChia += kq[i];
            }

            int conLai = (int)(tong - daChia);
            foreach (int i in Enumerable.Range(0, n).OrderByDescending(i => du[i]).ThenBy(i => i).Take(conLai))
            {
                kq[i] += 1;
            }

            if (am) for (int i = 0; i < n; i++) kq[i] = -kq[i];
            return kq;
        }

        private static void TinhTangTruong(List<DoanhThuKyDTO> ds)
        {
            for (int i = 0; i < ds.Count; i++)
            {
                if (i == 0 || ds[i - 1].TongThu == 0) { ds[i].TangTruong = null; continue; }
                ds[i].TangTruong = Math.Round((double)((ds[i].TongThu - ds[i - 1].TongThu) / ds[i - 1].TongThu * 100), 1);
            }
        }

        private static string SoLaMa(int q)
        {
            switch (q)
            {
                case 1: return "I";
                case 2: return "II";
                case 3: return "III";
                default: return "IV";
            }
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

