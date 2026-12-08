// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DeathFadeStructure;

[Token(Token = "0x20000A9")]
public class DeathFade : IImageEffect
{
    [Token(Token = "0x400054C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ValueId;

    [Token(Token = "0x400054D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ColorId;

    [Token(Token = "0x400054E")]
    [FieldOffset(Offset = "0x10")]
    private readonly DeathFadeProfile _profile;

    [Token(Token = "0x400054F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _deathFadeCopy;

    [Token(Token = "0x4000550")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _deathColorFadeCopy;

    [Token(Token = "0x4000551")]
    [FieldOffset(Offset = "0x28")]
    private float _deathTimer;

    [Token(Token = "0x4000552")]
    [FieldOffset(Offset = "0x2C")]
    private float _time;

    [Token(Token = "0x4000553")]
    [FieldOffset(Offset = "0x30")]
    private bool _isDead;

    [Token(Token = "0x4000554")]
    [FieldOffset(Offset = "0x34")]
    private float _closeEyesTimer;

    [Token(Token = "0x4000555")]
    [FieldOffset(Offset = "0x38")]
    private float _fadeTimer;

    [Token(Token = "0x4000556")]
    [FieldOffset(Offset = "0x40")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x4000557")]
    [FieldOffset(Offset = "0x48")]
    private float _closeEyesValue;

    [Token(Token = "0x4000558")]
    [FieldOffset(Offset = "0x4C")]
    private float _fadeValue;

    [Token(Token = "0x4000559")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700020B")]
    public bool IsEnabled
    {
        [Token(Token = "0x60004A9")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004A9 nativeRVA=0x7187F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60004AA")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004AA nativeRVA=0x718800.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60004AB")]
    [Address(RVA = "0x4A9F1C0", Offset = "0x4A9DBC0", VA = "0x184A9F1C0")]
    public DeathFade(DeathFadeProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AB token=0x60004AB RVA=0x4A9F1C0");
    }

    [Token(Token = "0x60004AC")]
    [Address(RVA = "0x4A9F360", Offset = "0x4A9DD60", VA = "0x184A9F360", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AC token=0x60004AC RVA=0x4A9F360");
    }

    [Token(Token = "0x60004AD")]
    [Address(RVA = "0x4A9F3D0", Offset = "0x4A9DDD0", VA = "0x184A9F3D0")]
    public void EnableEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AD token=0x60004AD RVA=0x4A9F3D0");
    }

    [Token(Token = "0x60004AE")]
    [Address(RVA = "0x4A9F450", Offset = "0x4A9DE50", VA = "0x184A9F450")]
    public void DisableEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AE token=0x60004AE RVA=0x4A9F450");
    }

    [Token(Token = "0x60004AF")]
    [Address(RVA = "0x4A9F4E0", Offset = "0x4A9DEE0", VA = "0x184A9F4E0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004AF token=0x60004AF RVA=0x4A9F4E0");
    }

    [Token(Token = "0x60004B0")]
    [Address(RVA = "0x4A9F510", Offset = "0x4A9DF10", VA = "0x184A9F510")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B0 token=0x60004B0 RVA=0x4A9F510");
    }

    [Token(Token = "0x60004B1")]
    [Address(RVA = "0x4A9F820", Offset = "0x4A9E220", VA = "0x184A9F820")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B1 token=0x60004B1 RVA=0x4A9F820");
    }

    [Token(Token = "0x60004B2")]
    [Address(RVA = "0x4A9FB80", Offset = "0x4A9E580", VA = "0x184A9FB80")]
    static DeathFade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B2 token=0x60004B2 RVA=0x4A9FB80");
    }
}
