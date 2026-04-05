using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Diagnostics;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class HomeController : Controller
    {
        private string connectionString = VPConnectDB.ConnectDB.strcon();

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public ActionResult Index()
        {
            if (VPConnectDB.ConnectDB.strcon() == "" || VPConnectDB.ConnectDB.strcon() == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("TenDN")))
            {
                return RedirectToAction("Login", "DangNhap");
            }

            ViewBag.User = HttpContext.Session.GetString("TenDN");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Biểu đồ 1: Tổng tiền mua hàng theo từng tháng trong năm hiện tại
        // Stored procedure usp_rpt_baocaonhanh cần được tạo trong DB KTCongNo
        [HttpGet]
        public JsonResult GetBaoCaoNhanh()
        {
            List<BaoCaoNhanh> doanhThuData = new List<BaoCaoNhanh>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_rpt_baocaonhanh", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                doanhThuData.Add(new BaoCaoNhanh
                                {
                                    Thang    = reader["Thang"].ToString(),
                                    TienHang = reader.GetDecimal(reader.GetOrdinal("TienHang")),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi, trả về list rỗng để dashboard không crash
                _logger.LogWarning("GetBaoCaoNhanh lỗi: " + ex.Message);
            }
            return Json(doanhThuData);
        }

        // Biểu đồ 2: Tổng công nợ theo từng tháng trong năm hiện tại
        [HttpGet]
        public JsonResult GetBaoCaoNhanh2()
        {
            List<BaoCaoNhanh2> data = new List<BaoCaoNhanh2>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_rpt_baocaonhanh2", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                data.Add(new BaoCaoNhanh2
                                {
                                    Thang      = reader["Thang"].ToString(),
                                    TongCongNo = reader.GetDecimal(reader.GetOrdinal("TongCongNo"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("GetBaoCaoNhanh2 lỗi: " + ex.Message);
            }
            return Json(data);
        }

        // Biểu đồ 3: Top 10 khách hàng / nhà cung cấp có công nợ lớn nhất
        // LÝ DO ĐỔI: KTCongNo dùng bảng DMKH với cột TenKH (thay vì TenNCC trong KTMuaHang)
        [HttpGet]
        public JsonResult GetBaoCaoNhanh3()
        {
            List<BaoCaoNhanh3> data = new List<BaoCaoNhanh3>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_rpt_baocaonhanh3", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hasTenKH = false;
                            for (int i = 0; i < reader.FieldCount; i++) {
                                if (reader.GetName(i).Equals("TenKH", StringComparison.OrdinalIgnoreCase)) hasTenKH = true;
                            }

                            while (reader.Read())
                            {
                                data.Add(new BaoCaoNhanh3
                                {
                                    // Hỗ trợ cả SP trả về TenKH hoặc TenNCC
                                    TenNCC = hasTenKH ? reader["TenKH"].ToString() : reader["TenNCC"].ToString(),
                                    CongNo = reader.GetDecimal(reader.GetOrdinal("CongNo"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("GetBaoCaoNhanh3 lỗi: " + ex.Message);
            }
            return Json(data);
        }

        // Trang lỗi kết nối SQL
        public IActionResult LoiKetNoi(string msg)
        {
            ViewBag.ErrorMessage = msg;
            return View();
        }
    }
}
