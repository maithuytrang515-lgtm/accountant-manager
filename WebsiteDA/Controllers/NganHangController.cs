using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class NganHangController : Controller
    {
        // 📌 Lấy danh sách tất cả NganHang
        public async Task<IActionResult> Index()
        {
            var list = new List<NganHang>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NganHang", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new NganHang
                        {
                            MaNH = reader["MaNH"].ToString(),
                            TenNH = reader["TenNH"].ToString()
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 NganHang
        public async Task<IActionResult> Details(string id)
        {
            NganHang item = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NganHang WHERE MaNH = @MaNH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            item = new NganHang
                            {
                                MaNH = reader["MaNH"].ToString(),
                                TenNH = reader["TenNH"].ToString()
                            };
                        }
                    }
                }
            }

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // 📌 Hiển thị form thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // 📌 Thêm mới NganHang
        [HttpPost]
        public async Task<IActionResult> Create(NganHang model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO NganHang (MaNH, TenNH) VALUES (@MaNH, @TenNH)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNH", model.MaNH);
                    cmd.Parameters.AddWithValue("@TenNH", model.TenNH);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(string id)
        {
            NganHang model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NganHang WHERE MaNH = @MaNH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new NganHang
                            {
                                MaNH = reader["MaNH"].ToString(),
                                TenNH = reader["TenNH"].ToString()
                            };
                        }
                    }
                }
            }

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // 📌 Cập nhật dữ liệu
        [HttpPost]
        public async Task<IActionResult> Edit(NganHang model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE NganHang SET TenNH = @TenNH WHERE MaNH = @MaNH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNH", model.MaNH);
                    cmd.Parameters.AddWithValue("@TenNH", model.TenNH);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa NganHang
        public async Task<IActionResult> Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM NganHang WHERE MaNH = @MaNH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaNH", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
