namespace VPWebsiteMVC.Models
{
    public class PhieuTC
    {
        public string SoCT { get; set; } // Số chứng từ
        public DateTime? NgayCT { get; set; } // Ngày chứng từ
        public string MaKH { get; set; } // Mã khách hàng
        public string NguoiGD { get; set; } // Người giao dịch
        public string LyDo { get; set; } // Lý do chi
        public string MaCT { get; set; } // Mã chứng từ (PT/PC)

        public CTPhieu CTPhieu { get; set; } // 📌 Dùng  CTPhieu duy nhất 
    }
}