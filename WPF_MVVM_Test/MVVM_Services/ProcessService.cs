using System;
using System.Threading.Tasks;
using WPF_MVVM_Test.MVVM_Model.Common;
using WPF_MVVM_Test.MVVM_Model.Process;

namespace WPF_MVVM_Test.MVVM_Services
{
    /// <summary>
    /// 工艺流程服务
    /// </summary>
    public class ProcessService
    {
        private readonly HttpService _httpService;

        public ProcessService()
        {
            _httpService = new HttpService();
        }

        /// <summary>
        /// 获取生产工单的工序列表
        /// </summary>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <param name="includeDeleted">是否包含已删除的工序</param>
        /// <returns></returns>
        public async Task<ApiResponse<ProcessStepApiResponse>> GetProductionOrderProcessesAsync(
            string productionOrderId, 
            bool includeDeleted = true)
        {
            try
            {
                var url = $"api/ProductionOrder/GetProductionOrderProcesses/processes/{productionOrderId}?includeDeleted={includeDeleted}";
                var response = await _httpService.GetAsync<ProcessStepApiResponse>(url);
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProcessStepApiResponse>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"获取工序列表失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 获取指定工序的任务信息
        /// </summary>
        /// <param name="processStepId">工序ID</param>
        /// <param name="productionOrderId">生产工单ID</param>
        /// <returns></returns>
        public async Task<ApiResponse<ProcessTaskApiResponse>> GetProcessStepTasksAsync(
            string processStepId, 
            string productionOrderId)
        {
            try
            {
                var url = $"api/Process/GetProcessStepTasks?processStepId={processStepId}&productionOrderId={productionOrderId}";
                var response = await _httpService.GetAsync<ProcessTaskApiResponse>(url);
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProcessTaskApiResponse>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"获取任务信息失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 新增任务
        /// </summary>
        /// <param name="taskData">任务数据</param>
        /// <returns></returns>
        public async Task<ApiResponse<object>> AddTaskAsync(object taskData)
        {
            try
            {
                var response = await _httpService.PostAsync<object>("api/Process/AddTask", taskData);
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"新增任务失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 编辑任务
        /// </summary>
        /// <param name="taskData">任务数据</param>
        /// <returns></returns>
        public async Task<ApiResponse<object>> EditTaskAsync(object taskData)
        {
            try
            {
                var response = await _httpService.PutAsync<object>("api/Process/EditTask", taskData);
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"编辑任务失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="taskId">任务ID</param>
        /// <returns></returns>
        public async Task<ApiResponse<object>> DeleteTaskAsync(string taskId)
        {
            try
            {
                var url = $"api/Process/DeleteTask/{taskId}";
                var response = await _httpService.DeleteAsync<object>(url);
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    IsSuc = false,
                    Code = 500,
                    Msg = $"删除任务失败: {ex.Message}"
                };
            }
        }

        public void Dispose()
        {
            _httpService?.Dispose();
        }
    }
} 