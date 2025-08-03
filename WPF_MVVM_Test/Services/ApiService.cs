using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model.LMZWorkSchedule;

namespace WPF_MVVM_Test.Services
{
    /// <summary>
    /// API服务类，用于处理HTTP请求
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiService()
        {
            _httpClient = new HttpClient();
            _baseUrl = "http://localhost:64922"; // 根据你的API地址调整
            
            // 设置默认请求头
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        /// <summary>
        /// 获取质检方案列表
        /// </summary>
        /// <returns>质检方案列表</returns>
        public async Task<ApiResponse<List<QualityInspectionPlan>>> GetQualityInspectionPlansAsync()
        {
            try
            {
                var url = $"{_baseUrl}/api/LMZWorkSchedule/quality-inspection-plans";
                
                var response = await _httpClient.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<QualityInspectionPlan>>>(
                        responseContent, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    return result ?? new ApiResponse<List<QualityInspectionPlan>>
                    {
                        IsSuc = false,
                        Code = 500,
                        Msg = "响应数据解析失败",
                        Data = new List<QualityInspectionPlan>()
                    };
                }
                else
                {
                    return new ApiResponse<List<QualityInspectionPlan>>
                    {
                        IsSuc = false,
                        Code = (int)response.StatusCode,
                        Msg = $"请求失败: {response.ReasonPhrase}",
                        Data = new List<QualityInspectionPlan>()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<QualityInspectionPlan>>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"请求异常: {ex.Message}",
                    Data = new List<QualityInspectionPlan>()
                };
            }
        }

        /// <summary>
        /// 处理质检报工
        /// </summary>
        /// <param name="workReportInspectionId">报工质检ID</param>
        /// <param name="qualityInspectionPlanIds">质检方案ID数组</param>
        /// <returns>API响应结果</returns>
        public async Task<ApiResponse<ProcessQualityInspectionResponse>> ProcessQualityInspectionAsync(
            Guid workReportInspectionId, 
            string[] qualityInspectionPlanIds)
        {
            try
            {
                var url = $"{_baseUrl}/api/QualityInspectionPlanWorkReport/process-quality-inspection?workReportInspectionId={workReportInspectionId}";
                
                // 直接序列化字符串数组，不包装在对象中
                var json = JsonSerializer.Serialize(qualityInspectionPlanIds);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ProcessQualityInspectionResponse>>(
                        responseContent, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    return result ?? new ApiResponse<ProcessQualityInspectionResponse>
                    {
                        IsSuc = false,
                        Code = 500,
                        Msg = "响应数据解析失败"
                    };
                }
                else
                {
                    return new ApiResponse<ProcessQualityInspectionResponse>
                    {
                        IsSuc = false,
                        Code = (int)response.StatusCode,
                        Msg = $"请求失败: {response.ReasonPhrase}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProcessQualityInspectionResponse>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"请求异常: {ex.Message}"
                };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    /// <summary>
    /// API响应基类
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public bool IsSuc { get; set; }
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
    }

    /// <summary>
    /// 质检处理响应数据
    /// </summary>
    public class ProcessQualityInspectionResponse
    {
        public string WorkReportInspectionId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public int AddedAssociationsCount { get; set; }
        public string[] AssociationIds { get; set; } = Array.Empty<string>();
        public bool IsSuccess { get; set; }
    }
}