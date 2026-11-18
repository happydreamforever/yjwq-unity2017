//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using System;
using Nirvana;
using UnityEngine;
using DG.Tweening;

/// <summary>
/// Used to trigger a camera animation when animation event triggered.  
/// </summary>
[Serializable]
public sealed class ActorTriggerCameraFOV : ActorTriggerBase
{
    [SerializeField]
    [Tooltip("The camera field of view change.")]
    private float filedOfView = -5;

    [SerializeField]
    [Tooltip("The camera fov fade in time.")]
    private float duration = 0.5f;

    [SerializeField]
    private Ease ease = Ease.Linear;

    private Camera mainCamera;
    private CameraFollow cameraFollow;
    private float fadeTime;
    // The stop event handle.
    private SignalHandle stopHandle;
    private Tween tween;

    /// <inheritdoc/>
    protected override void OnEventTriggered(
        Transform source, Transform target, AnimatorStateInfo stateInfo)
    {
        this.mainCamera = Camera.main;
        if (this.mainCamera != null && this.mainCamera.isActiveAndEnabled)
        {
            this.cameraFollow = this.mainCamera.GetComponentInParent<CameraFollow>();
            this.tween = DOTween.To(() => this.cameraFollow.FieldOfView, x => this.cameraFollow.FieldOfView = x, this.filedOfView, this.duration);
            this.tween.SetEase(this.ease);
        }
    }

    public override void Init(
        ActorTriggers actorTriggers,
        AnimatorEventDispatcher dispatcher,
        IActorTarget target)
    {
        base.Init(actorTriggers, dispatcher, target);
        this.stopHandle = dispatcher.ListenEvent(
            "die",
            (param, stateInfo) =>
            {
                this.StopFOV();
                this.StopDelayTrigger();
            });
    }

    public override void Destroy()
    {
        base.Destroy();
        if (this.stopHandle != null)
        {
            this.stopHandle.Dispose();
            this.stopHandle = null;
        }
    }

    private void StopFOV()
    {
        if (null != this.tween)
        {
            this.tween.Pause();
            this.tween = null;
        }
    }
}
