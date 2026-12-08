// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace EFT.CameraControl;

[Token(Token = "0x200348A")]
public abstract class EmptyEffectAccumulator
{
    [Token(Token = "0x4010C86")]
    [FieldOffset(Offset = "0x10")]
    protected IEffectsController Controller;

    [Token(Token = "0x4010C87")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private IImageEffect Effect__BackingField;

    [Token(Token = "0x4010C88")]
    [FieldOffset(Offset = "0x20")]
    public readonly List<IHealthEffect> ActiveEffects;

    [Token(Token = "0x4010C89")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Type[] ValidTypes__BackingField;

    [Token(Token = "0x4010C8A")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float MaxEffectValue__BackingField;

    [Token(Token = "0x4010C8B")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x17003433")]
    protected IImageEffect Effect
    {
        [Token(Token = "0x6013E71")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013E71 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Effect__BackingField;
        }
        [Token(Token = "0x6013E72")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E72 token=0x6013E72 RVA=0x759C30"); }
    }

    [Token(Token = "0x17003434")]
    public Type[] ValidTypes
    {
        [Token(Token = "0x6013E73")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013E73 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ValidTypes__BackingField;
        }
        [Token(Token = "0x6013E74")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E74 token=0x6013E74 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17003435")]
    public float MaxEffectValue
    {
        [Token(Token = "0x6013E75")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013E75 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxEffectValue__BackingField;
        }
        [Token(Token = "0x6013E76")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06013E76 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxEffectValue__BackingField = value;
        }
    }

    [Token(Token = "0x17003436")]
    public bool Enabled
    {
        [Token(Token = "0x6013E77")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013E77 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6013E78")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013E78 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x6013E79")]
    [Address(RVA = "0x12B9660", Offset = "0x12B8060", VA = "0x1812B9660")]
    protected EmptyEffectAccumulator(IImageEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E79 token=0x6013E79 RVA=0x12B9660");
    }

    [Token(Token = "0x6013E7A")]
    [Address(RVA = "0x12B9780", Offset = "0x12B8180", VA = "0x1812B9780", Slot = "4")]
    public virtual void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7A token=0x6013E7A RVA=0x12B9780");
    }

    [Token(Token = "0x6013E7B")]
    [Address(RVA = "0x12B9850", Offset = "0x12B8250", VA = "0x1812B9850", Slot = "5")]
    public virtual void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7B token=0x6013E7B RVA=0x12B9850");
    }

    [Token(Token = "0x6013E7C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void StimulatorBuff(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7C token=0x6013E7C RVA=0x6C2000");
    }

    [Token(Token = "0x6013E7D")]
    [Address(RVA = "0x12B9900", Offset = "0x12B8300", VA = "0x1812B9900", Slot = "7")]
    protected virtual float CurrentAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7D token=0x6013E7D RVA=0x12B9900");
    }

    [Token(Token = "0x6013E7E")]
    [Address(RVA = "0x12B9B30", Offset = "0x12B8530", VA = "0x1812B9B30", Slot = "8")]
    public virtual void Toggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7E token=0x6013E7E RVA=0x12B9B30");
    }

    [Token(Token = "0x6013E7F")]
    [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650", Slot = "9")]
    public virtual void AccumulatorToggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E7F token=0x6013E7F RVA=0xA1E650");
    }

    [Token(Token = "0x6013E80")]
    public abstract void UpdateAmount();
}
