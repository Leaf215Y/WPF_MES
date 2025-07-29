using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model.Material;

namespace WPF_MVVM_Test.Services.Material
{
    /// <summary>
    /// 物料服务类
    /// </summary>
    public class MaterialService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:64922/api/Material";

        public MaterialService()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 获取物料列表
        /// </summary>
        /// <param name="categoryId">分类编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页大小</param>
        /// <returns></returns>
        public async Task<MaterialApiResponse> GetMaterialsByCategoryAsync(string categoryId = "", int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var url = $"{_baseUrl}/GetMaterialsByCategory?pageIndex={pageIndex}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(categoryId))
                {
                    url += $"&categoryId={categoryId}";
                }

                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    
                    var result = JsonSerializer.Deserialize<MaterialApiResponse>(jsonString, options);
                    return result ?? new MaterialApiResponse();
                }
                else
                {
                    return new MaterialApiResponse
                    {
                        IsSuc = false,
                        Code = (int)response.StatusCode,
                        Msg = $"请求失败: {response.StatusCode}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new MaterialApiResponse
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"请求异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 根据ID获取物料详情
        /// </summary>
        /// <param name="materialId">物料ID</param>
        /// <returns></returns>
        public async Task<MVVM_Model.Material.Material?> GetMaterialByIdAsync(string materialId)
        {
            try
            {
                var url = $"{_baseUrl}/GetMaterialById?id={materialId}";
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    
                    var result = JsonSerializer.Deserialize<MVVM_Model.Material.Material>(jsonString, options);
                    return result;
                }
                
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 新增物料
        /// </summary>
        /// <param name="material">物料信息</param>
        /// <returns></returns>
        public async Task<MaterialApiResponse> AddMaterialAsync(MVVM_Model.Material.Material material)
        {
            try
            {
                var url = $"{_baseUrl}/AddMaterial";
                
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var jsonString = JsonSerializer.Serialize(material, options);
                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync(url, content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<MaterialApiResponse>(responseContent, options);
                    return result ?? new MaterialApiResponse { IsSuc = true, Code = 200, Msg = "操作成功" };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new MaterialApiResponse
                    {
                        IsSuc = false,
                        Code = (int)response.StatusCode,
                        Msg = $"请求失败: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new MaterialApiResponse
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"请求异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 更新物料信息
        /// </summary>
        /// <param name="material">物料信息</param>
        /// <returns></returns>
        public async Task<bool> UpdateMaterialAsync(MVVM_Model.Material.Material material)
        {
            try
            {
                var url = $"{_baseUrl}/UpdateMaterial";
                
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                
                var jsonString = JsonSerializer.Serialize(material, options);
                var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}