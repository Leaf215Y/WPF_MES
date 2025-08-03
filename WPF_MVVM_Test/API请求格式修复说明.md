# API请求格式修复说明

## 问题描述

虽然字段检查显示"所有数据字段都正常"，但API调用仍然报错"工单任务列表不能为空"。

## 根本原因

**API请求格式不匹配** - 我们的代码使用了错误的JSON结构。

### 错误的JSON结构（之前）
```json
{
  "dto": {
    "tasks": [
      {
        "sequenceNumber": 0,
        "taskNumber": "string",
        // ... 其他字段
      }
    ]
  }
}
```

### 正确的JSON结构（curl命令显示）
```json
{
  "tasks": [
    {
      "sequenceNumber": 0,
      "taskNumber": "string",
      "taskName": "string",
      "productionOrderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "stationName": "string",
      "processCode": "string",
      "processName": "string",
      "processFlow": "string",
      "processType": "string",
      "taskColor": "string",
      "planQuantity": 0.01,
      "planStartTime": "2025-08-01T14:09:51.930Z",
      "planEndTime": "2025-08-01T14:09:51.930Z",
      "planDuration": 0.01,
      "status": "string",
      "processRouteId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "processStepId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "priority": 4,
      "remarks": "string"
    }
  ]
}
```

## 解决方案

### 1. 移除DTO包装
不再使用`BatchAddWorkOrderTasksDtoRequest`，直接使用`BatchAddWorkOrderTasksRequest`。

### 2. 修改API调用
```csharp
// 之前（错误）
var dtoRequest = new BatchAddWorkOrderTasksDtoRequest
{
    Dto = batchRequest
};
var response = await _processService.BatchAddWorkOrderTasksAsync(dtoRequest);

// 现在（正确）
var response = await _processService.BatchAddWorkOrderTasksAsync(batchRequest);
```

### 3. 修改测试方法
```csharp
// 之前（错误）
var testDtoRequest = new BatchAddWorkOrderTasksDtoRequest
{
    Dto = testBatchRequest
};
var response = await _processService.BatchAddWorkOrderTasksAsync(testDtoRequest);

// 现在（正确）
var response = await _processService.BatchAddWorkOrderTasksAsync(testBatchRequest);
```

### 4. 修改直接测试方法
```csharp
// 之前（错误）
var jsonData = @"{
  ""dto"": {
    ""tasks"": [
      // ...
    ]
  }
}";

// 现在（正确）
var jsonData = @"{
  ""tasks"": [
    // ...
  ]
}";
```

## 修改的文件

### 1. ScheduleProductionDialogViewModel.cs
- `ConfirmSchedule()` 方法 - 移除DTO包装
- `TestApiCall()` 方法 - 移除DTO包装
- `DirectTestApiCall()` 方法 - 修改JSON结构

### 2. 调试功能增强
- 添加了`CheckTaskDictionary()` 方法
- 增强了`ShowTaskDataStatistics()` 方法的调试日志
- 在XAML中添加了"📋 字典检查"按钮

## 验证步骤

### 1. 编译检查
```bash
# 清理并重新编译
Clean Solution
Rebuild Solution
```

### 2. 功能测试
1. **字典检查** - 点击"📋 字典检查"按钮，确认任务字典状态
2. **字段检查** - 点击"🔍 字段检查"按钮，确认数据完整性
3. **任务统计** - 点击"📊 任务统计"按钮，查看任务数量
4. **直接测试** - 点击"🔧 直接测试"按钮，测试原始JSON格式
5. **API测试** - 点击"🧪 测试API"按钮，测试C#模型序列化
6. **确定排产** - 点击"✅ 确定排产"按钮，进行实际排产

### 3. 预期结果
- 所有检查都应该显示正常
- API调用应该成功
- 返回结果应该是：`{"isSuc": true, "code": 200, "msg": "成功"}`

## 调试信息

### 查看调试日志
1. 打开Visual Studio
2. 运行应用程序
3. 打开"输出"窗口
4. 执行各种操作
5. 查看详细的调试日志

### 关键调试信息
```
[时间] === 任务数据统计开始 ===
[时间] 工序总数: X
[时间] 任务字典键数量: X
[时间] 总任务数: X
[时间] === 任务数据统计结束 ===

[时间] 开始收集任务数据
[时间] 总任务数量: X
[时间] 创建默认任务成功: 任务名称 (编号: 任务编号)
[时间] 默认任务创建完成，总任务数: X
```

## 总结

问题的根本原因是**API请求格式不匹配**：
- 后端期望直接的`tasks`数组
- 我们的代码错误地使用了`dto`包装

修复后：
1. ✅ 移除了DTO包装
2. ✅ 使用正确的JSON结构
3. ✅ 增强了调试功能
4. ✅ 添加了详细的日志记录

现在API调用应该能够正常工作，不再出现"工单任务列表不能为空"的错误。 