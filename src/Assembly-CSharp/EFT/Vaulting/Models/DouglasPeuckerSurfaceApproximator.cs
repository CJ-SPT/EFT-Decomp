// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200289E")]
public class DouglasPeuckerSurfaceApproximator : ISurfaceApproximatorModel, ISurfaceApproximatorModelDebug
{
    [Token(Token = "0x400E289")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<int> _pointIndexsToKeep;

    [Token(Token = "0x400E28A")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<VaultingPoint> _resultPoints;

    [Token(Token = "0x400E28B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Tolerance__BackingField;

    [Token(Token = "0x1700263D")]
    public float Tolerance
    {
        [Token(Token = "0x600FF3A")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FF3A nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tolerance__BackingField;
        }
        [Token(Token = "0x600FF3B")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FF3B nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Tolerance__BackingField = value;
        }
    }

    [Token(Token = "0x1700263E")]
    public List<VaultingPoint> ResultPoints
    {
        [Token(Token = "0x600FF3C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600FF3C nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._resultPoints;
        }
    }

    [Token(Token = "0x600FF3D")]
    [Address(RVA = "0xEB90D0", Offset = "0xEB7AD0", VA = "0x180EB90D0")]
    public DouglasPeuckerSurfaceApproximator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF3D token=0x600FF3D RVA=0xEB90D0");
    }

    [Token(Token = "0x600FF3E")]
    [Address(RVA = "0xEB9230", Offset = "0xEB7C30", VA = "0x180EB9230", Slot = "9")]
    public List<VaultingPoint> Approximate(List<VaultingPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF3E token=0x600FF3E RVA=0xEB9230");
    }

    [Token(Token = "0x600FF3F")]
    [Address(RVA = "0xEB9240", Offset = "0xEB7C40", VA = "0x180EB9240")]
    private List<VaultingPoint> DouglasPeuckerReduction(List<VaultingPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF3F token=0x600FF3F RVA=0xEB9240");
    }

    [Token(Token = "0x600FF40")]
    [Address(RVA = "0xEB9700", Offset = "0xEB8100", VA = "0x180EB9700")]
    private void DouglasPeuckerReduction(
        List<VaultingPoint> points,
        int firstPoint,
        int lastPoint,
        float tolerance,
        List<int> pointIndexsToKeep
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF40 token=0x600FF40 RVA=0xEB9700");
    }

    [Token(Token = "0x600FF41")]
    [Address(RVA = "0xEB99C0", Offset = "0xEB83C0", VA = "0x180EB99C0")]
    private float PerpendicularDistance(Vector3 a, Vector3 b, Vector3 c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF41 token=0x600FF41 RVA=0xEB99C0");
    }
}
