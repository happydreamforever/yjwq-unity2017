//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using HedgehogTeam.EasyTouch;
using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// Click manager used to control the click and ray cast to the scene objects.
/// </summary>
[RequireComponent(typeof(Camera))]
public sealed class ClickManager : MonoBehaviour
{
    // Look camera
    private Camera lookCamera;

    // The click event.
    private ClickGroundDelegate clickGroundEvent;

    /// <summary>
    /// The click ground delegate.
    /// </summary>
    public delegate void ClickGroundDelegate(RaycastHit hit);

    /// <summary>
    /// Gets the singleton instance.
    /// </summary>
    public static ClickManager Instance { get; private set; }

    /// <summary>
    /// Listen when player click the ground.
    /// </summary>
    public ClickGroundDelegate ListenClickGround(ClickGroundDelegate clickDelegate)
    {
        return this.clickGroundEvent += clickDelegate;
    }

    /// <summary>
    /// Unlisten the click ground event.
    /// </summary>
    public void UnlistenClickGround(ClickGroundDelegate clickDelegate)
    {
        this.clickGroundEvent -= clickDelegate;
    }

    private void Awake()
    {
        Assert.IsNull(Instance);
        Instance = this;
        this.lookCamera = this.GetComponent<Camera>();

        EasyTouch.On_SimpleTap += this.HandleOnTap;
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    private void HandleOnTap(Gesture gesture)
    {
        if (this.lookCamera == null)
        {
            return;
        }

        var ray = this.lookCamera.ScreenPointToRay(new Vector3(
            gesture.position.x, gesture.position.y, 0.0f));

        // Process Selectable
        var clickableHits = Physics.RaycastAll(
            ray, Mathf.Infinity, 1 << GameLayers.Clickable);
        if (this.ProcessClickableHit(ray, clickableHits))
        {
            return;
        }

        // Process Scene
        var sceneHits = Physics.RaycastAll(
            ray, Mathf.Infinity, 1 << GameLayers.Walkable);
        if (this.ProcessSceneHit(ray, sceneHits))
        {
            return;
        }
    }

    private bool ProcessClickableHit(Ray ray, RaycastHit[] hits)
    {
        // Check whether click any game entity.
        float distance = float.PositiveInfinity;
        ClickableObject owner = null;
        foreach (var hit in hits)
        {
            if (hit.distance < distance)
            {
                var clickable = hit.collider.GetComponent<Clickable>();
                if (clickable != null)
                {
                    // Check the selected has an owner.
                    var target = clickable.Owner;
                    if (target == null)
                    {
                        continue;
                    }

                    owner = target;
                    distance = hit.distance;
                }
            }
        }

        if (owner != null)
        {
            owner.TriggerClick();
            return true;
        }

        return false;
    }

    private bool ProcessSceneHit(Ray ray, RaycastHit[] hits)
    {
        // Check whether click any game entity.
        float distance = float.PositiveInfinity;
        RaycastHit nearest = new RaycastHit();
        bool hasFind = false;
        foreach (var hit in hits)
        {
            if (hit.distance < distance)
            {
                nearest = hit;
                hasFind = true;
                distance = hit.distance;
            }
        }

        if (hasFind && this.clickGroundEvent != null)
        {
            this.clickGroundEvent(nearest);
            return true;
        }

        return false;
    }
}
