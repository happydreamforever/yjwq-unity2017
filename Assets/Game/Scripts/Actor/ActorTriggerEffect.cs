//------------------------------------------------------------------------------
//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using Nirvana;
using UnityEngine;

/// <summary>
/// Used to play effect when animation event triggered.  
/// </summary>
[Serializable]
public sealed class ActorTriggerEffect : ActorTriggerBase
{
    private static Nirvana.Logger logger =
        LogSystem.GetLogger("ActorTriggerEffect");

    [SerializeField]
    [Tooltip("The effect prefab")]
    [AssetType(typeof(EffectControl))]
    private AssetID effectAsset;

    [SerializeField]
    [Tooltip("Whether to play at target.")]
    private bool playAtTarget;

    [SerializeField]
    [Tooltip("The reference node for the effect to play.")]
    private Transform referenceNode;

    [SerializeField]
    [Tooltip("Whether attach to the reference node.")]
    private bool isAttach;

    [SerializeField]
    [Tooltip("是否施法者目标")]
    private bool isDeliverer;

    [SerializeField]
    [Tooltip("设置position")]
    private Vector3 positionValue;

    [SerializeField]
    [Tooltip("设置rotation")]
    private Vector3 rotationValue;

    [SerializeField]
    [Tooltip("设置scale")]
    private Vector3 scaleValue = Vector3.one;

    [SerializeField]
    [ActorEvent]
    [Tooltip("The event name stop this effect.")]
    private string stopEvent;

    // The stop event handle.
    private SignalHandle stopHandle;

    // All running effect.
    private LinkedList<EffectControl> effects =
        new LinkedList<EffectControl>();

    public AssetID EffectAsset
    {
        get { return this.effectAsset;  }
        set { this.effectAsset = value;  }
    }

    public Transform ReferenceNode
    {
        get { return this.referenceNode; }
        set { this.referenceNode = value; }
    }

    /// <summary>
    /// Stop all effects.
    /// </summary>
    public void StopEffects()
    {
        foreach (var effect in this.effects)
        {
            if (effect != null)
            {
                effect.Stop();
            }
        }
    }

    /// <inheritdoc/>
    public override void Init(
        ActorTriggers actorTriggers,
        AnimatorEventDispatcher dispatcher,
        IActorTarget target)
    {
        base.Init(actorTriggers, dispatcher, target);
        this.stopHandle = dispatcher.ListenEvent(
            this.stopEvent,
            (param, stateInfo) =>
            {
                this.StopEffects();
                this.StopDelayTrigger();
            });
    }

    /// <inheritdoc/>
    public override void Destroy()
    {
        base.Destroy();
        if (this.stopHandle != null)
        {
            this.stopHandle.Dispose();
            this.stopHandle = null;
        }
    }

    /// <inheritdoc/>
    protected override void OnEventTriggered(
        Transform source, Transform target, AnimatorStateInfo stateInfo)
    {
        Scheduler.RunCoroutine(this.OnEventTriggeredImpl(
            source, target, stateInfo));
    }

    private IEnumerator OnEventTriggeredImpl(
        Transform source, Transform target, AnimatorStateInfo stateInfo)
    {
        if (this.effectAsset.IsEmpty)
        {
            logger.LogWarning("Missing effect trigger's prefab.");
            yield break;
        }

        // Find the reference node.
        Transform reference = null;
        Transform deliverer = null;
        if (this.playAtTarget)
        {
            reference = target;
            deliverer = (this.referenceNode != null) ?
                this.referenceNode : source.transform;
        }
        else
        {
            reference = (this.referenceNode != null) ?
                this.referenceNode : source.transform;
            deliverer = (this.referenceNode != null) ?
              this.referenceNode : source.transform;
        }

        if (reference == null || deliverer == null)
        {
            yield break;
        }

        // Load the effect.
        var wait = GameObjectPool.Instance.SpawnAsset(this.effectAsset);
        yield return wait;

        if (this == null)
        {
            yield break;
        }

        if (wait.Error != null)
        {
            logger.LogWarning(
                "Load prefab {0} failed: {1}.", this.effectAsset, wait.Error);
            yield break;
        }

        // Instantiate this effect.
        var instance = wait.Instance;
        if (instance == null)
        {
            logger.LogWarning(
                "The prefab {0} get instance from pool failed.", this.effectAsset);
            yield break;
        }

        instance.SetLayerRecursively(this.Actor.layer);
        var effect = instance.GetComponent<EffectControl>();
        if (effect == null)
        {
            logger.LogWarning(
                "The prefab {0} does not has EffectControl.", this.effectAsset);
            yield break;
        }

        // Setup the transform.
        var effect_transform = effect.transform;
        if (this.isAttach)
        {

            effect_transform.SetParent(reference);

            // 设置是否释放者目标
            if (this.isDeliverer)
            {
                if (this.rotationValue != Vector3.zero)
                {
                    var position = reference.position + reference.rotation * this.positionValue;
                    var direction = position - deliverer.position;
                    direction.y = 0.0f;
                    effect_transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction));
                }
                else
                {
                    effect_transform.localPosition = positionValue;
                    effect_transform.localRotation = Quaternion.identity;
                }

                effect_transform.localScale = this.scaleValue;
            }
            else
            {
                effect_transform.SetPositionAndRotation(source.rotation * this.positionValue, Quaternion.Euler(this.rotationValue));
                effect_transform.localScale = this.scaleValue;
            }
        }
        else
        {
            var display = source.GetComponentInParent<Nirvana.UI3DDisplay>();
            if (display != null)
            {
                var parent = display.FitScaleRoot.Find("New Game Object");
                if (parent != null)
                {
                    effect_transform.SetParent(parent);
                }
            }

            effect_transform.SetPositionAndRotation(
                reference.position + reference.rotation * this.positionValue, reference.rotation);
        }

        // Record and check the effect finish.
        var node = this.effects.AddLast(effect);
        effect.FinishEvent += () =>
        {
            this.effects.Remove(node);
            GameObjectPool.Instance.Free(effect.gameObject);
        };

        // Start to play.
        effect.Reset();
        effect.PlaybackSpeed = stateInfo.speedMultiplier;
        effect.Play();
    }

    public void SetData(ActorTriggerEffect effect, Transform referenceNode)
    {
        base.SetData(effect);
        this.effectAsset = effect.effectAsset;
        this.playAtTarget = effect.playAtTarget;
        this.referenceNode = referenceNode;
        this.isAttach = effect.isAttach;
        this.isDeliverer = effect.isDeliverer;
        this.positionValue = effect.positionValue;
        this.rotationValue = effect.rotationValue;
        this.scaleValue = effect.scaleValue;
        this.stopEvent = effect.stopEvent;
    }
}
