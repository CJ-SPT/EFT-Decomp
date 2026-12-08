// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio;

[Token(Token = "0x20010CD")]
public sealed class TransformPositionTracker : ITransformTracker
{
    [Token(Token = "0x400678D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Transform _positionTracker;

    [Token(Token = "0x400678E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Vector3 _positionTrackerOffset;

    [Token(Token = "0x400678F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsPositionTracked__BackingField;

    [Token(Token = "0x4006790")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x170010DE")]
    public bool IsPositionTracked
    {
        [Token(Token = "0x6006EDB")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006EDB nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPositionTracked__BackingField;
        }
        [Token(Token = "0x6006EDC")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006EDC nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPositionTracked__BackingField = value;
        }
    }

    [Token(Token = "0x170010DF")]
    public Vector3 Position
    {
        [Token(Token = "0x6006EDD")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EDD token=0x6006EDD RVA=0xDC7230"); }
        [Token(Token = "0x6006EDE")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EDE token=0x6006EDE RVA=0x1221C70"); }
    }

    [Token(Token = "0x6006EDF")]
    [Address(RVA = "0x21ADF20", Offset = "0x21AC920", VA = "0x1821ADF20", Slot = "6")]
    public void StartTracking(Transform tracker, [Optional] Vector3 positionOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EDF token=0x6006EDF RVA=0x21ADF20");
    }

    [Token(Token = "0x6006EE0")]
    [Address(RVA = "0x21ADF90", Offset = "0x21AC990", VA = "0x1821ADF90", Slot = "7")]
    public void StopTracking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EE0 token=0x6006EE0 RVA=0x21ADF90");
    }

    [Token(Token = "0x6006EE1")]
    [Address(RVA = "0x21AE040", Offset = "0x21ACA40", VA = "0x1821AE040", Slot = "8")]
    public void UpdatePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EE1 token=0x6006EE1 RVA=0x21AE040");
    }

    [Token(Token = "0x6006EE2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransformPositionTracker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EE2 token=0x6006EE2 RVA=0x6C2000");
    }
}
