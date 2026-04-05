using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class DMTKController : BaseController
    {
        // 📌 Lấy danh sách tất cả DMTK
        public async Task<IActionResult> Index()
        {
            var list = new List<DMTK>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMTK", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new DMTK
                        {
                            MaTK = reader["MaTK"].ToString(),
                            TenTK = reader["TenTK"]?.ToString(),
                            TKCapTren = reader["TKCapTren"]?.ToString(),
                            CapTK = reader["CapTK"] as int?
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 DMTK
        public async Task<IActionResult> Details(string id)
        {
            DMTK dmtk = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMTK WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            dmtk = new DMTK
                            {
                                MaTK = reader["MaTK"].ToString(),
                                TenTK = reader["TenTK"]?.ToString(),
                                TKCapTren = reader["TKCapTren"]?.ToString(),
                                CapTK = reader["CapTK"] as int?
                            };
                        }
                    }
                }
            }

            if (dmtk == null)
            {
                return NotFound();
            }

            return View(dmtk);
        }

        // 📌 Hiển thị form thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // 📌 Thêm mới DMTK
        [HttpPost]
        public async Task<IActionResult> Create(DMTK model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO DMTK (MaTK, TenTK, TKCapTren, CapTK) VALUES (@MaTK, @TenTK, @TKCapTren, @CapTK)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@TenTK", model.TenTK ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TKCapTren", model.TKCapTren ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CapTK", model.CapTK ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(string id)
        {
            DMTK model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DMTK WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new DMTK
                            {
                                MaTK = reader["MaTK"].ToString(),
                                TenTK = reader["TenTK"]?.ToString(),
                                TKCapTren = reader["TKCapTren"]?.ToString(),
                                CapTK = reader["CapTK"] as int?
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
        public async Task<IActionResult> Edit(DMTK model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE DMTK SET TenTK = @TenTK, TKCapTren = @TKCapTren, CapTK = @CapTK WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@TenTK", model.TenTK ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TKCapTren", model.TKCapTren ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CapTK", model.CapTK ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa DMTK
        public async Task<IActionResult> Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM DMTK WHERE MaTK = @MaTK", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
