using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF_MVVM_Test.MVVM_Model.Process;
using WPF_MVVM_Test.MVVM_Services;

namespace WPF_MVVM_Test.MVVM_ViewModel.Process_process
{
    /// <summary>
    /// 工艺流程ViewModel
    /// </summary>
    public class ProcessFlowViewModel : BaseViewModel
    {
        private readonly ProcessService _processService;
        private string _productionOrderId;
        private string _processRouteName = "新产品工艺路线";
        private string _processRouteNumber = "GYLX05484";
        private bool _isLoading;
        private ProcessStepModel? _selectedProcessStep;

        public ProcessFlowViewModel(string productionOrderId)
        {
            _productionOrderId = productionOrderId;
            _processService = new ProcessService();
            
            // 初始化命令
            InitializeCommands();
            
            // 加载工序数据
            _ = LoadProcessStepsAsync();
        }

        #region 属性

        /// <summary>
        /// 工艺路线名称
        /// </summary>
        public string ProcessRouteName
        {
            get => _processRouteName;
            set => SetProperty(ref _processRouteName, value);
        }

        /// <summary>
        /// 工艺路线编号
        /// </summary>
        public string ProcessRouteNumber
        {
            get => _processRouteNumber;
            set => SetProperty(ref _processRouteNumber, value);
        }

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
                if (SetProperty(ref _selectedProcessStep, value))
                {
                    // 选中工序变化时，加载对应的任务信息
                    _ = LoadTasksAsync();
                }
            }
        }

        /// <summary>
        /// 任务列表
        /// </summary>
        public ObservableCollection<ProcessTaskModel> Tasks { get; set; } = new ObservableCollection<ProcessTaskModel>();

        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        #endregion

        #region 命令

        public ICommand SelectProcessStepCommand { get; private set; } = null!;
        public ICommand AddTaskCommand { get; private set; } = null!;
        public ICommand EditTaskCommand { get; private set; } = null!;
        public ICommand DeleteTaskCommand { get; private set; } = null!;
        public ICommand ViewMaterialsCommand { get; private set; } = null!;

        #endregion

        #region 私有方法

        private void InitializeCommands()
        {
            SelectProcessStepCommand = CreateCommand<ProcessStepModel>(SelectProcessStep);
            AddTaskCommand = CreateCommand(AddTask);
            EditTaskCommand = CreateCommand<ProcessTaskModel>(EditTask);
            DeleteTaskCommand = CreateCommand<ProcessTaskModel>(DeleteTask);
            ViewMaterialsCommand = CreateCommand<ProcessTaskModel>(ViewMaterials);
        }

        /// <summary>
        /// 加载工序列表
        /// </summary>
        private async Task LoadProcessStepsAsync()
        {
            try
            {
                IsLoading = true;
                
                // 模拟API调用延迟
                await Task.Delay(500);
                
                var response = await _processService.GetProductionOrderProcessesAsync(_productionOrderId);
                
                if (response.IsSuc && response.Data?.Data != null)
                {
                    ProcessSteps.Clear();
                    
                    foreach (var processStep in response.Data.Data)
                    {
                        ProcessSteps.Add(processStep);
                    }
                    
                    // 默认选中第一个工序
                    if (ProcessSteps.Count > 0)
                    {
                        SelectedProcessStep = ProcessSteps.First();
                    }
                }
                else
                {
                    // 如果API调用失败，使用测试数据
                    LoadTestProcessSteps();
                }
            }
            catch (Exception ex)
            {
                // 如果发生异常，使用测试数据
                LoadTestProcessSteps();
                System.Diagnostics.Debug.WriteLine($"加载工序列表异常: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 加载测试工序数据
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

        /// <summary>
        /// 加载任务信息
        /// </summary>
        private async Task LoadTasksAsync()
        {
            if (SelectedProcessStep == null) return;

            try
            {
                IsLoading = true;
                
                // 模拟API调用延迟
                await Task.Delay(300);
                
                var response = await _processService.GetProcessStepTasksAsync(
                    SelectedProcessStep.Id, _productionOrderId);
                
                if (response.IsSuc && response.Data?.Data != null)
                {
                    Tasks.Clear();
                    
                    foreach (var task in response.Data.Data)
                    {
                        Tasks.Add(task);
                    }
                }
                else
                {
                    // 如果没有任务数据，使用测试数据
                    LoadTestTasks();
                }
            }
            catch (Exception ex)
            {
                // 如果发生异常，使用测试数据
                LoadTestTasks();
                System.Diagnostics.Debug.WriteLine($"加载任务信息异常: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 加载测试任务数据
        /// </summary>
        private void LoadTestTasks()
        {
            Tasks.Clear();
            
            var testTasks = new[]
            {
                new ProcessTaskModel 
                { 
                    Id = "1", 
                    SequenceNo = 1, 
                    TaskId = "RWBH001", 
                    TaskName = "任务一", 
                    StationName = "站点一", 
                    StationId = "zd0001", 
                    PlannedQuantity = 50, 
                    PlannedStartTime = DateTime.Now.AddHours(1), 
                    PlannedEndTime = DateTime.Now.AddHours(3),
                    TaskColor = "#1890FF"
                },
                new ProcessTaskModel 
                { 
                    Id = "2", 
                    SequenceNo = 2, 
                    TaskId = "RWBH002", 
                    TaskName = "任务二", 
                    StationName = "站点二", 
                    StationId = "zd0002", 
                    PlannedQuantity = 60, 
                    PlannedStartTime = DateTime.Now.AddHours(3), 
                    PlannedEndTime = DateTime.Now.AddHours(5),
                    TaskColor = "#52C41A"
                },
                new ProcessTaskModel 
                { 
                    Id = "3", 
                    SequenceNo = 3, 
                    TaskId = "RWBH003", 
                    TaskName = "任务三", 
                    StationName = "站点三", 
                    StationId = "zd0003", 
                    PlannedQuantity = 40, 
                    PlannedStartTime = DateTime.Now.AddHours(5), 
                    PlannedEndTime = DateTime.Now.AddHours(7),
                    TaskColor = "#FA8C16"
                }
            };
            
            foreach (var task in testTasks)
            {
                Tasks.Add(task);
            }
        }

        /// <summary>
        /// 选择工序
        /// </summary>
        private void SelectProcessStep(ProcessStepModel processStep)
        {
            if (processStep == null) return;

            // 更新选中状态
            foreach (var step in ProcessSteps)
            {
                step.IsSelected = (step == processStep);
            }
            
            SelectedProcessStep = processStep;
        }

        /// <summary>
        /// 新增任务
        /// </summary>
        private void AddTask()
        {
            if (SelectedProcessStep == null)
            {
                MessageBox.Show("请先选择一个工序", "提示", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // TODO: 实现新增任务对话框
            MessageBox.Show($"为工序 '{SelectedProcessStep.ProcessStepName}' 新增任务", "提示", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 编辑任务
        /// </summary>
        private void EditTask(ProcessTaskModel task)
        {
            if (task == null) return;

            // TODO: 实现编辑任务对话框
            MessageBox.Show($"编辑任务 '{task.TaskName}'", "提示", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        private async void DeleteTask(ProcessTaskModel task)
        {
            if (task == null) return;

            var result = MessageBox.Show($"确定要删除任务 '{task.TaskName}' 吗？", "确认删除", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result != MessageBoxResult.Yes) return;

            try
            {
                var response = await _processService.DeleteTaskAsync(task.Id);
                
                if (response.IsSuc)
                {
                    Tasks.Remove(task);
                    MessageBox.Show("删除成功", "提示", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"删除失败: {response.Msg}", "错误", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除任务异常: {ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 查看物料
        /// </summary>
        private void ViewMaterials(ProcessTaskModel task)
        {
            if (task == null) return;

            // TODO: 实现查看物料对话框
            MessageBox.Show($"查看任务 '{task.TaskName}' 的物料信息", "提示", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _processService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
} 