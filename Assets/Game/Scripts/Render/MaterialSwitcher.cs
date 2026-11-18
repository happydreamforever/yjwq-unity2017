//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using LuaInterface;
using System;
using UnityEngine;

public class MaterialSwitcher : MonoBehaviour
{
    [SerializeField]
    private new Renderer renderer;

    [SerializeField]
    private MaterialRecord[] materials;

#if UNITY_EDITOR
    [NoToLua]
    public void ChangeRenderer(Renderer renderer)
    {
        this.renderer = renderer;
    }

    [NoToLua]
    public void ChangeMaterial(int index, Material material)
    {
        if (null == this.materials || this.materials.Length < 2)
        {
            this.materials = new MaterialRecord[2];
        }

        if (this.materials != null
          && index >= 0
          && index <= this.materials.Length)
        {
            MaterialRecord record = new MaterialRecord();
            record.materials = new Material[] { material };
            this.materials[index] = record;
        }
    }
#endif

    /// <summary>
    /// Switch the material by index.
    /// </summary>
    public void Switch(int index)
    {
        if (this.materials == null || 
            index < 0 || 
            index >= this.materials.Length)
        {
            return;
        }

        this.materials[index].Active(this.renderer);
    }

    /// <summary>
    /// Switch the material by name.
    /// </summary>
    public void Switch(string name)
    {
        if (this.materials == null)
        {
            return;
        }

        for (int i = 0; i < this.materials.Length; ++i)
        {
            if (this.materials[i].Name == name)
            {
                this.materials[i].Active(this.renderer);
                return;
            }
        }
    }

    [Serializable]
    private struct MaterialRecord
    {
        [SerializeField]
        public string name;

        [SerializeField]
        public Material[] materials;

        public string Name
        {
            get { return this.name; }
        }

        public void Active(Renderer renderer)
        {
            var nirvanaRenderer = renderer.GetComponent<Nirvana.NirvanaRenderer>();
            if (nirvanaRenderer != null)
            {
                nirvanaRenderer.Materials = this.materials;
            }
            else
            {
                renderer.sharedMaterials = this.materials;
            }
        }
    }
}
