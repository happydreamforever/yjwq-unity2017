using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class TimeScaleManager : Nirvana.UnitySingleton<TimeScaleManager> {
    private float timeScale = 1f;
    private Action complete;
    private Tween tween;
    public float TimeScale
    {
        get { return this.timeScale; }
    }

    public void SetTimeScale(float timeScale, float duration, Action complete = null, Ease ease = Ease.Linear)
    {
        if (timeScale >= 0f && timeScale <= 10f)
        {
            this.StopTimeScale();
            this.complete = complete;
            Time.timeScale = timeScale;
            this.tween = DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, duration);
            this.tween.SetEase(ease);
            this.tween.SetUpdate(true);
            this.tween.onComplete = () => {
                if (null != this.complete)
                {
                    var lastComplete = this.complete;
                    this.complete = null;
                    lastComplete();
                }
            };
        }
        else
        {
            if (null != complete)
            {
                complete();
            }
        }
    }

    public void StopTimeScale()
    {
        if (null != this.tween)
        {
            this.tween.Pause();
            this.tween = null;
        }
        if (null != this.complete)
        {
            var lastComplete = this.complete;
            this.complete = null;
            lastComplete();
        }
    }
}
