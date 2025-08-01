using System;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace WPF_MVVM_Test.MVVM_Model.Process
{
    /// <summary>
    /// 工艺流程任务模型
    /// </summary>
    public class ProcessTaskModel : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private int _sequenceNo;
        private string _taskId = string.Empty;
        private string _taskName = string.Empty;
        private string _stationName = string.Empty;
        private string _stationId = string.Empty;
        private decimal _plannedQuantity;
        private DateTime? _plannedStartTime;
        private DateTime? _plannedEndTime;
        private string _taskColor = "#1890FF";
        private bool _isSelected = false;

        /// <summary>
        /// 任务ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }

        /// <summary>
        /// 序号
        /// </summary>
        [JsonPropertyName("sequenceNo")]
        public int SequenceNo
        {
            get => _sequenceNo;
            set
            {
                if (_sequenceNo != value)
                {
                    _sequenceNo = value;
                    OnPropertyChanged(nameof(SequenceNo));
                }
            }
        }

        /// <summary>
        /// 任务编号
        /// </summary>
        [JsonPropertyName("taskId")]
        public string TaskId
        {
            get => _taskId;
            set
            {
                if (_taskId != value)
                {
                    _taskId = value;
                    OnPropertyChanged(nameof(TaskId));
                }
            }
        }

        /// <summary>
        /// 任务名称
        /// </summary>
        [JsonPropertyName("taskName")]
        public string TaskName
        {
            get => _taskName;
            set
            {
                if (_taskName != value)
                {
                    _taskName = value;
                    OnPropertyChanged(nameof(TaskName));
                }
            }
        }

        /// <summary>
        /// 站点名称
        /// </summary>
        [JsonPropertyName("stationName")]
        public string StationName
        {
            get => _stationName;
            set
            {
                if (_stationName != value)
                {
                    _stationName = value;
                    OnPropertyChanged(nameof(StationName));
                }
            }
        }

        /// <summary>
        /// 站点编号
        /// </summary>
        [JsonPropertyName("stationId")]
        public string StationId
        {
            get => _stationId;
            set
            {
                if (_stationId != value)
                {
                    _stationId = value;
                    OnPropertyChanged(nameof(StationId));
                }
            }
        }

        /// <summary>
        /// 计划数量
        /// </summary>
        [JsonPropertyName("plannedQuantity")]
        public decimal PlannedQuantity
        {
            get => _plannedQuantity;
            set
            {
                if (_plannedQuantity != value)
                {
                    _plannedQuantity = value;
                    OnPropertyChanged(nameof(PlannedQuantity));
                }
            }
        }

        /// <summary>
        /// 计划开工时间
        /// </summary>
        [JsonPropertyName("plannedStartTime")]
        public DateTime? PlannedStartTime
        {
            get => _plannedStartTime;
            set
            {
                if (_plannedStartTime != value)
                {
                    _plannedStartTime = value;
                    OnPropertyChanged(nameof(PlannedStartTime));
                }
            }
        }

        /// <summary>
        /// 计划完工时间
        /// </summary>
        [JsonPropertyName("plannedEndTime")]
        public DateTime? PlannedEndTime
        {
            get => _plannedEndTime;
            set
            {
                if (_plannedEndTime != value)
                {
                    _plannedEndTime = value;
                    OnPropertyChanged(nameof(PlannedEndTime));
                }
            }
        }

        /// <summary>
        /// 任务颜色
        /// </summary>
        [JsonPropertyName("taskColor")]
        public string TaskColor
        {
            get => _taskColor;
            set
            {
                if (_taskColor != value)
                {
                    _taskColor = value;
                    OnPropertyChanged(nameof(TaskColor));
                }
            }
        }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// 工艺流程任务API响应模型
    /// </summary>
    public class ProcessTaskApiResponse
    {
        [JsonPropertyName("data")]
        public List<ProcessTaskModel> Data { get; set; } = new List<ProcessTaskModel>();

        [JsonPropertyName("isSuc")]
        public bool IsSuc { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("msg")]
        public string Msg { get; set; } = string.Empty;
    }
} 