namespace VPWebsiteMVC.Models
{
    // Model cho bảng CTHoaDon (chi tiết hóa đơn bán hàng HDHH trong KTCongNo)
    // Các cột TenHH và DVT là JOIN từ bảng DMHH, không có trong bảng CTHoaDon
    public class CTHoaDon
    {
        public int Id { get; set; }           // ID (PK, auto-increment)
        public string SoCT { get; set; }      // Số chứng từ (FK → HDHH)
        public string MaHH { get; set; }      // Mã hàng hóa (FK → DMHH)
        public decimal? SoLuong { get; set; } // Số lượng
        public decimal? DonGia { get; set; }  // Đơn giá
        public decimal? ThanhTien { get; set; } // Thành tiền = SoLuong * DonGia

        // Các trường JOIN từ DMHH (dùng khi hiển thị, không lưu vào DB)
        public string TenHH { get; set; }
        public string DVT { get; set; }
    }
}
