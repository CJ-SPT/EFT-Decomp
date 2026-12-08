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

[Token(Token = "0x20032E3")]
[Obfuscation(Exclude = true)]
public class FirstShellingExplosionInRoundEvent : SyncEventFromServer
{
    [Token(Token = "0x4010637")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x4010638")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Radius__BackingField;

    [Token(Token = "0x4010639")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Center__BackingField;

    [Token(Token = "0x170031B2")]
    public string ZoneId
    {
        [Token(Token = "0x60134B9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134B9 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x60134BA")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134BA token=0x60134BA RVA=0x759C30"); }
    }

    [Token(Token = "0x170031B3")]
    public float Radius
    {
        [Token(Token = "0x60134BB")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134BB nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
        [Token(Token = "0x60134BC")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134BC nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Radius__BackingField = value;
        }
    }

    [Token(Token = "0x170031B4")]
    public Vector3 Center
    {
        [Token(Token = "0x60134BD")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134BD token=0x60134BD RVA=0x75CC30"); }
        [Token(Token = "0x60134BE")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134BE token=0x60134BE RVA=0x75CC50"); }
    }

    [Token(Token = "0x60134BF")]
    [Address(RVA = "0x1228090", Offset = "0x1226A90", VA = "0x181228090")]
    public void Invoke(string id, float radius, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134BF token=0x60134BF RVA=0x1228090");
    }

    [Token(Token = "0x60134C0")]
    [Address(RVA = "0x1228110", Offset = "0x1226B10", VA = "0x181228110", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C0 token=0x60134C0 RVA=0x1228110");
    }

    [Token(Token = "0x60134C1")]
    [Address(RVA = "0x1228150", Offset = "0x1226B50", VA = "0x181228150", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C1 token=0x60134C1 RVA=0x1228150");
    }

    [Token(Token = "0x60134C2")]
    [Address(RVA = "0x1228280", Offset = "0x1226C80", VA = "0x181228280", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C2 token=0x60134C2 RVA=0x1228280");
    }

    [Token(Token = "0x60134C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FirstShellingExplosionInRoundEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C3 token=0x60134C3 RVA=0x6C2000");
    }
}
