using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class Cloud : MonoBehaviour
{

    public GameObject SkyDome = null;
    public Shader CloudShader = null;
    public Texture2D CloudTexture = null;
    [Range(1, 4)]
    public int CloudTextureTiling = 1;

    [Range(1f, 10f)]
    public float AlphaSaturation = 1.5f;
    [Range(-1f, 1f)]
    public float RotateSpeed = 0.5f;
    public Color SkyColor = new Color(1f, 1f, 1f);

    public bool EnableLightColor = false;
    public Color LightColor = new Color(0.8f, 1f, 1f);
    [Range(0.001f, 0.01f)]
    public float LightStep = 0.002f;
    [Range(0, 1f)]
    public float LightStrength = 0.4f;
    public Transform LightTransform = null;

    [Range(0, 31)]
    public int DrawLayer = 0;

    private Mesh _mesh = null;
    private Material _material;

    /*void Start() {
        if (!initMesh()) {
            Debug.LogError("init cloud mesh error");
            enabled = false;
            return;
        }

        if (!initMaterial()) {
            Debug.LogError("init cloud material error");
            enabled = false;
            return;
        }

        updateMaterial();
    }*/

    void OnValidate()
    {
        if (!enabled) return;

        if (_material && (_material.shader != CloudShader || _material.mainTexture != CloudTexture))
        {
            DestroyImmediate(_material);
            _material = null;
        }

        if (!initMesh()) return;
        if (!initMaterial()) return;

        updateMaterial();
    }

    void OnEnable()
    {
        if (!initMesh()) return;
        if (!initMaterial()) return;

        updateMaterial();
    }

    void OnDisable()
    {
        if (_material)
        {
            DestroyImmediate(_material);
            _material = null;
        }
    }

    void Update()
    {
        if (_mesh && _material)
        {
            updateMaterial();
            Graphics.DrawMesh(_mesh, Vector3.zero, Quaternion.identity, _material, 0, null, 0, null, ShadowCastingMode.Off, false, null);
        }
    }

    bool initMesh()
    {
        if (!_mesh)
        {
            if (SkyDome == null) return false;

            MeshFilter mf = SkyDome.GetComponent<MeshFilter>();
            if (mf == null) return false;
            if (mf.sharedMesh == null) return false;

            _mesh = mf.sharedMesh;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2e9f);
        }

        return true;
    }

    bool initMaterial()
    {
        if (!_material)
        {
            if (CloudShader == null) return false;
            if (CloudTexture == null) return false;

            _material = new Material(CloudShader);
            _material.mainTexture = CloudTexture;
            _material.hideFlags = HideFlags.DontSave;
        }

        return true;
    }

    bool updateMaterial()
    {
        if (!_material) return false;

        _material.SetInt("_TexTiling", CloudTextureTiling);
        _material.SetFloat("_AlphaSaturation", AlphaSaturation);
        _material.SetFloat("_RotateSpeed", RotateSpeed);
        _material.SetColor("_SkyColor", SkyColor);

        if (EnableLightColor)
        {
            _material.EnableKeyword("LIGHT_COLOR");
            _material.SetColor("_LightColor", LightColor);
            _material.SetFloat("_LightStep", LightStep);
            _material.SetFloat("_LightStrength", LightStrength);
            if (LightTransform)
            {
                _material.SetVector("_LightDir", LightTransform.forward * -1f);
            }
        }
        else
        {
            _material.DisableKeyword("LIGHT_COLOR");
        }

        return true;
    }

}
