// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001193")]
public class EmptyAudioRoom : ISpatialAudioRoom, ISpatialRoom
{
    [Token(Token = "0x4006BFB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<ISpatialPortal> _fakePortalsList;

    [Token(Token = "0x4006BFC")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly BoxCollider[] Colliders__BackingField;

    [Token(Token = "0x4006BFD")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly RoomAmbientData RoomAmbientData__BackingField;

    [Token(Token = "0x4006BFE")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Bounds Bounds__BackingField;

    [Token(Token = "0x4006BFF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly AudioRoomAreaColliderCache[] ColliderCache__BackingField;

    [Token(Token = "0x170011BC")]
    public EAudioRoomTypeMask Type
    {
        [Token(Token = "0x600749D")]
        [Address(RVA = "0xE29160", Offset = "0xE27B60", VA = "0x180E29160", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749D token=0x600749D RVA=0xE29160"); }
    }

    [Token(Token = "0x170011BD")]
    public string Name
    {
        [Token(Token = "0x600749E")]
        [Address(RVA = "0x220DC90", Offset = "0x220C690", VA = "0x18220DC90", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749E token=0x600749E RVA=0x220DC90"); }
    }

    [Token(Token = "0x170011BE")]
    public short ID
    {
        [Token(Token = "0x600749F")]
        [Address(RVA = "0xC3AF50", Offset = "0xC39950", VA = "0x180C3AF50", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600749F token=0x600749F RVA=0xC3AF50"); }
    }

    [Token(Token = "0x170011BF")]
    public BoxCollider[] Colliders
    {
        [Token(Token = "0x60074A0")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060074A0 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Colliders__BackingField;
        }
    }

    [Token(Token = "0x170011C0")]
    public bool IsOutdoor
    {
        [Token(Token = "0x60074A1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x060074A1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170011C1")]
    public bool IsIsolated
    {
        [Token(Token = "0x60074A2")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x060074A2 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170011C2")]
    public float RoomSize
    {
        [Token(Token = "0x60074A3")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074A3 token=0x60074A3 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x170011C3")]
    public RoomAmbientData RoomAmbientData
    {
        [Token(Token = "0x60074A4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060074A4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RoomAmbientData__BackingField;
        }
    }

    [Token(Token = "0x170011C4")]
    public Bounds Bounds
    {
        [Token(Token = "0x60074A5")]
        [Address(RVA = "0x129F5D0", Offset = "0x129DFD0", VA = "0x18129F5D0", Slot = "11")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074A5 token=0x60074A5 RVA=0x129F5D0"); }
    }

    [Token(Token = "0x170011C5")]
    public bool IsValid
    {
        [Token(Token = "0x60074A6")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        get
        {
            // Reimplemented token=0x060074A6 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170011C6")]
    public AudioRoomAreaColliderCache[] ColliderCache
    {
        [Token(Token = "0x60074A7")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060074A7 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ColliderCache__BackingField;
        }
    }

    [Token(Token = "0x60074A8")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
    public bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074A8 token=0x60074A8 RVA=0x6C3680");
    }

    [Token(Token = "0x60074A9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    public void PlayRoomToneSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074A9 token=0x60074A9 RVA=0x6C2000");
    }

    [Token(Token = "0x60074AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public void StopRoomToneSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074AA token=0x60074AA RVA=0x6C2000");
    }

    [Token(Token = "0x60074AB")]
    [Address(RVA = "0x220DCD0", Offset = "0x220C6D0", VA = "0x18220DCD0", Slot = "18")]
    public List<ISpatialPortal> GetPortals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074AB token=0x60074AB RVA=0x220DCD0");
    }

    [Token(Token = "0x60074AC")]
    [Address(RVA = "0x220DD30", Offset = "0x220C730", VA = "0x18220DD30")]
    public EmptyAudioRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074AC token=0x60074AC RVA=0x220DD30");
    }

    [Token(Token = "0x60074AD")]
    [Address(RVA = "0x220DF30", Offset = "0x220C930", VA = "0x18220DF30")]
    static EmptyAudioRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074AD token=0x60074AD RVA=0x220DF30");
    }
}
