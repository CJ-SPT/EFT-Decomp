// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000507")]
public class BotHealAnotherTarget : BotData
{
    [Token(Token = "0x4001BAB")]
    private const float MAX_SDIST_TO_START_HEAL = 4f;

    [Token(Token = "0x4001BAC")]
    [FieldOffset(Offset = "0x18")]
    public IPlayer Target;

    [Token(Token = "0x4001BAD")]
    [FieldOffset(Offset = "0x20")]
    private float _nextPosible;

    [Token(Token = "0x4001BAE")]
    [FieldOffset(Offset = "0x24")]
    private float _askTime;

    [Token(Token = "0x4001BAF")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnHealAsked;

    [Token(Token = "0x4001BB0")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsInProcess__BackingField;

    [Token(Token = "0x170005EC")]
    public bool IsInProcess
    {
        [Token(Token = "0x6002549")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002549 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInProcess__BackingField;
        }
        [Token(Token = "0x600254A")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600254A nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInProcess__BackingField = value;
        }
    }

    [Token(Token = "0x14000043")]
    public event Action<IPlayer> OnHealAsked
    {
        [Token(Token = "0x6002547")]
        [Address(RVA = "0x1AB9FE0", Offset = "0x1AB89E0", VA = "0x181AB9FE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002547 token=0x6002547 RVA=0x1AB9FE0"); }
        [Token(Token = "0x6002548")]
        [Address(RVA = "0x1ABA0F0", Offset = "0x1AB8AF0", VA = "0x181ABA0F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002548 token=0x6002548 RVA=0x1ABA0F0"); }
    }

    [Token(Token = "0x600254B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotHealAnotherTarget(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600254B token=0x600254B RVA=0x700780");
    }

    [Token(Token = "0x600254C")]
    [Address(RVA = "0x1ABA200", Offset = "0x1AB8C00", VA = "0x181ABA200")]
    public void HealAsk(IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600254C token=0x600254C RVA=0x1ABA200");
    }

    [Token(Token = "0x600254D")]
    [Address(RVA = "0x1ABA3F0", Offset = "0x1AB8DF0", VA = "0x181ABA3F0")]
    public bool ShallDoHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600254D token=0x600254D RVA=0x1ABA3F0");
    }

    [Token(Token = "0x600254E")]
    [Address(RVA = "0x1ABA630", Offset = "0x1AB9030", VA = "0x181ABA630")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600254E token=0x600254E RVA=0x1ABA630");
    }

    [Token(Token = "0x600254F")]
    [Address(RVA = "0x1ABA990", Offset = "0x1AB9390", VA = "0x181ABA990")]
    private void HealComplete(bool isOok)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600254F token=0x600254F RVA=0x1ABA990");
    }
}
