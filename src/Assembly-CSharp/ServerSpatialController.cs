// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20006DB")]
public class ServerSpatialController : MonoBehaviourSingleton<ServerSpatialController>
{
    [Token(Token = "0x4002937")]
    [FieldOffset(Offset = "0x20")]
    public List<BaseSpatialRoom> Rooms;

    [Token(Token = "0x4002938")]
    [FieldOffset(Offset = "0x28")]
    public List<ServerSpatialPortal> Portals;

    [Token(Token = "0x4002939")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Restored__BackingField;

    [Token(Token = "0x17000883")]
    public bool Restored
    {
        [Token(Token = "0x6003319")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003319 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Restored__BackingField;
        }
        [Token(Token = "0x600331A")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600331A nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Restored__BackingField = value;
        }
    }

    [Token(Token = "0x600331B")]
    [Address(RVA = "0x1C01A60", Offset = "0x1C00460", VA = "0x181C01A60")]
    public void Restore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600331B token=0x600331B RVA=0x1C01A60");
    }

    [Token(Token = "0x600331C")]
    [Address(RVA = "0x1C01FC0", Offset = "0x1C009C0", VA = "0x181C01FC0")]
    public void ClearInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600331C token=0x600331C RVA=0x1C01FC0");
    }

    [Token(Token = "0x600331D")]
    [Address(RVA = "0x1C02120", Offset = "0x1C00B20", VA = "0x181C02120")]
    public ServerSpatialController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600331D token=0x600331D RVA=0x1C02120");
    }
}
