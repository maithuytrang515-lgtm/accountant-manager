using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

public class DangNhapController : Controller
{
    private string connectionString = VPConnectDB.ConnectDB.strcon();

    // Phương thức GET: Hiển thị form đăng nhập
    public ActionResult Login()
    {
        return View(); // Trả về view Login.cshtml từ Views\DangNhap
    }

    // Phương thức POST: Xử lý đăng nhập
    [HttpPost]
    public ActionResult Login(string TenDN, string MatKhau)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT TenNguoiDung, Quyen FROM NguoiDung WHERE TenDN = @TenDN AND MatKhau = @MatKhau";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TenDN", TenDN);
            cmd.Parameters.AddWithValue("@MatKhau", MatKhau);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                HttpContext.Session.SetString("TenDN", TenDN); // Lưu session nếu đăng nhập thành công
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View(); // Trả lại view nếu đăng nhập thất bại
            }
        }
    }

    // Phương thức Logout: Xóa session và chuyển đến trang đăng nhập
    public ActionResult Logout()
    {
        HttpContext.Session.Remove("TenDN"); // Xóa session
        return RedirectToAction("Login"); // Chuyển hướng về trang đăng nhập
    }
}
