using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using VPWebsiteMVC.Models;
using VPConnectDB.Models;

namespace VPWebsiteMVC.Controllers
{
    public class HoaDonMuaHangController : BaseController
    {
        private readonly string _connectionString = VPConnectDB.ConnectDB.strcon();

        // HIỂN THỊ DANH SÁCH HÓA ĐƠN
        public async Task<IActionResult> Index()
        {
            List<HoaDonMuaHang> danhSachHoaDon = new List<HoaDonMuaHang>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                HeThong.P_ThamSo = VPConnectDB.Csharps.LoadData.GetDataFromDB<List<VPConnectDB.Models.N0Para>>("SELECT * FROM f_Relation() As T1", out HeThong.P_ThongBao)
                        .Where(m => m.TblMaster == "HoaDonMuaHang").FirstOrDefault();

                HeThong.P_ThamSo.MaCT = "MH"; // Mã chứng từ của hóa đơn mua hàng

                danhSachHoaDon = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<HoaDonMuaHang>>("SELECT * FROM " + HeThong.P_ThamSo.TblMaster + " As T1", out HeThong.P_ThongBao).ToList();

                return View(danhSachHoaDon);
            }
        }

        // HIỂN THỊ FORM THÊM HÓA ĐƠN
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(HoaDonMuaHang hoaDon, List<CTHoaDonMuaHang> chiTietHoaDon)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    var P_HoaDon = new List<HoaDonMuaHang>();

                    // Gán MaCT và kiểm tra các trường string
                    hoaDon.MaCT = "MH";
                    hoaDon.HTTT ??= "";
                    hoaDon.TKNoHang ??= "";
                    hoaDon.TKNoThue ??= "";
                    hoaDon.TKCoThanhToan ??= "";
                    hoaDon.TKChietKhau ??= "";
                    hoaDon.DienGiai ??= "";

                    // Nếu danh sách chi tiết null thì gán rỗng
                    var chiTietList = chiTietHoaDon ?? new List<CTHoaDonMuaHang>();

                    P_HoaDon.Add(hoaDon);

                    HeThong.P_ThamSo.Action = "Add";

                    VPConnectDB.Csharps.LoadData.SaveDataToDB(HeThong.P_ThamSo, P_HoaDon, chiTietList, null, out HeThong.P_ThongBao);

                    return RedirectToAction("Index");
                }
            }
        }

        // HIỂN THỊ FORM SỬA HÓA ĐƠN
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            HoaDonMuaHang hoaDon = null;
            List<CTHoaDonMuaHang> chiTietList = new List<CTHoaDonMuaHang>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                hoaDon = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<HoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblMaster + " WHERE " + HeThong.P_ThamSo.colMaster + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).FirstOrDefault();

                chiTietList = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<CTHoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblDetail + " WHERE " + HeThong.P_ThamSo.colDetail + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).ToList();

                hoaDon.ChiTietHoaDon = chiTietList;
                return View(hoaDon);
            }
        }

        // CẬP NHẬT DỮ LIỆU SỬA HÓA ĐƠN
        [HttpPost]
        public async Task<IActionResult> Edit(HoaDonMuaHang hoaDon)
        {
            if (hoaDon == null)
            {
                return BadRequest();
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    hoaDon.MaCT = "MH";
                    hoaDon.HTTT ??= "";
                    hoaDon.TKChietKhau ??= "";
                    hoaDon.DienGiai ??= "";
                    hoaDon.TKNoHang ??= "";
                    hoaDon.TKNoThue ??= "";
                    hoaDon.TKCoThanhToan ??= "";

                    var P_HoaDon = new List<HoaDonMuaHang> { hoaDon };

                    HeThong.P_ThamSo.Action = "Edit";
                    HeThong.P_ThamSo.ColKeyOldValue = hoaDon.SoCT;

                    VPConnectDB.Csharps.LoadData.SaveDataToDB(HeThong.P_ThamSo, P_HoaDon, hoaDon.ChiTietHoaDon, null, out HeThong.P_ThongBao);

                    return RedirectToAction("Index"); // 👈 Sửa chỗ này: Sau khi lưu xong, về Index
                }
            }
        }

        // XOÁ HÓA ĐƠN
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            HoaDonMuaHang hoaDon = new HoaDonMuaHang();
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Lỗi khi xóa hóa đơn.");
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using (var transaction = conn.BeginTransaction())
                {
                    hoaDon = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<HoaDonMuaHang>>("SELECT * FROM " + HeThong.P_ThamSo.TblMaster + " As T1 WHERE " + HeThong.P_ThamSo.colMaster + " = N'" + id + "'", out HeThong.P_ThongBao).FirstOrDefault();

                    var P_HoaDon = new List<HoaDonMuaHang>();
                    P_HoaDon.Add(hoaDon);

                    HeThong.P_ThamSo.Action = "Delete"; // Hành động xóa
                    HeThong.P_ThamSo.ColKeyOldValue = hoaDon.SoCT;

                    VPConnectDB.Csharps.LoadData.SaveDataToDB(HeThong.P_ThamSo, P_HoaDon, hoaDon.ChiTietHoaDon, null, out HeThong.P_ThongBao);

                    return RedirectToAction("Index");
                }
            }
        }

        // IN HÓA ĐƠN
        public async Task<IActionResult> Print(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            HoaDonMuaHang hoaDon = null;
            List<CTHoaDonMuaHang> chiTietList = new List<CTHoaDonMuaHang>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                // Lấy dữ liệu giống hệt như Details
                hoaDon = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<HoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblMaster + " WHERE " + HeThong.P_ThamSo.colMaster + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).FirstOrDefault();

                chiTietList = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<CTHoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblDetail + " WHERE " + HeThong.P_ThamSo.colDetail + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).ToList();

                if (hoaDon == null) return NotFound();

                hoaDon.ChiTietHoaDon = chiTietList;
                return View(hoaDon);
            }
        }

        // Action Details
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            HoaDonMuaHang hoaDon = null;
            List<CTHoaDonMuaHang> chiTietList = new List<CTHoaDonMuaHang>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                hoaDon = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<HoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblMaster + " WHERE " + HeThong.P_ThamSo.colMaster + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).FirstOrDefault();

                chiTietList = VPConnectDB.Csharps.LoadData.GetDataFromDB<IList<CTHoaDonMuaHang>>(
                    "SELECT * FROM " + HeThong.P_ThamSo.TblDetail + " WHERE " + HeThong.P_ThamSo.colDetail + " = N'" + id + "'",
                    out HeThong.P_ThongBao
                ).ToList();

                if (hoaDon == null) return NotFound();

                hoaDon.ChiTietHoaDon = chiTietList;
                return View(hoaDon);
            }
        }
    }
}

