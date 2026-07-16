namespace WpfApp_QLMAYMAC_1.Models
{
    // Wrapper chung kh?p v?i ApiResponse bên WebApp_QLMAYMAC-1 (ThanhCong/ThongBao/Data)
    public class ApiResponse<T>
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; } = "";
        public T? Data { get; set; }
    }
}
