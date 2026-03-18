using UnityEngine;

/// <summary>
/// 该脚本用于背景全屏适配
/// </summary>
[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
public abstract class FullScreenBaseComponent : MonoBehaviour, IEditorAdaptater
{
    #region Propeties
    [HideInInspector]
    public RectTransform rectTransform;
    #endregion

    #region Public Methods

    #endregion

    #region Internal Methods
    /// <inheritdoc/>
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        Adaptation.OnAdaptation += OnAdaptation;
        OnBaseAwake();
    }

    /// <summary>
    /// Awake回调
    /// </summary>
    protected virtual void OnBaseAwake()
    {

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
        if (rectTransform.anchorMin == new Vector2(0, 0.5f) && rectTransform.anchorMax == new Vector2(1, 0.5f) && rectTransform.pivot == new Vector2(0.5f, 0.5f))
        {
            WAdaptation();
        }
    }

    /// <summary>
    /// 宽适配
    /// </summary>
    private void WAdaptation()
    {
        if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.InRange)
        {
            WAdaptationInRange();
        }
        else if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.GreaterThanRange)
        {
            WAdaptationGreaterThanRange();
        }
        else if (Adaptation.ResolutionRangeType == Adaptation.EResolutionRangeType.LessThanRange)
        {
            WAdaptationLessThanRange();
        }
    }

    /// <summary>
    /// 分辨率比例在适配范围内的宽适配
    /// </summary>
    private void WAdaptationInRange()
    {
        //Left,Bottom
        rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
        //Right,Top
        rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
        var textureRect = GetTextureRect();
        // 获取当前屏幕宽度和高度
        float screenWidth = Adaptation.AdaptationInfo.ScreenSize.x;
        float screenHeight = Adaptation.AdaptationInfo.ScreenSize.y;

        // 获取原始宽度和高度
        float originalWidth = textureRect.width;
        float originalHeight = textureRect.height;
        float heightScaleFactor = screenHeight / originalHeight;
        if (heightScaleFactor > 1)
        {
            rectTransform.localScale = new Vector3(heightScaleFactor, heightScaleFactor, 1);
        }
        else
        {
            rectTransform.localScale = Vector3.one;
        }

        float relativeHairSize;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                rectTransform.anchoredPosition = new Vector2(0, relativeHairSize * 0.5f);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                rectTransform.anchoredPosition = new Vector2(0, -relativeHairSize * 0.5f);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(-relativeHairSize, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(relativeHairSize, rectTransform.offsetMax.y);
                break;
        }
    }

    /// <summary>
    /// 分辨率比例大于适配范围的宽适配
    /// </summary>
    private void WAdaptationGreaterThanRange()
    {
        float relativeHairSize;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.height ? relativeHairSize - Adaptation.Offset.height : 0;
                rectTransform.anchoredPosition = new Vector2(0, relativeHairSize * 0.5f);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.y ? relativeHairSize - Adaptation.Offset.y : 0;
                rectTransform.anchoredPosition = new Vector2(0, -relativeHairSize * 0.5f);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.x ? relativeHairSize - Adaptation.Offset.x : 0;
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(-relativeHairSize, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.width ? relativeHairSize - Adaptation.Offset.width : 0;
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(relativeHairSize, rectTransform.offsetMax.y);
                break;
        }

        rectTransform.localScale = Vector3.one;
    }

    /// <summary>
    /// 分辨率比例小于适配范围的宽适配
    /// </summary>
    private void WAdaptationLessThanRange()
    {
        float relativeHairSize;
        float offsetY;
        switch (Adaptation.Direction)
        {
            case Adaptation.EDirection.Up:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.height ? relativeHairSize - Adaptation.Offset.height : 0;
                offsetY = (relativeHairSize + WCountPosYExceedValue()) * 0.5f;
                rectTransform.anchoredPosition = new Vector2(0, offsetY);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Down:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.y ? relativeHairSize - Adaptation.Offset.y : 0;
                offsetY = (-relativeHairSize + WCountPosYExceedValue()) * 0.5f;
                rectTransform.anchoredPosition = new Vector2(0, offsetY);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Left:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.x ? relativeHairSize - Adaptation.Offset.x : 0;
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(-relativeHairSize, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(0, rectTransform.offsetMax.y);
                break;
            case Adaptation.EDirection.Right:
                relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                relativeHairSize = relativeHairSize >= Adaptation.Offset.width ? relativeHairSize - Adaptation.Offset.width : 0;
                rectTransform.anchoredPosition = new Vector2(0, 0);
                //Left,Bottom
                rectTransform.offsetMin = new Vector2(0, rectTransform.offsetMin.y);
                //Right,Top
                rectTransform.offsetMax = new Vector2(relativeHairSize, rectTransform.offsetMax.y);
                break;
        }

        rectTransform.localScale = Vector3.one;
    }

    /// <summary>
    /// 宽适配计算Y轴超出界面的值
    /// </summary>
    /// <returns></returns>
    private float WCountPosYExceedValue()
    {
        Rect tempRect;
        switch (Adaptation.AdaptationInfo.EffectRangeType)
        {
            case Adaptation.EEffectRangeType.Center:
                return 0;
            case Adaptation.EEffectRangeType.Top:
                tempRect = GetTextureRect();
                return -(Adaptation.AdaptationInfo.MinSize.x / tempRect.width * tempRect.height - Adaptation.AdaptationInfo.MinSize.y);
            case Adaptation.EEffectRangeType.Bottom:
                tempRect = GetTextureRect();
                return Adaptation.AdaptationInfo.MinSize.x / tempRect.width * tempRect.height - Adaptation.AdaptationInfo.MinSize.y;
            case Adaptation.EEffectRangeType.Left:
                return 0;
            case Adaptation.EEffectRangeType.Right:
                return 0;
            default:
                return 0;
        }
    }

    /// <summary>
    /// 获取纹理矩形区域
    /// </summary>
    /// <returns></returns>
    protected abstract Rect GetTextureRect();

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
}
