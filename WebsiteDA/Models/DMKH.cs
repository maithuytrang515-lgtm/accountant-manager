namespace VPWebsiteMVC.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class DMKH
    {
        [Key]
        public string MaKH { get; set; }

        [Required]
        [StringLength(80)]
        public string TenKH { get; set; }

        [StringLength(150)]
        public string DiaChi { get; set; }

        [StringLength(30)]
        public string Email { get; set; }

        [StringLength(14)]
        public string DienThoai { get; set; }

        [StringLength(14)]
        public string MaSoThue { get; set; }
    }
}
