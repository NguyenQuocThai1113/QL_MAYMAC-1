using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using WpfApp_QLMAYMAC_1.Services;
using WpfApp_QLMAYMAC_1.Services.WpfApp_QLMAYMAC_1.Services;

namespace WpfApp_QLMAYMAC_1.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private static readonly Lazy<ApiClient> _instance = new Lazy<ApiClient>(() => new ApiClient());

        public static ApiClient Instance => _instance.Value;

        private ApiClient()
        {
            _httpClient = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            })
            {
                BaseAddress = new Uri("https://localhost:7016/api/"),
                Timeout = TimeSpan.FromSeconds(30)
            };
            UpdateAuthorizationHeader();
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
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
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
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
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
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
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
                MessageBox.Show($"Lỗi kết nối: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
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
                    var errorDoc = JsonDocument.Parse(errorContent);
                    if (errorDoc.RootElement.TryGetProperty("ThongBao", out var thongBao))
                    {
                        errorMessage = thongBao.GetString() ?? errorMessage;
                    }
                    else if (errorDoc.RootElement.TryGetProperty("title", out var title))
                    {
                         errorMessage = title.GetString() ?? errorMessage;
                    }
                }
                catch { /* Ignore parsing error */ }
            }
            MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
