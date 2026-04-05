using System;
using System.Collections.Generic;

namespace VPWebsiteMVC.Models
{
    // Model cho bảng HDHH (Hóa Đơn Hàng Hóa - bán hàng)
    // Tương ứng đúng với schema bảng HDHH trong KTCongNo:
    // SoCT, NgayCT, MaKH, TKNoThanhToan, TKCoDoanhThu, TKCoThue,
    // HanTT, TienThanhToan, TienDoanhThu, ThueSuat, TienThue,
    // HTTT, TienCK, TyLeCK, TKChietKhau, DienGiai, MaCT
    public class HDHH
    {
        public string SoCT { get; set; }            // Số chứng từ (PK)
        public DateTime? NgayCT { get; set; }        // Ngày chứng từ
        public string MaKH { get; set; }             // Mã khách hàng (FK → DMKH)
        public string TKNoThanhToan { get; set; }    // TK Nợ thanh toán (VD: 131)
        public string TKCoDoanhThu { get; set; }     // TK Có doanh thu (VD: 511)
        public string TKCoThue { get; set; }         // TK Có thuế (VD: 3331)
        public decimal? HanTT { get; set; }          // Số ngày hạn thanh toán
        public decimal? TienThanhToan { get; set; }  // Tổng tiền thanh toán
        public decimal? TienDoanhThu { get; set; }   // Tiền doanh thu (trước thuế)
        public decimal? ThueSuat { get; set; }       // Thuế suất (%)
        public decimal? TienThue { get; set; }       // Tiền thuế
        public string HTTT { get; set; }             // Hình thức thanh toán
        public decimal? TienCK { get; set; }         // Tiền chiết khấu
        public decimal? TyLeCK { get; set; }         // Tỷ lệ chiết khấu (%)
        public string TKChietKhau { get; set; }      // TK chiết khấu
        public string DienGiai { get; set; }         // Diễn giải
        public string MaCT { get; set; }             // Mã loại chứng từ (VD: "BH")

        // Danh sách chi tiết hóa đơn (từ bảng CTHoaDon)
        public List<CTHoaDon> ChiTietHoaDon { get; set; } = new List<CTHoaDon>();

        // Thuộc tính mở rộng (JOIN từ DMKH, không có trong bảng HDHH)
        public string TenKH { get; set; }
        public string DiaChi { get; set; }
    }
}
