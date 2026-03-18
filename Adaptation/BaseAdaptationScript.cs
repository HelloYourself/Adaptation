using UnityEngine;

/// <summary>
/// 适配组件基类
/// </summary>
public abstract class BaseAdaptationScript : MonoBehaviour
{
    #region Properties
    /// <summary>
    /// 是否显示刘海
    /// </summary>
    public bool ShowHair;
    /// <summary>
    /// 刘海的高度
    /// </summary>
    public float HairHeight = 40;
    /// <summary>
    /// 刘海位置
    /// </summary>
    public Adaptation.EDirection HairDirection = Adaptation.EDirection.Up;
    /// <summary>
    /// 是否显示菜单栏
    /// </summary>
    public bool ShowMenu;
    /// <summary>
    /// 菜单栏高度
    /// </summary>
    public float MenuHeight = 20;
    /// <summary>
    /// 菜单栏位置
    /// </summary>
    public Adaptation.EDirection MenuDirection = Adaptation.EDirection.Down;
    /// <summary>
    /// 默认尺寸
    /// </summary>
    public Vector2 DefaultSize;
    /// <summary>
    /// 最小尺寸
    /// </summary>
    public Vector2 MinSize = new Vector2(640, 1494);
    /// <summary>
    /// 最大尺寸
    /// </summary>
    public Vector2 MaxSize = new Vector2(640, 1390);
    #endregion
}