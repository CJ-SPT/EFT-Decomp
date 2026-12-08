// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200046A")]
public class VSRFTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x4001780")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private CustomNavigationPoint _coverInMiddle__BackingField;

    [Token(Token = "0x4001781")]
    [FieldOffset(Offset = "0x98")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x17000580")]
    public CustomNavigationPoint _coverInMiddle
    {
        [Token(Token = "0x6002131")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002131 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverInMiddle__BackingField;
        }
        [Token(Token = "0x6002132")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002132 token=0x6002132 RVA=0x722A40"); }
    }

    [Token(Token = "0x6002133")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public VSRFTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002133 token=0x6002133 RVA=0xF206C0");
    }

    [Token(Token = "0x6002134")]
    [Address(RVA = "0x1A2C4A0", Offset = "0x1A2AEA0", VA = "0x181A2C4A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002134 token=0x6002134 RVA=0x1A2C4A0");
    }

    [Token(Token = "0x6002135")]
    [Address(RVA = "0x1A2C720", Offset = "0x1A2B120", VA = "0x181A2C720")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002135 token=0x6002135 RVA=0x1A2C720");
    }

    [Token(Token = "0x6002136")]
    [Address(RVA = "0x1A2CCA0", Offset = "0x1A2B6A0", VA = "0x181A2CCA0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002136 token=0x6002136 RVA=0x1A2CCA0");
    }

    [Token(Token = "0x6002137")]
    [Address(RVA = "0x1A2CF90", Offset = "0x1A2B990", VA = "0x181A2CF90")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002137 token=0x6002137 RVA=0x1A2CF90");
    }

    [Token(Token = "0x6002138")]
    [Address(RVA = "0x1A2D040", Offset = "0x1A2BA40", VA = "0x181A2D040")]
    protected CoverSearchData RecheckCoverData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002138 token=0x6002138 RVA=0x1A2D040");
    }

    [Token(Token = "0x6002139")]
    [Address(RVA = "0x10AABF0", Offset = "0x10A95F0", VA = "0x1810AABF0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002139 token=0x6002139 RVA=0x10AABF0");
    }

    [Token(Token = "0x600213A")]
    [Address(RVA = "0x1A2D280", Offset = "0x1A2BC80", VA = "0x181A2D280", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600213A token=0x600213A RVA=0x1A2D280");
    }

    [Token(Token = "0x600213B")]
    [Address(RVA = "0x10B7E40", Offset = "0x10B6840", VA = "0x1810B7E40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600213B token=0x600213B RVA=0x10B7E40");
    }

    [Token(Token = "0x600213C")]
    [Address(RVA = "0x1A2D2C0", Offset = "0x1A2BCC0", VA = "0x181A2D2C0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600213C token=0x600213C RVA=0x1A2D2C0");
    }
}
