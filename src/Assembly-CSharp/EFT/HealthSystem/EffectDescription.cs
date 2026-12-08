// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C8D")]
public sealed class EffectDescription
{
    [Token(Token = "0x2002C8E")]
    public enum EBuffType
    {
        [Token(Token = "0x400F271")]
        Regular,

        [Token(Token = "0x400F272")]
        Stackable,

        [Token(Token = "0x400F273")]
        Stimulant,
    }

    [Token(Token = "0x2002C8F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400F274")]
        [FieldOffset(Offset = "0x10")]
        public IHealthEffect effect;

        [Token(Token = "0x6011575")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011575 token=0x6011575 RVA=0x6C2000");
        }

        [Token(Token = "0x6011576")]
        [Address(RVA = "0x1036830", Offset = "0x1035230", VA = "0x181036830")]
        internal float _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011576 token=0x6011576 RVA=0x1036830");
        }

        [Token(Token = "0x6011577")]
        [Address(RVA = "0x1036880", Offset = "0x1035280", VA = "0x181036880")]
        internal EEffectState _003C_002Ector_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011577 token=0x6011577 RVA=0x1036880");
        }
    }

    [Token(Token = "0x2002C90")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400F275")]
        [FieldOffset(Offset = "0x10")]
        public IStimulator stimulator;

        [Token(Token = "0x6011578")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011578 token=0x6011578 RVA=0x6C2000");
        }

        [Token(Token = "0x6011579")]
        [Address(RVA = "0x10368D0", Offset = "0x10352D0", VA = "0x1810368D0")]
        internal float _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011579 token=0x6011579 RVA=0x10368D0");
        }

        [Token(Token = "0x601157A")]
        [Address(RVA = "0x1036920", Offset = "0x1035320", VA = "0x181036920")]
        internal EEffectState _003C_002Ector_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601157A token=0x601157A RVA=0x1036920");
        }
    }

    [Token(Token = "0x2002C91")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400F276")]
        [FieldOffset(Offset = "0x10")]
        public BuffDescription description;

        [Token(Token = "0x601157B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601157B token=0x601157B RVA=0x6C2000");
        }

        [Token(Token = "0x601157C")]
        [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
        internal bool _003CAdd_003Eb__0(SimpleBuffDescription x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601157C token=0x601157C RVA=0xA96F00");
        }
    }

    [Token(Token = "0x2002C92")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400F277")]
        [FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x601157D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601157D token=0x601157D RVA=0x6C2000");
        }

        [Token(Token = "0x601157E")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CRemove_003Eb__0(SimpleBuffDescription x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601157E token=0x601157E RVA=0x966AF0");
        }
    }

    [Token(Token = "0x400F266")]
    [FieldOffset(Offset = "0x10")]
    public Type Type;

    [Token(Token = "0x400F267")]
    [FieldOffset(Offset = "0x18")]
    public List<SimpleBuffDescription> Buffs;

    [Token(Token = "0x400F268")]
    [FieldOffset(Offset = "0x20")]
    public float OverallDuration;

    [Token(Token = "0x400F269")]
    [FieldOffset(Offset = "0x28")]
    public Func<float> WholeTime;

    [Token(Token = "0x400F26A")]
    [FieldOffset(Offset = "0x30")]
    public Func<EEffectState> EffectState;

    [Token(Token = "0x400F26B")]
    [FieldOffset(Offset = "0x38")]
    public EBuffType BuffType;

    [Token(Token = "0x400F26C")]
    [FieldOffset(Offset = "0x3C")]
    public bool ExactTime;

    [Token(Token = "0x400F26D")]
    [FieldOffset(Offset = "0x40")]
    public Type[] HiddenByOtherEffectsAllOverBodyPart;

    [Token(Token = "0x400F26E")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly bool Critical__BackingField;

    [Token(Token = "0x400F26F")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnBuffsUpdated;

    [Token(Token = "0x17002A91")]
    public bool Critical
    {
        [Token(Token = "0x601156B")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601156B nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Critical__BackingField;
        }
    }

    [Token(Token = "0x17002A92")]
    public float TimeLeft
    {
        [Token(Token = "0x601156E")]
        [Address(RVA = "0x1035AB0", Offset = "0x10344B0", VA = "0x181035AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601156E token=0x601156E RVA=0x1035AB0"); }
    }

    [Token(Token = "0x14000387")]
    public event Action OnBuffsUpdated
    {
        [Token(Token = "0x601156C")]
        [Address(RVA = "0x10358D0", Offset = "0x10342D0", VA = "0x1810358D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601156C token=0x601156C RVA=0x10358D0"); }
        [Token(Token = "0x601156D")]
        [Address(RVA = "0x10359C0", Offset = "0x10343C0", VA = "0x1810359C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601156D token=0x601156D RVA=0x10359C0"); }
    }

    [Token(Token = "0x601156F")]
    [Address(RVA = "0x1035AF0", Offset = "0x10344F0", VA = "0x181035AF0")]
    public EffectDescription(IHealthEffect effect, bool exactTime, List<SimpleBuffDescription> buffs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601156F token=0x601156F RVA=0x1035AF0");
    }

    [Token(Token = "0x6011570")]
    [Address(RVA = "0x1036010", Offset = "0x1034A10", VA = "0x181036010")]
    public EffectDescription(IStimulator stimulator, Type buffType, List<SimpleBuffDescription> buffs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011570 token=0x6011570 RVA=0x1036010");
    }

    [Token(Token = "0x6011571")]
    [Address(RVA = "0x1036440", Offset = "0x1034E40", VA = "0x181036440")]
    public void Add(BuffDescription description)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011571 token=0x6011571 RVA=0x1036440");
    }

    [Token(Token = "0x6011572")]
    [Address(RVA = "0x10365D0", Offset = "0x1034FD0", VA = "0x1810365D0")]
    public void Replace(List<SimpleBuffDescription> newBuffs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011572 token=0x6011572 RVA=0x10365D0");
    }

    [Token(Token = "0x6011573")]
    [Address(RVA = "0x10366A0", Offset = "0x10350A0", VA = "0x1810366A0")]
    public void Remove(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011573 token=0x6011573 RVA=0x10366A0");
    }

    [Token(Token = "0x6011574")]
    [Address(RVA = "0x1036810", Offset = "0x1035210", VA = "0x181036810")]
    public void InvokeInternalBuffChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011574 token=0x6011574 RVA=0x1036810");
    }
}
