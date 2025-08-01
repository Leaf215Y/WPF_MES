using System;
using System.Collections.Generic;

namespace WPF_MVVM_Test.MVVM_Model.LMZWorkSchedule
{
    /// <summary>
    /// 报工质检数据项模型
    /// </summary>
    public class WorkReportQualityItem
    {
        public string Id { get; set; } = string.Empty;
        public int SequenceNumber { get; set; }
        public string TaskNumber { get; set; } = string.Empty;
        public string InspectionCode { get; set; } = string.Empty;
        public string InspectionName { get; set; } = string.Empty;
        public string InspectionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public string ProcessStepId { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string StationId { get; set; } = string.Empty;
        public string TeamId { get; set; } = string.Empty;
        public string ReporterId { get; set; } = string.Empty;
        public string InspectorId { get; set; } = string.Empty;
        public string InspectorName { get; set; } = string.Empty;
        public int ReportedQuantity { get; set; }
        public DateTime? ReportTime { get; set; }
        public DateTime? InspectionTime { get; set; }
        public string InspectionDepartment { get; set; } = string.Empty;
        public int TestedQuantity { get; set; }
        public int QualifiedQuantity { get; set; }
        public int UnqualifiedQuantity { get; set; }
        public string OverallResult { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public DateTime? PlanStartTime { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderName { get; set; } = string.Empty;
        public string ProductionPlanId { get; set; } = string.Empty;
        public string Specification { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal OrderPlanQuantity { get; set; }
        public decimal OrderActualQuantity { get; set; }
        public DateTime? OrderPlanStartTime { get; set; }
        public DateTime? OrderPlanEndTime { get; set; }
        public DateTime? OrderActualStartTime { get; set; }
        public DateTime? OrderActualEndTime { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
    }

    /// <summary>
    /// 报工质检分页数据模型
    /// </summary>
    public class WorkReportQualityPagedData
    {
        public int TotalCount { get; set; }
        public int TotalPage { get; set; }
        public List<WorkReportQualityItem> Data { get; set; } = new List<WorkReportQualityItem>();
    }

    /// <summary>
    /// 报工质检API响应模型
    /// </summary>
    public class WorkReportQualityApiResponse
    {
        public WorkReportQualityPagedData Data { get; set; } = new WorkReportQualityPagedData();
        public bool IsSuc { get; set; }
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
    }

    /// <summary>
    /// 报工质检查询参数模型
    /// </summary>
    public class WorkReportQualityQueryParams
    {
        public string OrderName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}