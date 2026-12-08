// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents;

[Token(Token = "0x20032E8")]
public class ShellProjectileCreateEvent : BaseEvent
{
    [Token(Token = "0x4010647")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int ProjectileID__BackingField;

    [Token(Token = "0x4010648")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private Vector3 StartPosition__BackingField;

    [Token(Token = "0x4010649")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Transform ProjectileTransform__BackingField;

    [Token(Token = "0x170031C2")]
    public int ProjectileID
    {
        [Token(Token = "0x60134F2")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134F2 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProjectileID__BackingField;
        }
        [Token(Token = "0x60134F3")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134F3 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProjectileID__BackingField = value;
        }
    }

    [Token(Token = "0x170031C3")]
    public Vector3 StartPosition
    {
        [Token(Token = "0x60134F4")]
        [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F4 token=0x60134F4 RVA=0x1228DE0"); }
        [Token(Token = "0x60134F5")]
        [Address(RVA = "0x1228E00", Offset = "0x1227800", VA = "0x181228E00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F5 token=0x60134F5 RVA=0x1228E00"); }
    }

    [Token(Token = "0x170031C4")]
    public Transform ProjectileTransform
    {
        [Token(Token = "0x60134F6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134F6 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProjectileTransform__BackingField;
        }
        [Token(Token = "0x60134F7")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F7 token=0x60134F7 RVA=0x7246B0"); }
    }

    [Token(Token = "0x60134F8")]
    [Address(RVA = "0x1228E10", Offset = "0x1227810", VA = "0x181228E10")]
    public void Invoke(int projectileID, Vector3 startPosition, Transform projectileTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F8 token=0x60134F8 RVA=0x1228E10");
    }

    [Token(Token = "0x60134F9")]
    [Address(RVA = "0x1228E80", Offset = "0x1227880", VA = "0x181228E80", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134F9 token=0x60134F9 RVA=0x1228E80");
    }

    [Token(Token = "0x60134FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShellProjectileCreateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134FA token=0x60134FA RVA=0x6C2000");
    }
}
