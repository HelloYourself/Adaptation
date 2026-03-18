[README.md](https://github.com/user-attachments/files/26074568/README.md)
# Adaptation

- 解决不同分辨率/刘海屏/全面屏下的 UI 适配问题
- 提供全屏背景/组件/RectTransform 的适配封装

## 核心类

- 入口/管理：`Adaptation.cs`
- 基类/脚本：`BaseAdaptation.cs`、`BaseAdaptationScript.cs`
- 全屏组件：`FullScreenBackGround.cs`、`FullScreenBaseComponent.cs`、`FullScreenRectTransform.cs`
- UGUI 适配：`UGUIAdaptation.cs`
- 常量/动作：`StaticActionDefine.cs`

## 常见用法

- 在 UI 初始化后调用 `Adaptation` 管理进行当前设备的适配
- 对需要铺满的元素挂载 `FullScreen...` 组件，自动处理安全区域与比例
- UGUI 布局场景使用 `UGUIAdaptation` 统一规则

## 关联

- 与 `App/Platform` 的屏幕与密度信息联动
- 细节实现请直接查看以上核心类源码

