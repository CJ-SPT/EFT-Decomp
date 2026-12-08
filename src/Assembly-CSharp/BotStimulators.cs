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

[Token(Token = "0x200050A")]
public class BotStimulators : BotAbstractMeds
{
    [Token(Token = "0x200050B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4001BC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotStimulators _003C_003E4__this;

        [Token(Token = "0x4001BC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action<bool> callback;

        [Token(Token = "0x4001BC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<IQuickUseItem> _003C_003E9__1;

        [Token(Token = "0x600256E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256E token=0x600256E RVA=0x6C2000");
        }

        [Token(Token = "0x600256F")]
        [Address(RVA = "0x1ABBFF0", Offset = "0x1ABA9F0", VA = "0x181ABBFF0")]
        internal void _003CTryApply_003Eb__0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256F token=0x600256F RVA=0x1ABBFF0");
        }

        [Token(Token = "0x6002570")]
        [Address(RVA = "0x1ABC120", Offset = "0x1ABAB20", VA = "0x181ABC120")]
        internal void _003CTryApply_003Eb__1(Result<IQuickUseItem> applyResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002570 token=0x6002570 RVA=0x1ABC120");
        }
    }

    [Token(Token = "0x4001BBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Stimulator _stimulator;

    [Token(Token = "0x4001BBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _shallUseInSafe;

    [Token(Token = "0x4001BBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    [CompilerGenerated]
    private bool HaveSmt__BackingField;

    [Token(Token = "0x4001BBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float LastUseTime__BackingField;

    [Token(Token = "0x4001BC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float LastEndUseTime__BackingField;

    [Token(Token = "0x170005EF")]
    public bool HaveSmt
    {
        [Token(Token = "0x6002561")]
        [Address(RVA = "0x1AAF3F0", Offset = "0x1AADDF0", VA = "0x181AAF3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002561 nativeRVA=0x1AAF3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveSmt__BackingField;
        }
        [Token(Token = "0x6002562")]
        [Address(RVA = "0x1AAF400", Offset = "0x1AADE00", VA = "0x181AAF400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002562 nativeRVA=0x1AAF400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveSmt__BackingField = value;
        }
    }

    [Token(Token = "0x170005F0")]
    public float LastUseTime
    {
        [Token(Token = "0x6002563")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002563 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastUseTime__BackingField;
        }
        [Token(Token = "0x6002564")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002564 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastUseTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005F1")]
    public float LastEndUseTime
    {
        [Token(Token = "0x6002565")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002565 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastEndUseTime__BackingField;
        }
        [Token(Token = "0x6002566")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002566 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastEndUseTime__BackingField = value;
        }
    }

    [Token(Token = "0x6002567")]
    [Address(RVA = "0x1ABB880", Offset = "0x1ABA280", VA = "0x181ABB880")]
    public BotStimulators(BotOwner owner, Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002567 token=0x6002567 RVA=0x1ABB880");
    }

    [Token(Token = "0x6002568")]
    [Address(RVA = "0x1ABB890", Offset = "0x1ABA290", VA = "0x181ABB890")]
    public void StartApplyToTarget([Optional] Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002568 token=0x6002568 RVA=0x1ABB890");
    }

    [Token(Token = "0x6002569")]
    [Address(RVA = "0x1ABB8B0", Offset = "0x1ABA2B0", VA = "0x181ABB8B0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002569 token=0x6002569 RVA=0x1ABB8B0");
    }

    [Token(Token = "0x600256A")]
    [Address(RVA = "0x1ABB910", Offset = "0x1ABA310", VA = "0x181ABB910")]
    public bool CanUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256A token=0x600256A RVA=0x1ABB910");
    }

    [Token(Token = "0x600256B")]
    [Address(RVA = "0x1ABB9A0", Offset = "0x1ABA3A0", VA = "0x181ABB9A0")]
    public void TryApply(
        [Optional] [DefaultParameterValue(false)] bool noCheckDelay,
        [Optional] int? animVarian,
        [Optional] Action<bool> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256B token=0x600256B RVA=0x1ABB9A0");
    }

    [Token(Token = "0x600256C")]
    [Address(RVA = "0x1ABBC80", Offset = "0x1ABA680", VA = "0x181ABBC80")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256C token=0x600256C RVA=0x1ABBC80");
    }

    [Token(Token = "0x600256D")]
    [Address(RVA = "0x1ABBCE0", Offset = "0x1ABA6E0", VA = "0x181ABBCE0")]
    private void FindMeds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600256D token=0x600256D RVA=0x1ABBCE0");
    }
}
