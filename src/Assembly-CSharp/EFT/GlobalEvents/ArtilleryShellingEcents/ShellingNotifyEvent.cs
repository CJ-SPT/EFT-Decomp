// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.ArtilleryShellingEcents;

[Token(Token = "0x20032EA")]
[Obfuscation(Exclude = true)]
public class ShellingNotifyEvent : SyncEventFromServer
{
    [Token(Token = "0x401064C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x401064D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int[] PlayersIDs__BackingField;

    [Token(Token = "0x170031C7")]
    public string ZoneId
    {
        [Token(Token = "0x6013502")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013502 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x6013503")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013503 token=0x6013503 RVA=0x759C30"); }
    }

    [Token(Token = "0x170031C8")]
    public int[] PlayersIDs
    {
        [Token(Token = "0x6013504")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013504 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersIDs__BackingField;
        }
        [Token(Token = "0x6013505")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013505 token=0x6013505 RVA=0x710A20"); }
    }

    [Token(Token = "0x6013506")]
    [Address(RVA = "0x1228F30", Offset = "0x1227930", VA = "0x181228F30")]
    public void Invoke(int[] playerIds, string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013506 token=0x6013506 RVA=0x1228F30");
    }

    [Token(Token = "0x6013507")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013507 token=0x6013507 RVA=0x6C2000");
    }

    [Token(Token = "0x6013508")]
    [Address(RVA = "0x1228FF0", Offset = "0x12279F0", VA = "0x181228FF0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013508 token=0x6013508 RVA=0x1228FF0");
    }

    [Token(Token = "0x6013509")]
    [Address(RVA = "0x12291A0", Offset = "0x1227BA0", VA = "0x1812291A0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013509 token=0x6013509 RVA=0x12291A0");
    }

    [Token(Token = "0x601350A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShellingNotifyEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601350A token=0x601350A RVA=0x6C2000");
    }
}
