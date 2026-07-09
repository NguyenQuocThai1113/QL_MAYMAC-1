using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Services
{
    public class ApiClient
    {
        private static ApiClient? _instance;
        public static ApiClient Instance => _instance ??= new ApiClient();

        private readonly HttpClient _httpClient;

        private ApiClient()
        {
            // 1. QUAN TRỌNG: Tạo handler bỏ qua lỗi SSL Certificate khi chạy HTTPS Localhost
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            // 2. Khởi tạo HttpClient với handler trên
            _httpClient = new HttpClient(handler)
            {
                // 3. QUAN TRỌNG: Khớp chính xác 100% cổng 7016 từ test cURL của bạn!
                BaseAddress = new Uri("https://localhost:7016/api/"),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Hàm gán Token JWT sau khi đăng nhập thành công
        public void SetAuthorizationHeader(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        

        public void UpdateAuthorizationHeader()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
            if (!string.IsNullOrEmpty(PhienLamViec.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", PhienLamViec.Token);
            }
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                else
                {
                    HandleApiError(response);
                    return default;
                }
            }
            catch (Exception ex)
            {
                // Lấy nguyên nhân sâu nhất gây ra lỗi
                string rootCause = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nNguyên nhân gốc: {rootCause}", "Chẩn đoán lỗi Mạng", MessageBoxButton.OK, MessageBoxImage.Error);
                return default;
            }
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(endpoint, data);
                if (response.IsSuccessStatusCode)
                {
                    if (response.Content.Headers.ContentLength > 0)
                        return await response.Content.ReadFromJsonAsync<TResponse>();
                    return default;
                }
                else
                {
                    HandleApiError(response);
                    return default;
                }
            }
            catch (Exception ex)
            {
                // Lấy nguyên nhân sâu nhất gây ra lỗi
                string rootCause = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nNguyên nhân gốc: {rootCause}", "Chẩn đoán lỗi Mạng", MessageBoxButton.OK, MessageBoxImage.Error);
                return default;
            }
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
             try
            {
                var response = await _httpClient.PutAsJsonAsync(endpoint, data);
                if (response.IsSuccessStatusCode)
                {
                     if (response.Content.Headers.ContentLength > 0)
                        return await response.Content.ReadFromJsonAsync<TResponse>();
                    return default;
                }
                else
                {
                    HandleApiError(response);
                    return default;
                }
            }
            catch (Exception ex)
            {
                // Lấy nguyên nhân sâu nhất gây ra lỗi
                string rootCause = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nNguyên nhân gốc: {rootCause}", "Chẩn đoán lỗi Mạng", MessageBoxButton.OK, MessageBoxImage.Error);
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    HandleApiError(response);
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Lấy nguyên nhân sâu nhất gây ra lỗi
                string rootCause = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nNguyên nhân gốc: {rootCause}", "Chẩn đoán lỗi Mạng", MessageBoxButton.OK, MessageBoxImage.Error);
                return default;
            }
        }

        private async void HandleApiError(HttpResponseMessage response)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            string errorMessage = $"Lỗi API: {response.StatusCode}";
            if (!string.IsNullOrEmpty(errorContent))
            {
                try
                {
                    using var errorDoc = JsonDocument.Parse(errorContent);
                    var root = errorDoc.RootElement;

                    // Thử tìm các thuộc tính thông báo phổ biến (không phân biệt hoa/thường)
                    if (root.TryGetProperty("thongBao", out var tb1)) errorMessage = tb1.GetString() ?? errorMessage;
                    else if (root.TryGetProperty("ThongBao", out var tb2)) errorMessage = tb2.GetString() ?? errorMessage;
                    else if (root.TryGetProperty("message", out var msg1)) errorMessage = msg1.GetString() ?? errorMessage;
                    else if (root.TryGetProperty("Message", out var msg2)) errorMessage = msg2.GetString() ?? errorMessage;
                    else if (root.TryGetProperty("title", out var title1)) errorMessage = title1.GetString() ?? errorMessage;
                    else if (root.TryGetProperty("Title", out var title2)) errorMessage = title2.GetString() ?? errorMessage;

                    // Nếu Server trả về danh sách lỗi Validation chi tiết
                    if (root.TryGetProperty("errors", out var errors))
                    {
                        errorMessage += "\n\nChi tiết lỗi từ Server:\n" + errors.GetRawText();
                    }
                }
                catch
                {
                    // Nếu không parse được JSON, hiển thị nguyên văn chuỗi Server trả về
                    errorMessage = $"Lỗi từ Server ({response.StatusCode}):\n{errorContent}";
                }
            }
            MessageBox.Show(errorMessage, "Thông báo từ Backend", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
