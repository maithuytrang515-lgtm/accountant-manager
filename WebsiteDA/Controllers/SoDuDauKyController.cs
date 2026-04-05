using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class SoDuDauKyController : BaseController
    {
        // 📌 Lấy danh sách tất cả SoDuDauKy
        public async Task<IActionResult> Index()
        {
            var list = new List<SoDuDauKy>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM SoDuDauKy", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SoDuDauKy
                        {
                            MaTK = reader["MaTK"].ToString(),
                            DuNo = reader["DuNo"] as decimal?,
                            DuCo = reader["DuCo"] as decimal?
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 SoDuDauKy
        public async Task<IActionResult> Details(string id)
        {
            SoDuDauKy item = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM SoDuDauKy WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            item = new SoDuDauKy
                            {
                                MaTK = reader["MaTK"].ToString(),
                                DuNo = reader["DuNo"] as decimal?,
                                DuCo = reader["DuCo"] as decimal?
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

        // 📌 Thêm mới SoDuDauKy
        [HttpPost]
        public async Task<IActionResult> Create(SoDuDauKy model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO SoDuDauKy (MaTK, DuNo, DuCo) VALUES (@MaTK, @DuNo, @DuCo)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@DuNo", model.DuNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DuCo", model.DuCo ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(string id)
        {
            SoDuDauKy model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM SoDuDauKy WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new SoDuDauKy
                            {
                                MaTK = reader["MaTK"].ToString(),
                                DuNo = reader["DuNo"] as decimal?,
                                DuCo = reader["DuCo"] as decimal?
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
        public async Task<IActionResult> Edit(SoDuDauKy model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE SoDuDauKy SET DuNo = @DuNo, DuCo = @DuCo WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@DuNo", model.DuNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DuCo", model.DuCo ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa SoDuDauKy
        public async Task<IActionResult> Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM SoDuDauKy WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
