using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMiniMap : MonoBehaviour {
    [SerializeField]
    private Vector2 sizeDelta = Vector2.zero;
    [SerializeField]
    private RectTransform mainRoleIcon;
    [SerializeField]
    private Vector2 uvPos = Vector2.zero;
    [SerializeField]
    private Vector2 fixedSize = Vector2.zero;

    private Transform mainRole;
    private Texture textTure;
    private bool isMergeTexture = true;
    private RawImage rawImage;
    private Texture2D mergeTexture;
    private float fixedRadioX = 1f;
    private float fixedRadioY = 1f;
    private void Awake()
    {
        this.rawImage = this.GetComponent<RawImage>();
    }

    private void OnEnable()
    {
        this.UpdateTexture();
    }
    private void UpdateTexture()
    {
        if (null != this.rawImage && null != this.rawImage.texture)
        {
            this.rawImage.texture.wrapMode = TextureWrapMode.Clamp;
            var uvWidth = this.sizeDelta.x / (this.rawImage.texture.width - this.fixedSize.x);
            var uvHeight = this.sizeDelta.y / (this.rawImage.texture.height - this.fixedSize.y);
            var fixedUvPosx = this.fixedSize.x / this.rawImage.texture.width / 2;
            var fixedUvPosy = this.fixedSize.y / this.rawImage.texture.height / 2;
            this.rawImage.uvRect = new Rect(this.uvPos.x * this.fixedRadioX - uvWidth / 2 + fixedUvPosx, this.uvPos.y * this.fixedRadioY  - uvHeight / 2 + fixedUvPosy, uvWidth, uvHeight);
        }
    }

    private void Update()
    {
        if (null != this.mainRole && null != this.mainRoleIcon)
        {
            var targetEuler = Quaternion.LookRotation(this.mainRole.forward).eulerAngles;
            if (null != Nirvana.MinimapCamera.Instance)
            {
                var cameraEuler = Nirvana.MinimapCamera.Instance.transform.localEulerAngles.y;
                this.mainRoleIcon.localRotation = Quaternion.Euler(0, 0, -targetEuler.y + cameraEuler);
            }
        }
    }

    public void MergeImage(Texture2D tex, Vector2 uvPos)
    {
        this.SetPiexl(tex, uvPos);
    }

    private void SetPiexl(Texture2D tex, Vector2 uvPos)
    {
        if (null != this.mergeTexture)
        {
            var startX = (int)(this.mergeTexture.width * uvPos.x) - tex.width / 2;
            var startY = (int)(this.mergeTexture.height * uvPos.y) - tex.height / 2;
            for (int x = 0; x < tex.width; ++x)
            {
                for (int y = 0; y < tex.height; ++y)
                {
                    var color = tex.GetPixel(x, y);
                    if (color.a > 0.7f)
                    {
                        this.mergeTexture.SetPixel(startX + x, startY + y, color);
                    }
                }
            }
            this.mergeTexture.Apply();
        }
    }

    private void ResetMergeTexture()
    {
        if (null != this.textTure)
        {
            this.mergeTexture = new Texture2D(this.textTure.width, this.textTure.height);
            var oldTexture = this.textTure as Texture2D;
            this.mergeTexture.SetPixels32(0, 0, this.textTure.width, this.textTure.height, oldTexture.GetPixels32());
            this.mergeTexture.Apply();
        }
    }

    public Texture TextTure
    {
        set
        {
            if (this.textTure != value)
            {
                this.textTure = value;
                if (null != this.textTure && null != this.rawImage)
                {
                    if (this.isMergeTexture)
                    {
                        this.ResetMergeTexture();
                        this.rawImage.texture = this.mergeTexture;
                    }
                    else
                    {
                        this.rawImage.texture = this.textTure;
                    }
                    this.fixedRadioX = (this.rawImage.texture.width - this.fixedSize.x) / this.rawImage.texture.width;
                    this.fixedRadioY = (this.rawImage.texture.height - this.fixedSize.y) / this.rawImage.texture.height;
                }
                this.UpdateTexture();
            }
        }
        get
        {
            return this.textTure;
        }
    }

    public Vector2 SizeDelta
    {
        set
        {
            if (this.sizeDelta != value)
            {
                this.sizeDelta = value;
                this.UpdateTexture();
            }
        }
        get { return this.sizeDelta; }
    }

    public Vector2 UVPos
    {
        set
        {
            if (this.uvPos != value)
            {
                this.uvPos = value;
                this.UpdateTexture();
            }
        }
        get { return this.uvPos; }
    }

    public Transform MainRole
    {
        set
        {
            this.mainRole = value;
        }
        get { return this.mainRole; }
    }

    public RectTransform MainRoleIcon
    {
        set
        {
            this.mainRoleIcon = value;
        }
        get { return this.mainRoleIcon; }
    }

    public bool IsMergeTexture
    {
        set
        {
            if (this.isMergeTexture != value)
            {
                this.isMergeTexture = value;
                if (null != this.rawImage)
                {
                    if (this.isMergeTexture)
                    {
                        this.ResetMergeTexture();
                        this.rawImage.texture = this.mergeTexture;
                    }
                    else
                        this.rawImage.texture = this.textTure;
                }
            }
        }
        get { return this.isMergeTexture; }
    }

    public Vector2 FixedSize
    {
        set
        {
            if (this.fixedSize != value)
            {
                this.fixedSize = value;
                if (null != this.textTure && null != this.rawImage)
                {
                    this.fixedRadioX = (this.rawImage.texture.width - this.fixedSize.x) / this.rawImage.texture.width;
                    this.fixedRadioY = (this.rawImage.texture.height - this.fixedSize.y) / this.rawImage.texture.height;
                }
            }
        }
        get { return this.fixedSize; }
    }
}
