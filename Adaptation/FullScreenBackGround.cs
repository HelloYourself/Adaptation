using System;
using UnityEngine;

/// <summary>
/// 该脚本用于背景全屏适配
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class FullScreenBackGround : MonoBehaviour, IEditorAdaptater
{
    #region Propety

    private RectTransform mTsf;

    #endregion


    #region Lifecycle

    private void Awake()
    {
        mTsf = transform as RectTransform;
        mTsf.anchorMin = new Vector2(0.5f, 0.5f);
        mTsf.anchorMax = new Vector2(0.5f, 0.5f);
        mTsf.pivot = new Vector2(0.5f, 0.5f);
        mTsf.anchoredPosition = Vector2.zero;
        mTsf.sizeDelta = Adaptation.AdaptationInfo.MinSize;

        OnAdaptation();
    }

    private void OnEnable()
    {
        StaticActionDefine.RegisterEditorAdaptater?.Invoke(this);
        Adaptation.OnAdaptation += OnAdaptation;
    }

    /// <inheritdoc/>
    private void OnDisable()
    {
        StaticActionDefine.UnRegisterEditorAdaptater?.Invoke(this);
        Adaptation.OnAdaptation -= OnAdaptation;
    }

    //适配监听
    private void OnAdaptation()
    {
        DoAdaptation(Adaptation.AdaptationInfo.DesignSize);
    }

    /// <summary>
    /// 背景全屏适配处理
    /// </summary>
    /// <param name="designSize">设计尺寸</param>
    public void DoAdaptation(Vector2 designSize)
    {
        var screenSize = Adaptation.AdaptationInfo.ScreenSize;
        screenSize.x = screenSize.x == 0 ? Screen.width : screenSize.x;
        screenSize.y = screenSize.y == 0 ? Screen.height : screenSize.y;

        var wRate = designSize.x / screenSize.x;
        screenSize.x *= wRate;
        screenSize.y *= wRate;

        var sRate = (float)screenSize.x / screenSize.y;
        var designRate = designSize.x / designSize.y;

        if (sRate < designRate)
        {
            //比设计分辨率小，偏长屏，与高度对齐
            var scale = screenSize.y / designSize.y;
            mTsf.sizeDelta = new Vector2(designSize.x, designSize.y) * scale;

            //mTsf.anchorMin = new Vector2(0.5f, 0);
            //mTsf.anchorMax = new Vector2(0.5f, 0);
            //mTsf.pivot = new Vector2(0.5f, 0);
            mTsf.anchoredPosition = new Vector2(0, Adaptation.HairSize / 2);
        }
        else
        {
            //mTsf.anchorMin = new Vector2(0.5f, 0.5f);
            //mTsf.anchorMax = new Vector2(0.5f, 0.5f);
            //mTsf.pivot = new Vector2(0.5f, 0.5f);
            mTsf.anchoredPosition = new Vector2(0, Adaptation.HairSize / 2);

            if (Math.Abs(sRate - designRate) < 0.001f)
            {
                //一样
                mTsf.sizeDelta = designSize;
            }
            else
            {
                //比设计分辨率小，偏短屏 
                mTsf.sizeDelta = designSize;
            }
        }
    }

    #endregion

    /// <summary>
    /// 编辑器更新处理
    /// </summary>
    public void OnEditorUpdate()
    {
    }

    /// <summary>
    /// 编辑器适配处理
    /// </summary>
    public void OnEditorAdaptation()
    {
        OnAdaptation();
    }
}