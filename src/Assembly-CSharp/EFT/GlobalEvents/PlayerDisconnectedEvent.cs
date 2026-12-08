// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B7")]
public class PlayerDisconnectedEvent : BaseEvent
{
    [Token(Token = "0x40105CB")]
    [FieldOffset(Offset = "0x18")]
    private string _profileID;

    [Token(Token = "0x17003168")]
    public string ProfileID
    {
        [Token(Token = "0x6013392")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06013392 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profileID;
        }
    }

    [Token(Token = "0x6013393")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string playerProfileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013393 token=0x6013393 RVA=0x121D1C0");
    }

    [Token(Token = "0x6013394")]
    [Address(RVA = "0x1222150", Offset = "0x1220B50", VA = "0x181222150", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013394 token=0x6013394 RVA=0x1222150");
    }

    [Token(Token = "0x6013395")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerDisconnectedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013395 token=0x6013395 RVA=0x6C2000");
    }
}
