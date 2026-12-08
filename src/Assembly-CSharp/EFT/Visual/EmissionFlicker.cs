// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022F2")]
public class EmissionFlicker : Flicker
{
    [Token(Token = "0x400C863")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _emissionVisibility;

    [Token(Token = "0x400C864")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private MeshRenderer _meshRenderer;

    [Token(Token = "0x400C865")]
    [FieldOffset(Offset = "0x50")]
    private float _intensity;

    [Token(Token = "0x400C866")]
    [FieldOffset(Offset = "0x58")]
    private MaterialPropertyBlock _mpb;

    [Token(Token = "0x17001FE0")]
    private float EmissionVisibility
    {
        [Token(Token = "0x600DF7A")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x0600DF7A nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x600DF7B")]
        [Address(RVA = "0xC61270", Offset = "0xC5FC70", VA = "0x180C61270")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF7B token=0x600DF7B RVA=0xC61270"); }
    }

    [Token(Token = "0x600DF7C")]
    [Address(RVA = "0xC61430", Offset = "0xC5FE30", VA = "0x180C61430", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF7C token=0x600DF7C RVA=0xC61430");
    }

    [Token(Token = "0x600DF7D")]
    [Address(RVA = "0xC61450", Offset = "0xC5FE50", VA = "0x180C61450")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF7D token=0x600DF7D RVA=0xC61450");
    }

    [Token(Token = "0x600DF7E")]
    [Address(RVA = "0xC61530", Offset = "0xC5FF30", VA = "0x180C61530", Slot = "7")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF7E token=0x600DF7E RVA=0xC61530");
    }

    [Token(Token = "0x600DF7F")]
    [Address(RVA = "0xC61590", Offset = "0xC5FF90", VA = "0x180C61590", Slot = "8")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF7F token=0x600DF7F RVA=0xC61590");
    }

    [Token(Token = "0x600DF80")]
    [Address(RVA = "0xC616B0", Offset = "0xC600B0", VA = "0x180C616B0")]
    public EmissionFlicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF80 token=0x600DF80 RVA=0xC616B0");
    }

    [Token(Token = "0x600DF81")]
    [Address(RVA = "0xC61710", Offset = "0xC60110", VA = "0x180C61710")]
    static EmissionFlicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF81 token=0x600DF81 RVA=0xC61710");
    }
}
