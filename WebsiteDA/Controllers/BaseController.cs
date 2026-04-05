using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

// BaseController: cung cấp ViewBag chung cho tất cả các controller kế thừa.
// Lý do tập trung ở đây: tránh lặp code truy vấn danh mục ở mỗi controller.
public class BaseController : Controller
{
    private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Truyền các danh sách vào ViewBag để các View có thể dùng dropdown
        ViewBag.DMTKList    = await GetDMTKList();         // Danh mục tài khoản kế toán
        ViewBag.DMKHList    = await GetDMKHList();         // Danh mục khách hàng / nhà cung cấp (bảng DMKH trong KTCongNo)
        ViewBag.DMHHList    = await GetDMHHList();         // Danh mục mã hàng hóa
        ViewBag.DVTList     = await GetDVTList();          // Danh mục MaHH - TenHH - DVT
        ViewBag.DMKhoList   = new List<SelectListItem>();  // KTCongNo không có bảng DMKho → list rỗng, tránh crash
        ViewBag.NganHangList    = await GetNganHangList();     // Danh mục ngân hàng
        ViewBag.TaiKhoanNHList  = await GetTaiKhoanNHList();   // Danh mục tài khoản ngân hàng
        ViewBag.NCCAddresses    = await GetKHAddresses();       // Địa chỉ khách hàng (từ DMKH)
        ViewBag.MaHHList        = await GetMaHHList();          // MaHH - TenHH
        ViewBag.DVTListOnly     = await GetOnlyDVTList();       // DVT riêng lẻ
        ViewBag.DiaChiList      = await GetDiaChiList();        // MaKH - DiaChi
        ViewBag.DienThoaiList   = await GetDienThoaiList();    // MaKH - DienThoai

        await next();
    }

    // Danh mục tài khoản kế toán từ bảng DMTK
    private async Task<List<SelectListItem>> GetDMTKList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaTK, TenTK FROM DMTK ORDER BY MaTK", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaTK"].ToString(),
                            Text  = $"{reader["MaTK"]} - {reader["TenTK"]}"
                        });
                    }
                }
            }
        }
        catch { /* Nếu lỗi kết nối, trả về list rỗng để tránh crash toàn trang */ }
        return list;
    }

    // ===========================================================
    // LÝ DO ĐỔI: KTCongNo không có bảng DMNCC.
    // Bảng thống nhất khách hàng / nhà cung cấp trong KTCongNo là DMKH.
    // Cột TenNCC đã được thay bằng TenKH.
    // ===========================================================
    private async Task<List<SelectListItem>> GetDMKHList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaKH, TenKH FROM DMKH ORDER BY MaKH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaKH"].ToString(),
                            Text  = $"{reader["MaKH"]} - {reader["TenKH"]}"
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Địa chỉ khách hàng từ bảng DMKH
    // LÝ DO: Trước đây dùng DMNCC.DiaChi, nay đổi sang DMKH.DiaChi
    private async Task<Dictionary<string, string>> GetKHAddresses()
    {
        var addresses = new Dictionary<string, string>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaKH, DiaChi FROM DMKH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var maKH    = reader["MaKH"].ToString();
                        var diaChi  = reader["DiaChi"]?.ToString() ?? "";
                        if (!addresses.ContainsKey(maKH))
                            addresses[maKH] = diaChi;
                    }
                }
            }
        }
        catch { }
        return addresses;
    }

    // Danh mục mã hàng hóa (chỉ MaHH) từ bảng DMHH
    private async Task<List<SelectListItem>> GetDMHHList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaHH FROM DMHH ORDER BY MaHH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var maHH = reader["MaHH"].ToString();
                        list.Add(new SelectListItem { Value = maHH, Text = maHH });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Danh mục hàng hóa đầy đủ MaHH - TenHH - DVT
    private async Task<List<SelectListItem>> GetDVTList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaHH, TenHH, DVT FROM DMHH ORDER BY MaHH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaHH"].ToString(),
                            Text  = $"{reader["MaHH"]} - {reader["TenHH"]} - {reader["DVT"]}"
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Danh mục ngân hàng
    private async Task<List<SelectListItem>> GetNganHangList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaNH, TenNH FROM NganHang ORDER BY MaNH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaNH"].ToString(),
                            Text  = $"{reader["MaNH"]} - {reader["TenNH"]}"
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Danh mục tài khoản ngân hàng
    private async Task<List<SelectListItem>> GetTaiKhoanNHList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT SoTKNH, ChuTaiKhoan, MaNH FROM TaiKhoanNH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["SoTKNH"].ToString(),
                            Text  = $"{reader["SoTKNH"]} - {reader["ChuTaiKhoan"]} - {reader["MaNH"]}"
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Danh mục MaHH - TenHH (cho dropdown chọn hàng hóa trong form nhập liệu)
    private async Task<List<SelectListItem>> GetMaHHList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaHH, TenHH FROM DMHH ORDER BY MaHH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaHH"].ToString(),
                            Text  = $"{reader["MaHH"]} - {reader["TenHH"]}"
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Chỉ lấy DVT (đơn vị tính) theo MaHH — dùng để tự động điền DVT khi chọn hàng hóa
    private async Task<List<SelectListItem>> GetOnlyDVTList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaHH, DVT FROM DMHH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaHH"].ToString(),
                            Text  = reader["DVT"].ToString()
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Lấy địa chỉ theo MaKH — đã đổi từ DMNCC sang DMKH
    private async Task<List<SelectListItem>> GetDiaChiList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaKH, DiaChi FROM DMKH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaKH"].ToString(),
                            Text  = reader["DiaChi"]?.ToString() ?? ""
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }

    // Lấy điện thoại theo MaKH — đã đổi từ DMNCC sang DMKH
    private async Task<List<SelectListItem>> GetDienThoaiList()
    {
        var list = new List<SelectListItem>();
        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand("SELECT MaKH, DienThoai FROM DMKH", conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["MaKH"].ToString(),
                            Text  = reader["DienThoai"]?.ToString() ?? ""
                        });
                    }
                }
            }
        }
        catch { }
        return list;
    }
}
