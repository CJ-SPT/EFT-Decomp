// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D4")]
public class AudioOcclusionRequestEvent : BaseEvent
{
    [Token(Token = "0x4010614")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ID__BackingField;

    [Token(Token = "0x4010615")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Vector3 PlayingPosition__BackingField;

    [Token(Token = "0x4010616")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BetterSource Source__BackingField;

    [Token(Token = "0x4010617")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private EOcclusionTest OcclusionTest__BackingField;

    [Token(Token = "0x1700318F")]
    public new string ID
    {
        [Token(Token = "0x6013443")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013443 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
        [Token(Token = "0x6013444")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013444 token=0x6013444 RVA=0x759C30"); }
    }

    [Token(Token = "0x17003190")]
    public Vector3 PlayingPosition
    {
        [Token(Token = "0x6013445")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013445 token=0x6013445 RVA=0xBC81E0"); }
        [Token(Token = "0x6013446")]
        [Address(RVA = "0xEB8E80", Offset = "0xEB7880", VA = "0x180EB8E80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013446 token=0x6013446 RVA=0xEB8E80"); }
    }

    [Token(Token = "0x17003191")]
    public BetterSource Source
    {
        [Token(Token = "0x6013447")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013447 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Source__BackingField;
        }
        [Token(Token = "0x6013448")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013448 token=0x6013448 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17003192")]
    public EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x6013449")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013449 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionTest__BackingField;
        }
        [Token(Token = "0x601344A")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601344A nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionTest__BackingField = value;
        }
    }

    [Token(Token = "0x601344B")]
    [Address(RVA = "0x12269D0", Offset = "0x12253D0", VA = "0x1812269D0")]
    public void Invoke(string id, Vector3 originalPosition, BetterSource source, EOcclusionTest occlusionTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601344B token=0x601344B RVA=0x12269D0");
    }

    [Token(Token = "0x601344C")]
    [Address(RVA = "0x1226AA0", Offset = "0x12254A0", VA = "0x181226AA0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601344C token=0x601344C RVA=0x1226AA0");
    }

    [Token(Token = "0x601344D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioOcclusionRequestEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601344D token=0x601344D RVA=0x6C2000");
    }
}
