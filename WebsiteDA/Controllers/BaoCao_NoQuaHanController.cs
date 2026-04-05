using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class BaoCao_NoQuaHanController : BaseController
    {
        private string connectionString = VPConnectDB.ConnectDB.strcon();

        // GET: BaoCao_NoQuaHan/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: BaoCao_NoQuaHan/Index
        [HttpPost]
        public IActionResult Index(DateTime TuNgay, DateTime DenNgay, string MaTK, string MaKH)
        {
            MaTK = string.IsNullOrEmpty(MaTK) ? "331" : MaTK;
            MaKH = string.IsNullOrEmpty(MaKH) ? "" : MaKH;

            List<BaoCao_NoQuaHan> reportData = new List<BaoCao_NoQuaHan>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // LÝ DO đổi tên SP: usp_rpt_NoQuaHan đã được tạo trong StoredProcs_KTCongNo.sql
                    // SP này không có @MaKH, dùng TuNgay/DenNgay và @SoNgayQH (mặc định 30)
                    using (SqlCommand cmd = new SqlCommand("usp_rpt_NoQuaHan", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TuNgay",   TuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay",  DenNgay);
                        cmd.Parameters.AddWithValue("@SoNgayQH", 30); // Mặc định 30 ngày

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportData.Add(new BaoCao_NoQuaHan
                                {
                                    MaKH         = reader["MaKH"]?.ToString() ?? "",
                                    // LÝ DO đổi TenNCC → TenKH: KTCongNo dùng bảng DMKH
                                    TenKH        = reader["TenKH"]?.ToString() ?? "",
                                    TTNoCuoi     = reader["TienThanhToan"] != DBNull.Value ? Convert.ToDecimal(reader["TienThanhToan"]) : 0,
                                    TTCoCuoi     = 0,
                                    NoQuaHan     = reader["TienThanhToan"] != DBNull.Value ? Convert.ToDecimal(reader["TienThanhToan"]) : 0,
                                    TuNgay       = TuNgay,
                                    DenNgay      = DenNgay
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi báo cáo: " + ex.Message;
            }

            ViewBag.TuNgay  = TuNgay;
            ViewBag.DenNgay = DenNgay;
            ViewBag.MaTK    = MaTK;
            ViewBag.MaKH    = MaKH;

            return View("Report", reportData);
        }
    }
}
