using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class DMKHController : Controller
    {
        // 📌 Lấy danh sách tất cả DMKH
        public async Task<IActionResult> Index()
        {
            var list = new List<DMKH>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMKH", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new DMKH
                        {
                            MaKH = reader["MaKH"].ToString(),
                            TenKH = reader["TenKH"].ToString(),
                            DiaChi = reader["DiaChi"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            DienThoai = reader["DienThoai"]?.ToString(),
                            MaSoThue = reader["MaSoThue"]?.ToString()
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 DMKH
        public async Task<IActionResult> Details(string id)
        {
            DMKH item = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMKH WHERE MaKH = @MaKH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            item = new DMKH
                            {
                                MaKH = reader["MaKH"].ToString(),
                                TenKH = reader["TenKH"].ToString(),
                                DiaChi = reader["DiaChi"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                DienThoai = reader["DienThoai"]?.ToString(),
                                MaSoThue = reader["MaSoThue"]?.ToString()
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

        // 📌 Thêm mới DMKH
        [HttpPost]
        public async Task<IActionResult> Create(DMKH model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO DMKH (MaKH, TenKH, DiaChi, Email, DienThoai, MaSoThue) VALUES (@MaKH, @TenKH, @DiaChi, @Email, @DienThoai, @MaSoThue)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", model.MaKH);
                    cmd.Parameters.AddWithValue("@TenKH", model.TenKH);
                    cmd.Parameters.AddWithValue("@DiaChi", model.DiaChi ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", model.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DienThoai", model.DienThoai ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaSoThue", model.MaSoThue ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(string id)
        {
            DMKH model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMKH WHERE MaKH = @MaKH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new DMKH
                            {
                                MaKH = reader["MaKH"].ToString(),
                                TenKH = reader["TenKH"].ToString(),
                                DiaChi = reader["DiaChi"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                DienThoai = reader["DienThoai"]?.ToString(),
                                MaSoThue = reader["MaSoThue"]?.ToString()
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
        public async Task<IActionResult> Edit(DMKH model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE DMKH SET TenKH = @TenKH, DiaChi = @DiaChi, Email = @Email, DienThoai = @DienThoai, MaSoThue = @MaSoThue WHERE MaKH = @MaKH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", model.MaKH);
                    cmd.Parameters.AddWithValue("@TenKH", model.TenKH);
                    cmd.Parameters.AddWithValue("@DiaChi", model.DiaChi ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", model.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DienThoai", model.DienThoai ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaSoThue", model.MaSoThue ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa DMKH
        public async Task<IActionResult> Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM DMKH WHERE MaKH = @MaKH", conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
