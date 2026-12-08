// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents;

[Token(Token = "0x20032E9")]
public class ShellProjectileExplosionEvent : BaseEvent
{
    [Token(Token = "0x401064A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int ProjectileID__BackingField;

    [Token(Token = "0x401064B")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private Vector3 ExplosionPosition__BackingField;

    [Token(Token = "0x170031C5")]
    public int ProjectileID
    {
        [Token(Token = "0x60134FB")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134FB nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProjectileID__BackingField;
        }
        [Token(Token = "0x60134FC")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134FC nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProjectileID__BackingField = value;
        }
    }

    [Token(Token = "0x170031C6")]
    public Vector3 ExplosionPosition
    {
        [Token(Token = "0x60134FD")]
        [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134FD token=0x60134FD RVA=0x1228DE0"); }
        [Token(Token = "0x60134FE")]
        [Address(RVA = "0x1228E00", Offset = "0x1227800", VA = "0x181228E00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134FE token=0x60134FE RVA=0x1228E00"); }
    }

    [Token(Token = "0x60134FF")]
    [Address(RVA = "0x1228EF0", Offset = "0x12278F0", VA = "0x181228EF0")]
    public void Invoke(int projectileID, Vector3 explosionPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134FF token=0x60134FF RVA=0x1228EF0");
    }

    [Token(Token = "0x6013500")]
    [Address(RVA = "0x1228F10", Offset = "0x1227910", VA = "0x181228F10", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013500 token=0x6013500 RVA=0x1228F10");
    }

    [Token(Token = "0x6013501")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShellProjectileExplosionEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013501 token=0x6013501 RVA=0x6C2000");
    }
}
