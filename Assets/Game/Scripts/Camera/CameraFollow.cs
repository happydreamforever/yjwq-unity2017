//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// The camera follow the target.
/// </summary>
[ExecuteInEditMode]
public sealed class CameraFollow : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The camera target")]
    private Transform target;

    [SerializeField]
    [Tooltip("The audio listener")]
    private AudioListener audioListener;

    //[SerializeField]
    //[Tooltip("The fieldOfView of the camera")]
    //private float fieldOfView = 40;

    //[SerializeField]
    //[Tooltip("The offset from camera to target.")]
    //private Vector3 offset = new Vector3(0, 4.0f, -4.0f);

    //[SerializeField]
    //[Tooltip("The rotation from camera to target.")]
    //private float rotation;

    //[SerializeField]
    //[Tooltip("The pitch of the camera.")]
    //private float pitch = 40.0f;

    [SerializeField]
    [Tooltip("The camera follow transforms.")]
    private CameraTransform[] transforms;

    [SerializeField]
    [Tooltip("The camera follow transforms index.")]
    private int transformIndex;

    [SerializeField]
    [Tooltip("Addition rotation.")]
    private float rotation;

    [SerializeField]
    [Tooltip("Addition fov.")]
    private float fieldOfView;

    private float overrideLerpSpeed;

    [SerializeField]
    [Tooltip("The elastic curve from the target.")]
    private AnimationCurve elastic = AnimationCurve.Linear(
        0.0f, 0.0f, 1.0f, 1.0f);

    private Vector3 targetPos = Vector3.zero;
    private bool isTween = false;
    private Vector3 offsetWorld;
    private CameraTransform activeTransform = new CameraTransform();
    private float activeLerp;
    private bool fixBug = true;
    private Coroutine fixBugCoroutine;

    /// <summary>
    /// Gets or sets the follow target.
    /// </summary>
    public Transform Target
    {
        get
        {
            return this.target;
        }

        set
        {
            if (this.target != value)
            {
                this.target = value;
                this.SyncRotation();
            }
        }
    }

    /// <summary>
    /// Gets or sets the target_pos.
    /// </summary>
    public Vector3 TargetPos
    {
        get { return this.targetPos; }
        set { this.targetPos = value; }
    }

    /// <summary>
    /// Gets or sets the is_tween.
    /// </summary>
    public bool IsTween
    {
        get { return this.isTween; }
        set { this.isTween = value; }
    }

    /// <summary>
    /// Gets the camera transform count.
    /// </summary>
    public int CameraTransformCount
    {
        get
        {
            return this.transforms.Length;
        }
    }

    /// <summary>
    /// Gets the camera transforms.
    /// </summary>
    public CameraTransform[] CameraTransforms
    {
        get
        {
            return this.transforms;
        }
    }

    /// <summary>
    /// Gets or sets the rotation.
    /// </summary>
    public float Rotation
    {
        get
        {
            return this.rotation;
        }

        set
        {
            if (this.rotation != value)
            {
                this.rotation = value;
                this.SyncRotation();
            }
        }
    }

    /// <summary>
    /// Gets or sets the filed of view.
    /// </summary>
    public float FieldOfView
    {
        get
        {
            return this.fieldOfView;
        }

        set
        {
            if (this.fieldOfView != value)
            {
                this.fieldOfView = value;
                this.SyncFieldOfView();
                if (this.fixBug)
                {
                    if (null != this.fixBugCoroutine)
                    {
                        StopCoroutine(this.fixBugCoroutine);
                        this.fixBugCoroutine = null;
                    }
                    this.fixBugCoroutine = StartCoroutine(ForeceChangeFieldOfView());
                }
            }
        }
    }

    public bool FixBug
    {
        get
        {
            return this.fixBug;
        }
        set
        {
            this.fixBug = value;
        }
    }

    private IEnumerator ForeceChangeFieldOfView()
    {
        yield return new WaitForSeconds(5);
        this.fixBugCoroutine = null;
        FieldOfView = 0f;
    }

    /// <summary>
    /// Do animation.
    /// </summary>
    public Tweener DoRotation(float endValue, float duration)
    {
        return DOTween.To(
            () => this.rotation,
            v => 
            {
                this.rotation = v;
                this.SyncRotation();
            },
            endValue, 
            duration);
    }

    /// <summary>
    /// Do animation.
    /// </summary>
    public Tweener DOFieldOfView(float endValue, float duration)
    {
        return DOTween.To(
            () => this.FieldOfView,
            v =>
            {
                this.FieldOfView = v;
            },
            endValue,
            duration);
    }

    /// <summary>
    /// Gets the camera transformIndex.
    /// </summary>
    public int GetCameraTransformIndex()
    {
        return this.transformIndex;
    }

    public void SetOverrideLerpSpeed(float overrideSpeed)
    {
        this.overrideLerpSpeed = overrideSpeed;
    }

    /// <summary>
    /// Sets the camera transform.
    /// </summary>
    public void SetCameraTransform(int index)
    {
        if (index >= 0 && index < this.transforms.Length)
        {
            this.transformIndex = index;
            this.activeLerp = 0.0f;
            this.SyncRotation();
            this.SyncFieldOfView();
        }
    }

    /// <summary>
    /// Sets the camera transform by name.
    /// </summary>
    public void SetCameraTransformByName(string name)
    {
        for (int i = 0; i < this.transforms.Length; ++i)
        {
            var t = this.transforms[i];
            if (t.Name == name)
            {
                this.transformIndex = i;
                this.activeLerp = 0.0f;
                this.SyncRotation();
                this.SyncFieldOfView();

                break;
            }
        }
    }

    /// <summary>
    /// Synchronous the position to the target
    /// </summary>
    public void SyncImmediate()
    {
        if (this.target == null)
        {
            return;
        }

        this.transform.position = this.target.position + this.offsetWorld;
        this.activeLerp = 1.0f;
        var trans = this.transforms[this.transformIndex];
        this.activeTransform.SetData(trans);
        this.SyncRotation();
        this.SyncFieldOfView();
    }

    public void SyncRotation()
    {
        this.offsetWorld = Quaternion.Euler(0, this.activeTransform.Rotation + this.rotation, 0) * this.activeTransform.Offset;
        var cameraRotation = this.transform.rotation;
        cameraRotation.SetLookRotation(-this.offsetWorld, Vector3.up);
        var eulerAngles = cameraRotation.eulerAngles;
        eulerAngles.x = this.activeTransform.Pitch;
        cameraRotation.eulerAngles = eulerAngles;
        this.transform.rotation = cameraRotation;
    }

    public void SyncFieldOfView()
    {
        Camera camera = this.GetComponentInChildren<Camera>();
        if (null != camera)
        {
            camera.fieldOfView = this.activeTransform.FieldOfView + this.fieldOfView;
        }
    }

    private void Awake()
    {
        this.SyncRotation();
        this.SyncFieldOfView();
        SceneManager.activeSceneChanged += this.OnChangeScene;
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            this.activeLerp = 1f;
            var trans = this.transforms[this.transformIndex];
            this.activeTransform.LerpData(trans, this.activeLerp);
        }
#endif
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= this.OnChangeScene;
    }

    private void OnChangeScene(Scene fron, Scene to)
    {
        this.rotation = 0;
        this.fieldOfView = 0;
    }

    private void LateUpdate()
    {
        if (this.target != null)
        {
            this.FollowPosition(this.target.position);
        }
        else if (!this.targetPos.Equals(Vector3.zero))
        {
            this.FollowPosition(this.targetPos);
        }

        if (this.transformIndex >= 0 && 
            this.transformIndex < this.transforms.Length && 
            this.activeLerp < 1.0f)
        {
            float real_speed = this.overrideLerpSpeed > 0 ? this.overrideLerpSpeed : this.transforms[this.transformIndex].LerpSpeed;
            this.activeLerp += Time.deltaTime * real_speed;
            if (this.activeLerp >= 1.0f)
            {
                this.overrideLerpSpeed = 0;
            }

            var trans = this.transforms[this.transformIndex];
            this.activeTransform.LerpData(trans, this.activeLerp);
            this.SyncRotation();
            this.SyncFieldOfView();
        }
#if UNITY_EDITOR
        else if (!Application.isPlaying)
        {
            this.SyncRotation();
            this.SyncFieldOfView();
        }
#endif

        // Audio listener follow the target.
        if (this.target != null && this.audioListener != null)
        {
            this.audioListener.transform.position = this.target.position;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        this.activeLerp = 0.0f;
        this.SyncRotation();
        this.SyncFieldOfView();
        if (this.target != null)
        {
            this.transform.position = this.target.position + this.offsetWorld;
        }
    }
#endif

    private void FollowPosition(Vector3 position)
    {
        if (!this.IsTween)
        {
            this.transform.position = position + this.offsetWorld;
        }
        else
        {
            var targetPos = position;
            targetPos += this.offsetWorld;
            var offset = targetPos - this.transform.position;
            var distance = offset.magnitude;
            var movement = this.elastic.Evaluate(distance) * distance * Time.deltaTime;
            if (movement >= distance)
            {
                this.transform.position = position + this.offsetWorld;
            }
            else
            {
                this.transform.position += movement * offset / distance;
            }
        }
    }

    [Serializable]
    public class CameraTransform
    {
        [SerializeField]
        [Tooltip("The name of the camera")]
        private string name;

        [SerializeField]
        [Tooltip("The fieldOfView of the camera")]
        private float fieldOfView = 40;

        [SerializeField]
        [Tooltip("The offset from camera to target.")]
        private Vector3 offset = new Vector3(6.67f, 8.8f, 5.6f);

        [SerializeField]
        [Tooltip("The rotation from camera to target.")]
        private float rotation = 0;

        [SerializeField]
        [Tooltip("The pitch of the camera.")]
        private float pitch = 40;

        [SerializeField]
        [Tooltip("The lerp speed to this camera transform.")]
        private float lerpSpeed = 1.0f;

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        /// <summary>
        /// Gets or sets the fieldOfView.
        /// </summary>
        public float FieldOfView
        {
            get { return this.fieldOfView; }
            set { this.fieldOfView = value; }
        }

        /// <summary>
        /// Gets or sets the offset.
        /// </summary>
        public Vector3 Offset
        {
            get { return this.offset; }
            set { this.offset = value; }
        }

        /// <summary>
        /// Gets or sets the rotation.
        /// </summary>
        public float Rotation
        {
            get { return this.rotation; }
            set { this.rotation = value; }
        }

        /// <summary>
        /// Gets or sets the pitch.
        /// </summary>
        public float Pitch
        {
            get { return this.pitch; }
            set { this.pitch = value; }
        }

        /// <summary>
        /// Gets or sets the lerp speed.
        /// </summary>
        public float LerpSpeed
        {
            get { return this.lerpSpeed; }
            set { this.lerpSpeed = value; }
        }

        /// <summary>
        /// Set data directly to this transform.
        /// </summary>
        public void SetData(CameraTransform other)
        {
            this.fieldOfView = other.fieldOfView;
            this.offset = other.offset;
            this.rotation = other.rotation;
            this.pitch = other.pitch;
        }

        /// <summary>
        /// Lerp data to the target.
        /// </summary>
        public void LerpData(CameraTransform other, float k)
        {
            this.fieldOfView = Mathf.Lerp(this.fieldOfView, other.fieldOfView, k);
            this.offset = Vector3.Lerp(this.offset, other.offset, k);
            this.rotation = Mathf.Lerp(this.rotation, other.rotation, k);
            this.pitch = Mathf.Lerp(this.pitch, other.pitch, k);
        }
    }
}
