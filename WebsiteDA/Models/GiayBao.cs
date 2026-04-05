using System;

namespace VPWebsiteMVC.Models
{
    public class GiayBao
    {
        public string SoCT { get; set; } // Mã chứng từ
        public DateTime? NgayCT { get; set; } // Ngày chứng từ
        public string MaKH { get; set; } // Mã nhà cung cấp
        public string NguoiGD { get; set; } // Người giao dịch
        public string LyDo { get; set; } // Lý do
        public string MaCT { get; set; } // Mã chứng từ (Ví dụ: "BC", "BN")
        public string SoTKNHDi { get; set; } // Số tài khoản ngân hàng đi
        public string SoTKNHDen { get; set; } // Số tài khoản ngân hàng đến

        public CTPhieu CTPhieu { get; set; } // 📌 Dùng  CTPhieu duy nhất 
    }
}
