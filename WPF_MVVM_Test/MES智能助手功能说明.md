# MES智能助手功能说明

## 概述
基于现有的AI聊天功能，新增了"MES智能助手"页面，专门为MES（制造执行系统）提供智能支持。

## 新增文件

### 1. 服务层
- **WPF_MVVM_Test\Services\MesAiService.cs**
  - 新的MES AI服务类
  - 调用新的API接口：`http://localhost:64922/api/LangChain/quick-send`
  - 使用简化的请求格式，只需要发送content字段

### 2. 模型层
- **WPF_MVVM_Test\MVVM_Model\ChatModels.cs** (已更新)
  - 新增 `MesAiRequest` 类：简化的请求模型
  - 新增 `MesAiResponse` 类：包含完整的响应字段

### 3. ViewModel层
- **WPF_MVVM_Test\MVVM_ViewModel\MesAiChatViewModel.cs**
  - 新的MES AI聊天ViewModel
  - 继承自BaseViewModel，实现MVVM模式
  - 包含发送消息、清空聊天等功能

### 4. 视图层
- **WPF_MVVM_Test\MVVM_View\UserControl\MesAiChat.xaml**
  - 新的MES AI聊天用户控件界面
  - 专门针对MES系统优化的UI设计
  - 包含输入框、发送按钮、聊天记录显示等

- **WPF_MVVM_Test\MVVM_View\UserControl\MesAiChat.xaml.cs**
  - MES AI聊天用户控件的代码后置
  - 处理键盘事件、滚动等交互逻辑

## 修改的文件

### 1. MainWindowViewModel.cs
- 新增 `MesAiChatViewModel` 属性
- 新增 `ShowMesAiChatCommand` 命令
- 新增 `IsMesAiChatPageVisible` 页面可见性属性
- 在属性变更通知中添加MES智能助手页面

### 2. MainWindow.xaml
- 新增"🏭 MES智能助手"菜单按钮
- 新增MES智能助手页面的ContentControl
- 绑定到相应的ViewModel和可见性属性

## API接口对比

### 原AI助手接口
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

### 新MES智能助手接口
- **URL**: `http://localhost:64922/api/LangChain/quick-send`
- **请求格式**:
```json
{
  "content": "用户消息"
}
```

## 功能特点

1. **独立页面**: MES智能助手作为独立页面，不影响原有AI助手功能
2. **专业定位**: 专门针对MES系统提供智能支持
3. **简化接口**: 使用更简单的API接口，只需要发送内容即可
4. **一致体验**: 保持与原AI助手相同的用户体验和交互方式
5. **本地服务**: 使用本地API服务，响应更快

## 使用方法

1. 启动应用程序
2. 在左侧菜单中点击"🏭 MES智能助手"
3. 在输入框中输入关于MES系统的问题
4. 点击"发送"按钮或按Enter键发送消息
5. 查看MES智能助手的回复

## 注意事项

1. 确保MES AI服务在 `http://localhost:64922` 端口运行
2. 原有的AI助手功能保持不变，两个功能可以独立使用
3. 如果MES AI服务不可用，会显示相应的错误信息

## 技术实现

- 使用MVVM设计模式
- 异步HTTP请求处理
- 响应式UI更新
- 错误处理和超时机制
- 支持键盘快捷键（Enter发送，Shift+Enter换行）
