// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000504")]
public class BotFirstAid : BotAbstractMedsToPart
{
    [Serializable]
    [Token(Token = "0x2000505")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001BA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001BA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<MedKit, bool> _003C_003E9__39_0;

        [Token(Token = "0x6002541")]
        [Address(RVA = "0x1AB9930", Offset = "0x1AB8330", VA = "0x181AB9930")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002541 token=0x6002541 RVA=0x1AB9930");
        }

        [Token(Token = "0x6002542")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002542 token=0x6002542 RVA=0x6C2000");
        }

        [Token(Token = "0x6002543")]
        [Address(RVA = "0x1AB99D0", Offset = "0x1AB83D0", VA = "0x181AB99D0")]
        internal bool _003CRefreshMeds_003Eb__39_0(MedKit kit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002543 token=0x6002543 RVA=0x1AB99D0");
        }
    }

    [Token(Token = "0x2000506")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x4001BA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotFirstAid _003C_003E4__this;

        [Token(Token = "0x4001BA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x4001BAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<IQuickUseItem> _003C_003E9__1;

        [Token(Token = "0x6002544")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002544 token=0x6002544 RVA=0x6C2000");
        }

        [Token(Token = "0x6002545")]
        [Address(RVA = "0x1AB9A50", Offset = "0x1AB8450", VA = "0x181AB9A50")]
        internal void _003CApplyToSelf_003Eb__0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002545 token=0x6002545 RVA=0x1AB9A50");
        }

        [Token(Token = "0x6002546")]
        [Address(RVA = "0x1AB9CB0", Offset = "0x1AB86B0", VA = "0x181AB9CB0")]
        internal void _003CApplyToSelf_003Eb__1(Result<IQuickUseItem> applyResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002546 token=0x6002546 RVA=0x1AB9CB0");
        }
    }

    [Token(Token = "0x4001B9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EDamageEffectType[] bleeds;

    [Token(Token = "0x4001B9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    protected float _lastEndTime;

    [Token(Token = "0x4001B9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private bool _shallUseInSafe;

    [Token(Token = "0x4001B9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x55")]
    private bool _isBleedingLight;

    [Token(Token = "0x4001BA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x56")]
    private bool _isBleedingHeavy;

    [Token(Token = "0x4001BA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x57")]
    private bool _errorPrinted;

    [Token(Token = "0x4001BA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnNoDamagedParts;

    [Token(Token = "0x4001BA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnStartApply;

    [Token(Token = "0x4001BA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnEndApply;

    [Token(Token = "0x4001BA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool Damaged__BackingField;

    [Token(Token = "0x170005E7")]
    public bool IsBleeding
    {
        [Token(Token = "0x6002528")]
        [Address(RVA = "0x1AB76D0", Offset = "0x1AB60D0", VA = "0x181AB76D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002528 token=0x6002528 RVA=0x1AB76D0"); }
    }

    [Token(Token = "0x170005E8")]
    protected virtual float min_percent
    {
        [Token(Token = "0x6002529")]
        [Address(RVA = "0x8ABDB0", Offset = "0x8AA7B0", VA = "0x1808ABDB0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002529 token=0x6002529 RVA=0x8ABDB0"); }
    }

    [Token(Token = "0x170005E9")]
    public float LastEndTime
    {
        [Token(Token = "0x600252A")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x0600252A nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastEndTime;
        }
    }

    [Token(Token = "0x170005EA")]
    public bool Have2Do
    {
        [Token(Token = "0x600252B")]
        [Address(RVA = "0x1AB76E0", Offset = "0x1AB60E0", VA = "0x181AB76E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600252B token=0x600252B RVA=0x1AB76E0"); }
    }

    [Token(Token = "0x170005EB")]
    public bool Damaged
    {
        [Token(Token = "0x600252C")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600252C nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Damaged__BackingField;
        }
        [Token(Token = "0x600252D")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600252D nativeRVA=0xE26990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Damaged__BackingField = value;
        }
    }

    [Token(Token = "0x14000040")]
    public event Action OnNoDamagedParts
    {
        [Token(Token = "0x6002522")]
        [Address(RVA = "0x1AB70B0", Offset = "0x1AB5AB0", VA = "0x181AB70B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002522 token=0x6002522 RVA=0x1AB70B0"); }
        [Token(Token = "0x6002523")]
        [Address(RVA = "0x1AB71A0", Offset = "0x1AB5BA0", VA = "0x181AB71A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002523 token=0x6002523 RVA=0x1AB71A0"); }
    }

    [Token(Token = "0x14000041")]
    public event Action<BotOwner> OnStartApply
    {
        [Token(Token = "0x6002524")]
        [Address(RVA = "0x1AB7290", Offset = "0x1AB5C90", VA = "0x181AB7290")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002524 token=0x6002524 RVA=0x1AB7290"); }
        [Token(Token = "0x6002525")]
        [Address(RVA = "0x1AB73A0", Offset = "0x1AB5DA0", VA = "0x181AB73A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002525 token=0x6002525 RVA=0x1AB73A0"); }
    }

    [Token(Token = "0x14000042")]
    public event Action<BotOwner> OnEndApply
    {
        [Token(Token = "0x6002526")]
        [Address(RVA = "0x1AB74B0", Offset = "0x1AB5EB0", VA = "0x181AB74B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002526 token=0x6002526 RVA=0x1AB74B0"); }
        [Token(Token = "0x6002527")]
        [Address(RVA = "0x1AB75C0", Offset = "0x1AB5FC0", VA = "0x181AB75C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002527 token=0x6002527 RVA=0x1AB75C0"); }
    }

    [Token(Token = "0x600252E")]
    [Address(RVA = "0x1AB7710", Offset = "0x1AB6110", VA = "0x181AB7710")]
    public BotFirstAid(BotOwner owner, Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600252E token=0x600252E RVA=0x1AB7710");
    }

    [Token(Token = "0x600252F")]
    [Address(RVA = "0x1AB7720", Offset = "0x1AB6120", VA = "0x181AB7720")]
    private bool CanUseByTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600252F token=0x600252F RVA=0x1AB7720");
    }

    [Token(Token = "0x6002530")]
    [Address(RVA = "0x1AB7780", Offset = "0x1AB6180", VA = "0x181AB7780")]
    public bool ShallStartUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002530 token=0x6002530 RVA=0x1AB7780");
    }

    [Token(Token = "0x6002531")]
    [Address(RVA = "0x1AB7860", Offset = "0x1AB6260", VA = "0x181AB7860")]
    public float GetHpPercent(EBodyPart percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002531 token=0x6002531 RVA=0x1AB7860");
    }

    [Token(Token = "0x6002532")]
    [Address(RVA = "0x1AB78D0", Offset = "0x1AB62D0", VA = "0x181AB78D0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002532 token=0x6002532 RVA=0x1AB78D0");
    }

    [Token(Token = "0x6002533")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    public void GetDamaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002533 token=0x6002533 RVA=0x117FE70");
    }

    [Token(Token = "0x6002534")]
    [Address(RVA = "0x1AB79B0", Offset = "0x1AB63B0", VA = "0x181AB79B0")]
    public bool IsPartDamaged(EBodyPart partType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002534 token=0x6002534 RVA=0x1AB79B0");
    }

    [Token(Token = "0x6002535")]
    [Address(RVA = "0x1AB7AD0", Offset = "0x1AB64D0", VA = "0x181AB7AD0")]
    public void TryApplyToCurrentPart([Optional] int? varianAnim, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002535 token=0x6002535 RVA=0x1AB7AD0");
    }

    [Token(Token = "0x6002536")]
    [Address(RVA = "0x1AB7F20", Offset = "0x1AB6920", VA = "0x181AB7F20", Slot = "7")]
    public virtual void SetRandomPartToHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002536 token=0x6002536 RVA=0x1AB7F20");
    }

    [Token(Token = "0x6002537")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    public void CheckParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002537 token=0x6002537 RVA=0x117FE70");
    }

    [Token(Token = "0x6002538")]
    [Address(RVA = "0x1AB8130", Offset = "0x1AB6B30", VA = "0x181AB8130")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002538 token=0x6002538 RVA=0x1AB8130");
    }

    [Token(Token = "0x6002539")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void FirstAidApplied()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002539 token=0x6002539 RVA=0x6C2000");
    }

    [Token(Token = "0x600253A")]
    [Address(RVA = "0x1AB81A0", Offset = "0x1AB6BA0", VA = "0x181AB81A0", Slot = "9")]
    protected virtual void RefreshMeds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253A token=0x600253A RVA=0x1AB81A0");
    }

    [Token(Token = "0x600253B")]
    [Address(RVA = "0x1AB8690", Offset = "0x1AB7090", VA = "0x181AB8690", Slot = "10")]
    protected virtual void FindDamagedPart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253B token=0x600253B RVA=0x1AB8690");
    }

    [Token(Token = "0x600253C")]
    [Address(RVA = "0x1AB9070", Offset = "0x1AB7A70", VA = "0x181AB9070")]
    private bool CanHealDamageEffectType(Meds med, EDamageEffectType damageEffectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253C token=0x600253C RVA=0x1AB9070");
    }

    [Token(Token = "0x600253D")]
    [Address(RVA = "0x1AB91B0", Offset = "0x1AB7BB0", VA = "0x181AB91B0")]
    private void ApplyToSelf([Optional] int? varianAnim, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253D token=0x600253D RVA=0x1AB91B0");
    }

    [Token(Token = "0x600253E")]
    [Address(RVA = "0x1AB9620", Offset = "0x1AB8020", VA = "0x181AB9620")]
    private void StopUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253E token=0x600253E RVA=0x1AB9620");
    }

    [Token(Token = "0x600253F")]
    [Address(RVA = "0x1AB6EA0", Offset = "0x1AB58A0", VA = "0x181AB6EA0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600253F token=0x600253F RVA=0x1AB6EA0");
    }

    [Token(Token = "0x6002540")]
    [Address(RVA = "0x1AB9850", Offset = "0x1AB8250", VA = "0x181AB9850")]
    static BotFirstAid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002540 token=0x6002540 RVA=0x1AB9850");
    }
}
