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

[Token(Token = "0x20032EB")]
[Obfuscation(Exclude = true)]
public class ShellingProjectileExplosionEvent : SyncEventFromServer
{
    [Token(Token = "0x401064E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ZoneId__BackingField;

    [Token(Token = "0x401064F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Radius__BackingField;

    [Token(Token = "0x4010650")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector3 Center__BackingField;

    [Token(Token = "0x170031C9")]
    public string ZoneId
    {
        [Token(Token = "0x601350B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601350B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneId__BackingField;
        }
        [Token(Token = "0x601350C")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601350C token=0x601350C RVA=0x759C30"); }
    }

    [Token(Token = "0x170031CA")]
    public float Radius
    {
        [Token(Token = "0x601350D")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601350D nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Radius__BackingField;
        }
        [Token(Token = "0x601350E")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601350E nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Radius__BackingField = value;
        }
    }

    [Token(Token = "0x170031CB")]
    public Vector3 Center
    {
        [Token(Token = "0x601350F")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601350F token=0x601350F RVA=0x75CC30"); }
        [Token(Token = "0x6013510")]
        [Address(RVA = "0x75CC50", Offset = "0x75B650", VA = "0x18075CC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013510 token=0x6013510 RVA=0x75CC50"); }
    }

    [Token(Token = "0x6013511")]
    [Address(RVA = "0x1228090", Offset = "0x1226A90", VA = "0x181228090")]
    public void Invoke(string id, float radius, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013511 token=0x6013511 RVA=0x1228090");
    }

    [Token(Token = "0x6013512")]
    [Address(RVA = "0x1229430", Offset = "0x1227E30", VA = "0x181229430", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013512 token=0x6013512 RVA=0x1229430");
    }

    [Token(Token = "0x6013513")]
    [Address(RVA = "0x1229470", Offset = "0x1227E70", VA = "0x181229470", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013513 token=0x6013513 RVA=0x1229470");
    }

    [Token(Token = "0x6013514")]
    [Address(RVA = "0x12295A0", Offset = "0x1227FA0", VA = "0x1812295A0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013514 token=0x6013514 RVA=0x12295A0");
    }

    [Token(Token = "0x6013515")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShellingProjectileExplosionEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013515 token=0x6013515 RVA=0x6C2000");
    }
}
