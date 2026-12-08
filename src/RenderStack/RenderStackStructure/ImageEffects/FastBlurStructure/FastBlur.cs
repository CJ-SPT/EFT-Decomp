// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBlurStructure;

[Token(Token = "0x200008F")]
public class FastBlur : IImageEffect
{
    [Token(Token = "0x4000443")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BlurTexId;

    [Token(Token = "0x4000444")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int UpsampleTexId;

    [Token(Token = "0x4000445")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DownsampleTexId;

    [Token(Token = "0x4000446")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ValueId;

    [Token(Token = "0x4000447")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastBlurProfile _profile;

    [Token(Token = "0x4000448")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000449")]
    [FieldOffset(Offset = "0x20")]
    private float _value;

    [Token(Token = "0x400044A")]
    [FieldOffset(Offset = "0x24")]
    private float _currentTime;

    [Token(Token = "0x400044B")]
    [FieldOffset(Offset = "0x28")]
    private float _timer;

    [Token(Token = "0x400044C")]
    [FieldOffset(Offset = "0x30")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x400044D")]
    [FieldOffset(Offset = "0x38")]
    private bool _isDead;

    [Token(Token = "0x400044E")]
    [FieldOffset(Offset = "0x3C")]
    private float _power;

    [Token(Token = "0x400044F")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000197")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003B0")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003B0 nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60003B1")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003B1 nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60003B2")]
    [Address(RVA = "0x4A22610", Offset = "0x4A21010", VA = "0x184A22610")]
    public FastBlur(FastBlurProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B2 token=0x60003B2 RVA=0x4A22610");
    }

    [Token(Token = "0x60003B3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B3 token=0x60003B3 RVA=0x6C2000");
    }

    [Token(Token = "0x60003B4")]
    [Address(RVA = "0x4A22770", Offset = "0x4A21170", VA = "0x184A22770")]
    public void Hit(float power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B4 token=0x60003B4 RVA=0x4A22770");
    }

    [Token(Token = "0x60003B5")]
    [Address(RVA = "0x4A22800", Offset = "0x4A21200", VA = "0x184A22800")]
    public void Die()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B5 token=0x60003B5 RVA=0x4A22800");
    }

    [Token(Token = "0x60003B6")]
    [Address(RVA = "0x4A22890", Offset = "0x4A21290", VA = "0x184A22890")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B6 token=0x60003B6 RVA=0x4A22890");
    }

    [Token(Token = "0x60003B7")]
    [Address(RVA = "0x4A22910", Offset = "0x4A21310", VA = "0x184A22910", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B7 token=0x60003B7 RVA=0x4A22910");
    }

    [Token(Token = "0x60003B8")]
    [Address(RVA = "0x4A22A60", Offset = "0x4A21460", VA = "0x184A22A60")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B8 token=0x60003B8 RVA=0x4A22A60");
    }

    [Token(Token = "0x60003B9")]
    [Address(RVA = "0x4A23370", Offset = "0x4A21D70", VA = "0x184A23370")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B9 token=0x60003B9 RVA=0x4A23370");
    }

    [Token(Token = "0x60003BA")]
    [Address(RVA = "0x4A234A0", Offset = "0x4A21EA0", VA = "0x184A234A0")]
    static FastBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BA token=0x60003BA RVA=0x4A234A0");
    }
}
