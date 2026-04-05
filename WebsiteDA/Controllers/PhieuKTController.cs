using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;
using System.Collections.Generic;

namespace VPWebsiteMVC.Controllers
{
    public class PhieuKTController : BaseController
    {
        private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

        // Hiển thị danh sách Phiếu Kế Toán
        public async Task<IActionResult> Index()
        {
            var list = new List<PhieuKT>();

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT * FROM PhieuKT WHERE MaCT = 'KT'", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new PhieuKT
                        {
                            SoCT = reader["SoCT"].ToString(),
                            NgayCT = reader["NgayCT"] as DateTime?,
                            MaKH = reader["MaKH"].ToString(),
                            LyDo = reader["LyDo"].ToString(),
                            CTLQ = reader["CTLQ"]?.ToString() ?? "",  // Gán chuỗi rỗng nếu CTLQ là null
                            MaCT = reader["MaCT"].ToString(),
                            CTPhieu = new CTPhieu() // Khởi tạo CTPhieu cho mỗi PhiếuKT
                        });
                    }
                }
            }

            return View(list);
        }

        // Tạo Phiếu Kế Toán mới
        public IActionResult Create()
        {
            return View();
        }

        // Thêm Phiếu Kế Toán vào cơ sở dữ liệu
        [HttpPost]
        public async Task<IActionResult> Create(PhieuKT model)
        {
            model.MaCT = "KT"; // Gán mã chứng từ KT
            model.CTLQ = model.CTLQ ?? "";  // Nếu CTLQ là null thì gán "" cho nó

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert Phiếu Kế Toán
                        var cmd1 = new SqlCommand(@"INSERT INTO PhieuKT (SoCT, NgayCT, MaKH, LyDo, MaCT, CTLQ)
                                                    VALUES (@SoCT, @NgayCT, @MaKH, @LyDo, @MaCT, @CTLQ)", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? "");
                        cmd1.Parameters.AddWithValue("@MaCT", model.MaCT);
                        cmd1.Parameters.AddWithValue("@CTLQ", model.CTLQ);  // Dùng giá trị CTLQ đã được gán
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

        // Sửa Phiếu Kế Toán
        public async Task<IActionResult> Edit(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            PhieuKT model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // Lấy thông tin Phiếu Kế Toán
                using (var cmd = new SqlCommand("SELECT * FROM PhieuKT WHERE SoCT = @SoCT", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new PhieuKT
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                CTLQ = reader["CTLQ"]?.ToString() ?? "",  // Gán chuỗi rỗng nếu CTLQ là null
                                MaCT = reader["MaCT"].ToString(),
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

        // Cập nhật Phiếu Kế Toán
        [HttpPost]
        public async Task<IActionResult> Edit(PhieuKT model)
        {
            model.CTLQ = model.CTLQ ?? ""; // Nếu CTLQ là null thì gán "" cho nó

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Update Phiếu Kế Toán
                        var cmd1 = new SqlCommand(@"UPDATE PhieuKT SET NgayCT = @NgayCT, MaKH = @MaKH, LyDo = @LyDo, CTLQ = @CTLQ
                                                    WHERE SoCT = @SoCT", conn, tran);
                        cmd1.Parameters.AddWithValue("@SoCT", model.SoCT);
                        cmd1.Parameters.AddWithValue("@NgayCT", model.NgayCT ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@MaKH", model.MaKH ?? (object)DBNull.Value);
                        cmd1.Parameters.AddWithValue("@LyDo", model.LyDo ?? "");
                        cmd1.Parameters.AddWithValue("@CTLQ", model.CTLQ);  // Dùng giá trị CTLQ đã được gán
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

        // Xóa Phiếu Kế Toán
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

                        var cmd2 = new SqlCommand("DELETE FROM PhieuKT WHERE SoCT = @SoCT AND MaCT = 'KT'", conn, tran);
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

        // Xem chi tiết Phiếu Kế Toán
        public async Task<IActionResult> Details(string soCT)
        {
            if (string.IsNullOrEmpty(soCT)) return NotFound();

            PhieuKT model = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // Lấy thông tin Phiếu Kế Toán từ bảng PhieuKT
                using (var cmd = new SqlCommand("SELECT * FROM PhieuKT WHERE SoCT = @SoCT AND MaCT = 'KT'", conn))
                {
                    cmd.Parameters.AddWithValue("@SoCT", soCT);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            model = new PhieuKT
                            {
                                SoCT = reader["SoCT"].ToString(),
                                NgayCT = reader["NgayCT"] as DateTime?,
                                MaKH = reader["MaKH"].ToString(),
                                LyDo = reader["LyDo"].ToString(),
                                MaCT = reader["MaCT"].ToString(),
                                CTLQ = reader["CTLQ"]?.ToString() ?? "", // Nếu CTLQ là null thì gán ""
                                CTPhieu = new CTPhieu() // Khởi tạo CTPhieu cho mỗi PhiếuKT
                            };
                        }
                    }
                }

                // Lấy thông tin chi tiết CTPhieu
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
    }
}
