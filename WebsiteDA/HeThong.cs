namespace VPWebsiteMVC
{
    public static class HeThong
    {
        //Sửa thông tin SQL:
        public static string SQLName = @"ADMIN-PC\SQLEXPRESS02"; //Tên Server Name của SQL
        public static string SQLUser = "sa"; //Tên User đăng nhập SQL
        public static string SQLPass = "123"; //Mật khẩu đăng nhập SQL
        public static string Database = "KTCongNo"; //Tên CSDL 


        public static string tencongty = "CÔNG TY Cổ phần Thiết bị Khí tượng Thủy văn và Môi trường Việt Nam"; //Tên công ty đầy đủ
        public static string diachi = "Ngõ 62/23 Nguyễn Chí Thanh, Phường Láng Thượng, Quận Đống Đa, Hà Nội"; //Địa chỉ
        public static string masothue = "0100510766"; //Mã số thuế
        public static string sodienthoai = "0438343582"; //Số điện thoại công ty
        public static string giamdoc = "Hà Thị Thuận"; //Họ tên giám độc
        public static string tensv = "Mai Thùy Trang"; //Họ tên sinh viên
        public static string gvhd = "TS. Đồng Thị Ngọc Lan"; //Họ tên GVHD
        public static string ktt = "Trương Thị Nhung"; //Họ tên kế toán trưởng
                                                                                                                                                                public static string SendKey = "";
                                                                                                                                                                public static string Accept = "8954412A212Mg12Tn12Hn120612CM12F012";
        public static VPConnectDB.Models.N0Para P_ThamSo { get; set; } = new VPConnectDB.Models.N0Para();
        public static VPConnectDB.Models.N0Mes P_ThongBao = new VPConnectDB.Models.N0Mes();

    }
}
