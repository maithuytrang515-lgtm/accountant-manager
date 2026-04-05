using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;
using System.Collections.Generic;

namespace VPWebsiteMVC.Controllers
{
    public class PhieuThuController : BaseController
    {
        private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

        // Hiển thị danh sách Phiếu Thu
        public async Task<IActionResult> Index()
        {
            var list = new List<PhieuTC>();

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT * FROM PhieuTC WHERE MaCT = 'PT'", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new PhieuTC
                        {
                            SoCT = reader["SoCT"].ToString(),
                            NgayCT = reader["NgayCT"] as DateTime?,
                            MaKH = reader["MaKH"].ToString(),
                            NguoiGD = reader["NguoiGD"].ToString(),
                            LyDo = reader["LyDo"].ToString(),
                            MaCT = reader["MaCT"].ToString(),
                        });
                    }
                }
            }

            return View(list);
        }

        // Form tạo Phiếu Thu
        public IActionResult Create()
        {
            return View();
        }

        // Thêm Phiếu Thu
        [HttpPost]
        public async Task<IActionResult> Create(PhieuTC model)
        {
            model.MaCT = "PT";

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd1 = new SqlCommand(@"INSERT INTO PhieuTC (SoCT, NgayCT, MaKH, NguoiGD, LyDo, MaCT)
                                                    VALUES (@SoCT, @NgayCT, @MaKH, @NguoiGD, @LyDo, @MaCT)", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@NguoiGD", model.NguoiGD ?? "");
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaCT", model.MaCT);
                        await cmd1.ExecuteNonQueryAsync();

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

        // Form sửa Phiếu Thu
        public async Task<IActionResult> Edit(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            PhieuTC model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SELECT * FROM PhieuTC WHERE SoCT = @SoCT AND MaCT = 'PT'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new PhieuTC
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
            return View(model);
        }

        // Cập nhật Phiếu Thu
        [HttpPost]
        public async Task<IActionResult> Edit(PhieuTC model)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd1 = new SqlCommand(@"UPDATE PhieuTC SET NgayCT = @NgayCT, MaKH = @MaKH, NguoiGD = @NguoiGD, LyDo = @LyDo
                                                    WHERE SoCT = @SoCT AND MaCT = 'PT'", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@NguoiGD", model.NguoiGD ?? "");
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? (object)DBNull.Value);
                        await cmd1.ExecuteNonQueryAsync();

                        var cmdDel = new SqlCommand("DELETE FROM CTPhieu WHERE SoCT = @SoCT", conn, tran);
                        cmdDel.Parameters.AddWithValue("@SoCT", model.SoCT);
                        await cmdDel.ExecuteNonQueryAsync();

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

        // Xóa Phiếu Thu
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

                        var cmd2 = new SqlCommand("DELETE FROM PhieuTC WHERE SoCT = @SoCT AND MaCT = 'PT'", conn, tran);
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

        // Xem chi tiết Phiếu Thu
        public async Task<IActionResult> Details(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            PhieuTC model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var cmd = new SqlCommand("SELECT * FROM PhieuTC WHERE SoCT = @SoCT AND MaCT = 'PT'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new PhieuTC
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
            return View(model);
        }

        // In Phiếu Thu
        public async Task<IActionResult> Print(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            PhieuTC model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // Lấy phiếu chính với MaCT = "PT" cho Phiếu Thu
                using (var cmd = new SqlCommand("SELECT * FROM PhieuTC WHERE SoCT = @SoCT AND MaCT = 'PT'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new PhieuTC
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                NguoiGD = reader["NguoiGD"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                MaCT = reader["MaCT"].ToString(),
                                CTPhieu = new CTPhieu() // Tạo đối tượng CTPhieu
                            };
                        }
                    }
                }

                // Lấy chi tiết của Phiếu Thu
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
