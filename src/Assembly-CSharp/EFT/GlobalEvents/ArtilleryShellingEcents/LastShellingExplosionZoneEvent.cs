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

[Token(Token = "0x20032E7")]
[Obfuscation(Exclude = true)]
public class LastShellingExplosionZoneEvent : SyncEventFromServer
{
    [Token(Token = "0x4010644")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x4010645")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Radius__BackingField;

    [Token(Token = "0x4010646")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Center__BackingField;

    [Token(Token = "0x170031BF")]
    public string ZoneId
    {
        [Token(Token = "0x60134E7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134E7 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x60134E8")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E8 token=0x60134E8 RVA=0x759C30"); }
    }

    [Token(Token = "0x170031C0")]
    public float Radius
    {
        [Token(Token = "0x60134E9")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134E9 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
        [Token(Token = "0x60134EA")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134EA nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Radius__BackingField = value;
        }
    }

    [Token(Token = "0x170031C1")]
    public Vector3 Center
    {
        [Token(Token = "0x60134EB")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134EB token=0x60134EB RVA=0x75CC30"); }
        [Token(Token = "0x60134EC")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134EC token=0x60134EC RVA=0x75CC50"); }
    }

    [Token(Token = "0x60134ED")]
    [Address(RVA = "0x1228090", Offset = "0x1226A90", VA = "0x181228090")]
    public void Invoke(string id, float radius, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134ED token=0x60134ED RVA=0x1228090");
    }

    [Token(Token = "0x60134EE")]
    [Address(RVA = "0x1228B60", Offset = "0x1227560", VA = "0x181228B60", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134EE token=0x60134EE RVA=0x1228B60");
    }

    [Token(Token = "0x60134EF")]
    [Address(RVA = "0x1228BA0", Offset = "0x12275A0", VA = "0x181228BA0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134EF token=0x60134EF RVA=0x1228BA0");
    }

    [Token(Token = "0x60134F0")]
    [Address(RVA = "0x1228CD0", Offset = "0x12276D0", VA = "0x181228CD0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F0 token=0x60134F0 RVA=0x1228CD0");
    }

    [Token(Token = "0x60134F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LastShellingExplosionZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F1 token=0x60134F1 RVA=0x6C2000");
    }
}
