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

[Token(Token = "0x20032E6")]
[Obfuscation(Exclude = true)]
public class LastShellingExplosionInRoundEvent : SyncEventFromServer
{
    [Token(Token = "0x4010641")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x4010642")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Radius__BackingField;

    [Token(Token = "0x4010643")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Center__BackingField;

    [Token(Token = "0x170031BC")]
    public string ZoneId
    {
        [Token(Token = "0x60134DC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134DC nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x60134DD")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134DD token=0x60134DD RVA=0x759C30"); }
    }

    [Token(Token = "0x170031BD")]
    public float Radius
    {
        [Token(Token = "0x60134DE")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134DE nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
        [Token(Token = "0x60134DF")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134DF nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Radius__BackingField = value;
        }
    }

    [Token(Token = "0x170031BE")]
    public Vector3 Center
    {
        [Token(Token = "0x60134E0")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E0 token=0x60134E0 RVA=0x75CC30"); }
        [Token(Token = "0x60134E1")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E1 token=0x60134E1 RVA=0x75CC50"); }
    }

    [Token(Token = "0x60134E2")]
    [Address(RVA = "0x1228090", Offset = "0x1226A90", VA = "0x181228090")]
    public void Invoke(string id, float radius, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E2 token=0x60134E2 RVA=0x1228090");
    }

    [Token(Token = "0x60134E3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E3 token=0x60134E3 RVA=0x6C2000");
    }

    [Token(Token = "0x60134E4")]
    [Address(RVA = "0x1228920", Offset = "0x1227320", VA = "0x181228920", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E4 token=0x60134E4 RVA=0x1228920");
    }

    [Token(Token = "0x60134E5")]
    [Address(RVA = "0x1228A50", Offset = "0x1227450", VA = "0x181228A50", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E5 token=0x60134E5 RVA=0x1228A50");
    }

    [Token(Token = "0x60134E6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LastShellingExplosionInRoundEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134E6 token=0x60134E6 RVA=0x6C2000");
    }
}
