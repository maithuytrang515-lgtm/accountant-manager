namespace VPWebsiteMVC.Models
{
    public class BaoCao_Thue
    {
        public DateTime NgayCT { get; set; }
        public string SoCT { get; set; }
        public string NoiDung { get; set; }
        public string TKDU { get; set; }
        public string MaKH { get; set; }
        public string TenNCC { get; set; }
        public decimal TienHang { get; set; }
        public decimal ThueSuat { get; set; }
        public decimal TienThue { get; set; }
        public string MaCT { get; set; }
        public int SX { get; set; }

        // Thông tin tiêu đề báo cáo
        public string RptTitle { get; set; }
        public string TenTK { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
    }
}
