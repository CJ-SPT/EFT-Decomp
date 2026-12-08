// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B1")]
public class OnNeedToSendSpawnCmdToServerEvent : BaseEvent
{
    [Token(Token = "0x40105BE")]
    [FieldOffset(Offset = "0x18")]
    private int _playerID;

    [Token(Token = "0x1700315E")]
    public int PlayerID
    {
        [Token(Token = "0x6013369")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06013369 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerID;
        }
    }

    [Token(Token = "0x601336A")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(int playerProfileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601336A token=0x601336A RVA=0x121E840");
    }

    [Token(Token = "0x601336B")]
    [Address(RVA = "0xC6DE70", Offset = "0xC6C870", VA = "0x180C6DE70", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601336B token=0x601336B RVA=0xC6DE70");
    }

    [Token(Token = "0x601336C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public OnNeedToSendSpawnCmdToServerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601336C token=0x601336C RVA=0x6C2000");
    }
}
