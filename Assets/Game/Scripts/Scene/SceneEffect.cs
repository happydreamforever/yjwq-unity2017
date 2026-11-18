//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using Nirvana;
using UnityEngine;

#if UNITY_EDITOR

/// <summary>
/// The effect of this scene.
/// </summary>
[ExecuteInEditMode]
public sealed class SceneEffect : SceneObject
{
    [SerializeField]
    [Tooltip("The target scene ID.")]
    private AssetID asset;

    [SerializeField]
    [Tooltip("The offset of the effect view.")]
    private Vector3 offset;

    [SerializeField]
    [Tooltip("The rotation of the effect view.")]
    private Vector3 rotation;

    /// <summary>
    /// Gets the effect asset.
    /// </summary>
    public AssetID AssetID
    {
        get { return this.asset; }
        set { this.asset = value; }
    }

    /// <summary>
    /// Gets the door offset.
    /// </summary>
    public Vector3 Offset
    {
        get { return this.offset; }
    }

    /// <summary>
    /// Gets the door rotation.
    /// </summary>
    public Vector3 Rotation
    {
        get { return this.rotation; }
    }

    private void Awake()
    {
        this.LoadPreview();
    }

    private void OnValidate()
    {
        if (Application.isPlaying)
        {
            return;
        }

        this.name = "Effect";
        this.LoadPreview();
    }

    private void LoadPreview()
    {
        if (!this.asset.IsEmpty)
        {
            var previewPrefab = AssetManager.LoadObjectLocal(
            this.asset, typeof(GameObject)) as GameObject;
            if (previewPrefab)
            {
                var preview = GameObject.Instantiate(previewPrefab);
                preview.transform.localPosition = this.offset;
                var previewObj = this.GetOrAddComponent<PreviewObject>();
                previewObj.SetPreview(preview);
            }
        }
        else
        {
            var previewObj = this.GetComponent<PreviewObject>();
            if (previewObj != null)
            {
                previewObj.ClearPreview();
            }
        }
    }
}

#endif
