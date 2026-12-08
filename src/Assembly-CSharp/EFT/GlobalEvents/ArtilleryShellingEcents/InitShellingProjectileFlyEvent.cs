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

[Token(Token = "0x20032E5")]
[Obfuscation(Exclude = true)]
public class InitShellingProjectileFlyEvent : SyncEventFromServer
{
    [Token(Token = "0x401063D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int ProjectileID__BackingField;

    [Token(Token = "0x401063E")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float Speed__BackingField;

    [Token(Token = "0x401063F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Vector3 StartPosition__BackingField;

    [Token(Token = "0x4010640")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private Vector3 EndPosition__BackingField;

    [Token(Token = "0x170031B8")]
    public int ProjectileID
    {
        [Token(Token = "0x60134CF")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134CF nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProjectileID__BackingField;
        }
        [Token(Token = "0x60134D0")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134D0 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProjectileID__BackingField = value;
        }
    }

    [Token(Token = "0x170031B9")]
    public float Speed
    {
        [Token(Token = "0x60134D1")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134D1 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Speed__BackingField;
        }
        [Token(Token = "0x60134D2")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134D2 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Speed__BackingField = value;
        }
    }

    [Token(Token = "0x170031BA")]
    public Vector3 StartPosition
    {
        [Token(Token = "0x60134D3")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D3 token=0x60134D3 RVA=0xBC81E0"); }
        [Token(Token = "0x60134D4")]
        [Address(RVA = "0xEB8E80", Offset = "0xEB7880", VA = "0x180EB8E80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D4 token=0x60134D4 RVA=0xEB8E80"); }
    }

    [Token(Token = "0x170031BB")]
    public Vector3 EndPosition
    {
        [Token(Token = "0x60134D5")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D5 token=0x60134D5 RVA=0xE3D2E0"); }
        [Token(Token = "0x60134D6")]
        [Address(RVA = "0x1228610", Offset = "0x1227010", VA = "0x181228610")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D6 token=0x60134D6 RVA=0x1228610"); }
    }

    [Token(Token = "0x60134D7")]
    [Address(RVA = "0x1228620", Offset = "0x1227020", VA = "0x181228620")]
    public void Invoke(int id, float speed, Vector3 startPosition, Vector3 endPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D7 token=0x60134D7 RVA=0x1228620");
    }

    [Token(Token = "0x60134D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D8 token=0x60134D8 RVA=0x6C2000");
    }

    [Token(Token = "0x60134D9")]
    [Address(RVA = "0x1228660", Offset = "0x1227060", VA = "0x181228660", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134D9 token=0x60134D9 RVA=0x1228660");
    }

    [Token(Token = "0x60134DA")]
    [Address(RVA = "0x1228840", Offset = "0x1227240", VA = "0x181228840", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134DA token=0x60134DA RVA=0x1228840");
    }

    [Token(Token = "0x60134DB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InitShellingProjectileFlyEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134DB token=0x60134DB RVA=0x6C2000");
    }
}
