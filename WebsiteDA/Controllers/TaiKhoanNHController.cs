using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class TaiKhoanNHController : BaseController
    {
        // 📌 Lấy danh sách tất cả tài khoản NH
        public async Task<IActionResult> Index()
        {
            var list = new List<TaiKhoanNH>();

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TaiKhoanNH", conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new TaiKhoanNH
                        {
                            SoTKNH = reader["SoTKNH"].ToString(),
                            ChuTaiKhoan = reader["ChuTaiKhoan"].ToString(),
                            ChiNhanh = reader["ChiNhanh"].ToString(),
                            MaNH = reader["MaNH"]?.ToString()
                        });
                    }
                }
            }

            return View(list);
        }

        // 📌 Hiển thị chi tiết 1 tài khoản NH
        public async Task<IActionResult> Details(string id)
        {
            TaiKhoanNH item = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TaiKhoanNH WHERE SoTKNH = @SoTKNH", conn))
                {
                    cmd.Parameters.AddWithValue("@SoTKNH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            item = new TaiKhoanNH
                            {
                                SoTKNH = reader["SoTKNH"].ToString(),
                                ChuTaiKhoan = reader["ChuTaiKhoan"].ToString(),
                                ChiNhanh = reader["ChiNhanh"].ToString(),
                                MaNH = reader["MaNH"]?.ToString()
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

        // 📌 Thêm mới tài khoản NH
        [HttpPost]
        public async Task<IActionResult> Create(TaiKhoanNH model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO TaiKhoanNH (SoTKNH, ChuTaiKhoan, ChiNhanh, MaNH) VALUES (@SoTKNH, @ChuTaiKhoan, @ChiNhanh, @MaNH)", conn))
                {
                    cmd.Parameters.AddWithValue("@SoTKNH", model.SoTKNH);
                    cmd.Parameters.AddWithValue("@ChuTaiKhoan", model.ChuTaiKhoan);
                    cmd.Parameters.AddWithValue("@ChiNhanh", model.ChiNhanh);
                    cmd.Parameters.AddWithValue("@MaNH", model.MaNH ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Hiển thị form sửa
        public async Task<IActionResult> Edit(string id)
        {
            TaiKhoanNH model = null;

            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TaiKhoanNH WHERE SoTKNH = @SoTKNH", conn))
                {
                    cmd.Parameters.AddWithValue("@SoTKNH", id);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new TaiKhoanNH
                            {
                                SoTKNH = reader["SoTKNH"].ToString(),
                                ChuTaiKhoan = reader["ChuTaiKhoan"].ToString(),
                                ChiNhanh = reader["ChiNhanh"].ToString(),
                                MaNH = reader["MaNH"]?.ToString()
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
        public async Task<IActionResult> Edit(TaiKhoanNH model)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("UPDATE TaiKhoanNH SET ChuTaiKhoan = @ChuTaiKhoan, ChiNhanh = @ChiNhanh, MaNH = @MaNH WHERE SoTKNH = @SoTKNH", conn))
                {
                    cmd.Parameters.AddWithValue("@SoTKNH", model.SoTKNH);
                    cmd.Parameters.AddWithValue("@ChuTaiKhoan", model.ChuTaiKhoan);
                    cmd.Parameters.AddWithValue("@ChiNhanh", model.ChiNhanh);
                    cmd.Parameters.AddWithValue("@MaNH", model.MaNH ?? (object)DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }

        // 📌 Xóa tài khoản NH
        public async Task<IActionResult> Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(VPConnectDB.ConnectDB.strcon()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM TaiKhoanNH WHERE SoTKNH = @SoTKNH", conn))
                {
                    cmd.Parameters.AddWithValue("@SoTKNH", id);
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
