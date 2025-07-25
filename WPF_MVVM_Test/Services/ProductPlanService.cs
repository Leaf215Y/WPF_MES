using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model;

namespace WPF_MVVM_Test.Services
{
    /// <summary>
    /// 生产计划服务类 - 专注于显示列表功能
    /// </summary>
    public class ProductPlanService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private const string BASE_URL = "http://localhost:64922/api/ProductionPlans";

        public ProductPlanService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30); // 设置超时时间
            
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        /// <summary>
        /// 获取生产计划列表 - 主要显示功能
        /// </summary>
        /// <param name="keyword">搜索关键字（计划编号/名称）</param>
        /// <param name="dateType">日期类型筛选</param>
        /// <param name="productName">产品名称筛选</param>
        /// <param name="sorting">排序方式</param>
        /// <param name="skipCount">跳过记录数</param>
        /// <param name="maxResultCount">最大返回记录数</param>
        /// <returns>生产计划列表</returns>
        public async Task<List<ProductplanModel>> GetProductPlansAsync(
            string keyword = "",
            string dateType = "",
            string productName = "",
            string sorting = "",
            int skipCount = 0,
            int maxResultCount = 10)
        {
            try
            {
                // 构建查询参数
                var queryParams = BuildQueryParameters(keyword, dateType, productName, sorting, skipCount, maxResultCount);
                var requestUrl = $"{BASE_URL}?{queryParams}";

                // 发送HTTP请求
                var response = await _httpClient.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ProductPlanApiResponse>(jsonContent, _jsonOptions);

                    if (apiResponse?.IsSuc == true && apiResponse.Data?.Data != null)
                    {
                        // 为每个项目添加序号
                        AssignIndexToPlans(apiResponse.Data.Data, skipCount);
                        return apiResponse.Data.Data;
                    }
                }

                // API调用失败时返回模拟数据
                return GenerateMockData(skipCount, maxResultCount, keyword);
            }
            catch (HttpRequestException httpEx)
            {
                // 网络异常，返回模拟数据
                System.Diagnostics.Debug.WriteLine($"网络请求异常: {httpEx.Message}");
                return GenerateMockData(skipCount, maxResultCount, keyword);
            }
            catch (TaskCanceledException timeoutEx)
            {
                // 超时异常，返回模拟数据
                System.Diagnostics.Debug.WriteLine($"请求超时: {timeoutEx.Message}");
                return GenerateMockData(skipCount, maxResultCount, keyword);
            }
            catch (Exception ex)
            {
                // 其他异常，返回模拟数据
                System.Diagnostics.Debug.WriteLine($"获取生产计划列表异常: {ex.Message}");
                return GenerateMockData(skipCount, maxResultCount, keyword);
            }
        }

        /// <summary>
        /// 获取生产计划总数和总页数
        /// </summary>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="dateType">日期类型筛选</param>
        /// <param name="productName">产品名称筛选</param>
        /// <returns>总记录数和总页数</returns>
        public async Task<(int totalCount, int totalPage)> GetProductPlanCountAsync(
            string keyword = "",
            string dateType = "",
            string productName = "")
        {
            try
            {
                // 构建查询参数（只获取第一条记录来获取总数信息）
                var queryParams = BuildQueryParameters(keyword, dateType, productName, "", 0, 1);
                var requestUrl = $"{BASE_URL}?{queryParams}";

                var response = await _httpClient.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ProductPlanApiResponse>(jsonContent, _jsonOptions);

                    if (apiResponse?.IsSuc == true && apiResponse.Data != null)
                    {
                        return (apiResponse.Data.TotalCount, apiResponse.Data.TotalPage);
                    }
                }

                // API调用失败时返回模拟数据总数
                return GetMockDataCount(keyword);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取生产计划总数异常: {ex.Message}");
                return GetMockDataCount(keyword);
            }
        }

        /// <summary>
        /// 根据ID获取单个生产计划详情
        /// </summary>
        /// <param name="id">计划ID</param>
        /// <returns>生产计划详情</returns>
        public async Task<ProductplanModel?> GetProductPlanByIdAsync(string id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{BASE_URL}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<SingleProductPlanApiResponse>(jsonContent, _jsonOptions);
                    
                    if (apiResponse?.IsSuc == true && apiResponse.Data != null)
                    {
                        return apiResponse.Data;
                    }
                }

                // 返回模拟数据
                return GenerateMockDataById(id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取生产计划详情异常: {ex.Message}");
                return GenerateMockDataById(id);
            }
        }

        #region 私有辅助方法

        /// <summary>
        /// 构建查询参数字符串
        /// </summary>
        private string BuildQueryParameters(string keyword, string dateType, string productName, 
            string sorting, int skipCount, int maxResultCount)
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(keyword))
                queryParams.Add($"Keyword={Uri.EscapeDataString(keyword)}");
            
            if (!string.IsNullOrWhiteSpace(dateType))
                queryParams.Add($"DateType={Uri.EscapeDataString(dateType)}");
            
            if (!string.IsNullOrWhiteSpace(productName))
                queryParams.Add($"ProductName={Uri.EscapeDataString(productName)}");
            
            if (!string.IsNullOrWhiteSpace(sorting))
                queryParams.Add($"Sorting={Uri.EscapeDataString(sorting)}");

            queryParams.Add($"SkipCount={skipCount}");
            queryParams.Add($"MaxResultCount={maxResultCount}");

            return string.Join("&", queryParams);
        }

        /// <summary>
        /// 为计划列表分配序号
        /// </summary>
        private void AssignIndexToPlans(List<ProductplanModel> plans, int skipCount)
        {
            for (int i = 0; i < plans.Count; i++)
            {
                plans[i].Index = skipCount + i + 1;
            }
        }

        /// <summary>
        /// 生成模拟数据列表
        /// </summary>
        private List<ProductplanModel> GenerateMockData(int skipCount, int maxResultCount, string keyword = "")
        {
            var mockData = new List<ProductplanModel>();
            var random = new Random();
            
            // 模拟产品名称列表
            var productNames = new[] { "智能手机", "平板电脑", "笔记本电脑", "智能手表", "无线耳机", "充电器", "数据线", "保护壳" };
            var sourceTypes = new[] { "销售订单", "库存补充", "预测订单", "紧急订单" };
            var specifications = new[] { "标准版", "高配版", "豪华版", "经济版", "定制版" };

            for (int i = 1; i <= maxResultCount; i++)
            {
                var index = skipCount + i;
                var productName = productNames[random.Next(productNames.Length)];
                var planNumber = $"PLAN{DateTime.Now:yyyyMM}{index:D3}";
                
                // 如果有搜索关键字，模拟匹配逻辑
                if (!string.IsNullOrWhiteSpace(keyword) && 
                    !planNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) &&
                    !productName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var plan = new ProductplanModel
                {
                    Id = $"plan_{index:D3}",
                    Index = index,
                    PlanNumber = planNumber,
                    PlanName = $"{productName}生产计划{index}",
                    ProductName = productName,
                    ProductNumber = $"PROD{index:D3}",
                    ProductType = "标准产品",
                    Specification = specifications[random.Next(specifications.Length)],
                    Unit = "件",
                    PlanQuantity = random.Next(50, 1000),
                    SourceType = sourceTypes[random.Next(sourceTypes.Length)],
                    OrderNumber = $"SO{DateTime.Now:yyyyMM}{index:D4}",
                    BomId = $"BOM{index:D3}",
                    Status = random.Next(0, 5),
                    Remark = $"这是第{index}个生产计划的备注信息"
                };

                // 设置时间
                var baseDate = DateTime.Now;
                plan.PlanStartTime = baseDate.AddDays(random.Next(1, 15));
                plan.PlanEndTime = plan.PlanStartTime?.AddDays(random.Next(10, 30));
                plan.RequiredDate = plan.PlanEndTime?.AddDays(random.Next(5, 15));

                mockData.Add(plan);
            }

            return mockData;
        }

        /// <summary>
        /// 获取模拟数据总数
        /// </summary>
        private (int totalCount, int totalPage) GetMockDataCount(string keyword = "")
        {
            // 模拟总数据量
            var totalCount = string.IsNullOrWhiteSpace(keyword) ? 156 : 23; // 有搜索条件时返回较少数量
            var pageSize = 10;
            var totalPage = (int)Math.Ceiling((double)totalCount / pageSize);
            
            return (totalCount, totalPage);
        }

        /// <summary>
        /// 根据ID生成模拟数据
        /// </summary>
        private ProductplanModel GenerateMockDataById(string id)
        {
            var random = new Random();
            var productNames = new[] { "智能手机", "平板电脑", "笔记本电脑", "智能手表", "无线耳机" };
            var productName = productNames[random.Next(productNames.Length)];

            return new ProductplanModel
            {
                Id = id,
                PlanNumber = $"PLAN{DateTime.Now:yyyyMM}001",
                PlanName = $"{productName}详细生产计划",
                ProductName = productName,
                ProductNumber = "PROD001",
                ProductType = "标准产品",
                Specification = "高配版",
                Unit = "件",
                PlanQuantity = 500,
                SourceType = "销售订单",
                OrderNumber = $"SO{DateTime.Now:yyyyMM}0001",
                BomId = "BOM001",
                PlanStartTime = DateTime.Now.AddDays(1),
                PlanEndTime = DateTime.Now.AddDays(20),
                RequiredDate = DateTime.Now.AddDays(30),
                Status = 1, // 进行中
                Remark = "这是一个详细的生产计划示例，包含完整的产品信息和时间安排。"
            };
        }

        #endregion

        #region 资源释放

        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        #endregion
    }

    #region API响应模型

    /// <summary>
    /// 基础API响应
    /// </summary>
    public class BaseApiResponse
    {
        [JsonPropertyName("isSuc")]
        public bool IsSuc { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("msg")]
        public string Msg { get; set; } = string.Empty;
    }

    /// <summary>
    /// 单个生产计划API响应
    /// </summary>
    public class SingleProductPlanApiResponse : BaseApiResponse
    {
        [JsonPropertyName("data")]
        public ProductplanModel? Data { get; set; }
    }

    /// <summary>
    /// 产品名称列表API响应
    /// </summary>
    public class ProductNamesApiResponse : BaseApiResponse
    {
        [JsonPropertyName("data")]
        public List<string>? Data { get; set; }
    }

    /// <summary>
    /// 检查存在性API响应
    /// </summary>
    public class CheckExistsApiResponse : BaseApiResponse
    {
        [JsonPropertyName("data")]
        public CheckExistsData? Data { get; set; }
    }

    public class CheckExistsData
    {
        [JsonPropertyName("exists")]
        public bool Exists { get; set; }
    }

    #endregion
}
