using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model;

namespace WPF_MVVM_Test.Services
{
    /// <summary>
    /// BOM数据服务类
    /// </summary>
    public class BomService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:64922/api/Bom";

        public BomService()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 获取分页BOM列表
        /// </summary>
        /// <param name="queryParams">查询参数</param>
        /// <returns>BOM分页数据</returns>
        public async Task<BomPagedData> GetBomPagedAsync(BomQueryParams queryParams)
        {
            try
            {
                // 构建查询URL
                var url = $"{_baseUrl}/paged?pageIndex={queryParams.PageIndex}&pageSize={queryParams.PageSize}";
                
                if (!string.IsNullOrEmpty(queryParams.ProductName))
                {
                    url += $"&productName={Uri.EscapeDataString(queryParams.ProductName)}";
                }
                
                if (!string.IsNullOrEmpty(queryParams.BomNumber))
                {
                    url += $"&bomNumber={Uri.EscapeDataString(queryParams.BomNumber)}";
                }

                // 发送GET请求
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    
                    // 配置JSON序列化选项
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    
                    var apiResponse = JsonSerializer.Deserialize<BomApiResponse>(jsonString, options);
                    
                    if (apiResponse?.IsSuc == true && apiResponse.Data != null)
                    {
                        return apiResponse.Data;
                    }
                    else
                    {
                        throw new Exception($"API返回错误: {apiResponse?.Msg ?? "未知错误"}");
                    }
                }
                else
                {
                    throw new Exception($"HTTP请求失败: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取BOM数据失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}