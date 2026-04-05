using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;
using System.Collections.Generic;

namespace VPWebsiteMVC.Controllers
{
    public class GBNoController : BaseController
    {
        private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

        // Hiển thị danh sách Giấy Báo
        public async Task<IActionResult> Index()
        {
            var list = new List<GiayBao>();

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT * FROM GiayBao WHERE MaCT = 'BN'", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new GiayBao
                        {
                            SoCT = reader["SoCT"].ToString(),
                            NgayCT = reader["NgayCT"] as DateTime?,
                            MaKH = reader["MaKH"].ToString(),
                            NguoiGD = reader["NguoiGD"].ToString(),
                            LyDo = reader["LyDo"].ToString(),
                            MaCT = reader["MaCT"].ToString(),
                            SoTKNHDi = reader["SoTKNHDi"].ToString(),
                            SoTKNHDen = reader["SoTKNHDen"].ToString(),
                            CTPhieu = new CTPhieu() // Khởi tạo CTPhieu cho mỗi GiayBao
                        });
                    }
                }
            }

            return View(list);
        }

        // Tạo Giấy Báo mới
        public IActionResult Create()
        {
            return View();
        }

        // Thêm Giấy Báo vào cơ sở dữ liệu
        [HttpPost]
        public async Task<IActionResult> Create(GiayBao model)
        {
            model.MaCT = "BN"; // Gán mã chứng từ BN

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert GiayBao
                        var cmd1 = new SqlCommand(@"INSERT INTO GiayBao (SoCT, NgayCT, MaKH, NguoiGD, LyDo, MaCT, SoTKNHDi, SoTKNHDen)
                                                    VALUES (@SoCT, @NgayCT, @MaKH, @NguoiGD, @LyDo, @MaCT, @SoTKNHDi, @SoTKNHDen)", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@NguoiGD", model.NguoiGD ?? "");
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaCT", model.MaCT);
                        cmd1.Parameters.AddWithValue("@SoTKNHDi", model.SoTKNHDi ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@SoTKNHDen", model.SoTKNHDen ?? (object)DBNull.Value);
                        await cmd1.ExecuteNonQueryAsync();

                        // Insert CTPhieu
                        var cmd2 = new SqlCommand(@"INSERT INTO CTPhieu (SoCT, TKNo, TKCo, NoiDung, SoTien)
                                                    VALUES (@SoCT, @TKNo, @TKCo, @NoiDung, @SoTien)", conn, tran);
                        cmd2.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd2.Parameters.AddWithValue("@TKNo", model.CTPhieu.TKNo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@TKCo", model.CTPhieu.TKCo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@NoiDung", model.LyDo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@SoTien", model.CTPhieu.SoTien ?? 0m);
                        await cmd2.ExecuteNonQueryAsync();

                        await tran.CommitAsync();
                    }
                    catch
                    {
                        await tran.RollbackAsync();
                        throw;
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // Form sửa Giấy Báo
        public async Task<IActionResult> Edit(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            GiayBao model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // Lấy thông tin GiayBao
                using (var cmd = new SqlCommand("SELECT * FROM GiayBao WHERE SoCT = @SoCT", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new GiayBao
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                NguoiGD = reader["NguoiGD"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                MaCT = reader["MaCT"].ToString(),
                                SoTKNHDi = reader["SoTKNHDi"].ToString(),
                                SoTKNHDen = reader["SoTKNHDen"].ToString(),
                                CTPhieu = new CTPhieu()
                            };
                        }
                    }
                }

                // Lấy chi tiết CTPhieu
                if (model != null)
                {
                    using (var cmd = new SqlCommand("SELECT TOP 1 * FROM CTPhieu WHERE SoCT = @SoCT", conn))
                    {
                        cmd.Parameters.AddWithValue("@SoCT", soCT);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                model.CTPhieu = new CTPhieu
                                {
                                    TKNo = reader["TKNo"].ToString(),
                                    TKCo = reader["TKCo"].ToString(),
                                    SoTien = reader["SoTien"] == DBNull.Value ? null : (decimal?)reader["SoTien"]
                                };
                            }
                        }
                    }
                }
            }

            if (model == null) return NotFound();
            return View(model);
        }

        // Cập nhật Giấy Báo
        [HttpPost]
        public async Task<IActionResult> Edit(GiayBao model)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Update Giấy Báo
                        var cmd1 = new SqlCommand(@"UPDATE GiayBao SET NgayCT = @NgayCT, MaKH = @MaKH, NguoiGD = @NguoiGD, LyDo = @LyDo, SoTKNHDi = @SoTKNHDi, SoTKNHDen = @SoTKNHDen
                                                    WHERE SoCT = @SoCT", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@NguoiGD", model.NguoiGD ?? "");
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@SoTKNHDi", model.SoTKNHDi ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@SoTKNHDen", model.SoTKNHDen ?? (object)DBNull.Value);
                        await cmd1.ExecuteNonQueryAsync();

                        // Xóa chi tiết cũ
                        var cmdDel = new SqlCommand("DELETE FROM CTPhieu WHERE SoCT = @SoCT", conn, tran);
                        cmdDel.Parameters.AddWithValue("@SoCT", model.SoCT);
                        await cmdDel.ExecuteNonQueryAsync();

                        // Insert chi tiết mới
                        var cmd2 = new SqlCommand(@"INSERT INTO CTPhieu (SoCT, TKNo, TKCo, NoiDung, SoTien)
                                                    VALUES (@SoCT, @TKNo, @TKCo, @NoiDung, @SoTien)", conn, tran);
                        cmd2.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd2.Parameters.AddWithValue("@TKNo", model.CTPhieu.TKNo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@TKCo", model.CTPhieu.TKCo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@NoiDung", model.LyDo ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@SoTien", model.CTPhieu.SoTien ?? 0m);
                        await cmd2.ExecuteNonQueryAsync();

                        await tran.CommitAsync();
                    }
                    catch
                    {
                        await tran.RollbackAsync();
                        throw;
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // Xóa Giấy Báo
        public async Task<IActionResult> Delete(string soCT)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd1 = new SqlCommand("DELETE FROM CTPhieu WHERE SoCT = @SoCT", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", soCT);
                        await cmd1.ExecuteNonQueryAsync();

                        var cmd2 = new SqlCommand("DELETE FROM GiayBao WHERE SoCT = @SoCT AND MaCT = 'BN'", conn, tran);
                        cmd2.Parameters.AddWithValue("@SoCT", soCT);
                        await cmd2.ExecuteNonQueryAsync();

                        await tran.CommitAsync();
                    }
                    catch
                    {
                        await tran.RollbackAsync();
                        throw;
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // Xem chi tiết Giấy Báo
        public async Task<IActionResult> Details(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            GiayBao model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SELECT * FROM GiayBao WHERE SoCT = @SoCT AND MaCT = 'BN'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new GiayBao
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                NguoiGD = reader["NguoiGD"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                MaCT = reader["MaCT"].ToString(),
                                SoTKNHDi = reader["SoTKNHDi"].ToString(),
                                SoTKNHDen = reader["SoTKNHDen"].ToString(),
                                CTPhieu = new CTPhieu()
                            };
                        }
                    }
                }

                // Lấy chi tiết CTPhieu
                if (model != null)
                {
                    using (var cmd = new SqlCommand("SELECT TOP 1 * FROM CTPhieu WHERE SoCT = @SoCT", conn))
                    {
                        cmd.Parameters.AddWithValue("@SoCT", soCT);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                model.CTPhieu = new CTPhieu
                                {
                                    TKNo = reader["TKNo"].ToString(),
                                    TKCo = reader["TKCo"].ToString(),
                                    SoTien = reader["SoTien"] == DBNull.Value ? null : (decimal?)reader["SoTien"]
                                };
                            }
                        }
                    }
                }
            }

            if (model == null) return NotFound();
            return View(model); // Trả về View Details.cshtml
        }

        // In Giấy Báo
        public async Task<IActionResult> Print(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            GiayBao model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SELECT * FROM GiayBao WHERE SoCT = @SoCT AND MaCT = 'BN'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new GiayBao
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                NguoiGD = reader["NguoiGD"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                MaCT = reader["MaCT"].ToString(),
                                CTPhieu = new CTPhieu()
                            };
                        }
                    }
                }

                if (model != null)
                {
                    using (var cmd = new SqlCommand("SELECT TOP 1 * FROM CTPhieu WHERE SoCT = @SoCT", conn))
                    {
                        cmd.Parameters.AddWithValue("@SoCT", soCT);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                model.CTPhieu = new CTPhieu
                                {
                                    TKNo = reader["TKNo"].ToString(),
                                    TKCo = reader["TKCo"].ToString(),
                                    SoTien = reader["SoTien"] == DBNull.Value ? null : (decimal?)reader["SoTien"]
                                };
                            }
                        }
                    }
                }
            }

            if (model == null) return NotFound();
            return View(model); // Trả về View Print.cshtml
        }
    }
}
