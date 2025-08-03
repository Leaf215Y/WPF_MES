using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using WPF_MVVM_Test.MVVM_Model.WorkOrderTask;
using WPF_MVVM_Test.MVVM_ViewModel;
using WPF_MVVM_Test.Services;

namespace WPF_MVVM_Test.MVVM_ViewModel.WorkOrderTask
{
    /// <summary>
    /// 工单任务页面ViewModel
    /// </summary>
    public class WorkOrderTaskViewModel : INotifyPropertyChanged
    {
        #region 私有字段

        private readonly WorkOrderTaskService _workOrderTaskService;
        private readonly SignalRService _signalRService;
        private ObservableCollection<WorkOrderTaskModel> _workOrderTasks;
        private ObservableCollection<WorkOrderTaskModel> _filteredTasks;
        private WorkOrderTaskModel _selectedTask;
        private string _searchText;
        private string _selectedStatus;
        private string _selectedStation;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private bool _isLoading;
        private int _currentPage;
        private int _pageSize;
        private int _totalPages;
        private int _totalCount;
        private bool _isAllSelected;

        #endregion

        #region 构造函数

        public WorkOrderTaskViewModel()
        {
            _workOrderTaskService = new WorkOrderTaskService();
            _signalRService = new SignalRService("http://localhost:64922/workOrderHub");
            WorkOrderTasks = new ObservableCollection<WorkOrderTaskModel>();
            FilteredTasks = new ObservableCollection<WorkOrderTaskModel>();

            // 初始化分页
            CurrentPage = 1;
            PageSize = 10;

            // 初始化SignalR
            InitializeSignalR();

            // 初始化下拉选项
            StatusOptions = new ObservableCollection<string>(_workOrderTaskService.GetStatusOptions());
            StationOptions = new ObservableCollection<string>(_workOrderTaskService.GetStationOptions());

            // 设置默认选项
            SelectedStatus = "全部";
            SelectedStation = "全部";

            // 初始化命令
            InitializeCommands();



            // 加载数据
            _ = LoadDataAsync();
        }

        #endregion

        #region 公共属性

        /// <summary>
        /// 工单任务集合
        /// </summary>
        public ObservableCollection<WorkOrderTaskModel> WorkOrderTasks
        {
            get => _workOrderTasks;
            set => SetProperty(ref _workOrderTasks, value);
        }

        /// <summary>
        /// 过滤后的任务集合
        /// </summary>
        public ObservableCollection<WorkOrderTaskModel> FilteredTasks
        {
            get => _filteredTasks;
            set => SetProperty(ref _filteredTasks, value);
        }

        /// <summary>
        /// 选中的任务
        /// </summary>
        public WorkOrderTaskModel SelectedTask
        {
            get => _selectedTask;
            set => SetProperty(ref _selectedTask, value);
        }

        /// <summary>
        /// 搜索文本
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterTasks();
                }
            }
        }

        /// <summary>
        /// 选中的状态
        /// </summary>
        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (SetProperty(ref _selectedStatus, value))
                {
                    FilterTasks();
                }
            }
        }

        /// <summary>
        /// 选中的站点
        /// </summary>
        public string SelectedStation
        {
            get => _selectedStation;
            set
            {
                if (SetProperty(ref _selectedStation, value))
                {
                    FilterTasks();
                }
            }
        }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => SetProperty(ref _pageSize, value);
        }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages
        {
            get => _totalPages;
            set => SetProperty(ref _totalPages, value);
        }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount
        {
            get => _totalCount;
            set => SetProperty(ref _totalCount, value);
        }

        /// <summary>
        /// 状态选项
        /// </summary>
        public ObservableCollection<string> StatusOptions { get; set; }

        /// <summary>
        /// 站点选项
        /// </summary>
        public ObservableCollection<string> StationOptions { get; set; }

        /// <summary>
        /// 是否全选
        /// </summary>
        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                _isAllSelected = value;
                OnPropertyChanged();

                // 直接更新所有未派工任务的选择状态
                if (FilteredTasks != null)
                {
                    foreach (var task in FilteredTasks.Where(t => t.Status == "未派工"))
                    {
                        task.IsSelected = value;
                    }
                }

                // 更新相关属性
                OnPropertyChanged(nameof(HasSelectedTasks));
                OnPropertyChanged(nameof(SelectedTasksCountText));
            }
        }

        /// <summary>
        /// 是否有选中的任务
        /// </summary>
        public bool HasSelectedTasks => FilteredTasks?.Any(t => t.IsSelected && t.Status == "未派工") == true;

        /// <summary>
        /// 选中任务数量文本
        /// </summary>
        public string SelectedTasksCountText
        {
            get
            {
                var selectedCount = FilteredTasks?.Count(t => t.IsSelected && t.Status == "未派工") ?? 0;
                var totalUnassigned = FilteredTasks?.Count(t => t.Status == "未派工") ?? 0;
                return $"已选择 {selectedCount} 个未派工任务，共 {totalUnassigned} 个未派工任务";
            }
        }

        #endregion

        #region 命令

        public ICommand SearchCommand { get; private set; }
        public ICommand ResetCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }
        public ICommand StartTaskCommand { get; private set; }
        public ICommand CompleteTaskCommand { get; private set; }
        public ICommand PauseTaskCommand { get; private set; }
        public ICommand EditTaskCommand { get; private set; }
        public ICommand StartWorkCommand { get; private set; }
        public ICommand CloseTaskCommand { get; private set; }
        public ICommand ReportWorkCommand { get; private set; }
        public ICommand RestartTaskCommand { get; private set; }
        public ICommand ViewTaskCommand { get; private set; }
        public ICommand FirstPageCommand { get; private set; }
        public ICommand PreviousPageCommand { get; private set; }
        public ICommand NextPageCommand { get; private set; }
        public ICommand LastPageCommand { get; private set; }
        public ICommand SelectAllCommand { get; private set; }
        public ICommand BatchDispatchCommand { get; private set; }
        public ICommand TaskSelectionChangedCommand { get; private set; }

        #endregion

        #region 私有方法

        private void InitializeCommands()
        {
            SearchCommand = new RelayCommand(async () => await SearchAsync());
            ResetCommand = new RelayCommand(ResetSearch);
            RefreshCommand = new RelayCommand(async () => await LoadDataAsync());
            StartTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await StartTaskAsync(task));
            CompleteTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await CompleteTaskAsync(task));
            PauseTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await PauseTaskAsync(task));
            EditTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await EditTaskAsync(task));
            StartWorkCommand = new RelayCommand<WorkOrderTaskModel>(async task => await StartWorkAsync(task));
            CloseTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await CloseTaskAsync(task));
            ReportWorkCommand = new RelayCommand<WorkOrderTaskModel>(async task => await ReportWorkAsync(task));
            RestartTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await RestartTaskAsync(task));
            ViewTaskCommand = new RelayCommand<WorkOrderTaskModel>(async task => await ViewTaskAsync(task));
            FirstPageCommand = new RelayCommand(GoToFirstPage, () => CurrentPage > 1);
            PreviousPageCommand = new RelayCommand(GoToPreviousPage, () => CurrentPage > 1);
            NextPageCommand = new RelayCommand(GoToNextPage, () => CurrentPage < TotalPages);
            LastPageCommand = new RelayCommand(GoToLastPage, () => CurrentPage < TotalPages);
            SelectAllCommand = new RelayCommand(ToggleSelectAll);
            BatchDispatchCommand = new RelayCommand(async () => await BatchDispatchAsync(), () => HasSelectedTasks);
            TaskSelectionChangedCommand = new RelayCommand<WorkOrderTaskModel>(OnTaskSelectionChanged);
        }

        private async Task LoadDataAsync()
        {
            try
            {
                IsLoading = true;
                System.Diagnostics.Debug.WriteLine($"开始加载数据 - 页码: {CurrentPage}, 页大小: {PageSize}");

                // 使用新的API方法获取分页数据
                var (tasks, totalCount) = await _workOrderTaskService.GetWorkOrderTasksAsync(CurrentPage, PageSize);

                System.Diagnostics.Debug.WriteLine($"API返回数据 - 任务数量: {tasks?.Count ?? 0}, 总数量: {totalCount}");

                // 在UI线程上更新数据
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    WorkOrderTasks.Clear();
                    if (tasks != null)
                    {
                        foreach (var task in tasks)
                        {
                            WorkOrderTasks.Add(task);
                        }
                    }

                    // 更新分页信息
                    TotalCount = totalCount;
                    TotalPages = totalCount > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 1;

                    // 直接显示API返回的数据，不再进行本地搜索
                    FilteredTasks.Clear();
                    if (tasks != null)
                    {
                        foreach (var task in tasks)
                        {
                            FilteredTasks.Add(task);
                        }
                    }

                    // 重置选择状态
                    ResetSelectionState();
                });

                System.Diagnostics.Debug.WriteLine($"数据加载完成 - 显示任务数量: {FilteredTasks.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载数据失败: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"异常详情: {ex}");

                // 在UI线程上显示错误信息
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"加载数据失败: {ex.Message}\n\n请检查网络连接和后端服务是否正常运行。",
                        "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SearchAsync()
        {
            try
            {
                IsLoading = true;

                // 重新加载当前页的数据
                // 注意：这里简化处理，实际应该将搜索条件传递给API
                var (tasks, totalCount) = await _workOrderTaskService.GetWorkOrderTasksAsync(CurrentPage, PageSize);

                // 本地过滤（临时方案，理想情况下应该在API端处理）
                var filteredTasks = tasks.AsEnumerable();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    filteredTasks = filteredTasks.Where(t =>
                        t.TaskName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
                        t.TaskNumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);
                }

                if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "全部")
                {
                    filteredTasks = filteredTasks.Where(t => t.Status == SelectedStatus);
                }

                if (!string.IsNullOrEmpty(SelectedStation) && SelectedStation != "全部")
                {
                    filteredTasks = filteredTasks.Where(t => t.StationName == SelectedStation);
                }

                if (StartDate.HasValue)
                {
                    filteredTasks = filteredTasks.Where(t => t.PlanStartTime >= StartDate.Value);
                }

                if (EndDate.HasValue)
                {
                    filteredTasks = filteredTasks.Where(t => t.PlanStartTime <= EndDate.Value);
                }

                var resultTasks = filteredTasks.ToList();

                FilteredTasks.Clear();
                foreach (var task in resultTasks)
                {
                    FilteredTasks.Add(task);
                }

                // 重置选择状态
                ResetSelectionState();

                // 更新分页信息（基于过滤后的结果）
                TotalCount = resultTasks.Count;
                TotalPages = Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"搜索失败: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void FilterTasks()
        {
            _ = SearchAsync();
        }

        private void ResetSearch()
        {
            SearchText = string.Empty;
            SelectedStatus = "全部";
            SelectedStation = "全部";
            StartDate = null;
            EndDate = null;
            CurrentPage = 1;
            _ = SearchAsync();
        }

        private async Task StartTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null && task.Status == "未派工")
            {
                try
                {
                    var dialog = new MVVM_View.WorkOrderTask.WorkOrderTaskEditDialog(task, false);
                    var result = dialog.ShowDialog();

                    if (result == true && dialog.IsConfirmed)
                    {
                        // 派工成功，刷新数据
                        await SearchAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"打开派工对话框失败: {ex.Message}");
                }
            }
        }

        private async Task CompleteTaskAsync(WorkOrderTaskModel task)
        {
            if (task?.CanComplete == true)
            {
                var success = await _workOrderTaskService.CompleteTaskAsync(task.Id);
                if (success)
                {
                    task.Status = "已完成";
                    task.ActualEndTime = DateTime.Now;
                }
            }
        }

        private async Task PauseTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null)
            {
                var success = await _workOrderTaskService.PauseTaskAsync(task.Id);
                if (success)
                {
                    task.Status = "已暂停";
                }
            }
        }

        private async Task EditTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null)
            {
                try
                {
                    var dialog = new MVVM_View.WorkOrderTask.WorkOrderTaskEditDialog(task, true);
                    var result = dialog.ShowDialog();

                    if (result == true && dialog.IsConfirmed)
                    {
                        // 编辑成功，刷新数据
                        await SearchAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"打开编辑对话框失败: {ex.Message}");
                }
            }
        }

        private async Task StartWorkAsync(WorkOrderTaskModel task)
        {
            if (task != null && task.Status == "已下达")
            {
                var success = await _workOrderTaskService.StartTaskAsync(task.Id);
                if (success)
                {
                    task.Status = "进行中";
                    task.ActualStartTime = DateTime.Now;
                }
            }
        }

        private async Task CloseTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null)
            {
                var success = await _workOrderTaskService.UpdateTaskStatusAsync(task.Id, "已关闭");
                if (success)
                {
                    task.Status = "已关闭";
                }
            }
        }

        private async Task ReportWorkAsync(WorkOrderTaskModel task)
        {
            if (task != null)
            {
                try
                {
                    // 打开报工对话框
                    var dialog = new WPF_MVVM_Test.MVVM_View.WorkOrderTask.WorkReportDialog(task);
                    var result = dialog.ShowDialog();

                    if (result == true)
                    {
                        // 获取用户输入的报工数据
                        var reportRequest = dialog.GetWorkReportRequest();

                        // 提交报工数据
                        var success = await _workOrderTaskService.SubmitWorkReportAsync(task, reportRequest);

                        if (success)
                        {
                            System.Diagnostics.Debug.WriteLine($"报工成功: {task.TaskName}");
                            // 显示成功消息
                            System.Windows.MessageBox.Show("报工成功！", "提示",
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                            // 刷新数据
                            await LoadDataAsync();
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"报工失败: {task.TaskName}");
                            System.Windows.MessageBox.Show("报工失败，请重试！", "错误",
                                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"报工异常: {ex.Message}");
                    System.Windows.MessageBox.Show($"报工异常: {ex.Message}", "错误",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private async Task RestartTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null && (task.Status == "已完成" || task.Status == "已关闭"))
            {
                var success = await _workOrderTaskService.UpdateTaskStatusAsync(task.Id, "未派工");
                if (success)
                {
                    task.Status = "未派工";
                    task.ActualStartTime = null;
                    task.ActualEndTime = null;
                }
            }
        }

        private async Task ViewTaskAsync(WorkOrderTaskModel task)
        {
            if (task != null)
            {
                // 这里应该打开查看详情对话框
                // 目前只是模拟操作
                await Task.Delay(100);
                System.Diagnostics.Debug.WriteLine($"查看任务详情: {task.TaskName}");
            }
        }

        #endregion

        #region 分页方法

        private void GoToFirstPage()
        {
            CurrentPage = 1;
            _ = SearchAsync();
        }

        private void GoToPreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                _ = SearchAsync();
            }
        }

        private void GoToNextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                _ = SearchAsync();
            }
        }

        private void GoToLastPage()
        {
            CurrentPage = TotalPages;
            _ = SearchAsync();
        }

        #endregion

        #region 批量派工相关方法

        /// <summary>
        /// 更新所有任务的选中状态
        /// </summary>
        private void UpdateAllTasksSelection(bool isSelected)
        {
            if (FilteredTasks == null) return;

            foreach (var task in FilteredTasks.Where(t => t.Status == "未派工"))
            {
                task.IsSelected = isSelected;
            }
        }

        /// <summary>
        /// 切换全选状态
        /// </summary>
        private void ToggleSelectAll()
        {
            IsAllSelected = !IsAllSelected;
        }

        /// <summary>
        /// 批量派工
        /// </summary>
        private async Task BatchDispatchAsync()
        {
            // 获取选中的未派工任务
            var selectedTasks = FilteredTasks?.Where(t => t.IsSelected && t.Status == "未派工").ToList();

            if (selectedTasks == null || selectedTasks.Count == 0)
            {
                System.Windows.MessageBox.Show("请选择要派工的任务！", "提示",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return;
            }

            // 显示派工对话框
            var dialog = new WPF_MVVM_Test.MVVM_View.WorkOrderTask.DispatchDialog(selectedTasks);
            if (dialog.ShowDialog() == true)
            {
                // 派工成功后，更新任务状态并刷新界面
                foreach (var task in selectedTasks)
                {
                    task.Status = "已派工";
                    task.IsSelected = false;
                }

                // 刷新界面
                OnPropertyChanged(nameof(FilteredTasks));
                OnPropertyChanged(nameof(HasSelectedTasks));
                OnPropertyChanged(nameof(SelectedTasksCountText));
                OnPropertyChanged(nameof(IsAllSelected));

                System.Windows.MessageBox.Show($"成功派工 {selectedTasks.Count} 个任务！", "成功",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 任务选择状态改变时的处理
        /// </summary>
        public void OnTaskSelectionChanged(WorkOrderTaskModel task)
        {
            // 更新相关属性
            OnPropertyChanged(nameof(HasSelectedTasks));
            OnPropertyChanged(nameof(SelectedTasksCountText));

            // 检查是否所有未派工任务都被选中
            var unassignedTasks = FilteredTasks?.Where(t => t.Status == "未派工").ToList();
            if (unassignedTasks != null && unassignedTasks.Any())
            {
                _isAllSelected = unassignedTasks.All(t => t.IsSelected);
                OnPropertyChanged(nameof(IsAllSelected));
            }
        }

        /// <summary>
        /// 重置选择状态
        /// </summary>
        private void ResetSelectionState()
        {
            // 清除所有任务的选择状态
            if (FilteredTasks != null)
            {
                foreach (var task in FilteredTasks)
                {
                    task.IsSelected = false;
                }
            }

            // 重置全选状态
            _isAllSelected = false;
            OnPropertyChanged(nameof(IsAllSelected));
            OnPropertyChanged(nameof(HasSelectedTasks));
            OnPropertyChanged(nameof(SelectedTasksCountText));
        }



        #endregion

        #region INotifyPropertyChanged实现

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        #endregion

        #region SignalR相关方法

        /// <summary>
        /// 初始化SignalR连接
        /// </summary>
        private async void InitializeSignalR()
        {
            try
            {
                _signalRService.NotificationReceived += OnWorkOrderUpdatedFromSignalR;
                var connected = await _signalRService.ConnectAsync();
                if (!connected)
                {
                    System.Diagnostics.Debug.WriteLine("SignalR连接失败，将使用轮询模式");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"初始化SignalR时出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 处理SignalR工单更新消息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="message"></param>
        private void OnWorkOrderUpdatedFromSignalR(object sender, string message)
        {
            try
            {
                // 在UI线程上执行
                Application.Current?.Dispatcher.Invoke(async () =>
                {
                    System.Diagnostics.Debug.WriteLine($"收到SignalR消息: {message}");
                    // 刷新数据
                    await LoadDataAsync();
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"处理SignalR消息时出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            try
            {
                _signalRService?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"释放SignalR资源时出错: {ex.Message}");
            }
        }

        #endregion
    }
}
