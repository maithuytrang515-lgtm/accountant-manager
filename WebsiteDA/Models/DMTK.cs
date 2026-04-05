namespace VPWebsiteMVC.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class DMTK
    {
        [Key]
        public string MaTK { get; set; }

        public string TenTK { get; set; }

        public string TKCapTren { get; set; }

        public int? CapTK { get; set; }
    }

}
