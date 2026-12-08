// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Serializable]
[Token(Token = "0x2000F3C")]
public class BatchSettings
{
    [Token(Token = "0x4005F01")]
    [FieldOffset(Offset = "0x10")]
    private float _alphaMultiplier;

    [Token(Token = "0x4005F02")]
    [FieldOffset(Offset = "0x14")]
    private float _sizeMultiplier;

    [Token(Token = "0x4005F03")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private int _capacity;

    [Token(Token = "0x4005F04")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4005F05")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _blindProtectionAlphaFactor;

    [Token(Token = "0x4005F06")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _blindProtectionSizeFactor;

    [Token(Token = "0x4005F07")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsNvEnabled__BackingField;

    [Token(Token = "0x17000FCC")]
    public int Capacity
    {
        [Token(Token = "0x6006704")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06006704 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x17000FCD")]
    public Material Material
    {
        [Token(Token = "0x6006705")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06006705 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x17000FCE")]
    public float AlphaMultiplier
    {
        [Token(Token = "0x6006706")]
        [Address(RVA = "0x20D4780", Offset = "0x20D3180", VA = "0x1820D4780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006706 token=0x6006706 RVA=0x20D4780"); }
    }

    [Token(Token = "0x17000FCF")]
    public float SizeMultiplier
    {
        [Token(Token = "0x6006707")]
        [Address(RVA = "0x20D47A0", Offset = "0x20D31A0", VA = "0x1820D47A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006707 token=0x6006707 RVA=0x20D47A0"); }
    }

    [Token(Token = "0x17000FD0")]
    public bool IsNvEnabled
    {
        [Token(Token = "0x6006708")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006708 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNvEnabled__BackingField;
        }
        [Token(Token = "0x6006709")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006709 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsNvEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x600670A")]
    [Address(RVA = "0x20D47C0", Offset = "0x20D31C0", VA = "0x1820D47C0")]
    public void SetBlindnessProtectionFactor(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670A token=0x600670A RVA=0x20D47C0");
    }

    [Token(Token = "0x600670B")]
    [Address(RVA = "0x20D4800", Offset = "0x20D3200", VA = "0x1820D4800")]
    public BatchSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600670B token=0x600670B RVA=0x20D4800");
    }
}
