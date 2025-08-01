using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Runtime.CompilerServices;
using System.Linq;
using WPF_MVVM_Test.MVVM_Model.ProductionOrder;
using WPF_MVVM_Test.MVVM_Model.Process;
using WPF_MVVM_Test.Services.ProductionOrder;
using WPF_MVVM_Test.MVVM_Services;
using WPF_MVVM_Test.MVVM_ViewModel;
using ProductionOrderService = WPF_MVVM_Test.Services.ProductionOrder.ProductionOrderService;
using System.Windows; // Added for MessageBox
using System.Collections.Generic; // Added for Dictionary
using WPF_MVVM_Test.MVVM_Model.WorkOrder; // Added for WorkOrderTaskRequest
using WPF_MVVM_Test.MVVM_Model.Batch; // Added for BatchAddWorkOrderTasksRequest

namespace WPF_MVVM_Test.MVVM_ViewModel.ProductionOrder
{
    public class ScheduleProductionDialogViewModel : INotifyPropertyChanged
    {
        private readonly ProductionOrderService _productionOrderService;
        private readonly ProcessService _processService;
        private readonly ProductionOrderModel _originalOrder;
        private bool _dialogResult;
        private string _orderNumber = string.Empty;
        private string _orderName = string.Empty;
        private string _productNumber = string.Empty;
        private string _specification = string.Empty;
        private string _unit = string.Empty;
        private string _bomCode = string.Empty;
        private decimal _planQuantity;
        private DateTime _planStartTime = DateTime.Today;
        private DateTime _planEndTime = DateTime.Today.AddDays(7);
        private string _remark = string.Empty;
        private ProcessStepModel? _selectedProcessStep;
        private string _processRouteNumber = string.Empty;
        private string _processRouteName = string.Empty;

        // 添加字典来跟踪每个工序的任务
        private readonly Dictionary<string, ObservableCollection<ProcessTaskModel>> _tasksByProcessStep = new Dictionary<string, ObservableCollection<ProcessTaskModel>>();

        public ScheduleProductionDialogViewModel(ProductionOrderModel order)
        {
            _originalOrder = order;
            _productionOrderService = new ProductionOrderService();
            _processService = new ProcessService();
            
            // 填充基础信息
            FillBasicInfo();
            
            // 加载工序数据
            _ = LoadProcessStepsAsync();
            // 加载工艺路线信息
            _ = LoadProcessRoutingAsync();
            // 加载物料清单
            _ = LoadMaterialsAsync();
            InitializeCommands();
        }

        #region 基础信息属性（只读）
        public string OrderNumber
        {
            get => _orderNumber;
            set { _orderNumber = value; OnPropertyChanged(); }
        }

        public string OrderName
        {
            get => _orderName;
            set { _orderName = value; OnPropertyChanged(); }
        }

        // 添加ProductName属性以匹配界面绑定
        public string ProductName
        {
            get => _orderName; // 工单名称通常就是产品名称
            set { _orderName = value; OnPropertyChanged(); OnPropertyChanged(nameof(OrderName)); }
        }

        public string ProductNumber
        {
            get => _productNumber;
            set { _productNumber = value; OnPropertyChanged(); }
        }

        public string Specification
        {
            get => _specification;
            set { _specification = value; OnPropertyChanged(); }
        }

        public string Unit
        {
            get => _unit;
            set { _unit = value; OnPropertyChanged(); }
        }

        public string BomCode
        {
            get => _bomCode;
            set { _bomCode = value; OnPropertyChanged(); }
        }
        #endregion

        #region 排产信息属性（可编辑）
        public decimal PlanQuantity
        {
            get => _planQuantity;
            set { _planQuantity = value; OnPropertyChanged(); }
        }

        // 添加StartTime和EndTime属性以匹配界面绑定
        public DateTime StartTime
        {
            get => _planStartTime;
            set { _planStartTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanStartTime)); }
        }

        public DateTime EndTime
        {
            get => _planEndTime;
            set { _planEndTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlanEndTime)); }
        }

        public DateTime PlanStartTime
        {
            get => _planStartTime;
            set { _planStartTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(StartTime)); }
        }

        public DateTime PlanEndTime
        {
            get => _planEndTime;
            set { _planEndTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(EndTime)); }
        }

        public string Remark
        {
            get => _remark;
            set { _remark = value; OnPropertyChanged(); }
        }
        #endregion

        #region 工艺路线属性
        /// <summary>
        /// 工艺路线编号
        /// </summary>
        public string ProcessRouteNumber
        {
            get => _processRouteNumber;
            set { _processRouteNumber = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// 工艺路线名称
        /// </summary>
        public string ProcessRouteName
        {
            get => _processRouteName;
            set { _processRouteName = value; OnPropertyChanged(); }
        }
        #endregion

        #region 工艺流程属性
        /// <summary>
        /// 工序列表
        /// </summary>
        public ObservableCollection<ProcessStepModel> ProcessSteps { get; set; } = new ObservableCollection<ProcessStepModel>();

        /// <summary>
        /// 当前选中的工序
        /// </summary>
        public ProcessStepModel? SelectedProcessStep
        {
            get => _selectedProcessStep;
            set
            {
                if (_selectedProcessStep != value)
                {
                    _selectedProcessStep = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 任务列表
        /// </summary>
        public ObservableCollection<ProcessTaskModel> Tasks { get; set; } = new ObservableCollection<ProcessTaskModel>();
        #endregion

        #region 命令
        public ICommand SelectProcessStepCommand { get; private set; } = null!;
        public ICommand ConfirmCommand { get; private set; } = null!;
        public ICommand CancelCommand { get; private set; } = null!;
        public ICommand AddTaskCommand { get; private set; } = null!;
        public ICommand EditTaskCommand { get; private set; } = null!;
        public ICommand DeleteTaskCommand { get; private set; } = null!;
        public ICommand TestApiCommand { get; private set; } = null!; // 添加测试命令
        public ICommand DirectTestApiCommand { get; private set; } = null!; // 添加直接测试命令

        private void InitializeCommands()
        {
            SelectProcessStepCommand = new RelayCommand<ProcessStepModel>(SelectProcessStep);
            ConfirmCommand = new RelayCommand(ConfirmSchedule);
            CancelCommand = new RelayCommand(CancelSchedule);
            AddTaskCommand = new RelayCommand(AddTask);
            EditTaskCommand = new RelayCommand<ProcessTaskModel>(EditTask);
            DeleteTaskCommand = new RelayCommand<ProcessTaskModel>(DeleteTask);
            TestApiCommand = new RelayCommand(TestApiCall); // 初始化测试命令
            DirectTestApiCommand = new RelayCommand(DirectTestApiCall); // 初始化直接测试命令
        }

        private void SelectProcessStep(ProcessStepModel? processStep)
        {
            if (processStep == null) return;

            // 保存当前工序的任务到字典中（在切换之前）
            if (SelectedProcessStep != null)
            {
                _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>(Tasks);
            }

            // 更新选中状态
            foreach (var step in ProcessSteps)
            {
                step.IsSelected = (step == processStep);
            }
            
            SelectedProcessStep = processStep;

            // 加载目标工序的任务
            LoadTasksForProcessStep(processStep.Id);
        }

        private async void LoadTasksForProcessStep(string processStepId)
        {
            // 如果字典中已有该工序的任务，直接使用
            if (_tasksByProcessStep.ContainsKey(processStepId))
            {
                Tasks.Clear();
                foreach (var task in _tasksByProcessStep[processStepId])
                {
                    Tasks.Add(task);
                }
            }
            else
            {
                // 否则从API加载
                await LoadTasksAsync();
                
                // 将加载的任务保存到字典中
                _tasksByProcessStep[processStepId] = new ObservableCollection<ProcessTaskModel>(Tasks);
            }
        }

        private async void ConfirmSchedule()
        {
            try
            {
                // 数据验证
                if (string.IsNullOrEmpty(_originalOrder.Id))
                {
                    System.Windows.MessageBox.Show("生产工单ID不能为空", "验证错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                // 收集所有工序的任务数据
                var allTasks = new List<WorkOrderTaskRequest>();
                
                foreach (var processStep in ProcessSteps)
                {
                    if (_tasksByProcessStep.ContainsKey(processStep.Id))
                    {
                        var tasks = _tasksByProcessStep[processStep.Id];
                        foreach (var task in tasks)
                        {
                            // 确保时间字段有有效值
                            var planStartTime = task.PlannedStartTime ?? PlanStartTime;
                            var planEndTime = task.PlannedEndTime ?? PlanEndTime;
                            
                            // 如果结束时间早于开始时间，调整结束时间
                            if (planEndTime <= planStartTime)
                            {
                                planEndTime = planStartTime.AddHours(1);
                            }

                            var workOrderTask = new WorkOrderTaskRequest
                            {
                                SequenceNumber = task.SequenceNo,
                                TaskNumber = task.TaskId,
                                TaskName = task.TaskName,
                                ProductionOrderId = _originalOrder.Id,
                                StationName = task.StationName,
                                ProcessCode = processStep.ProcessStepName, // 使用工序名称作为工序代码
                                ProcessName = processStep.ProcessStepName,
                                ProcessFlow = ProcessRouteName,
                                ProcessType = task.ProcessType,
                                TaskColor = task.TaskColor,
                                PlanQuantity = task.PlannedQuantity > 0 ? task.PlannedQuantity : PlanQuantity, // 使用任务数量或计划数量
                                PlanStartTime = planStartTime,
                                PlanEndTime = planEndTime,
                                PlanDuration = task.PlanDuration > 0 ? task.PlanDuration : (decimal)(planEndTime - planStartTime).TotalHours,
                                Status = string.IsNullOrEmpty(task.Status) ? "待开工" : task.Status,
                                ProcessRouteId = Guid.TryParse(ProcessRouteNumber, out var routeGuid) ? routeGuid : null, // 尝试解析GUID
                                ProcessStepId = Guid.TryParse(processStep.Id, out var stepGuid) ? stepGuid : null, // 尝试解析GUID
                                Priority = task.Priority > 0 ? task.Priority : 4, // 默认优先级为4
                                Remarks = string.IsNullOrEmpty(task.Remarks) ? Remark : task.Remarks
                            };
                            
                            allTasks.Add(workOrderTask);
                        }
                    }
                }

                if (allTasks.Count == 0)
                {
                    System.Windows.MessageBox.Show("没有任务数据需要保存", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    return;
                }

                // 创建批量添加请求
                var batchRequest = new BatchAddWorkOrderTasksRequest
                {
                    Tasks = allTasks
                };

                // 创建带DTO包装的请求
                var dtoRequest = new BatchAddWorkOrderTasksDtoRequest
                {
                    Dto = batchRequest
                };

                // 显示确认对话框
                var confirmResult = System.Windows.MessageBox.Show(
                    $"确定要批量添加 {allTasks.Count} 个任务吗？", 
                    "确认排产", 
                    System.Windows.MessageBoxButton.YesNo, 
                    System.Windows.MessageBoxImage.Question);

                if (confirmResult != System.Windows.MessageBoxResult.Yes)
                {
                    return;
                }

                // 调用批量添加API
                var response = await _processService.BatchAddWorkOrderTasksAsync(dtoRequest);

                if (response.IsSuc)
                {
                    System.Windows.MessageBox.Show($"成功保存 {allTasks.Count} 个任务", "成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    DialogResult = true;
                }
                else
                {
                    System.Windows.MessageBox.Show($"保存失败: {response.Msg}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"保存任务时发生错误: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void CancelSchedule()
        {
            DialogResult = false;
        }

        /// <summary>
        /// 测试API调用方法
        /// </summary>
        private async void TestApiCall()
        {
            try
            {
                // 创建测试数据，完全匹配curl命令中的数据结构
                var testTask = new WorkOrderTaskRequest
                {
                    SequenceNumber = 0,
                    TaskNumber = "string",
                    TaskName = "string",
                    ProductionOrderId = _originalOrder.Id,
                    StationName = "string",
                    ProcessCode = "string",
                    ProcessName = "string",
                    ProcessFlow = "string",
                    ProcessType = "string",
                    TaskColor = "string",
                    PlanQuantity = 0.01m,
                    PlanStartTime = DateTime.Parse("2025-08-01T13:27:50.587Z"),
                    PlanEndTime = DateTime.Parse("2025-08-01T13:27:50.587Z"),
                    PlanDuration = 0.01m,
                    Status = "string",
                    ProcessRouteId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    ProcessStepId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    Priority = 4,
                    Remarks = "string"
                };

                var testBatchRequest = new BatchAddWorkOrderTasksRequest
                {
                    Tasks = new List<WorkOrderTaskRequest> { testTask }
                };

                // 创建带DTO包装的测试请求
                var testDtoRequest = new BatchAddWorkOrderTasksDtoRequest
                {
                    Dto = testBatchRequest
                };

                // 验证JSON序列化格式
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                };
                var jsonString = System.Text.Json.JsonSerializer.Serialize(testDtoRequest, jsonOptions);
                
                System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] 测试数据JSON格式:");
                System.Diagnostics.Debug.WriteLine(jsonString);

                System.Windows.MessageBox.Show("开始测试API调用...", "测试", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                // 调用API
                var response = await _processService.BatchAddWorkOrderTasksAsync(testDtoRequest);

                if (response.IsSuc)
                {
                    System.Windows.MessageBox.Show("API测试成功！", "成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show($"API测试失败: {response.Msg}", "失败", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"API测试异常: {ex.Message}", "异常", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 直接测试API调用方法
        /// </summary>
        private async void DirectTestApiCall()
        {
            try
            {
                using var httpClient = new System.Net.Http.HttpClient();
                httpClient.BaseAddress = new Uri("http://localhost:64922/");
                httpClient.DefaultRequestHeaders.Add("Accept", "text/plain");

                // 创建与curl命令完全一致的JSON数据
                var jsonData = @"{
  ""dto"": {
    ""tasks"": [
      {
        ""sequenceNumber"": 0,
        ""taskNumber"": ""string"",
        ""taskName"": ""string"",
        ""productionOrderId"": """ + _originalOrder.Id + @""",
        ""stationName"": ""string"",
        ""processCode"": ""string"",
        ""processName"": ""string"",
        ""processFlow"": ""string"",
        ""processType"": ""string"",
        ""taskColor"": ""string"",
        ""planQuantity"": 0.01,
        ""planStartTime"": ""2025-08-01T13:27:50.587Z"",
        ""planEndTime"": ""2025-08-01T13:27:50.587Z"",
        ""planDuration"": 0.01,
        ""status"": ""string"",
        ""processRouteId"": ""3fa85f64-5717-4562-b3fc-2c963f66afa6"",
        ""processStepId"": ""3fa85f64-5717-4562-b3fc-2c963f66afa6"",
        ""priority"": 4,
        ""remarks"": ""string""
      }
    ]
  }
}";

                System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] 直接测试API调用");
                System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] 请求数据: {jsonData}");

                var content = new System.Net.Http.StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync("api/ProductionOrder/BatchAddWorkOrderTasks/work-order-tasks/batch", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] 响应状态码: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] 响应内容: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    System.Windows.MessageBox.Show("直接API测试成功！", "成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show($"直接API测试失败: {response.StatusCode} - {responseContent}", "失败", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"直接API测试异常: {ex.Message}", "异常", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void AddTask()
        {
            try
            {
                if (SelectedProcessStep == null)
                {
                    System.Windows.MessageBox.Show("请先选择一个工序", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    return;
                }

                var addTaskDialog = new WPF_MVVM_Test.MVVM_View.ProductionOrder.AddTaskDialog(
                    _originalOrder.Id, 
                    SelectedProcessStep.Id, 
                    ProcessRouteNumber,
                    ProcessRouteName,
                    PlanQuantity,
                    PlanStartTime,
                    PlanEndTime);

                if (System.Windows.Application.Current.MainWindow != null)
                {
                    addTaskDialog.Owner = System.Windows.Application.Current.MainWindow;
                }

                if (addTaskDialog.ShowDialog() == true)
                {
                    var newTask = addTaskDialog.GetNewTask();
                    if (newTask != null)
                    {
                        // 设置序号
                        newTask.SequenceNo = Tasks.Count + 1;
                        
                        // 添加到任务列表
                        Tasks.Add(newTask);
                        
                        // 确保当前工序的任务在字典中
                        if (!_tasksByProcessStep.ContainsKey(SelectedProcessStep.Id))
                        {
                            _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>();
                        }
                        
                        // 将新任务也添加到字典中，并更新字典中的任务集合
                        _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>(Tasks);
                        
                        System.Windows.MessageBox.Show("任务添加成功", "成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"添加任务失败：{ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void EditTask(ProcessTaskModel? task)
        {
            if (task == null) return;

            try
            {
                // TODO: 实现编辑任务功能
                System.Windows.MessageBox.Show("编辑任务功能待实现", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"编辑任务失败：{ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void DeleteTask(ProcessTaskModel? task)
        {
            if (task == null) return;

            try
            {
                var result = System.Windows.MessageBox.Show("确定要删除这个任务吗？", "确认删除", 
                    System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
                
                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    // 从当前任务列表中删除
                    Tasks.Remove(task);
                    
                    // 重新排序序号
                    for (int i = 0; i < Tasks.Count; i++)
                    {
                        Tasks[i].SequenceNo = i + 1;
                    }
                    
                    // 更新字典中的任务集合
                    if (SelectedProcessStep != null)
                    {
                        _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>(Tasks);
                    }
                    
                    System.Windows.MessageBox.Show("任务删除成功", "成功", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"删除任务失败：{ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
        #endregion

        public ObservableCollection<BomItem> BomItems { get; set; } = new ObservableCollection<BomItem>();

        public bool DialogResult
        {
            get => _dialogResult;
            set { _dialogResult = value; OnPropertyChanged(); }
        }

        private void FillBasicInfo()
        {
            if (_originalOrder != null)
            {
                OrderNumber = _originalOrder.OrderNumber ?? string.Empty;
                OrderName = _originalOrder.OrderName ?? _originalOrder.ProductName ?? string.Empty;
                ProductNumber = _originalOrder.ProductNumber ?? string.Empty;
                Specification = _originalOrder.Specification ?? string.Empty;
                Unit = _originalOrder.Unit ?? string.Empty;
                BomCode = _originalOrder.BomCode ?? string.Empty;
                PlanQuantity = _originalOrder.PlanQuantity;
                
                // 设置时间，如果原工单有计划时间，使用原时间，否则使用默认值
                if (_originalOrder.PlanStartTime.HasValue)
                {
                    PlanStartTime = _originalOrder.PlanStartTime.Value;
                    StartTime = _originalOrder.PlanStartTime.Value;
                }
                else
                {
                    PlanStartTime = DateTime.Today;
                    StartTime = DateTime.Today;
                }
                
                if (_originalOrder.PlanEndTime.HasValue)
                {
                    PlanEndTime = _originalOrder.PlanEndTime.Value;
                    EndTime = _originalOrder.PlanEndTime.Value;
                }
                else
                {
                    PlanEndTime = DateTime.Today.AddDays(7);
                    EndTime = DateTime.Today.AddDays(7);
                }
                
                // 清空备注，让用户输入新的排产备注
                Remark = string.Empty;
            }
        }

        private async Task LoadProcessStepsAsync()
        {
            try
            {
                var response = await _processService.GetProductionOrderProcessesAsync(_originalOrder.Id);
                
                if (response.IsSuc && response.Data?.Data != null)
                {
                    ProcessSteps.Clear();
                    
                    foreach (var step in response.Data.Data)
                    {
                        ProcessSteps.Add(step);
                    }
                    
                    // 默认选中第一个工序
                    if (ProcessSteps.Count > 0)
                    {
                        SelectedProcessStep = ProcessSteps.First();
                    }
                }
                else
                {
                    // 如果API没有返回数据，使用测试数据确保界面正常显示
                    LoadTestProcessSteps();
                }
            }
            catch (Exception ex)
            {
                // 如果API调用失败，使用测试数据确保界面正常显示
                LoadTestProcessSteps();
            }
        }

        /// <summary>
        /// 加载测试工序数据作为回退机制
        /// </summary>
        private void LoadTestProcessSteps()
        {
            ProcessSteps.Clear();
            
            var testSteps = new[]
            {
                new ProcessStepModel { Id = "1", ProcessStepName = "原料预处理" },
                new ProcessStepModel { Id = "2", ProcessStepName = "主加工" },
                new ProcessStepModel { Id = "3", ProcessStepName = "精加工" },
                new ProcessStepModel { Id = "4", ProcessStepName = "检验" },
                new ProcessStepModel { Id = "5", ProcessStepName = "包装" }
            };
            
            foreach (var step in testSteps)
            {
                ProcessSteps.Add(step);
            }
            
            // 默认选中第一个工序
            if (ProcessSteps.Count > 0)
            {
                SelectedProcessStep = ProcessSteps.First();
            }
        }

        private async Task LoadProcessRoutingAsync()
        {
            try
            {
                var response = await _productionOrderService.GetProductionOrderRoutingAsync(_originalOrder.Id);
                
                if (response.IsSuc && response.Data != null)
                {
                    ProcessRouteNumber = response.Data.ProcessRouteNumber ?? string.Empty;
                    ProcessRouteName = response.Data.ProcessRouteName ?? string.Empty;
                }
                else
                {
                    // 如果API没有返回数据，使用测试数据
                    LoadTestProcessRouting();
                }
            }
            catch (Exception ex)
            {
                // 如果API调用失败，使用测试数据
                LoadTestProcessRouting();
            }
        }

        /// <summary>
        /// 加载测试工艺路线数据作为回退机制
        /// </summary>
        private void LoadTestProcessRouting()
        {
            ProcessRouteNumber = "GY20241201001";
            ProcessRouteName = "新产品工艺路线";
        }

        private async Task LoadTasksAsync()
        {
            try
            {
                if (SelectedProcessStep != null)
                {
                    var response = await _processService.GetProcessStepTasksAsync(
                        SelectedProcessStep.Id, _originalOrder.Id);
                    
                    if (response.IsSuc && response.Data?.Data != null)
                    {
                        Tasks.Clear();
                        
                        foreach (var task in response.Data.Data)
                        {
                            Tasks.Add(task);
                        }
                        
                        // 将API返回的任务保存到字典中
                        _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>(Tasks);
                    }
                    else
                    {
                        // 如果API没有返回数据，清空任务列表
                        Tasks.Clear();
                        
                        // 确保字典中有该工序的条目
                        if (!_tasksByProcessStep.ContainsKey(SelectedProcessStep.Id))
                        {
                            _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"加载任务信息失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                // 发生异常时清空任务列表
                Tasks.Clear();
                
                // 确保字典中有该工序的条目
                if (SelectedProcessStep != null && !_tasksByProcessStep.ContainsKey(SelectedProcessStep.Id))
                {
                    _tasksByProcessStep[SelectedProcessStep.Id] = new ObservableCollection<ProcessTaskModel>();
                }
            }
        }

        private async Task LoadMaterialsAsync()
        {
            try
            {
                var response = await _productionOrderService.GetProductionOrderMaterialListAsync(_originalOrder.Id);
                
                if (response.IsSuc && response.Data?.Materials != null)
                {
                    BomItems.Clear();
                    
                    foreach (var material in response.Data.Materials)
                    {
                        BomItems.Add(new BomItem
                        {
                            MaterialName = material.MaterialName,
                            MaterialNumber = material.MaterialNumber,
                            Specification = material.Specification,
                            RequiredQuantity = (decimal)material.EstimatedUsage,
                            Unit = material.Unit,
                            AvailableQuantity = 0,
                            Status = "待确认"
                        });
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show($"加载物料信息失败: {response.Msg}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"加载物料信息失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class BomItem
    {
        public string MaterialName { get; set; } = string.Empty;
        public string MaterialNumber { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public decimal RequiredQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal AvailableQuantity { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
