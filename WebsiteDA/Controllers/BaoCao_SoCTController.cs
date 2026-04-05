using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class BaoCao_SoCTController : BaseController
    {
        private string connectionString = VPConnectDB.ConnectDB.strcon();

        public IActionResult Index()
        {
            // Truyền danh sách các mã tài khoản cho dropdown
            List<string> maTKList = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT MaTK FROM DMTK", conn))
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
            ViewBag.MaTKList = new SelectList(maTKList);
            return View();
        }

        [HttpPost]
        public IActionResult Index(DateTime TuNgay, DateTime DenNgay, string MaTK)
        {
            MaTK = string.IsNullOrEmpty(MaTK) ? "111" : MaTK;
            List<BaoCao_SoCT> reportData = new List<BaoCao_SoCT>();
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
                        if (reader.Read())
                        {
                            tenTaiKhoan = reader["TenTK"].ToString();
                        }

                        reader.NextResult();

                        while (reader.Read())
                        {
                            reportData.Add(new BaoCao_SoCT
                            {
                                NgayCT = reader["NgayCT"] as DateTime?,
                                SoCT = reader["SoCT"].ToString(),
                                NoiDung = reader["NoiDung"].ToString(),
                                TKDU = reader["TKDU"].ToString(),
                                TienNo = reader["TienNo"] != DBNull.Value ? Convert.ToDecimal(reader["TienNo"]) : 0,
                                TienCo = reader["TienCo"] != DBNull.Value ? Convert.ToDecimal(reader["TienCo"]) : 0,
                                TienTon = reader["TienTon"] != DBNull.Value ? Convert.ToDecimal(reader["TienTon"]) : 0,
                                MaCT = reader["MaCT"].ToString(),
                                SX = reader["SX"] != DBNull.Value ? Convert.ToInt32(reader["SX"]) : 0,
                                RptTitle = "SỔ CHI TIẾT TÀI KHOẢN",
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
