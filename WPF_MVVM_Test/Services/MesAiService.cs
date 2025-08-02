using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Diagnostics;
using WPF_MVVM_Test.MVVM_Model;

namespace WPF_MVVM_Test.Services
{
    public class MesAiService
    {
        private readonly HttpClient _httpClient;
        private const string MES_AI_API_URL = "http://localhost:64922/api/LangChain/quick-send";

        public MesAiService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("accept", "application/json");
            _httpClient.Timeout = TimeSpan.FromMinutes(10); // 增加到10分钟
        }

        public async Task SendMessageAsync(MesAiRequest request, Action<string> onDataReceived, Action onCompleted, Action<Exception> onError)
        {
            try
            {
                Debug.WriteLine($"发送MES AI请求: {JsonSerializer.Serialize(request)}");
                var jsonContent = JsonSerializer.Serialize(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // 发送API请求
                using var response = await _httpClient.PostAsync(MES_AI_API_URL, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"MES AI API请求失败: {response.StatusCode}, 内容: {errorContent}");
                    onError?.Invoke(new Exception($"API请求失败: {response.StatusCode}, 内容: {errorContent}"));
                    return;
                }

                // 读取响应内容
                var responseText = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"MES AI API响应: {responseText}");

                if (string.IsNullOrWhiteSpace(responseText))
                {
                    Debug.WriteLine("MES AI API返回空响应");
                    onError?.Invoke(new Exception("服务器返回空响应"));
                    return;
                }

                // 尝试解析为 MesAiResponse 对象
                try
                {
                    var mesAiResponse = JsonSerializer.Deserialize<MesAiResponse>(responseText);

                    if (mesAiResponse != null)
                    {
                        // 检查是否成功
                        if (!mesAiResponse.Success)
                        {
                            var errorMessage = !string.IsNullOrEmpty(mesAiResponse.ErrorMessage)
                                ? mesAiResponse.ErrorMessage
                                : "未知错误";

                            Debug.WriteLine($"MES AI API返回失败: {errorMessage}");
                            onError?.Invoke(new Exception($"API返回失败: {errorMessage}"));
                            return;
                        }

                        // 提取内容
                        if (!string.IsNullOrEmpty(mesAiResponse.Content))
                        {
                            Debug.WriteLine($"MES AI提取的内容: {mesAiResponse.Content}");
                            onDataReceived?.Invoke(mesAiResponse.Content);
                            onCompleted?.Invoke();
                            return;
                        }
                    }

                    // 如果无法从对象中获取内容，尝试直接解析JSON
                    var jsonDoc = JsonDocument.Parse(responseText);
                    Debug.WriteLine($"MES AI解析的JSON: {jsonDoc.RootElement}");

                    // 尝试从JSON中提取内容
                    if (jsonDoc.RootElement.TryGetProperty("content", out var contentProp))
                    {
                        var extractedContent = contentProp.GetString();
                        if (!string.IsNullOrEmpty(extractedContent))
                        {
                            Debug.WriteLine($"MES AI从JSON提取的内容: {extractedContent}");
                            onDataReceived?.Invoke(extractedContent);
                            onCompleted?.Invoke();
                            return;
                        }
                    }

                    // 如果仍然无法提取内容，返回默认消息
                    Debug.WriteLine("MES AI无法提取内容，返回默认消息");
                    onDataReceived?.Invoke("抱歉，我无法理解服务器的响应。");
                }
                catch (JsonException ex)
                {
                    // JSON解析失败，返回错误消息
                    Debug.WriteLine($"MES AI JSON解析失败: {ex.Message}");
                    onDataReceived?.Invoke("抱歉，服务器返回的数据格式有误。");
                }

                onCompleted?.Invoke();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MES AI发送消息异常: {ex}");
                onError?.Invoke(ex);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
