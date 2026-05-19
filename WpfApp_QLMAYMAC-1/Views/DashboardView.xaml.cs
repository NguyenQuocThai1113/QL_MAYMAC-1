using System.Windows.Controls;

namespace WpfApp_QLMAYMAC_1.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            TxtThoiGianDangNhap.Text = System.DateTime.Now.ToString("HH:mm  dd/MM/yyyy");
        }
    }
}
