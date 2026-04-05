using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;

namespace VPWebsiteMVC.Controllers
{
    // HDHHController: Quản lý Hóa Đơn Hàng Hóa (bán hàng)
    // Tương tác với 2 bảng trong KTCongNo:
    //   - HDHH  : header hóa đơn bán hàng
    //   - CTHoaDon: chi tiết hàng hóa của hóa đơn
    // LÝ DO dùng raw SQL thay vì VPConnectDB.LoadData:
    //   f_Relation() trong VPConnectDB chỉ biết các bảng đã được cấu hình trong DMCT.
    //   Nếu HDHH chưa có trong DMCT thì LoadData sẽ không hoạt động.
    //   Raw SQL an toàn hơn và dễ kiểm soát hơn.
    public class HDHHController : BaseController
    {
        private readonly string _conn = VPConnectDB.ConnectDB.strcon();

        // =====================================================
        // INDEX: Danh sách tất cả hóa đơn bán hàng
        // =====================================================
        public async Task<IActionResult> Index()
        {
            var list = new List<HDHH>();
            try
            {
                using var conn = new SqlConnection(_conn);
                await conn.OpenAsync();
                var sql = @"
                    SELECT H.*, K.TenKH
                    FROM HDHH H
                    LEFT JOIN DMKH K ON K.MaKH = H.MaKH
                    ORDER BY H.NgayCT DESC, H.SoCT DESC";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    list.Add(MapHDHH(reader));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi tải danh sách: " + ex.Message;
            }
            return View(list);
        }

        // =====================================================
        // DETAILS: Chi tiết 1 hóa đơn
        // =====================================================
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var hd = await GetHDHHById(id);
            if (hd == null) return NotFound();
            return View(hd);
        }

        // =====================================================
        // CREATE GET: Hiện form thêm mới
        // =====================================================
        public IActionResult Create()
        {
            // Tạo số CT mặc định: BH + ngày hôm nay
            var model = new HDHH
            {
                NgayCT   = DateTime.Today,
                MaCT     = "BH",
                ThueSuat = 10,
                HTTT     = "TM"
            };
            return View(model);
        }

        // =====================================================
        // CREATE POST: Lưu hóa đơn mới
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HDHH model,
            List<string>? MaHH, List<decimal?>? SoLuong, List<decimal?>? DonGia, List<decimal?>? ThanhTien)
        {
            if (string.IsNullOrWhiteSpace(model.SoCT))
            {
                ModelState.AddModelError("SoCT", "Số chứng từ không được để trống");
                return View(model);
            }

            try
            {
                using var conn = new SqlConnection(_conn);
                await conn.OpenAsync();

                // LÝ DO dùng Transaction: đảm bảo HDHH và CTHoaDon được lưu đồng bộ.
                // Nếu insert CTHoaDon thất bại, toàn bộ sẽ rollback về trạng thái ban đầu.
                using var tran = conn.BeginTransaction();
                try
                {
                    // 1. Insert header HDHH
                    var sqlHeader = @"
                        INSERT INTO HDHH (SoCT, NgayCT, MaKH, TKNoThanhToan, TKCoDoanhThu, TKCoThue,
                            HanTT, TienThanhToan, TienDoanhThu, ThueSuat, TienThue,
                            HTTT, TienCK, TyLeCK, TKChietKhau, DienGiai, MaCT)
                        VALUES (@SoCT, @NgayCT, @MaKH, @TKNoThanhToan, @TKCoDoanhThu, @TKCoThue,
                            @HanTT, @TienThanhToan, @TienDoanhThu, @ThueSuat, @TienThue,
                            @HTTT, @TienCK, @TyLeCK, @TKChietKhau, @DienGiai, @MaCT)";
                    using (var cmd = new SqlCommand(sqlHeader, conn, tran))
                    {
                        BindHDHHParams(cmd, model);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // 2. Insert chi tiết CTHoaDon (mỗi dòng hàng hóa)
                    if (MaHH != null)
                    {
                        for (int i = 0; i < MaHH.Count; i++)
                        {
                            if (string.IsNullOrWhiteSpace(MaHH[i])) continue;
                            var sqlCT = @"
                                INSERT INTO CTHoaDon (SoCT, MaHH, SoLuong, DonGia, ThanhTien)
                                VALUES (@SoCT, @MaHH, @SoLuong, @DonGia, @ThanhTien)";
                            using var cmdCT = new SqlCommand(sqlCT, conn, tran);
                            cmdCT.Parameters.AddWithValue("@SoCT",       model.SoCT);
                            cmdCT.Parameters.AddWithValue("@MaHH",       MaHH[i]);
                            cmdCT.Parameters.AddWithValue("@SoLuong",    (object?)SoLuong?[i]   ?? DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@DonGia",     (object?)DonGia?[i]    ?? DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@ThanhTien",  (object?)ThanhTien?[i] ?? DBNull.Value);
                            await cmdCT.ExecuteNonQueryAsync();
                        }
                    }

                    tran.Commit();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi lưu dữ liệu: " + ex.Message);
                return View(model);
            }
        }

        // =====================================================
        // EDIT GET: Hiện form sửa
        // =====================================================
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var hd = await GetHDHHById(id);
            if (hd == null) return NotFound();
            return View(hd);
        }

        // =====================================================
        // EDIT POST: Cập nhật hóa đơn
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HDHH model,
            List<string>? MaHH, List<decimal?>? SoLuong, List<decimal?>? DonGia, List<decimal?>? ThanhTien)
        {
            try
            {
                using var conn = new SqlConnection(_conn);
                await conn.OpenAsync();
                using var tran = conn.BeginTransaction();
                try
                {
                    // 1. Cập nhật header HDHH
                    var sqlUpdate = @"
                        UPDATE HDHH SET
                            NgayCT = @NgayCT, MaKH = @MaKH,
                            TKNoThanhToan = @TKNoThanhToan, TKCoDoanhThu = @TKCoDoanhThu, TKCoThue = @TKCoThue,
                            HanTT = @HanTT, TienThanhToan = @TienThanhToan, TienDoanhThu = @TienDoanhThu,
                            ThueSuat = @ThueSuat, TienThue = @TienThue, HTTT = @HTTT,
                            TienCK = @TienCK, TyLeCK = @TyLeCK, TKChietKhau = @TKChietKhau,
                            DienGiai = @DienGiai, MaCT = @MaCT
                        WHERE SoCT = @SoCT";
                    using (var cmd = new SqlCommand(sqlUpdate, conn, tran))
                    {
                        BindHDHHParams(cmd, model);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // 2. Xóa CTHoaDon cũ rồi insert lại (approach đơn giản và an toàn)
                    // LÝ DO: Việc xác định dòng nào bị sửa / xóa / thêm rất phức tạp
                    //        khi form gửi danh sách. Delete-all + re-insert đảm bảo đồng bộ.
                    using (var cmdDel = new SqlCommand("DELETE FROM CTHoaDon WHERE SoCT = @SoCT", conn, tran))
                    {
                        cmdDel.Parameters.AddWithValue("@SoCT", model.SoCT);
                        await cmdDel.ExecuteNonQueryAsync();
                    }

                    if (MaHH != null)
                    {
                        for (int i = 0; i < MaHH.Count; i++)
                        {
                            if (string.IsNullOrWhiteSpace(MaHH[i])) continue;
                            var sqlCT = @"
                                INSERT INTO CTHoaDon (SoCT, MaHH, SoLuong, DonGia, ThanhTien)
                                VALUES (@SoCT, @MaHH, @SoLuong, @DonGia, @ThanhTien)";
                            using var cmdCT = new SqlCommand(sqlCT, conn, tran);
                            cmdCT.Parameters.AddWithValue("@SoCT",       model.SoCT);
                            cmdCT.Parameters.AddWithValue("@MaHH",       MaHH[i]);
                            cmdCT.Parameters.AddWithValue("@SoLuong",    (object?)SoLuong?[i]   ?? DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@DonGia",     (object?)DonGia?[i]    ?? DBNull.Value);
                            cmdCT.Parameters.AddWithValue("@ThanhTien",  (object?)ThanhTien?[i] ?? DBNull.Value);
                            await cmdCT.ExecuteNonQueryAsync();
                        }
                    }

                    tran.Commit();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
                return View(model);
            }
        }

        // =====================================================
        // DELETE POST: Xóa hóa đơn
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                using var conn = new SqlConnection(_conn);
                await conn.OpenAsync();
                using var tran = conn.BeginTransaction();
                try
                {
                    // Xóa CTHoaDon trước (ràng buộc FK), rồi mới xóa HDHH
                    using (var cmd = new SqlCommand("DELETE FROM CTHoaDon WHERE SoCT = @SoCT", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@SoCT", id);
                        await cmd.ExecuteNonQueryAsync();
                    }
                    using (var cmd = new SqlCommand("DELETE FROM HDHH WHERE SoCT = @SoCT", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@SoCT", id);
                        await cmd.ExecuteNonQueryAsync();
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // PRINT: In hóa đơn
        // =====================================================
        public async Task<IActionResult> Print(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var hd = await GetHDHHById(id);
            if (hd == null) return NotFound();
            return View(hd);
        }

        // =====================================================
        // Helper: Lấy HDHH theo SoCT (kèm CTHoaDon)
        // =====================================================
        private async Task<HDHH?> GetHDHHById(string soCT)
        {
            HDHH? hd = null;
            using var conn = new SqlConnection(_conn);
            await conn.OpenAsync();

            // Header + TenKH, DiaChi từ DMKH
            var sqlH = @"
                SELECT H.*, K.TenKH, K.DiaChi
                FROM HDHH H
                LEFT JOIN DMKH K ON K.MaKH = H.MaKH
                WHERE H.SoCT = @SoCT";
            using (var cmd = new SqlCommand(sqlH, conn))
            {
                cmd.Parameters.AddWithValue("@SoCT", soCT);
                using var r = await cmd.ExecuteReaderAsync();
                if (await r.ReadAsync())
                    hd = MapHDHH(r);
            }

            if (hd == null) return null;

            // Chi tiết CTHoaDon kèm TenHH, DVT từ DMHH
            var sqlCT = @"
                SELECT C.*, H.TenHH, H.DVT
                FROM CTHoaDon C
                LEFT JOIN DMHH H ON H.MaHH = C.MaHH
                WHERE C.SoCT = @SoCT
                ORDER BY C.Id";
            using (var cmd = new SqlCommand(sqlCT, conn))
            {
                cmd.Parameters.AddWithValue("@SoCT", soCT);
                using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    hd.ChiTietHoaDon.Add(new CTHoaDon
                    {
                        Id         = (int)r["Id"],
                        SoCT       = r["SoCT"].ToString()!,
                        MaHH       = r["MaHH"].ToString()!,
                        SoLuong    = r["SoLuong"] as decimal?,
                        DonGia     = r["DonGia"]  as decimal?,
                        ThanhTien  = r["ThanhTien"] as decimal?,
                        TenHH      = r["TenHH"]?.ToString(),
                        DVT        = r["DVT"]?.ToString()
                    });
                }
            }
            return hd;
        }

        // Helper: Map SqlDataReader → HDHH object
        private static HDHH MapHDHH(SqlDataReader r)
        {
            return new HDHH
            {
                SoCT            = r["SoCT"].ToString()!,
                NgayCT          = r["NgayCT"] as DateTime?,
                MaKH            = r["MaKH"]?.ToString(),
                TKNoThanhToan   = r["TKNoThanhToan"]?.ToString(),
                TKCoDoanhThu    = r["TKCoDoanhThu"]?.ToString(),
                TKCoThue        = r["TKCoThue"]?.ToString(),
                HanTT           = r.TryGetDecimal("HanTT"),
                TienThanhToan   = r.TryGetDecimal("TienThanhToan"),
                TienDoanhThu    = r.TryGetDecimal("TienDoanhThu"),
                ThueSuat        = r.TryGetDecimal("ThueSuat"),
                TienThue        = r.TryGetDecimal("TienThue"),
                HTTT            = r["HTTT"]?.ToString(),
                TienCK          = r.TryGetDecimal("TienCK"),
                TyLeCK          = r.TryGetDecimal("TyLeCK"),
                TKChietKhau     = r["TKChietKhau"]?.ToString(),
                DienGiai        = r["DienGiai"]?.ToString(),
                MaCT            = r["MaCT"]?.ToString(),
                // Các cột JOIN (nullable)
                TenKH           = HasColumn(r, "TenKH") ? r["TenKH"]?.ToString() : null,
                DiaChi          = HasColumn(r, "DiaChi") ? r["DiaChi"]?.ToString() : null,
            };
        }

        // Helper: Bind parameters cho INSERT/UPDATE HDHH
        private static void BindHDHHParams(SqlCommand cmd, HDHH m)
        {
            cmd.Parameters.AddWithValue("@SoCT",            m.SoCT);
            cmd.Parameters.AddWithValue("@NgayCT",          (object?)m.NgayCT         ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MaKH",            (object?)m.MaKH           ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TKNoThanhToan",   (object?)m.TKNoThanhToan  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TKCoDoanhThu",    (object?)m.TKCoDoanhThu   ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TKCoThue",        (object?)m.TKCoThue       ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@HanTT",           (object?)m.HanTT          ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TienThanhToan",   (object?)m.TienThanhToan  ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TienDoanhThu",    (object?)m.TienDoanhThu   ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ThueSuat",        (object?)m.ThueSuat       ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TienThue",        (object?)m.TienThue       ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@HTTT",            m.HTTT ?? "");
            cmd.Parameters.AddWithValue("@TienCK",          (object?)m.TienCK         ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TyLeCK",          (object?)m.TyLeCK         ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TKChietKhau",     m.TKChietKhau ?? "");
            cmd.Parameters.AddWithValue("@DienGiai",        m.DienGiai ?? "");
            cmd.Parameters.AddWithValue("@MaCT",            m.MaCT ?? "BH");
        }

        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            try { return reader.GetOrdinal(columnName) >= 0; }
            catch { return false; }
        }
    }

    // Extension method: đọc decimal nullable từ SqlDataReader an toàn
    public static class SqlReaderExtensions
    {
        public static decimal? TryGetDecimal(this SqlDataReader r, string col)
        {
            try
            {
                int idx = r.GetOrdinal(col);
                return r.IsDBNull(idx) ? null : r.GetDecimal(idx);
            }
            catch { return null; }
        }
    }
}
