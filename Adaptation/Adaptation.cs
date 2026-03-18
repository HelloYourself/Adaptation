using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// UI适配
/// </summary>
public class Adaptation
{
    #region Propeties

    /// <summary>
    /// 执行适配回调
    /// </summary>
    public static Action OnAdaptation;

    /// <summary>
    /// 是否刘海屏
    /// </summary>
    public static bool IsHair => hairInfo.IsHair;

    /// <summary>
    /// 刘海的尺寸
    /// </summary>
    public static float HairSize { get; private set; }

    /// <summary>
    /// 刘海的方向
    /// </summary>
    public static EDirection Direction => hairInfo.Direction;

    /// <summary>
    /// 偏移绝对值Left,Bottom,Right,Top
    /// </summary>
    public static Rect Offset { get; private set; } = Rect.zero;

    private static SAdaptationInfo mAdaptationInfo;

    /// <summary>
    /// 适配尺寸设置
    /// </summary>
    public static SAdaptationInfo AdaptationInfo
    {
        get
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                var infoStr = EditorPrefs.GetString(adaptationInfoKey, "");
                if (!string.IsNullOrEmpty(infoStr))
                {
                    mAdaptationInfo = JsonUtility.FromJson<SAdaptationInfo>(infoStr);
                }
            }
#endif

            return mAdaptationInfo;
        }
        private set
        {
            mAdaptationInfo = value;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                var infoStr = JsonUtility.ToJson(value);
                if (!string.IsNullOrEmpty(infoStr))
                {
                    EditorPrefs.SetString(adaptationInfoKey, infoStr);
                }
            }
#endif
        }
    }

    /// <summary>
    /// 刘海信息
    /// </summary>
    private static SHairInfo hairInfo;

    /// <summary>
    /// 屏幕分辨率是否在适配范围内
    /// </summary>
    public static EResolutionRangeType ResolutionRangeType { get; private set; }

    /// <summary>
    /// 根节点尺寸
    /// </summary>
    public static Vector2 RootSize { get; private set; }

#if UNITY_EDITOR
    /// <summary>
    /// 适配信息Key
    /// </summary>
    private const string adaptationInfoKey = "Adaptation.AdaptationInfo";
#endif

    #endregion

    #region Public Methods

    /// <summary>
    /// 设置适配信息
    /// </summary>
    /// <param name="sAdaptationInfo"></param>
    public static void SetAdaptationInfo(SAdaptationInfo sAdaptationInfo)
    {
        AdaptationInfo = sAdaptationInfo;
    }

    /// <summary>
    /// 设置刘海信息
    /// </summary>
    /// <param name="sHairInfo"></param>
    public static void SetHairInfo(SHairInfo sHairInfo)
    {
        hairInfo = sHairInfo;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="sHairInfo"></param>
    /// <param name="sAdaptationInfo"></param>
    public static void FastDoAdaptation(SHairInfo sHairInfo, SAdaptationInfo sAdaptationInfo,
        Vector2 referenceResolution)
    {
        SetAdaptationInfo(sAdaptationInfo);
        SetHairInfo(sHairInfo);
        DoAdaptation();
    }

    /// <summary>
    /// 执行适配
    /// </summary>
    public static void DoAdaptation()
    {
        CountRealHairSize();
        CountAdaptation();
        OnAdaptation?.Invoke();
    }

    /// <summary>
    /// 计算相对尺寸
    /// </summary>
    /// <param name="absoluteSize">绝对尺寸</param>
    /// <param name="isHeight">是否为高度</param>
    /// <returns></returns>
    public static float CountRelativeSize(float absoluteSize, bool isHeight)
    {
        var relativeSize = absoluteSize;
        return relativeSize;
    }

    /// <summary>
    /// 归一化尺寸
    /// </summary>
    /// <param name="relativeSize"></param>
    /// <returns></returns>
    public static Vector2 NormalizeSize(Vector2 relativeSize)
    {
        var screenSize = AdaptationInfo.ScreenSize;
        //屏幕宽度固定,计算新的高度
        var relativeY = relativeSize.y * screenSize.x / relativeSize.x;
        return new Vector2(screenSize.x, relativeY);
    }

    #endregion

    #region Internal Methods

    /// <summary>
    /// 计算真实的刘海尺寸
    /// </summary>
    private static void CountRealHairSize()
    {
        if (!hairInfo.IsHair)
        {
            HairSize = 0;
            return;
        }

        HairSize = hairInfo.HairSize;
    }

    /// <summary>
    /// 计算适配数据
    /// </summary>
    private static void CountAdaptation()
    {
        float offsetWidth = 0f, offsetHeight = 0f, screen﻿AspectRatio = 1f, minAspectRatio = 1, maxAspectRatio = 1;
        Offset = Rect.zero;
        ResolutionRangeType = CountResolutionRangeType(ref screenAspectRatio, ref minAspectRatio, ref maxAspectRatio);
        if (ResolutionRangeType == EResolutionRangeType.Unlawful)
            return;

        if (screenAspectRatio > maxAspectRatio)
        {
            if (maxAspectRatio < 1)
            {
                offsetWidth = (AdaptationInfo.ScreenSize.x - AdaptationInfo.ScreenSize.y * maxAspectRatio) * 0.5f;
            }
        }
        else if (screenAspectRatio < minAspectRatio)
        {
            if (minAspectRatio < 1)
            {
                offsetHeight = (AdaptationInfo.ScreenSize.y - AdaptationInfo.ScreenSize.x / minAspectRatio) * 0.5f;
            }
        }

        switch (AdaptationInfo.EffectRangeType)
        {
            case EEffectRangeType.Center:
                Offset = new Rect(offsetWidth, offsetHeight, offsetWidth, offsetHeight);
                break;
            case EEffectRangeType.Top:
                Offset = new Rect(offsetWidth, offsetHeight * 2, offsetWidth, 0);
                break;
            case EEffectRangeType.Bottom:
                Offset = new Rect(offsetWidth, 0, offsetWidth, offsetHeight * 2);
                break;
            case EEffectRangeType.Left:
                Offset = new Rect(0, offsetHeight, offsetWidth * 2, offsetHeight);
                break;
            case EEffectRangeType.Right:
                Offset = new Rect(offsetWidth * 2, offsetHeight, 0, offsetHeight);
                break;
            default:
                break;
        }

        RootSize = CountRootSize();
    }

    /// <summary>
    /// 计算适配范围类型
    /// </summary>
    /// <returns></returns>
    private static EResolutionRangeType CountResolutionRangeType(ref float screen﻿AspectRatio, ref float minAspectRatio,
        ref float maxAspectRatio)
    {
        if (AdaptationInfo.ScreenSize.x <= 0 || AdaptationInfo.ScreenSize.y <= 0)
        {
            Debug.LogError($"无效的屏幕尺寸:{AdaptationInfo.ScreenSize}");
            return EResolutionRangeType.Unlawful;
        }

        screen﻿AspectRatio = AdaptationInfo.ScreenSize.x / AdaptationInfo.ScreenSize.y;
        if (AdaptationInfo.DefaultSize.x <= 0 || AdaptationInfo.DefaultSize.y <= 0)
        {
            Debug.LogError($"无效的默认尺寸:{AdaptationInfo.ScreenSize}");
            return EResolutionRangeType.Unlawful;
        }

        if (AdaptationInfo.MinSize.x <= 0 || AdaptationInfo.MinSize.y <= 0)
        {
            Debug.LogError($"无效的最小宽高比适配尺寸:{AdaptationInfo.ScreenSize}");
            return EResolutionRangeType.Unlawful;
        }

        minAspectRatio = AdaptationInfo.MinSize.x / AdaptationInfo.MinSize.y;
        if (AdaptationInfo.MaxSize.x <= 0 || AdaptationInfo.MaxSize.y <= 0)
        {
            Debug.LogError($"无效的最大宽高比适配尺寸:{AdaptationInfo.ScreenSize}");
            return EResolutionRangeType.Unlawful;
        }

        maxAspectRatio = AdaptationInfo.MaxSize.x / AdaptationInfo.MaxSize.y;
        if (minAspectRatio > maxAspectRatio)
        {
            Debug.LogError($"适配失败：配置的最小宽高比大于最大宽高比");
            return EResolutionRangeType.Unlawful;
        }

        if (screenAspectRatio < minAspectRatio)
        {
            return EResolutionRangeType.LessThanRange;
        }
        else if (screenAspectRatio > maxAspectRatio)
        {
            return EResolutionRangeType.GreaterThanRange;
        }
        else
        {
            return EResolutionRangeType.InRange;
        }
    }

    /// <summary>
    /// 计算根节点尺寸
    /// </summary>
    /// <returns></returns>
    private static Vector2 CountRootSize()
    {
        Vector2 result = AdaptationInfo.DefaultSize;
        switch (ResolutionRangeType)
        {
            case EResolutionRangeType.InRange:
                var sizePercent = AdaptationInfo.DefaultSize.x / AdaptationInfo.ScreenSize.x;
                result = new Vector2(AdaptationInfo.ScreenSize.x * sizePercent,
                    AdaptationInfo.ScreenSize.y * sizePercent);
                break;
            case EResolutionRangeType.GreaterThanRange:
                result = AdaptationInfo.MaxSize;
                break;
            case EResolutionRangeType.LessThanRange:
                result = AdaptationInfo.MinSize;
                break;
        }

        Vector2 hairOffset = Vector2.zero;
        if (hairInfo.IsHair)
        {
            switch (hairInfo.Direction)
            {
                case EDirection.Up:
                    hairOffset = new Vector2(0, Offset.height >= HairSize ? 0 : HairSize - Offset.height);
                    break;
                case EDirection.Down:
                    hairOffset = new Vector2(0, Offset.y >= HairSize ? 0 : HairSize - Offset.y);
                    break;
                case EDirection.Left:
                    hairOffset = new Vector2(Offset.x >= HairSize ? 0 : HairSize - Offset.x, 0);
                    break;
                case EDirection.Right:
                    hairOffset = new Vector2(Offset.width >= HairSize ? 0 : HairSize - Offset.width, 0);
                    break;
            }
        }

        result -= hairOffset;
        return result;
    }

    #endregion

    #region Declarations

    /// <summary>
    /// 刘海信息
    /// </summary>
    [Serializable]
    public struct SHairInfo
    {
        /// <summary>
        /// 是否为刘海屏
        /// </summary>
        public bool IsHair;

        /// <summary>
        /// 刘海尺寸
        /// </summary>
        public float HairSize;

        /// <summary>
        /// 刘海方向
        /// </summary>
        public EDirection Direction;
    }

    /// <summary>
    /// 适配尺寸配置
    /// </summary>
    [Serializable]
    public struct SAdaptationInfo
    {
        /// <summary>
        /// 屏幕尺寸
        /// </summary>
        public Vector2 ScreenSize;

        /// <summary>
        /// 默认尺寸
        /// </summary>
        public Vector2 DefaultSize;

        /// <summary>
        /// 最小尺寸
        /// </summary>
        public Vector2 MinSize;

        /// <summary>
        /// 最大尺寸
        /// </summary>
        public Vector2 MaxSize;

        /// <summary>
        /// 设计分辨率
        /// </summary>
        public Vector2 DesignSize;

        /// <summary>
        /// 有效区域类型
        /// </summary>
        public EEffectRangeType EffectRangeType;
    }

    /// <summary>
    /// 刘海的方位
    /// </summary>
    public enum EDirection
    {
        /// <summary>
        /// 上
        /// </summary>
        Up,

        /// <summary>
        /// 下
        /// </summary>
        Down,

        /// <summary>
        /// 左
        /// </summary>
        Left,

        /// <summary>
        /// 右
        /// </summary>
        Right
    }

    /// <summary>
    /// 有效区域类型
    /// </summary>
    public enum EEffectRangeType
    {
        /// <summary>
        /// 居中
        /// </summary>
        Center,

        /// <summary>
        /// 居上
        /// </summary>
        Top,

        /// <summary>
        /// 居下
        /// </summary>
        Bottom,

        /// <summary>
        /// 居左
        /// </summary>
        Left,

        /// <summary>
        /// 居右
        /// </summary>
        Right,
    }

    /// <summary>
    /// 适配范围类型
    /// </summary>
    public enum EResolutionRangeType
    {
        /// <summary>
        /// 在适配范围内
        /// </summary>
        InRange = 0,

        /// <summary>
        /// 大于适配范围
        /// </summary>
        GreaterThanRange = 1,

        /// <summary>
        /// 小于适配范围
        /// </summary>
        LessThanRange = 2,

        /// <summary>
        /// 非法范围
        /// </summary>
        Unlawful = 3,
    }

    #endregion
}