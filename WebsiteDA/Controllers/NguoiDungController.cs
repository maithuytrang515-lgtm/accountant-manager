using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

        public async Task<IActionResult> Index()
        {
            List<NguoiDung> list = new();
            using SqlConnection conn = new(_connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new("SELECT * FROM NguoiDung", conn);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new NguoiDung
                {
                    TenDN = reader["TenDN"].ToString(),
                    MatKhau = reader["MatKhau"].ToString(),
                    TenNguoiDung = reader["TenNguoiDung"].ToString(),
                    Quyen = reader["Quyen"] as int?
                });
            }

            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(NguoiDung model)
        {
            using SqlConnection conn = new(_connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new("INSERT INTO NguoiDung (TenDN, MatKhau, TenNguoiDung, Quyen) VALUES (@TenDN, @MatKhau, @TenNguoiDung, @Quyen)", conn);
            cmd.Parameters.AddWithValue("@TenDN", model.TenDN);
            cmd.Parameters.AddWithValue("@MatKhau", model.MatKhau);
            cmd.Parameters.AddWithValue("@TenNguoiDung", model.TenNguoiDung);
            cmd.Parameters.AddWithValue("@Quyen", model.Quyen ?? (object)DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string tenDN)
        {
            NguoiDung model = null;

            using SqlConnection conn = new(_connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new("SELECT * FROM NguoiDung WHERE TenDN = @TenDN", conn);
            cmd.Parameters.AddWithValue("@TenDN", tenDN);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                model = new NguoiDung
                {
                    TenDN = reader["TenDN"].ToString(),
                    MatKhau = reader["MatKhau"].ToString(),
                    TenNguoiDung = reader["TenNguoiDung"].ToString(),
                    Quyen = reader["Quyen"] as int?
                };
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(NguoiDung model)
        {
            using SqlConnection conn = new(_connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new("UPDATE NguoiDung SET MatKhau = @MatKhau, TenNguoiDung = @TenNguoiDung, Quyen = @Quyen WHERE TenDN = @TenDN", conn);
            cmd.Parameters.AddWithValue("@TenDN", model.TenDN);
            cmd.Parameters.AddWithValue("@MatKhau", model.MatKhau);
            cmd.Parameters.AddWithValue("@TenNguoiDung", model.TenNguoiDung);
            cmd.Parameters.AddWithValue("@Quyen", model.Quyen ?? (object)DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string tenDN)
        {
            using SqlConnection conn = new(_connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new("DELETE FROM NguoiDung WHERE TenDN = @TenDN", conn);
            cmd.Parameters.AddWithValue("@TenDN", tenDN);
            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction("Index");
        }
    }
}
