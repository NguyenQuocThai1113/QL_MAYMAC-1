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
                    // Với lỗi nghiệp vụ (400 Bad Request / 409 Conflict) server vẫn trả về ApiResponse
                    // -> deserialize để màn hình hiển thị đúng thông báo thay vì "Lỗi không xác định".
                    var parsed = await TryReadErrorAsync<TResponse>(response);
                    if (parsed != null) return parsed;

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
            // 1. Lấy chính xác đường dẫn URL vừa bị gọi lỗi
            string requestUrl = response.RequestMessage?.RequestUri?.ToString() ?? "Đường dẫn không xác định";

            // 2. Đọc nguyên văn nội dung Server trả về
            var errorContent = await response.Content.ReadAsStringAsync();

            // 3. Khởi tạo câu thông báo gốc
            string errorMessage = $"Mã lỗi: {(int)response.StatusCode} ({response.StatusCode})\n";
            //BỎ DÒNG NÀY ĐỂ HIỆN DƯỜNG DẪN API//errorMessage += $"Gọi tới: {requestUrl}\n";

            if (!string.IsNullOrEmpty(errorContent))
            {
                try
                {
                    using var errorDoc = JsonDocument.Parse(errorContent);
                    var root = errorDoc.RootElement;

                    string thongBao = "";
                    if (root.TryGetProperty("thongBao", out var tb1)) thongBao = tb1.GetString() ?? "";
                    else if (root.TryGetProperty("ThongBao", out var tb2)) thongBao = tb2.GetString() ?? "";
                    else if (root.TryGetProperty("message", out var msg1)) thongBao = msg1.GetString() ?? "";
                    else if (root.TryGetProperty("Message", out var msg2)) thongBao = msg2.GetString() ?? "";
                    else if (root.TryGetProperty("title", out var title1)) thongBao = title1.GetString() ?? "";
                    else if (root.TryGetProperty("Title", out var title2)) thongBao = title2.GetString() ?? "";

                    if (!string.IsNullOrEmpty(thongBao))
                    {
                        errorMessage += $"\nChi tiết: {thongBao}";
                    }

                    // Nếu có danh sách lỗi Validation
                    if (root.TryGetProperty("errors", out var errors))
                    {
                        errorMessage += "\n\nLỗi Dữ Liệu:\n" + errors.GetRawText();
                    }
                }
                catch
                {
                    // Nếu Server trả về HTML rác hoặc chuỗi Text thường (không phải JSON)
                    errorMessage += $"\n\nPhản hồi từ Server:\n{errorContent}";
                }
            }
            else
            {
                errorMessage += "\n\nServer không kèm theo thông báo chi tiết.";
            }

            // Hiển thị hộp thoại chẩn đoán
            MessageBox.Show(errorMessage, "Chẩn Đoán Lỗi API", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Cố gắng đọc phần thân lỗi thành TResponse (ApiResponse). Trả về null nếu không đọc được.
        private static async Task<TResponse?> TryReadErrorAsync<TResponse>(HttpResponseMessage response)
        {
            if (response.StatusCode != System.Net.HttpStatusCode.BadRequest
                && response.StatusCode != System.Net.HttpStatusCode.Conflict
                && response.StatusCode != System.Net.HttpStatusCode.NotFound
                && response.StatusCode != System.Net.HttpStatusCode.InternalServerError)
                return default;

            try
            {
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content)) return default;

                // Bỏ qua ProblemDetails của ModelState (không map được sang ApiResponse)
                using (var doc = JsonDocument.Parse(content))
                {
                    var root = doc.RootElement;
                    bool coThongBao = root.TryGetProperty("thongBao", out _) || root.TryGetProperty("ThongBao", out _);
                    if (!coThongBao) return default;
                }

                return JsonSerializer.Deserialize<TResponse>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return default;
            }
        }
    }
}
