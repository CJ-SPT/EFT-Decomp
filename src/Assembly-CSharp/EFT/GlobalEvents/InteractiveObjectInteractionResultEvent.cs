// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032AC")]
[Obfuscation(Exclude = true)]
public class InteractiveObjectInteractionResultEvent : SyncEventFromServer
{
    [Token(Token = "0x40105B4")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EDoorState InteractionResult__BackingField;

    [Token(Token = "0x40105B5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string ObjectID__BackingField;

    [Token(Token = "0x40105B6")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x40105B7")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool Operatable__BackingField;

    [Token(Token = "0x17003154")]
    public EDoorState InteractionResult
    {
        [Token(Token = "0x6013349")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013349 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionResult__BackingField;
        }
        [Token(Token = "0x601334A")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601334A nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionResult__BackingField = value;
        }
    }

    [Token(Token = "0x17003155")]
    public string ObjectID
    {
        [Token(Token = "0x601334B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601334B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObjectID__BackingField;
        }
        [Token(Token = "0x601334C")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601334C token=0x601334C RVA=0x710A20"); }
    }

    [Token(Token = "0x17003156")]
    public Vector3 Position
    {
        [Token(Token = "0x601334D")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601334D token=0x601334D RVA=0xDC7230"); }
        [Token(Token = "0x601334E")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601334E token=0x601334E RVA=0x1221C70"); }
    }

    [Token(Token = "0x17003157")]
    public bool Operatable
    {
        [Token(Token = "0x601334F")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601334F nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Operatable__BackingField;
        }
        [Token(Token = "0x6013350")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013350 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Operatable__BackingField = value;
        }
    }

    [Token(Token = "0x6013351")]
    [Address(RVA = "0x1221C80", Offset = "0x1220680", VA = "0x181221C80")]
    public void Invoke(WorldInteractiveObject interactiveObject, EDoorState result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013351 token=0x6013351 RVA=0x1221C80");
    }

    [Token(Token = "0x6013352")]
    [Address(RVA = "0x1221DE0", Offset = "0x12207E0", VA = "0x181221DE0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013352 token=0x6013352 RVA=0x1221DE0");
    }

    [Token(Token = "0x6013353")]
    [Address(RVA = "0x1221E90", Offset = "0x1220890", VA = "0x181221E90", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013353 token=0x6013353 RVA=0x1221E90");
    }

    [Token(Token = "0x6013354")]
    [Address(RVA = "0x1221FF0", Offset = "0x12209F0", VA = "0x181221FF0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013354 token=0x6013354 RVA=0x1221FF0");
    }

    [Token(Token = "0x6013355")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InteractiveObjectInteractionResultEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013355 token=0x6013355 RVA=0x6C2000");
    }
}
