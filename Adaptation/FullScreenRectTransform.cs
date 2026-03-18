using System;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
public class FullScreenRectTransform : MonoBehaviour, IEditorAdaptater
{
    #region Propeties
    [HideInInspector]
    public RectTransform rectTransform;
    /// <summary>
    /// 适配模式
    /// </summary>
    public EAdaptationMode adaptationMode = EAdaptationMode.Width;
    #endregion

    #region Public Methods

    #endregion

    #region Internal Methods
    /// <inheritdoc/>
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        Adaptation.OnAdaptation += OnAdaptation;
    }

    /// <inheritdoc/>
    private void Start()
    {
        OnAdaptation();
    }

    /// <inheritdoc/>
    private void OnEnable()
    {
        StaticActionDefine.RegisterEditorAdaptater?.Invoke(this);
    }

    /// <inheritdoc/>
    private void OnDisable()
    {
        StaticActionDefine.UnRegisterEditorAdaptater?.Invoke(this);
    }

    /// <inheritdoc/>
    private void OnDestroy()
    {
        Adaptation.OnAdaptation -= OnAdaptation;
    }

    /// <summary>
    /// 适配回调
    /// </summary>
    private void OnAdaptation()
    {
        if (rectTransform.anchorMin == new Vector2(0.5f, 0.5f) && rectTransform.anchorMax == new Vector2(0.5f, 0.5f) && rectTransform.pivot == new Vector2(0.5f, 0.5f))
        {
            if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.InRange)
            {
                AdaptationInRange();
            }
            else
            {
                switch (adaptationMode)
                {
                    case EAdaptationMode.Width:
                        WAdaptation();
                        break;
                    case EAdaptationMode.Auto:
                        AutoAdaptation();
                        break;
                    default:
                        break;
                }
            }
        }
    }

    /// <summary>
    /// 分辨率比例在适配范围内的适配
    /// </summary>
    private void AdaptationInRange()
    {
        var tempSize = GetSize();
        // 获取当前屏幕宽度和高度
        float screenWidth = Adaptation.AdaptationInfo.ScreenSize.x;
        float screenHeight = Adaptation.AdaptationInfo.ScreenSize.y;

        // 获取原始宽度和高度
        float originalWidth = tempSize.x;
        float originalHeight = tempSize.y;

        var scaleValue = 1f;
        if ((screenWidth > originalWidth || screenHeight > originalHeight) || screenWidth < originalWidth && screenHeight < originalHeight)
        {
            scaleValue = Math.Max(screenWidth / originalWidth, screenHeight / originalHeight);
        }
        rectTransform.localScale = new Vector3(scaleValue, scaleValue, 1);

        float relativeHairSize;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                rectTransform.anchoredPosition = new Vector2(0, relativeHairSize * 0.5f);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                rectTransform.anchoredPosition = new Vector2(0, -relativeHairSize * 0.5f);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                rectTransform.anchoredPosition = new Vector2(-relativeHairSize * 0.5f, 0);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                rectTransform.anchoredPosition = new Vector2(relativeHairSize * 0.5f, 0);
                break;
        }
    }

    /// <summary>
    /// 宽适配
    /// </summary>
    private void WAdaptation()
    {
        if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.GreaterThanRange)
        {
            WAdaptationGreaterThanRange();
        }
        else if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.LessThanRange)
        {
            WAdaptationLessThanRange();
        }
    }

    /// <summary>
    /// 分辨率比例大于适配范围的宽适配
    /// </summary>
    private void WAdaptationGreaterThanRange()
    {
        var tempSize = GetSize();
        var scaleValue = Adaptation.AdaptationInfo.MaxSize.x / tempSize.x;
        rectTransform.localScale = new Vector3(scaleValue, scaleValue, 1);

        float relativeHairSize;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.height ? relativeHairSize - Adaptation.Offset.height : 0;
                rectTransform.anchoredPosition = new Vector2(0, relativeHairSize * 0.5f);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.y ? relativeHairSize - Adaptation.Offset.y : 0;
                rectTransform.anchoredPosition = new Vector2(0, -relativeHairSize * 0.5f);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.x ? relativeHairSize - Adaptation.Offset.x : 0;
                rectTransform.anchoredPosition = new Vector2(-relativeHairSize * 0.5f, 0);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.width ? relativeHairSize - Adaptation.Offset.width : 0;
                rectTransform.anchoredPosition = new Vector2(relativeHairSize * 0.5f, 0);
                break;
        }
    }

    /// <summary>
    /// 分辨率比例小于适配范围的宽适配
    /// </summary>
    private void WAdaptationLessThanRange()
    {
        var tempSize = GetSize();
        var scaleValue = Adaptation.AdaptationInfo.MinSize.x / tempSize.x;
        rectTransform.localScale = new Vector3(scaleValue, scaleValue, 1);

        float relativeHairSize;
        float offsetY;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.height ? relativeHairSize - Adaptation.Offset.height : 0;
                offsetY = (relativeHairSize + WCountPosYExceedValue(scaleValue)) * 0.5f;
                rectTransform.anchoredPosition = new Vector2(0, offsetY);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.y ? relativeHairSize - Adaptation.Offset.y : 0;
                offsetY = (-relativeHairSize + WCountPosYExceedValue(scaleValue)) * 0.5f;
                rectTransform.anchoredPosition = new Vector2(0, offsetY);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.x ? relativeHairSize - Adaptation.Offset.x : 0;
                rectTransform.anchoredPosition = new Vector2(-relativeHairSize * 0.5f, 0);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.width ? relativeHairSize - Adaptation.Offset.width : 0;
                rectTransform.anchoredPosition = new Vector2(relativeHairSize * 0.5f, 0);
                break;
        }

    }

    /// <summary>
    /// 宽适配计算Y轴超出界面的值
    /// </summary>
    /// <returns></returns>
    private float WCountPosYExceedValue(float scale)
    {
        var tempSize = GetSize();
        var tempWidth = tempSize.x * scale;
        var tempHeight = tempSize.y * scale;
        switch (Adaptation.AdaptationInfo.EffectRangeType)
        {
            case Adaptation.EEffectRangeType.Center:
                return 0;
            case Adaptation.EEffectRangeType.Top:
                return -(Adaptation.AdaptationInfo.MinSize.x / tempWidth * tempHeight - Adaptation.AdaptationInfo.MinSize.y);
            case Adaptation.EEffectRangeType.Bottom:
                return Adaptation.AdaptationInfo.MinSize.x / tempWidth * tempHeight - Adaptation.AdaptationInfo.MinSize.y;
            case Adaptation.EEffectRangeType.Left:
                return 0;
            case Adaptation.EEffectRangeType.Right:
                return 0;
            default:
                return 0;
        }
    }

    /// <summary>
    /// 宽适配
    /// </summary>
    private void AutoAdaptation()
    {
        if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.GreaterThanRange)
        {
            AutoAdaptationGreaterThanRange();
        }
        else if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.LessThanRange)
        {
            WAdaptationLessThanRange();
        }
    }

    /// <summary>
    /// 分辨率比例大于适配范围的自动适配
    /// </summary>
    /// <returns></returns>
    private void AutoAdaptationGreaterThanRange()
    {

    }

    /// <summary>
    /// 分辨率比例小于适配范围的自动适配
    /// </summary>
    private void AutoAdaptationLessThanRange()
    {

    }

    /// <summary>
    /// 获取纹理矩形区域
    /// </summary>
    /// <returns></returns>
    private Vector2 GetSize()
    {
        return rectTransform.sizeDelta;
    }

    /// <inheritdoc/>
    void IEditorAdaptater.OnEditorUpdate()
    {

    }

    /// <inheritdoc/>
    void IEditorAdaptater.OnEditorAdaptation()
    {
        OnAdaptation();
    }
    #endregion

    #region Declarations
    /// <summary>
    /// 适配模式
    /// </summary>
    public enum EAdaptationMode
    {
        /// <summary>
        /// 宽适配
        /// </summary>
        Width,
        /// <summary>
        /// 自动适配
        /// </summary>
        Auto,
    }
    #endregion
}
