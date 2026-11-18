using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class ShrinkButton : MonoBehaviour
{
    [SerializeField]
    private int normalWidth;

    [SerializeField]
    private int spaceing;

    [SerializeField]
    private float changeTime = 0.5f;

    [SerializeField]
    private GameObject redPoint;

    [SerializeField]
    private ShrinkTransList[] transList;

    private List<Tween> tweenList = new List<Tween>();

    public void ClearTween()
    {
        int count = tweenList.Count;
        for (int i = 0; i < count; i++)
        {
            var tween = tweenList[i];
            if (tween != null)
            {
                tween.Kill();
            }
        }
        tweenList.Clear();
    }

    void Start()
    {
        var toggle = this.transform.GetComponent<Toggle>();
        if (null != toggle)
        {
            ShrinkOrUnShrink(toggle.isOn);
            toggle.onValueChanged.AddListener((bool value) => ToggleIsOnChange(value));
        }
    }

    void ToggleIsOnChange(bool value)
    {
        ClearTween();
        ShrinkOrUnShrink(value);
        if (value)
        {
            CheckRedPoint();
        }
    }

    public float GetChangeTime()
    {
        return this.changeTime;
    }

    public void CheckRedPoint()
    {
        int flag = GetRedPoint();
        if (redPoint != null)
        {
            redPoint.SetActive(flag == 1);
        }
    }

    public int GetRedPoint()
    {
        int flag = 0;
        int count = transList.Length;

        for (int i = 0; i < count; i++)
        {
            var trans = transList[i];
            var parent_obj = trans.GetGameObj();
            var red_point_obj = trans.GetRedPointObj();
            if (red_point_obj != null && red_point_obj.activeSelf && parent_obj.activeInHierarchy)
            {
                flag = 1;
                break;
            }
        }
        return flag;
    }

    //开始播放动画
    void ShrinkOrUnShrink(bool value)
    {
        int change_width = -spaceing;
        int move_pos_x = 0;
        if (value == true)
        {
            change_width = normalWidth;
            move_pos_x = -(normalWidth / 2);
        }
        int count = transList.Length;
        for (int i = 0; i < count; i++)
        {
            var obj = transList[i];
            if (obj.GetGameObj() == null)
            {
                continue;
            }
            var move = obj.GetMoveObj();
            if (move == null)
            {
                continue;
            }
            var move_rect = move.GetComponent<RectTransform>();
            if (move_rect == null)
            {
                continue;
            }

            var rect = obj.GetGameObj().GetComponent<RectTransform>();

            //渐隐渐显（必须得有canvas_group组件）
            var canvas_group = rect.GetComponent<CanvasGroup>();
            if (canvas_group != null)
            {
                var alpha = value ? 1 : 0;
                var canvas_group_tween = canvas_group.DOFade(alpha, changeTime);
                canvas_group_tween.SetEase(Ease.InOutQuad);
                canvas_group_tween.SetUpdate(true);
                tweenList.Add(canvas_group_tween);
            }

            //改变大小
            var obj_tween = rect.DOSizeDelta(new Vector2(change_width, rect.sizeDelta.y), changeTime);
            obj_tween.SetEase(Ease.InOutQuad);
            obj_tween.SetUpdate(true);
            tweenList.Add(obj_tween);

            //移动位置
            var move_tween = move_rect.DOAnchorPosX(move_pos_x, changeTime);
            move_tween.SetEase(Ease.InOutQuad);
            if (value)
            {
                move_rect.gameObject.SetActive(true);
                if (canvas_group != null)
                {
                    canvas_group.blocksRaycasts = true;
                }
            }
            else
            {
                move_tween.OnComplete(() =>
                {
                    move_rect.gameObject.SetActive(false);
                    if (canvas_group != null)
                    {
                        canvas_group.blocksRaycasts = false;
                    }
                });
            }
            move_tween.SetUpdate(true);
            tweenList.Add(move_tween);
        }
    }
}