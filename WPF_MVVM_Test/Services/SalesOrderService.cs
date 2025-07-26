using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model;

namespace WPF_MVVM_Test.Services
{
    public class SalesOrderService : IDisposable
    {
        /// <summary>
        /// 获取销售订单列表 - 目前使用测试数据
        /// </summary>
        public async Task<(List<SalesOrderModel> orders, int totalCount, int totalPage)> GetSalesOrdersAsync(
            string? searchKeyword = "",
            int pageIndex = 1,
            int pageSize = 10)
        {
            // 模拟异步操作
            await Task.Delay(500);
            
            return GetTestData(searchKeyword, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取测试数据
        /// </summary>
        private (List<SalesOrderModel> orders, int totalCount, int totalPage) GetTestData(
            string? searchKeyword, int pageIndex, int pageSize)
        {
            var testData = new List<SalesOrderModel>
            {
                new SalesOrderModel { Id = "5225b0e3-a860-4e84-801c-03e846dd929d", SalesCode = "XS0003", SalesName = "锤子", Salesperson = "张三", CustomerName = "李四", Remarks = "锤子" },
                new SalesOrderModel { Id = "63881404-908c-45ff-80b2-b4df54859610", SalesCode = "XS0001", SalesName = "螺丝钉", Salesperson = "张三", CustomerName = "李四", Remarks = "螺丝钉" },
                new SalesOrderModel { Id = "test-id-001", SalesCode = "XS0002", SalesName = "扳手", Salesperson = "王五", CustomerName = "赵六", Remarks = "扳手工具" },
                new SalesOrderModel { Id = "test-id-002", SalesCode = "XS0004", SalesName = "钻头", Salesperson = "李七", CustomerName = "孙八", Remarks = "钻头套装" },
                new SalesOrderModel { Id = "test-id-003", SalesCode = "XS0005", SalesName = "螺丝刀", Salesperson = "张三", CustomerName = "李四", Remarks = "螺丝刀套装" },
                new SalesOrderModel { Id = "test-id-004", SalesCode = "XS0006", SalesName = "电钻", Salesperson = "王五", CustomerName = "赵六", Remarks = "电动工具" }
            };

            // 搜索过滤
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                testData = testData.Where(o => 
                    o.SalesCode.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase) ||
                    o.SalesName.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase) ||
                    o.CustomerName.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase) ||
                    o.Salesperson.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // 分页
            var totalCount = testData.Count;
            var totalPage = (int)Math.Ceiling((double)totalCount / pageSize);
            var pagedData = testData.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            // 添加序号
            for (int i = 0; i < pagedData.Count; i++)
            {
                pagedData[i].Index = (pageIndex - 1) * pageSize + i + 1;
            }

            return (pagedData, totalCount, totalPage);
        }

        public void Dispose()
        {
            // 清理资源
        }
    }
}
