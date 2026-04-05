using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class BaoCao_SoCaiController : BaseController
    {
        private string connectionString = VPConnectDB.ConnectDB.strcon();

        public IActionResult Index()
        {
            // Truyền danh sách các mã tài khoản cho dropdown
            List<string> maTKList = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT MaTK FROM DMTK", conn)) // Lấy danh sách mã tài khoản
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            maTKList.Add(reader["MaTK"].ToString());
                        }
                    }
                }
            }
            ViewBag.MaTKList = new SelectList(maTKList); // Truyền danh sách vào ViewBag
            return View();
        }

        [HttpPost]
        public IActionResult Index(DateTime TuNgay, DateTime DenNgay, string MaTK)
        {
            // Kiểm tra nếu không có giá trị thì gán mặc định
            MaTK = string.IsNullOrEmpty(MaTK) ? "111" : MaTK; // Nếu không có mã tài khoản thì gán giá trị mặc định "111"

            List<BaoCao_SoCai> reportData = new List<BaoCao_SoCai>();
            string tenTaiKhoan = "";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_rpt_SoCai", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuNgay", TuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", DenNgay);
                    cmd.Parameters.AddWithValue("@MaTK", MaTK);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Đọc dữ liệu tiêu đề báo cáo từ result set đầu tiên
                        if (reader.Read())
                        {
                            tenTaiKhoan = reader["TenTK"].ToString();
                        }

                        reader.NextResult(); // Chuyển đến result chứa dữ liệu báo cáo

                        // Đọc dữ liệu chi tiết báo cáo
                        while (reader.Read())
                        {
                            reportData.Add(new BaoCao_SoCai
                            {
                                NgayCT = reader["NgayCT"] as DateTime?,
                                SoCT = reader["SoCT"].ToString(),
                                NoiDung = reader["NoiDung"].ToString(),
                                TKDU = reader["TKDU"].ToString(),
                                TienNo = reader["TienNo"] != DBNull.Value ? Convert.ToDecimal(reader["TienNo"]) : 0,
                                TienCo = reader["TienCo"] != DBNull.Value ? Convert.ToDecimal(reader["TienCo"]) : 0,
                                TienTon = reader["TienTon"] != DBNull.Value ? Convert.ToDecimal(reader["TienTon"]) : 0,
                                MaCT = reader["MaCT"].ToString(),
                                SX = Convert.ToInt32(reader["SX"]),
                                RptTitle = "SỔ CÁI TÀI KHOẢN", // Tiêu đề cố định
                                TenTK = tenTaiKhoan,
                                TuNgay = TuNgay,
                                DenNgay = DenNgay
                            });
                        }
                    }
                }
            }

            ViewBag.TuNgay = TuNgay;
            ViewBag.DenNgay = DenNgay;
            ViewBag.MaTK = MaTK;
            ViewBag.TenTK = tenTaiKhoan;

            return View("Report", reportData);
        }
    }
}
