// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200059B")]
public class BotSubTactic : BotData
{
    [Token(Token = "0x4001EAB")]
    [FieldOffset(Offset = "0x18")]
    protected BotsGroup.BotCurrentTactic _lastTactic;

    [Token(Token = "0x4001EAC")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<BotsGroup.BotCurrentTactic> m_OnTacticChange;

    [Token(Token = "0x4001EAD")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BotsGroup.BotCurrentTactic Tactic__BackingField;

    [Token(Token = "0x17000681")]
    public BotsGroup.BotCurrentTactic Tactic
    {
        [Token(Token = "0x60029B8")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060029B8 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tactic__BackingField;
        }
        [Token(Token = "0x60029B9")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060029B9 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Tactic__BackingField = value;
        }
    }

    [Token(Token = "0x1400004D")]
    public event Action<BotsGroup.BotCurrentTactic> OnTacticChange
    {
        [Token(Token = "0x60029B6")]
        [Address(RVA = "0x1B231A0", Offset = "0x1B21BA0", VA = "0x181B231A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029B6 token=0x60029B6 RVA=0x1B231A0"); }
        [Token(Token = "0x60029B7")]
        [Address(RVA = "0x1B232B0", Offset = "0x1B21CB0", VA = "0x181B232B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029B7 token=0x60029B7 RVA=0x1B232B0"); }
    }

    [Token(Token = "0x60029BA")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotSubTactic(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BA token=0x60029BA RVA=0x700780");
    }

    [Token(Token = "0x60029BB")]
    [Address(RVA = "0x1B233C0", Offset = "0x1B21DC0", VA = "0x181B233C0", Slot = "4")]
    public virtual float SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BB token=0x60029BB RVA=0x1B233C0");
    }

    [Token(Token = "0x60029BC")]
    [Address(RVA = "0x1B235C0", Offset = "0x1B21FC0", VA = "0x181B235C0")]
    public void SetLastTactic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BC token=0x60029BC RVA=0x1B235C0");
    }

    [Token(Token = "0x60029BD")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "5")]
    public virtual CoverSearchType SearchTypeGoToCover(CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BD token=0x60029BD RVA=0x90B070");
    }

    [Token(Token = "0x60029BE")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "6")]
    public virtual CoverSearchType SearchTypeAttackMoving(CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BE token=0x60029BE RVA=0x90B070");
    }

    [Token(Token = "0x60029BF")]
    [Address(RVA = "0x1B235F0", Offset = "0x1B21FF0", VA = "0x181B235F0", Slot = "7")]
    public virtual CoverSearchType SearchTypeAttack(CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029BF token=0x60029BF RVA=0x1B235F0");
    }

    [Token(Token = "0x60029C0")]
    [Address(RVA = "0x1B235F0", Offset = "0x1B21FF0", VA = "0x181B235F0", Slot = "8")]
    public virtual CoverSearchType SearchRunToCover(CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C0 token=0x60029C0 RVA=0x1B235F0");
    }

    [Token(Token = "0x60029C1")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "9")]
    public virtual CoverSearchType SearchTypeForCover(CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C1 token=0x60029C1 RVA=0x90B070");
    }

    [Token(Token = "0x60029C2")]
    [Address(RVA = "0x1227C40", Offset = "0x1226640", VA = "0x181227C40")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C2 token=0x60029C2 RVA=0x1227C40");
    }
}
