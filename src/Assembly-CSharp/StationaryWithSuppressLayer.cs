// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003F2")]
public class StationaryWithSuppressLayer : BaseLogicLayer
{
    [Token(Token = "0x40014B6")]
    [FieldOffset(Offset = "0x90")]
    private readonly string _name;

    [Token(Token = "0x40014B7")]
    private const float MAX_PERIOD_SUPRESS_NO_HIT = 3f;

    [Token(Token = "0x40014B8")]
    [FieldOffset(Offset = "0x98")]
    private float _blockUntil;

    [Token(Token = "0x1700055D")]
    protected AbstractSuppressStationary _suppress
    {
        [Token(Token = "0x6001BBC")]
        [Address(RVA = "0x1253430", Offset = "0x1251E30", VA = "0x181253430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBC token=0x6001BBC RVA=0x1253430"); }
    }

    [Token(Token = "0x6001BBD")]
    [Address(RVA = "0x10AC7D0", Offset = "0x10AB1D0", VA = "0x1810AC7D0")]
    public StationaryWithSuppressLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBD token=0x6001BBD RVA=0x10AC7D0");
    }

    [Token(Token = "0x6001BBE")]
    [Address(RVA = "0x1253460", Offset = "0x1251E60", VA = "0x181253460", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBE token=0x6001BBE RVA=0x1253460");
    }

    [Token(Token = "0x6001BBF")]
    [Address(RVA = "0x1253650", Offset = "0x1252050", VA = "0x181253650", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBF token=0x6001BBF RVA=0x1253650");
    }

    [Token(Token = "0x6001BC0")]
    [Address(RVA = "0x1253900", Offset = "0x1252300", VA = "0x181253900")]
    private bool CanShootAndHaveNoHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC0 token=0x6001BC0 RVA=0x1253900");
    }

    [Token(Token = "0x6001BC1")]
    [Address(RVA = "0x1253A00", Offset = "0x1252400", VA = "0x181253A00")]
    private bool IsStationaryReadyAndFree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC1 token=0x6001BC1 RVA=0x1253A00");
    }

    [Token(Token = "0x6001BC2")]
    [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06001BC2 nativeRVA=0x702D30.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._name;
    }

    [Token(Token = "0x6001BC3")]
    [Address(RVA = "0x1253B80", Offset = "0x1252580", VA = "0x181253B80", Slot = "26")]
    protected override AICoreActionEnd EndRunToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC3 token=0x6001BC3 RVA=0x1253B80");
    }

    [Token(Token = "0x6001BC4")]
    [Address(RVA = "0x1253BB0", Offset = "0x12525B0", VA = "0x181253BB0", Slot = "56")]
    protected override AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC4 token=0x6001BC4 RVA=0x1253BB0");
    }

    [Token(Token = "0x6001BC5")]
    [Address(RVA = "0x1254070", Offset = "0x1252A70", VA = "0x181254070", Slot = "55")]
    protected override AICoreActionEnd EndShootFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC5 token=0x6001BC5 RVA=0x1254070");
    }

    [Token(Token = "0x6001BC6")]
    [Address(RVA = "0x12543D0", Offset = "0x1252DD0", VA = "0x1812543D0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BC6 token=0x6001BC6 RVA=0x12543D0");
    }
}
