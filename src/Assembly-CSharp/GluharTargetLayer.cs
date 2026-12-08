// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000402")]
public class GluharTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x40014DE")]
    [FieldOffset(Offset = "0x90")]
    protected CustomNavigationPoint _pointToProtect;

    [Token(Token = "0x40014DF")]
    [FieldOffset(Offset = "0x98")]
    protected Vector3 _protecttionPos;

    [Token(Token = "0x40014E0")]
    [FieldOffset(Offset = "0xA4")]
    private float _adaptiveGoodDistSqrt;

    [Token(Token = "0x40014E1")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private BossGluhar _gluhar__BackingField;

    [Token(Token = "0x17000560")]
    protected BossGluhar _gluhar
    {
        [Token(Token = "0x6001C6C")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001C6C nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gluhar__BackingField;
        }
        [Token(Token = "0x6001C6D")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C6D token=0x6001C6D RVA=0x722B60"); }
    }

    [Token(Token = "0x6001C6E")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public GluharTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C6E token=0x6001C6E RVA=0xF206C0");
    }

    [Token(Token = "0x6001C6F")]
    [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
    public void SetBoss(BossGluhar gluhar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C6F token=0x6001C6F RVA=0x722B60");
    }

    [Token(Token = "0x6001C70")]
    [Address(RVA = "0x13E4DE0", Offset = "0x13E37E0", VA = "0x1813E4DE0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C70 token=0x6001C70 RVA=0x13E4DE0");
    }

    [Token(Token = "0x6001C71")]
    [Address(RVA = "0x13E5420", Offset = "0x13E3E20", VA = "0x1813E5420", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C71 token=0x6001C71 RVA=0x13E5420");
    }

    [Token(Token = "0x6001C72")]
    [Address(RVA = "0x13E5480", Offset = "0x13E3E80", VA = "0x1813E5480", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C72 token=0x6001C72 RVA=0x13E5480");
    }

    [Token(Token = "0x6001C73")]
    [Address(RVA = "0x13E54C0", Offset = "0x13E3EC0", VA = "0x1813E54C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C73 token=0x6001C73 RVA=0x13E54C0");
    }

    [Token(Token = "0x6001C74")]
    [Address(RVA = "0x13E5640", Offset = "0x13E4040", VA = "0x1813E5640", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C74 token=0x6001C74 RVA=0x13E5640");
    }
}
