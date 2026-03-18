using System;

/// <summary>
/// 编辑器更新接口
/// </summary>
public interface IEditorAdaptater
{
    /// <summary>
    /// 编辑器更新处理
    /// </summary>
    void OnEditorUpdate();
    /// <summary>
    /// 编辑器适配处理
    /// </summary>
    void OnEditorAdaptation();
}

/// <summary>
/// 静态事件定义
/// </summary>
public class StaticActionDefine
{
    /// <summary>
    /// 注册编辑器更新器
    /// </summary>
    public static Action<IEditorAdaptater> RegisterEditorAdaptater;
    /// <summary>
    /// 注销编辑器更新器
    /// </summary>
    public static Action<IEditorAdaptater> UnRegisterEditorAdaptater;
}
