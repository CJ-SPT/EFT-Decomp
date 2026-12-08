// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x200010B")]
public class WaterFoamObject : MonoBehaviour
{
    [Token(Token = "0x400084D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TrailRenderer _renderer;

    [Token(Token = "0x400084E")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x400084F")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _width;

    [Token(Token = "0x1700030F")]
    public bool Enabled
    {
        [Token(Token = "0x600073C")]
        [Address(RVA = "0x4AC9410", Offset = "0x4AC7E10", VA = "0x184AC9410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073C token=0x600073C RVA=0x4AC9410"); }
    }

    [Token(Token = "0x17000310")]
    public Renderer GetRenderer
    {
        [Token(Token = "0x600073D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073D token=0x600073D RVA=0x710A10"); }
    }

    [Token(Token = "0x17000311")]
    public Material GetMaterial
    {
        [Token(Token = "0x600073E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600073E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x600073F")]
    [Address(RVA = "0x4AC9590", Offset = "0x4AC7F90", VA = "0x184AC9590")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073F token=0x600073F RVA=0x4AC9590");
    }

    [Token(Token = "0x6000740")]
    [Address(RVA = "0x4AC9750", Offset = "0x4AC8150", VA = "0x184AC9750")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000740 token=0x6000740 RVA=0x4AC9750");
    }

    [Token(Token = "0x6000741")]
    [Address(RVA = "0x4AC98D0", Offset = "0x4AC82D0", VA = "0x184AC98D0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000741 token=0x6000741 RVA=0x4AC98D0");
    }

    [Token(Token = "0x6000742")]
    [Address(RVA = "0xBF37A0", Offset = "0xBF21A0", VA = "0x180BF37A0")]
    public WaterFoamObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000742 token=0x6000742 RVA=0xBF37A0");
    }
}
