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

[Token(Token = "0x20032E4")]
[Obfuscation(Exclude = true)]
public class FirstShellingExplosionZoneEvent : SyncEventFromServer
{
    [Token(Token = "0x401063A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x401063B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Radius__BackingField;

    [Token(Token = "0x401063C")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Center__BackingField;

    [Token(Token = "0x170031B5")]
    public string ZoneId
    {
        [Token(Token = "0x60134C4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134C4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x60134C5")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C5 token=0x60134C5 RVA=0x759C30"); }
    }

    [Token(Token = "0x170031B6")]
    public float Radius
    {
        [Token(Token = "0x60134C6")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134C6 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
        [Token(Token = "0x60134C7")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134C7 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Radius__BackingField = value;
        }
    }

    [Token(Token = "0x170031B7")]
    public Vector3 Center
    {
        [Token(Token = "0x60134C8")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C8 token=0x60134C8 RVA=0x75CC30"); }
        [Token(Token = "0x60134C9")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134C9 token=0x60134C9 RVA=0x75CC50"); }
    }

    [Token(Token = "0x60134CA")]
    [Address(RVA = "0x1228090", Offset = "0x1226A90", VA = "0x181228090")]
    public void Invoke(string id, float radius, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134CA token=0x60134CA RVA=0x1228090");
    }

    [Token(Token = "0x60134CB")]
    [Address(RVA = "0x1228390", Offset = "0x1226D90", VA = "0x181228390", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134CB token=0x60134CB RVA=0x1228390");
    }

    [Token(Token = "0x60134CC")]
    [Address(RVA = "0x12283D0", Offset = "0x1226DD0", VA = "0x1812283D0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134CC token=0x60134CC RVA=0x12283D0");
    }

    [Token(Token = "0x60134CD")]
    [Address(RVA = "0x1228500", Offset = "0x1226F00", VA = "0x181228500", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134CD token=0x60134CD RVA=0x1228500");
    }

    [Token(Token = "0x60134CE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FirstShellingExplosionZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134CE token=0x60134CE RVA=0x6C2000");
    }
}
