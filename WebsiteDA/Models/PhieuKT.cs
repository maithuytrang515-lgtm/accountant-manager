namespace VPWebsiteMVC.Models
{
    public class PhieuKT
    {
        public string SoCT { get; set; }
        public DateTime? NgayCT { get; set; }
        public string MaKH { get; set; }
        public string LyDo { get; set; }
        public string CTLQ { get; set; }
        public string MaCT { get; set; }

        public CTPhieu CTPhieu { get; set; } // 📌 Dùng  CTPhieu duy nhất 
    }
}
