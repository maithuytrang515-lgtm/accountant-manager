namespace VPWebsiteMVC.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class NganHang
    {
        [Key]
        public string MaNH { get; set; }

        [Required]
        [StringLength(128)]
        public string TenNH { get; set; }
    }
}
