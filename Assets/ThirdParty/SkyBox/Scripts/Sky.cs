using UnityEngine;


[ExecuteInEditMode]
[DisallowMultipleComponent]
public class Sky : MonoBehaviour
{

    public enum EnumTextureSize
    {
        _32x1 = 32,
        _64x1 = 64,
        _128x1 = 128,
        _256x1 = 256,
        _512x1 = 512,
        _1024x1 = 1024,
    }

    public Shader SkyboxShader;
    public Gradient SkyGradient = new Gradient()
    {
        alphaKeys = new GradientAlphaKey[2] {
                new GradientAlphaKey(1f, 0.0f),
                new GradientAlphaKey(1f, 1.0f),
            },
        colorKeys = new GradientColorKey[2] {
                new GradientColorKey(new Color(0.94f, 0.97f, 0.83f), 0.0f),
                new GradientColorKey(new Color(0.35f, 0.45f, 0.62f), 1.0f),
            }
    };
    public EnumTextureSize TextureSize = EnumTextureSize._32x1;

    public Color SunColor = new Color(0.51f, 0.32f, 0.03f);
    [Range(-10f, 10f)]
    public float SunOffset = 0;

    public Texture2D MoonTex;
    [Range(-180f, 180f)]
    public float MoonRotX = 45f;
    [Range(-180f, 180f)]
    public float MoonRotY = 0;
    [Range(0f, 1f)]
    public float MoonSize = 0.8f;
    [Range(0, 1f)]
    public float MoonAlpha = 0;

    public Cubemap SpaceTex;
    [Range(-180f, 180f)]
    public float SpaceRotX = 0;
    [Range(-180f, 180f)]
    public float SpaceRotY = 0;
    [Range(-180f, 180f)]
    public float SpaceRotZ = 0;
    [Range(0, 1f)]
    public float SpaceAlpha = 0;

    [Range(1f, 50f)]
    public float Stretch = 16f;
    [Range(0, 8f)]
    public float Exposure = 1f;

    private bool isBlending = false;
    private float _blendFactor = 0;
    private Gradient _blendGradient = new Gradient();

    private Material _material;
    private Texture2D _tex0;
    private Texture2D _tex1;
    private bool _tex0Dirty = true;
    private bool _tex1Dirty = true;

    public void SetGradient(Gradient gradient)
    {
        SkyGradient.SetKeys(gradient.colorKeys, gradient.alphaKeys);
        _tex0Dirty = true;
    }

    public void StartBlending(Gradient gradient)
    {
        if (gradient == null)
        {
            Debug.LogWarning("【渐变天空盒】Gradient为null");
            return;
        }
        isBlending = true;
        _blendGradient.SetKeys(gradient.colorKeys, gradient.alphaKeys);
        _blendFactor = 0;
        _tex1Dirty = true;
    }

    public void UpdateBlending(float factor)
    {
        if (!isBlending)
        {
            Debug.LogWarning("【渐变天空盒】没有在blending状态");
            return;
        }
        _blendFactor = factor;
    }

    public void StopBlending()
    {
        if (!isBlending)
        {
            Debug.LogWarning("【渐变天空盒】没有在blending状态");
            return;
        }
        SkyGradient.SetKeys(_blendGradient.colorKeys, _blendGradient.alphaKeys);
        _tex0Dirty = true;
        isBlending = false;
    }

    void OnValidate()
    {
        if (!enabled) return;

        _tex0Dirty = true;
    }

    void OnDisable()
    {
        if (_material)
        {
            DestroyImmediate(_material);
            _material = null;
        }

        _tex0Dirty = true;
        _tex1Dirty = true;
    }

    void Update()
    {
        if (initMaterial())
        {
            updateMaterial();
        }
        else
        {
            Debug.LogWarning("【渐变天空盒】无法创建天空盒材质，天空盒已关闭");
            enabled = false;
        }
    }

    bool initMaterial()
    {
        if (!_material)
        {
            if (!SkyboxShader) return false;

            _material = new Material(SkyboxShader);
            _material.hideFlags = HideFlags.DontSave;
        }

        RenderSettings.skybox = _material;
        return true;
    }

    bool updateMaterial()
    {
        if (!_material) return false;

        Color[] colors;
        int h = (int)TextureSize;

        if (!_tex0 || _tex0.height != h)
        {
            _tex0 = new Texture2D(1, h, TextureFormat.RGB24, false);
            _tex0.wrapMode = TextureWrapMode.Clamp;
            _tex0.filterMode = FilterMode.Bilinear;
            _tex0.anisoLevel = 1;
            _tex0Dirty = true;
        }

        if (_tex0Dirty)
        {
            colors = new Color[h];
            for (int i = 0; i < h; i++)
            {
                colors[i] = SkyGradient.Evaluate(i / (float)(h - 1));
            }
            _tex0.SetPixels(colors);
            _tex0.Apply();
            _tex0Dirty = false;
        }

        _material.SetTexture("_MainTex", _tex0);
        _material.SetFloat("_Stretch", Stretch);
        _material.SetFloat("_Exposure", Exposure);

        if (SunColor.grayscale < float.Epsilon)
        {
            _material.DisableKeyword("SUN_ON");
            _material.EnableKeyword("SUN_OFF");
        }
        else
        {
            _material.DisableKeyword("SUN_OFF");
            _material.EnableKeyword("SUN_ON");
            _material.SetColor("_SunColor", SunColor);
            _material.SetFloat("_SunOffset", SunOffset);
        }

        if (MoonAlpha < float.Epsilon)
        {
            _material.DisableKeyword("MOON_ON");
            _material.EnableKeyword("MOON_OFF");
        }
        else
        {
            _material.DisableKeyword("MOON_OFF");
            _material.EnableKeyword("MOON_ON");
            var moonForward = Quaternion.Euler(MoonRotX, MoonRotY, 0) * Vector3.forward;
            var moonSize = Mathf.Lerp(8f, 0.5f, MoonSize);
            _material.SetTexture("_MoonTex", MoonTex);
            _material.SetVector("_MoonDirSize", new Vector4(moonForward.x, moonForward.y, moonForward.z, moonSize));
            _material.SetFloat("_MoonAlpha", MoonAlpha);
        }

        if (SpaceAlpha < float.Epsilon)
        {
            _material.DisableKeyword("SPACE_ON");
            _material.DisableKeyword("SPACE_OFF");
        }
        else
        {
            _material.DisableKeyword("SPACE_OFF");
            _material.EnableKeyword("SPACE_ON");
            var spaceTrans = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(SpaceRotX, SpaceRotY, SpaceRotZ), Vector3.one);
            _material.SetTexture("_SpaceTex", SpaceTex);
            _material.SetMatrix("_SpaceTrans", spaceTrans);
            _material.SetFloat("_SpaceAlpha", SpaceAlpha);
        }

        if (isBlending)
        {
            if (!_tex1 || _tex1.height != h)
            {
                _tex1 = new Texture2D(1, h, TextureFormat.RGB24, false);
                _tex1.wrapMode = TextureWrapMode.Clamp;
                _tex1.filterMode = FilterMode.Bilinear;
                _tex1.anisoLevel = 1;
                _tex1Dirty = true;
            }

            if (_tex1Dirty)
            {
                colors = new Color[h];
                for (int i = 0; i < h; i++)
                {
                    colors[i] = _blendGradient.Evaluate(i / (float)(h - 1));
                }
                _tex1.SetPixels(colors);
                _tex1.Apply();
                _tex1Dirty = false;
            }

            _material.EnableKeyword("BLEND_ON");
            _material.SetTexture("_BlendTex", _tex1);
            _material.SetFloat("_BlendFactor", _blendFactor);
        }
        else
        {
            _material.DisableKeyword("BLEND_ON");
        }

        return true;
    }

}
