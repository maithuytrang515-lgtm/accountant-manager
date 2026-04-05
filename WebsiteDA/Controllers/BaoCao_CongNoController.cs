using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class BaoCao_CongNoController : BaseController
    {
        private string connectionString = VPConnectDB.ConnectDB.strcon();

        // GET: BaoCao_CongNo/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: BaoCao_CongNo/Index
        [HttpPost]
        public IActionResult Index(DateTime TuNgay, DateTime DenNgay, string MaTK, string MaKH)
        {
            // Gán giá trị mặc định nếu không nhập
            MaTK = string.IsNullOrEmpty(MaTK) ? "331" : MaTK;
            MaKH = string.IsNullOrEmpty(MaKH) ? "" : MaKH;

            List<BaoCao_CongNo> reportData = new List<BaoCao_CongNo>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_rpt_BaoCaoCongNo", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TuNgay", TuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", DenNgay);
                        if (!string.IsNullOrEmpty(MaTK)) cmd.Parameters.AddWithValue("@MaTK", MaTK);
                        if (!string.IsNullOrEmpty(MaKH)) cmd.Parameters.AddWithValue("@MaNCC", MaKH); // Backward compatibility parameter name

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hasTenKH = false;
                            bool usingOldColumns = false;
                            for(int i=0; i<reader.FieldCount; i++) {
                                if (reader.GetName(i).Equals("TenKH", StringComparison.OrdinalIgnoreCase)) hasTenKH = true;
                                if (reader.GetName(i).Equals("ttnod", StringComparison.OrdinalIgnoreCase)) usingOldColumns = true;
                            }

                            while (reader.Read())
                            {
                                reportData.Add(new BaoCao_CongNo
                                {
                                    MaKH      = reader.GetValue(0)?.ToString(), // Cột đầu tiên thường là MaKH/MaNCC
                                    TenKH     = hasTenKH ? reader["TenKH"]?.ToString() : (reader["TenNCC"]?.ToString() ?? ""),
                                    
                                    TTNoDau   = usingOldColumns ? (reader["ttnod"] != DBNull.Value ? Convert.ToDecimal(reader["ttnod"]) : 0) : (reader["DuNoDauKy"] != DBNull.Value ? Convert.ToDecimal(reader["DuNoDauKy"]) : 0),
                                    TTCoDau   = usingOldColumns ? (reader["ttcod"] != DBNull.Value ? Convert.ToDecimal(reader["ttcod"]) : 0) : (reader["DuCoDauKy"] != DBNull.Value ? Convert.ToDecimal(reader["DuCoDauKy"]) : 0),
                                    TTTang    = usingOldColumns ? (reader["ttt"] != DBNull.Value ? Convert.ToDecimal(reader["ttt"]) : 0) : (reader["PhatSinhNo"] != DBNull.Value ? Convert.ToDecimal(reader["PhatSinhNo"]) : 0),
                                    TTGiam    = usingOldColumns ? (reader["ttg"] != DBNull.Value ? Convert.ToDecimal(reader["ttg"]) : 0) : (reader["PhatSinhCo"] != DBNull.Value ? Convert.ToDecimal(reader["PhatSinhCo"]) : 0),
                                    TTNoCuoi  = usingOldColumns ? (reader["ttnoc"] != DBNull.Value ? Convert.ToDecimal(reader["ttnoc"]) : 0) : (reader["DuCuoiKy"] != DBNull.Value ? Convert.ToDecimal(reader["DuCuoiKy"]) : 0),
                                    TTCoCuoi  = usingOldColumns ? (reader["ttcoc"] != DBNull.Value ? Convert.ToDecimal(reader["ttcoc"]) : 0) : 0,
                                    
                                    TuNgay    = TuNgay,
                                    DenNgay   = DenNgay
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi xử lý Báo Cáo: " + ex.Message;
            }

            // Gửi dữ liệu tìm kiếm về view để giữ lại input
            ViewBag.TuNgay = TuNgay;
            ViewBag.DenNgay = DenNgay;
            ViewBag.MaTK = MaTK;
            ViewBag.MaKH = MaKH;

            return View("Report", reportData);
        }
    }
}
