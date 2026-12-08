// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Token(Token = "0x2002229")]
[ExecuteAlways]
public class DynamicWaterObject : MonoBehaviour
{
    [Token(Token = "0x400C494")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TrailRenderer _renderer;

    [Token(Token = "0x400C495")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x400C496")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _width;

    [Token(Token = "0x17001F7C")]
    public bool Enabled
    {
        [Token(Token = "0x600DBE8")]
        [Address(RVA = "0xBF3470", Offset = "0xBF1E70", VA = "0x180BF3470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBE8 token=0x600DBE8 RVA=0xBF3470"); }
    }

    [Token(Token = "0x17001F7D")]
    public Renderer GetRenderer
    {
        [Token(Token = "0x600DBE9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBE9 token=0x600DBE9 RVA=0x710A10"); }
    }

    [Token(Token = "0x17001F7E")]
    public Material GetMaterial
    {
        [Token(Token = "0x600DBEA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DBEA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x600DBEB")]
    [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
    public void SetWidth(float width)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBEB token=0x600DBEB RVA=0x8AF520");
    }

    [Token(Token = "0x600DBEC")]
    [Address(RVA = "0xBF35F0", Offset = "0xBF1FF0", VA = "0x180BF35F0")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBEC token=0x600DBEC RVA=0xBF35F0");
    }

    [Token(Token = "0x600DBED")]
    [Address(RVA = "0xBF36B0", Offset = "0xBF20B0", VA = "0x180BF36B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBED token=0x600DBED RVA=0xBF36B0");
    }

    [Token(Token = "0x600DBEE")]
    [Address(RVA = "0xBF3760", Offset = "0xBF2160", VA = "0x180BF3760")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBEE token=0x600DBEE RVA=0xBF3760");
    }

    [Token(Token = "0x600DBEF")]
    [Address(RVA = "0xBF37A0", Offset = "0xBF21A0", VA = "0x180BF37A0")]
    public DynamicWaterObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBEF token=0x600DBEF RVA=0xBF37A0");
    }
}
