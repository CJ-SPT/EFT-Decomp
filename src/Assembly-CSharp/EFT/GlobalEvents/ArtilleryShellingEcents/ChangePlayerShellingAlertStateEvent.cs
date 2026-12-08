// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents;

[Token(Token = "0x20032E2")]
[Obfuscation(Exclude = true)]
public class ChangePlayerShellingAlertStateEvent : SyncEventFromServer
{
    [Token(Token = "0x4010634")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4010635")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x4010636")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3 NearestPoint__BackingField;

    [Token(Token = "0x170031AF")]
    public int PlayerRaidId
    {
        [Token(Token = "0x60134AE")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134AE nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x60134AF")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134AF nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x170031B0")]
    public string ZoneId
    {
        [Token(Token = "0x60134B0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134B0 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x60134B1")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B1 token=0x60134B1 RVA=0x710A20"); }
    }

    [Token(Token = "0x170031B1")]
    public Vector3 NearestPoint
    {
        [Token(Token = "0x60134B2")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B2 token=0x60134B2 RVA=0xDC7230"); }
        [Token(Token = "0x60134B3")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B3 token=0x60134B3 RVA=0x1221C70"); }
    }

    [Token(Token = "0x60134B4")]
    [Address(RVA = "0x1227D60", Offset = "0x1226760", VA = "0x181227D60")]
    public void Invoke(int playerId, string alertStage, Vector3 nearestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B4 token=0x60134B4 RVA=0x1227D60");
    }

    [Token(Token = "0x60134B5")]
    [Address(RVA = "0x1227DD0", Offset = "0x12267D0", VA = "0x181227DD0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B5 token=0x60134B5 RVA=0x1227DD0");
    }

    [Token(Token = "0x60134B6")]
    [Address(RVA = "0x1227E40", Offset = "0x1226840", VA = "0x181227E40", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B6 token=0x60134B6 RVA=0x1227E40");
    }

    [Token(Token = "0x60134B7")]
    [Address(RVA = "0x1227F70", Offset = "0x1226970", VA = "0x181227F70", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B7 token=0x60134B7 RVA=0x1227F70");
    }

    [Token(Token = "0x60134B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangePlayerShellingAlertStateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134B8 token=0x60134B8 RVA=0x6C2000");
    }
}
