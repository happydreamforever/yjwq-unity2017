//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using System;
using Nirvana;
using LuaInterface;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// 可挂接物体.
/// </summary>
public sealed class AttachObject : MonoBehaviour
{
    [SerializeField]
    private PhysiqueConfig[] physiqueConfig;

#if UNITY_EDITOR
    private int prof;
#endif
    private Transform attached;
    private Vector3 localPosition;
    private Quaternion localRotation;

#if UNITY_EDITOR
    /// <summary>
    /// Gets the attached transform.
    /// </summary>
    [NoToLua]
    public Transform Attached
    {
        get { return this.attached; }
        set { this.attached = value; }
    }

    /// <summary>
    /// Gets the local position.
    /// </summary>
    [NoToLua]
    public Vector3 LocalPosition
    {
        get { return this.localPosition; }
        set { this.localPosition = value; }
    }

    /// <summary>
    /// Gets the local rotation.
    /// </summary>
    [NoToLua]
    public Quaternion LocalRotation
    {
        get { return this.localRotation; }
        set { this.localRotation = value; }
    }
#endif

    public void SetAttached(Transform attached)
    {
        this.attached = attached;
        this.gameObject.SetLayerRecursively(this.attached.gameObject.layer);
    }

    public void CleanAttached()
    {
        this.attached = null;
    }

    public void SetTransform(int prof)
    {
#if UNITY_EDITOR
        this.prof = prof;
#endif
        if (this.physiqueConfig != null)
        {
            foreach (var i in this.physiqueConfig)
            {
                if (i.Prof == prof)
                {
                    var rotation = Quaternion.Euler(i.Rotation);
                    this.transform.localPosition = i.Position;
                    this.transform.localRotation = rotation;
                    this.transform.localScale = i.Scale;
                    this.localPosition = this.transform.localPosition;
                    this.localRotation = rotation;
                    break;
                }
            }
        }
    }

    private void Awake()
    {
        this.localPosition = this.transform.localPosition;
        this.localRotation = this.transform.localRotation;
    }

    private void LateUpdate()
    {
        if (this.attached == null)
        {
            return;
        }

        var offset = new Vector3(
            this.attached.transform.lossyScale.x * this.localPosition.x,
            this.attached.transform.lossyScale.y * this.localPosition.y,
            this.attached.transform.lossyScale.z * this.localPosition.z);
        var position = this.attached.transform.position +
            this.attached.transform.rotation * offset;
        var rotation = this.attached.transform.rotation * this.localRotation;
        this.transform.SetPositionAndRotation(position, rotation);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        var prefabType = PrefabUtility.GetPrefabType(this.gameObject);
        if(Application.isPlaying && prefabType != PrefabType.Prefab)
        {
            this.SetTransform(this.prof);
        }
    }
#endif

    [Serializable]
    private struct PhysiqueConfig
    {
        public int Prof;
        public Vector3 Position;
        public Vector3 Rotation;
        public Vector3 Scale;
    }
}
