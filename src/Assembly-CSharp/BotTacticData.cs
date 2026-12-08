// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200059C")]
public class BotTacticData : BotData
{
    [Token(Token = "0x4001EAE")]
    [FieldOffset(Offset = "0x18")]
    public float AggressionCoef;

    [Token(Token = "0x4001EAF")]
    [FieldOffset(Offset = "0x1C")]
    private bool _shallReturnToAttack;

    [Token(Token = "0x4001EB0")]
    [FieldOffset(Offset = "0x20")]
    private float _returnToAttackTime;

    [Token(Token = "0x4001EB1")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BotSubTactic SubTactic__BackingField;

    [Token(Token = "0x17000682")]
    public BotsGroup.BotCurrentTactic Tactic
    {
        [Token(Token = "0x60029C3")]
        [Address(RVA = "0x1B23600", Offset = "0x1B22000", VA = "0x181B23600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C3 token=0x60029C3 RVA=0x1B23600"); }
    }

    [Token(Token = "0x17000683")]
    public BotSubTactic SubTactic
    {
        [Token(Token = "0x60029C4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060029C4 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SubTactic__BackingField;
        }
        [Token(Token = "0x60029C5")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C5 token=0x60029C5 RVA=0x7246B0"); }
    }

    [Token(Token = "0x60029C6")]
    [Address(RVA = "0xF023D0", Offset = "0xF00DD0", VA = "0x180F023D0")]
    public BotTacticData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C6 token=0x60029C6 RVA=0xF023D0");
    }

    [Token(Token = "0x60029C7")]
    [Address(RVA = "0x1B23620", Offset = "0x1B22020", VA = "0x181B23620")]
    public bool IsCurTactic(BotsGroup.BotCurrentTactic tactic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C7 token=0x60029C7 RVA=0x1B23620");
    }

    [Token(Token = "0x60029C8")]
    [Address(RVA = "0x1B23640", Offset = "0x1B22040", VA = "0x181B23640")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C8 token=0x60029C8 RVA=0x1B23640");
    }

    [Token(Token = "0x60029C9")]
    [Address(RVA = "0x1B23B20", Offset = "0x1B22520", VA = "0x181B23B20")]
    public void AggressionChange(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029C9 token=0x60029C9 RVA=0x1B23B20");
    }

    [Token(Token = "0x60029CA")]
    [Address(RVA = "0x1B23BC0", Offset = "0x1B225C0", VA = "0x181B23BC0")]
    public void SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029CA token=0x60029CA RVA=0x1B23BC0");
    }

    [Token(Token = "0x60029CB")]
    [Address(RVA = "0x1B23C30", Offset = "0x1B22630", VA = "0x181B23C30")]
    public void UpdateChangeTactics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029CB token=0x60029CB RVA=0x1B23C30");
    }

    [Token(Token = "0x60029CC")]
    [Address(RVA = "0x1B23CD0", Offset = "0x1B226D0", VA = "0x181B23CD0")]
    private void SetPrevTactic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029CC token=0x60029CC RVA=0x1B23CD0");
    }

    [Token(Token = "0x60029CD")]
    [Address(RVA = "0x1B23D10", Offset = "0x1B22710", VA = "0x181B23D10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029CD token=0x60029CD RVA=0x1B23D10");
    }
}
