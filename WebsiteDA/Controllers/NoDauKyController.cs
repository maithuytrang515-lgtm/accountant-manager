using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class NoDauKyController : BaseController
    {
        // 📌 Lấy danh sách tất cả NoDauKy
        public async Task<IActionResult> Index()
        {
            var list = new List<NoDauKy>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NoDauKy", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new NoDauKy
                        {
                            Id = (int)reader["Id"],
                            MaTK = reader["MaTK"].ToString(),
                            MaKH = reader["MaKH"].ToString(),
                            DuNo = reader["DuNo"] as decimal?,
                            DuCo = reader["DuCo"] as decimal?
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 NoDauKy
        public async Task<IActionResult> Details(int id)
        {
            NoDauKy item = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NoDauKy WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            item = new NoDauKy
                            {
                                Id = (int)reader["Id"],
                                MaTK = reader["MaTK"].ToString(),
                                MaKH = reader["MaKH"].ToString(),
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

        // 📌 Thêm mới NoDauKy
        [HttpPost]
        public async Task<IActionResult> Create(NoDauKy model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO NoDauKy (MaTK, MaKH, DuNo, DuCo) VALUES (@MaTK, @MaKH, @DuNo, @DuCo)", conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@MaKH", model.MaKH);
                    cmd.Parameters.AddWithValue("@DuNo", model.DuNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DuCo", model.DuCo ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(int id)
        {
            NoDauKy model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM NoDauKy WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new NoDauKy
                            {
                                Id = (int)reader["Id"],
                                MaTK = reader["MaTK"].ToString(),
                                MaKH = reader["MaKH"].ToString(),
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
        public async Task<IActionResult> Edit(NoDauKy model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE NoDauKy SET MaTK = @MaTK, MaKH = @MaKH, DuNo = @DuNo, DuCo = @DuCo WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@MaTK", model.MaTK);
                    cmd.Parameters.AddWithValue("@MaKH", model.MaKH);
                    cmd.Parameters.AddWithValue("@DuNo", model.DuNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DuCo", model.DuCo ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa NoDauKy
        public async Task<IActionResult> Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM NoDauKy WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
