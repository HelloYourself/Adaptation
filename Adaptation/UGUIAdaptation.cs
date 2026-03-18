using System;
using UnityEngine;
using UnityEngine.UI;
using static Adaptation;

/// <summary>
/// UGUI适配脚本
/// </summary>
[RequireComponent(typeof(CanvasScaler), typeof(Canvas))]
[ExecuteInEditMode]
public class UGUIAdaptation : BaseAdaptation, IEditorAdaptater
{
    #region Properties

    /// <summary>
    /// 主画布
    /// </summary>
    public RectTransform MainCanvas;

    /// <summary>
    /// 刘海节点
    /// </summary>
    public RectTransform UIHair;

    /// <summary>
    /// UI节点
    /// </summary>
    public RectTransform UIRoot;

    /// <summary>
    /// 菜单栏
    /// </summary>
    public RectTransform UIMenuBar;

    /// <summary>
    /// 适配组件
    /// </summary>
    public CanvasScaler CanvasScaler;

    /// <summary>
    /// 左边的遮罩
    /// </summary>
    public RectTransform LeftMask;

    /// <summary>
    /// 右边的遮罩
    /// </summary>
    public RectTransform RightMask;

    /// <summary>
    /// 上面的遮罩
    /// </summary>
    public RectTransform TopMask;

    /// <summary>
    /// 下面的遮罩
    /// </summary>
    public RectTransform BottomMask;

    /// <summary>
    /// 缓存上次的画布尺寸
    /// </summary>
    private Rect cacheCanvasRect = Rect.zero;

    /// <summary>
    /// 缓存上次的适配分辨率
    /// </summary>
    private Vector2 cacheReferenceResolution = Vector2.zero;

    #endregion

    #region Public Methods

    private static UGUIAdaptation _instance;
    public static UGUIAdaptation Instance => _instance;

    #endregion

    #region Internal Methods

    /// <inheritdoc/>
    void IEditorAdaptater.OnEditorUpdate()
    {
        var needAdaptation = false;
        if (MainCanvas != null)
        {
            if (cacheCanvasRect != MainCanvas.rect)
            {
                cacheCanvasRect = MainCanvas.rect;
                needAdaptation = true;
            }
        }

        if (CanvasScaler != null)
        {
            if (cacheReferenceResolution != CanvasScaler.referenceResolution)
            {
                cacheReferenceResolution = CanvasScaler.referenceResolution;
                if (cacheReferenceResolution.x > 0 && cacheReferenceResolution.y > 0)
                {
                    needAdaptation = true;
                }
            }
        }

        if (needAdaptation)
        {
            DoAdaptation();
        }
    }

    /// <inheritdoc/>
    void IEditorAdaptater.OnEditorAdaptation()
    {
        OnAdaptation();
    }

    protected virtual void Awake()
    {
        _instance = this;
        SetMatchStrategy();
        Adaptation.OnAdaptation += OnAdaptation;
        //#if UNITY_EDITOR
        //        if (Application.isPlaying)
        //        {
        //            DoAdaptation();
        //        }
        //        ;
        //#else
        //SDKManager.Basic.OnGetNotchAction += OnGetNotchAction;
        //#endif
        OnGetNotchAction();
        //if (Application.isPlaying)
        //{
        //    DoAdaptation();
        //}
    }

    private void OnEnable()
    {
        StaticActionDefine.RegisterEditorAdaptater?.Invoke(this);
    }

    private void OnDisable()
    {
        StaticActionDefine.UnRegisterEditorAdaptater?.Invoke(this);
    }

    private void OnDestroy()
    {
        Adaptation.OnAdaptation -= OnAdaptation;
        _instance = null;
    }

    /// <summary>
    /// 适配回调
    /// </summary>
    private void OnAdaptation()
    {
        float relativeHairSize = 0;
        var offsetRect = Adaptation.Offset;
        if (HairSize > 0)
        {
            switch (Adaptation.Direction)
            {
                case EDirection.Up:
                    relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                    offsetRect.height = Math.Max(relativeHairSize, offsetRect.height);
                    break;
                case EDirection.Down:
                    relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, true);
                    offsetRect.y = Math.Max(relativeHairSize, offsetRect.y);
                    break;
                case EDirection.Left:
                    relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                    offsetRect.x = Math.Max(relativeHairSize, offsetRect.x);
                    break;
                case EDirection.Right:
                    relativeHairSize = Adaptation.CountRelativeSize(Adaptation.HairSize, false);
                    offsetRect.width = Math.Max(relativeHairSize, offsetRect.width);
                    break;
            }
        }

        //Left,Bottom
        UIRoot.offsetMin = new Vector2(offsetRect.x, offsetRect.y);
        //Right,Top
        UIRoot.offsetMax = new Vector2(-offsetRect.width, -offsetRect.height);
        LeftMask.anchoredPosition = new Vector2(offsetRect.x, LeftMask.anchoredPosition.y);
        RightMask.anchoredPosition = new Vector2(-offsetRect.width, RightMask.anchoredPosition.y);

        /*        TopMask.anchoredPosition = new Vector2(TopMask.anchoredPosition.x, -offsetRect.height);
                BottomMask.anchoredPosition = new Vector2(TopMask.anchoredPosition.x, offsetRect.y);*/

        if (UIHair != null)
        {
            var hairImage = UIHair.GetChild(0).GetComponent<RectTransform>();
            UIHair.gameObject.SetActive(ShowHair);
            switch (Adaptation.Direction)
            {
                case Adaptation.EDirection.Up:
                case Adaptation.EDirection.Down:
                    UIHair.sizeDelta = new Vector2(UIHair.sizeDelta.x, relativeHairSize);
                    //Left,Bottom
                    UIHair.offsetMin = new Vector2(Adaptation.Offset.x, UIHair.offsetMin.y);
                    //Right,Top
                    UIHair.offsetMax = new Vector2(-Adaptation.Offset.width, UIHair.offsetMax.y);
                    hairImage.sizeDelta = new Vector2(hairImage.sizeDelta.x, relativeHairSize);
                    break;
                case Adaptation.EDirection.Left:
                case Adaptation.EDirection.Right:
                    UIHair.sizeDelta = new Vector2(relativeHairSize, UIHair.sizeDelta.y);
                    //Left,Bottom
                    UIHair.offsetMin = new Vector2(UIHair.offsetMin.x, Adaptation.Offset.y);
                    //Right,Top
                    UIHair.offsetMax = new Vector2(UIHair.offsetMax.x, -Adaptation.Offset.height);
                    hairImage.sizeDelta = new Vector2(relativeHairSize, hairImage.sizeDelta.y);
                    break;
            }
        }
    }

    /// <summary>
    /// 获取刘海信息回调
    /// </summary>
    /// <param name="response"></param>
    private void OnGetNotchAction()
    {
        var safeArea = Screen.safeArea;
        var height = (float)Screen.height;
        Debug.Log($"Screen.safeArea = {safeArea}, Screen.height = {height}");
        var top = Mathf.Abs(height - safeArea.height - safeArea.y);
        var hairSize = (top / height) * MinSize.y;

        ShowHair = hairSize > 0;
        if (hairSize > 0)
        {
            HairHeight = hairSize;
        }


        //if (!string.IsNullOrEmpty(response.notchLocationDetail))
        //{
        //    if (response.notchLocationDetail.Contains("top"))
        //    {
        //        hairInfo.Direction = EDirection.Up;
        //    }
        //    else if (response.notchLocationDetail.Contains("bottom"))
        //    {
        //        hairInfo.Direction = EDirection.Down;
        //    }
        //}

        //switch (hairInfo.Direction)
        //{
        //    case EDirection.Up:
        //    case EDirection.Down:
        //        hairInfo.HairSize = hairInfo.HairSize / SDKManager.Native.NativeScreenSize.y * MainCanvas.rect.height;
        //        break;
        //    case EDirection.Left:
        //    case EDirection.Right:
        //        hairInfo.HairSize = hairInfo.HairSize / SDKManager.Native.NativeScreenSize.x * MainCanvas.rect.width;
        //        break;
        //}

        var hairInfo = CreateHairInfo();
        var adaptationInfo = CreateAdaptationInfo();
        Adaptation.FastDoAdaptation(hairInfo, adaptationInfo, CanvasScaler.referenceResolution);
    }

    /// <summary>
    /// 用于测试适配，实际不需要调用
    /// </summary>
    private void DoAdaptation()
    {
        SetMatchStrategy();
        var hairInfo = CreateHairInfo();
        var adaptationInfo = CreateAdaptationInfo();
        Adaptation.FastDoAdaptation(hairInfo, adaptationInfo, CanvasScaler.referenceResolution);
    }

    /// <summary>
    /// 设置适配策略
    /// </summary>
    private void SetMatchStrategy()
    {
        var screenPercent = MainCanvas.rect.width / MainCanvas.rect.height;
        var maxPercent = MaxSize.x / MaxSize.y;
        if (screenPercent >= maxPercent)
        {
            CanvasScaler.matchWidthOrHeight = 1;
        }
        else
        {
            CanvasScaler.matchWidthOrHeight = 0;
        }
    }

    /// <summary>
    /// 创建刘海信息
    /// </summary>
    /// <returns></returns>
    private Adaptation.SHairInfo CreateHairInfo()
    {
        return new Adaptation.SHairInfo()
        {
            IsHair = ShowHair,
            HairSize = HairHeight,
            Direction = HairDirection,
        };
    }

    /// <summary>
    /// 创建适配信息
    /// </summary>
    /// <returns></returns>
    private Adaptation.SAdaptationInfo CreateAdaptationInfo()
    {
        Vector2 screenSize = new Vector2(MainCanvas.rect.width, MainCanvas.rect.height);
        return new Adaptation.SAdaptationInfo()
        {
            ScreenSize = screenSize,
            DefaultSize = CanvasScaler.referenceResolution,
            MinSize = MinSize,
            MaxSize = MaxSize,
            DesignSize = DesignSize,
            EffectRangeType = EffectRangeType,
        };
    }

    #endregion
}