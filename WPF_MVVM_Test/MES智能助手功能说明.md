# MES 智能助手功能说明

## 概述

基于现有的 AI 聊天功能，新增了"MES 智能助手"页面，专门为 MES（制造执行系统）提供智能支持。

## 新增文件

### 1. 服务层

- **WPF_MVVM_Test\Services\MesAiService.cs**
  - 新的 MES AI 服务类
  - 调用新的 API 接口：`http://8.140.242.140:8888/api/LangChain/quick-send`
  - 使用简化的请求格式，只需要发送 content 字段

### 2. 模型层

- **WPF_MVVM_Test\MVVM_Model\ChatModels.cs** (已更新)
  - 新增 `MesAiRequest` 类：简化的请求模型
  - 新增 `MesAiResponse` 类：包含完整的响应字段

### 3. ViewModel 层

- **WPF_MVVM_Test\MVVM_ViewModel\MesAiChatViewModel.cs**
  - 新的 MES AI 聊天 ViewModel
  - 继承自 BaseViewModel，实现 MVVM 模式
  - 包含发送消息、清空聊天等功能

### 4. 视图层

- **WPF_MVVM_Test\MVVM_View\UserControl\MesAiChat.xaml**

  - 新的 MES AI 聊天用户控件界面
  - 专门针对 MES 系统优化的 UI 设计
  - 包含输入框、发送按钮、聊天记录显示等

- **WPF_MVVM_Test\MVVM_View\UserControl\MesAiChat.xaml.cs**
  - MES AI 聊天用户控件的代码后置
  - 处理键盘事件、滚动等交互逻辑

## 修改的文件

### 1. MainWindowViewModel.cs

- 新增 `MesAiChatViewModel` 属性
- 新增 `ShowMesAiChatCommand` 命令
- 新增 `IsMesAiChatPageVisible` 页面可见性属性
- 在属性变更通知中添加 MES 智能助手页面

### 2. MainWindow.xaml

- 新增"🏭 MES 智能助手"菜单按钮
- 新增 MES 智能助手页面的 ContentControl
- 绑定到相应的 ViewModel 和可见性属性

## API 接口对比

### 原 AI 助手接口

- **URL**: `http://8.140.51.34:44394/api/app/kou-zi-aI/send-stream-merged`
- **请求格式**:

```json
{
  "content": "用户消息",
  "botId": "7524702072735367168",
  "userId": "123",
  "conversationId": "123",
  "stream": false,
  "autoSaveHistory": true
}
```

### 新 MES 智能助手接口

- **健康检查 URL**: `http://101.200.57.145:8888/api/LangChain/health-check`
- **发送消息 URL**: `http://101.200.57.145:8888/api/LangChain/quick-send`
- **请求格式**:

```json
{
  "userId": "用户ID（可选）",
  "content": "用户消息"
}
```

## 功能特点

1. **独立页面**: MES 智能助手作为独立页面，不影响原有 AI 助手功能
2. **专业定位**: 专门针对 MES 系统提供智能支持
3. **健康检查**: 启动时自动检查服务状态，确保服务可用
4. **服务状态显示**: 实时显示服务连接状态
5. **用户 ID 支持**: 支持传递用户 ID 参数（可选）
6. **一致体验**: 保持与原 AI 助手相同的用户体验和交互方式
7. **云端服务**: 使用云端 API 服务，功能更强大

## 使用方法

1. 启动应用程序
2. 在左侧菜单中点击"🏭 MES 智能助手"
3. 在输入框中输入关于 MES 系统的问题
4. 点击"发送"按钮或按 Enter 键发送消息
5. 查看 MES 智能助手的回复

## 注意事项

1. 确保 MES AI 服务在 `http://101.200.57.145:8888` 地址可访问
2. 应用启动时会自动检查服务健康状态
3. 只有在服务可用时才能发送消息
4. 原有的 AI 助手功能保持不变，两个功能可以独立使用
5. 如果 MES AI 服务不可用，会在界面上显示服务状态

## 技术实现

- 使用 MVVM 设计模式
- 异步 HTTP 请求处理
- 响应式 UI 更新
- 错误处理和超时机制
- 支持键盘快捷键（Enter 发送，Shift+Enter 换行）
