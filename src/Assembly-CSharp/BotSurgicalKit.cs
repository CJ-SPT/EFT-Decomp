// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200050C")]
public class BotSurgicalKit : BotAbstractMedsToPart
{
    [Token(Token = "0x200050D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4001BC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotSurgicalKit _003C_003E4__this;

        [Token(Token = "0x4001BC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callbackEndUse;

        [Token(Token = "0x4001BC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<IQuickUseItem> _003C_003E9__1;

        [Token(Token = "0x600257D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257D token=0x600257D RVA=0x6C2000");
        }

        [Token(Token = "0x600257E")]
        [Address(RVA = "0x1ABD160", Offset = "0x1ABBB60", VA = "0x181ABD160")]
        internal void _003CApplyToCurrentPart_003Eb__0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257E token=0x600257E RVA=0x1ABD160");
        }

        [Token(Token = "0x600257F")]
        [Address(RVA = "0x1ABD290", Offset = "0x1ABBC90", VA = "0x181ABD290")]
        internal void _003CApplyToCurrentPart_003Eb__1(Result<IQuickUseItem> applyResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257F token=0x600257F RVA=0x1ABD290");
        }
    }

    [Token(Token = "0x4001BC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _shallUseInSafe;

    [Token(Token = "0x4001BC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    [CompilerGenerated]
    private bool Damaged__BackingField;

    [Token(Token = "0x170005F2")]
    public bool Damaged
    {
        [Token(Token = "0x6002571")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002571 nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Damaged__BackingField;
        }
        [Token(Token = "0x6002572")]
        [Address(RVA = "0xA60BF0", Offset = "0xA5F5F0", VA = "0x180A60BF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002572 nativeRVA=0xA60BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Damaged__BackingField = value;
        }
    }

    [Token(Token = "0x170005F3")]
    public bool HaveWork
    {
        [Token(Token = "0x6002573")]
        [Address(RVA = "0x1ABC2F0", Offset = "0x1ABACF0", VA = "0x181ABC2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002573 token=0x6002573 RVA=0x1ABC2F0"); }
    }

    [Token(Token = "0x6002574")]
    [Address(RVA = "0x1AB7710", Offset = "0x1AB6110", VA = "0x181AB7710")]
    public BotSurgicalKit(BotOwner owner, Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002574 token=0x6002574 RVA=0x1AB7710");
    }

    [Token(Token = "0x6002575")]
    [Address(RVA = "0x1ABC310", Offset = "0x1ABAD10", VA = "0x181ABC310")]
    public bool ShallStartUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002575 token=0x6002575 RVA=0x1ABC310");
    }

    [Token(Token = "0x6002576")]
    [Address(RVA = "0x1ABC3D0", Offset = "0x1ABADD0", VA = "0x181ABC3D0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002576 token=0x6002576 RVA=0x1ABC3D0");
    }

    [Token(Token = "0x6002577")]
    [Address(RVA = "0x1ABC4B0", Offset = "0x1ABAEB0", VA = "0x181ABC4B0")]
    public void SetRandomPartToHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002577 token=0x6002577 RVA=0x1ABC4B0");
    }

    [Token(Token = "0x6002578")]
    [Address(RVA = "0x1ABC6C0", Offset = "0x1ABB0C0", VA = "0x181ABC6C0")]
    public void ApplyToCurrentPart([Optional] [CanBeNull] Action callbackEndUse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002578 token=0x6002578 RVA=0x1ABC6C0");
    }

    [Token(Token = "0x6002579")]
    [Address(RVA = "0x1ABCA20", Offset = "0x1ABB420", VA = "0x181ABCA20")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002579 token=0x6002579 RVA=0x1ABCA20");
    }

    [Token(Token = "0x600257A")]
    [Address(RVA = "0x1ABCA90", Offset = "0x1ABB490", VA = "0x181ABCA90", Slot = "6")]
    public virtual void GetDamage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257A token=0x600257A RVA=0x1ABCA90");
    }

    [Token(Token = "0x600257B")]
    [Address(RVA = "0x1ABCAA0", Offset = "0x1ABB4A0", VA = "0x181ABCAA0", Slot = "7")]
    protected virtual void RefreshMeds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257B token=0x600257B RVA=0x1ABCAA0");
    }

    [Token(Token = "0x600257C")]
    [Address(RVA = "0x1ABCF00", Offset = "0x1ABB900", VA = "0x181ABCF00")]
    public void FindDamagedPart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600257C token=0x600257C RVA=0x1ABCF00");
    }
}
