// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20005EB")]
public class StubAIDataRoomLogic : IAIDataRoomLogic
{
    [Token(Token = "0x4002047")]
    [FieldOffset(Offset = "0x10")]
    private List<ISpatialPortal> _stubPortals;

    [Token(Token = "0x6002CBD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void AddRoom(ISpatialRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CBD token=0x6002CBD RVA=0x6C2000");
    }

    [Token(Token = "0x6002CBE")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "7")]
    public List<ISpatialPortal> GetPortals()
    {
        // Reimplemented token=0x06002CBE nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._stubPortals;
    }

    [Token(Token = "0x6002CBF")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
    public bool HaveRoom()
    {
        // Reimplemented token=0x06002CBF nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6002CC0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void RemoveRoom(ISpatialRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CC0 token=0x6002CC0 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CC1")]
    [Address(RVA = "0x1B7BC40", Offset = "0x1B7A640", VA = "0x181B7BC40")]
    public StubAIDataRoomLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CC1 token=0x6002CC1 RVA=0x1B7BC40");
    }
}
