using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class BaoCao_ThueController : BaseController
    {
        private readonly string connectionString = VPConnectDB.ConnectDB.strcon();

        // GET: BaoCao_Thue/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: BaoCao_Thue/Index
        [HttpPost]
        public IActionResult Index(DateTime TuNgay, DateTime DenNgay, string MaTK)
        {
            MaTK = string.IsNullOrEmpty(MaTK) ? "133" : MaTK; // Nếu MaTK không có thì gán mặc định

            List<BaoCao_Thue> reportData = new List<BaoCao_Thue>();
            string tenTK = ""; // Khai báo biến tenTK

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_rpt_BaoCaoThue", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", TuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", DenNgay);
                    cmd.Parameters.AddWithValue("@MaTK", MaTK);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Đọc kết quả đầu tiên (tiêu đề báo cáo)
                        if (reader.Read())
                        {
                            tenTK = reader["TenTK"].ToString(); // Gán giá trị TenTK từ câu truy vấn
                        }

                        reader.NextResult(); // Chuyển qua bảng kết quả thứ hai

                        // Đọc dữ liệu chi tiết báo cáo
                        while (reader.Read())
                        {
                            reportData.Add(new BaoCao_Thue
                            {
                                NgayCT = Convert.ToDateTime(reader["NgayCT"]),
                                SoCT = reader["SoCT"].ToString(),
                                NoiDung = reader["NoiDung"].ToString(),
                                TKDU = reader["TKDU"].ToString(),
                                MaKH = reader["MaKH"].ToString(),
                                TenNCC = reader["TenNCC"].ToString(),
                                TienHang = Convert.ToDecimal(reader["TienHang"]),
                                ThueSuat = Convert.ToDecimal(reader["ThueSuat"]),
                                TienThue = Convert.ToDecimal(reader["TienThue"]),
                                MaCT = reader["MaCT"].ToString(),
                                SX = Convert.ToInt32(reader["SX"]),
                                RptTitle = "BẢNG KÊ THUẾ GTGT ĐẦU VÀO", // Tiêu đề báo cáo
                                TenTK = tenTK, // Truyền TenTK từ dữ liệu đọc được
                                TuNgay = TuNgay,
                                DenNgay = DenNgay
                            });
                        }
                    }
                }
            }

            // Truyền dữ liệu vào ViewBag để hiển thị thông tin tìm kiếm
            ViewBag.TuNgay = TuNgay;
            ViewBag.DenNgay = DenNgay;
            ViewBag.MaTK = MaTK;
            ViewBag.TenTK = tenTK; // Truyền TenTK vào ViewBag

            // Trả về view báo cáo với dữ liệu
            return View("Report", reportData);
        }
    }
}
