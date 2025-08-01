using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model.ProductionOrder;

namespace WPF_MVVM_Test.Services.ProductionOrder
{
    public class ProductionOrderService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProductionOrderService()
        {
            _httpClient = new HttpClient();
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        /// <summary>
        /// 获取生产工单物料清单
        /// </summary>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <returns></returns>
        public async Task<ProductionOrderMaterialResponse> GetProductionOrderMaterialListAsync(string productionOrderId)
        {
            try
            {
                var url = $"http://localhost:64922/api/ProductionOrder/GetProductionOrderMaterialList/material-list/{productionOrderId}";
                
                System.Diagnostics.Debug.WriteLine($"请求物料清单URL: {url}");
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"物料清单API响应: {jsonString}");
                    
                    var result = JsonSerializer.Deserialize<ProductionOrderMaterialResponse>(jsonString, _jsonOptions);
                    return result ?? new ProductionOrderMaterialResponse { IsSuc = false, Msg = "数据解析失败" };
                }
                else
                {
                    return new ProductionOrderMaterialResponse
                    {
                        IsSuc = false,
                        Code = (int)response.StatusCode,
                        Msg = $"请求失败: {response.ReasonPhrase}"
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取物料清单异常: {ex.Message}");
                return new ProductionOrderMaterialResponse
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"请求异常: {ex.Message}"
                };
            }
        }
    }
}


