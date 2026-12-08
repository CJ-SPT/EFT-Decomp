// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;

[Token(Token = "0x20005F5")]
public class OpenDoorRequest : BotRequest
{
    [Token(Token = "0x4002084")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly Action _completeCallback;

    [Token(Token = "0x4002085")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<bool> m_OnComplete;

    [Token(Token = "0x4002086")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly Door Door__BackingField;

    [Token(Token = "0x17000774")]
    public Door Door
    {
        [Token(Token = "0x6002D4E")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D4E nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Door__BackingField;
        }
    }

    [Token(Token = "0x17000775")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D4F")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D4F token=0x6002D4F RVA=0xB5B000"); }
    }

    [Token(Token = "0x14000064")]
    public event Action<bool> OnComplete
    {
        [Token(Token = "0x6002D4C")]
        [Address(RVA = "0x1B80730", Offset = "0x1B7F130", VA = "0x181B80730")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D4C token=0x6002D4C RVA=0x1B80730"); }
        [Token(Token = "0x6002D4D")]
        [Address(RVA = "0x1B80840", Offset = "0x1B7F240", VA = "0x181B80840")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D4D token=0x6002D4D RVA=0x1B80840"); }
    }

    [Token(Token = "0x6002D50")]
    [Address(RVA = "0x1B80950", Offset = "0x1B7F350", VA = "0x181B80950")]
    public OpenDoorRequest(Door door, Player requester, [Optional] Action completeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D50 token=0x6002D50 RVA=0x1B80950");
    }

    [Token(Token = "0x6002D51")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D51 token=0x6002D51 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D52")]
    [Address(RVA = "0x1B80B00", Offset = "0x1B7F500", VA = "0x181B80B00", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D52 token=0x6002D52 RVA=0x1B80B00");
    }

    [Token(Token = "0x6002D53")]
    [Address(RVA = "0x1B80CF0", Offset = "0x1B7F6F0", VA = "0x181B80CF0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D53 token=0x6002D53 RVA=0x1B80CF0");
    }

    [Token(Token = "0x6002D54")]
    [Address(RVA = "0x1B80D40", Offset = "0x1B7F740", VA = "0x181B80D40", Slot = "13")]
    public override void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D54 token=0x6002D54 RVA=0x1B80D40");
    }

    [Token(Token = "0x6002D55")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D55 token=0x6002D55 RVA=0x746A10");
    }

    [Token(Token = "0x6002D56")]
    [Address(RVA = "0x1B80E40", Offset = "0x1B7F840", VA = "0x181B80E40", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D56 token=0x6002D56 RVA=0x1B80E40");
    }
}
