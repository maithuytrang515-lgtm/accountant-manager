using System;
using System.Collections.Generic;

namespace VPWebsiteMVC.Models
{
    public class HoaDonMuaHang
    {
        public string SoCT { get; set; } // Số chứng từ
        public DateTime? NgayCT { get; set; } // Ngày chứng từ
        public string MaKH { get; set; } // Mã khách hàng
        public string TKNoHang { get; set; } // Tài khoản Nợ hàng
        public string TKNoThue { get; set; } // Tài khoản Nợ thuế
        public string TKCoThanhToan { get; set; } // Tài khoản Có thanh toán
        public decimal? TienThanhToan { get; set; } // Tiền thanh toán
        public decimal? TienHang { get; set; } // Tiền hàng
        public decimal? ThueSuat { get; set; } // Thuế suất
        public decimal? TienThue { get; set; } // Tiền thuế
        public string HTTT { get; set; } // Hình thức thanh 
        public string TenKH { get; set; } // Tên khách hàng
        public string DiaChi { get; set; } // Địa chỉ
        public string DienThoai { get; set; } // Điện thoại
        public decimal? TienCK { get; set; } // Tiền chiết khấu
        public decimal? TyLeCK { get; set; } // Tỷ lệ chiết khấu
        public string TKChietKhau { get; set; } // Tài khoản chiết khấu
        public string DienGiai { get; set; } // Diễn giải
        public string MaCT { get; set; } // Mã chứng từ

        public List<CTHoaDonMuaHang> ChiTietHoaDon { get; set; } // Chi tiết hóa đơn
    }
}
