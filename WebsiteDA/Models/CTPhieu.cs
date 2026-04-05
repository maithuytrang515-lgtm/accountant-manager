using System;

namespace VPWebsiteMVC.Models
{
    public class CTPhieu
    {
        public int Id { get; set; } // ID tự động tăng
        public string SoCT { get; set; } // Số chứng từ (liên kết tới bảng Phiếu)
        public string TKNo { get; set; } // Tài khoản Nợ
        public string TKCo { get; set; } // Tài khoản Có
        public string NoiDung { get; set; } // Nội dung hạch toán
        public decimal? SoTien { get; set; } // Số tiền

    }
}
