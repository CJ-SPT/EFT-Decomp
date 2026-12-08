// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028AE")]
public class VaultingStateModel : IVaultingStateModel, IVaultingStateModelDebug
{
    [Token(Token = "0x400E2B7")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E2B8")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float? AverageHeight__BackingField;

    [Token(Token = "0x400E2B9")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float? AverageLength__BackingField;

    [Token(Token = "0x400E2BA")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float? AverageDistance__BackingField;

    [Token(Token = "0x400E2BB")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Vector3? CurrentMotion__BackingField;

    [Token(Token = "0x400E2BC")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float VerticalOffset__BackingField;

    [Token(Token = "0x17002670")]
    public float? AverageHeight
    {
        [Token(Token = "0x600FF9E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF9E token=0x600FF9E RVA=0x765DD0"); }
        [Token(Token = "0x600FF9F")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF9F token=0x600FF9F RVA=0xE105A0"); }
    }

    [Token(Token = "0x17002671")]
    public float? AverageLength
    {
        [Token(Token = "0x600FFA0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA0 token=0x600FFA0 RVA=0x710A10"); }
        [Token(Token = "0x600FFA1")]
        [Address(RVA = "0xE4E350", Offset = "0xE4CD50", VA = "0x180E4E350")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA1 token=0x600FFA1 RVA=0xE4E350"); }
    }

    [Token(Token = "0x17002672")]
    public float? AverageDistance
    {
        [Token(Token = "0x600FFA2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA2 token=0x600FFA2 RVA=0x7246A0"); }
        [Token(Token = "0x600FFA3")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA3 token=0x600FFA3 RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x17002673")]
    public Vector3? CurrentMotion
    {
        [Token(Token = "0x600FFA4")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA4 token=0x600FFA4 RVA=0xCD24C0"); }
        [Token(Token = "0x600FFA5")]
        [Address(RVA = "0xEBD8E0", Offset = "0xEBC2E0", VA = "0x180EBD8E0", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA5 token=0x600FFA5 RVA=0xEBD8E0"); }
    }

    [Token(Token = "0x17002674")]
    public float VerticalOffset
    {
        [Token(Token = "0x600FFA6")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FFA6 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VerticalOffset__BackingField;
        }
        [Token(Token = "0x600FFA7")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FFA7 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VerticalOffset__BackingField = value;
        }
    }

    [Token(Token = "0x600FFA8")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public VaultingStateModel(Transform gridRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA8 token=0x600FFA8 RVA=0x700780");
    }

    [Token(Token = "0x600FFA9")]
    [Address(RVA = "0xEBD8F0", Offset = "0xEBC2F0", VA = "0x180EBD8F0", Slot = "11")]
    public void CalculateParameters(VaultingStateDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFA9 token=0x600FFA9 RVA=0xEBD8F0");
    }

    [Token(Token = "0x600FFAA")]
    [Address(RVA = "0xEBD930", Offset = "0xEBC330", VA = "0x180EBD930")]
    private void CalculateAverageDistantceToObstacle(ref VaultingStateDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFAA token=0x600FFAA RVA=0xEBD930");
    }

    [Token(Token = "0x600FFAB")]
    [Address(RVA = "0xEBDE80", Offset = "0xEBC880", VA = "0x180EBDE80")]
    private void CalculateSurfaceAverageLength(ref VaultingStateDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFAB token=0x600FFAB RVA=0xEBDE80");
    }

    [Token(Token = "0x600FFAC")]
    [Address(RVA = "0xEBE240", Offset = "0xEBCC40", VA = "0x180EBE240")]
    private void CalculateSurfaceAverageHeight(ref VaultingStateDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FFAC token=0x600FFAC RVA=0xEBE240");
    }
}
