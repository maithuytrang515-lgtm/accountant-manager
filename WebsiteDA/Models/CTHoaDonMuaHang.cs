using System;

namespace VPWebsiteMVC.Models
{
    public class CTHoaDonMuaHang
    {
        public int Id { get; set; } // ID tự động tăng
        public string SoCT { get; set; } // Số chứng từ (FK từ HoaDonMuaHang)
        public string MaHH { get; set; } // Mã hàng hóa
        public string TenHH { get; set; } // Mã hàng hóa
        public string DVT { get; set; } // Mã hàng hóa
        public decimal? SoLuong { get; set; } // Số lượng
        public decimal? DonGia { get; set; } // Đơn giá
        public decimal? ThanhTien { get; set; } // Thành tiền (SoLuong * DonGia)

    }
}
