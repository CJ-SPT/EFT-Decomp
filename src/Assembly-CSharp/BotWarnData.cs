// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200036C")]
public class BotWarnData : BotData
{
    [Token(Token = "0x40011EF")]
    [FieldOffset(Offset = "0x18")]
    private WarnPlayerRequest _warnPlayerRequest;

    [Token(Token = "0x170004FC")]
    public WarnPlayerRequest WarnPlayerRequest
    {
        [Token(Token = "0x600167E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600167E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._warnPlayerRequest;
        }
    }

    [Token(Token = "0x600167F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotWarnData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167F token=0x600167F RVA=0x700780");
    }

    [Token(Token = "0x6001680")]
    [Address(RVA = "0xC1F1D0", Offset = "0xC1DBD0", VA = "0x180C1F1D0")]
    public bool ThrowWarnPlayerRequest(IPlayer playerToWarn, PlayerWarnData dataWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001680 token=0x6001680 RVA=0xC1F1D0");
    }

    [Token(Token = "0x6001681")]
    [Address(RVA = "0xC1F320", Offset = "0xC1DD20", VA = "0x180C1F320")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001681 token=0x6001681 RVA=0xC1F320");
    }

    [Token(Token = "0x6001682")]
    [Address(RVA = "0xC1F440", Offset = "0xC1DE40", VA = "0x180C1F440")]
    public void StopWarn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001682 token=0x6001682 RVA=0xC1F440");
    }

    [Token(Token = "0x6001683")]
    [Address(RVA = "0xC1F4C0", Offset = "0xC1DEC0", VA = "0x180C1F4C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001683 token=0x6001683 RVA=0xC1F4C0");
    }
}
