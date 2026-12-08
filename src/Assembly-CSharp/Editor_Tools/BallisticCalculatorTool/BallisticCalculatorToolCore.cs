// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Editor_Tools.BallisticCalculatorTool;

[Token(Token = "0x2001034")]
public sealed class BallisticCalculatorToolCore
{
    [Token(Token = "0x2001035")]
    public struct AmmoData
    {
        [Token(Token = "0x40064CB")]
        [FieldOffset(Offset = "0x0")]
        public float StartVelocity;

        [Token(Token = "0x40064CC")]
        [FieldOffset(Offset = "0x4")]
        public float BulletMassGram;

        [Token(Token = "0x40064CD")]
        [FieldOffset(Offset = "0x8")]
        public float BulletDiameterMilimeters;

        [Token(Token = "0x40064CE")]
        [FieldOffset(Offset = "0xC")]
        public float BallisticCoefficientG1;

        [Token(Token = "0x6006C48")]
        [Address(RVA = "0x6E3210", Offset = "0x6E1C10", VA = "0x1806E3210")]
        public AmmoData(float startVelocity, float bulletMassGram, float bulletDiameterMilimeters, float ballisticCoefficientG1)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C48 token=0x6006C48 RVA=0x6E3210");
        }
    }

    [Token(Token = "0x2001036")]
    public struct BallisticData
    {
        [Token(Token = "0x40064CF")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x40064D0")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Velocity;

        [Token(Token = "0x6006C49")]
        [Address(RVA = "0x1B457C0", Offset = "0x1B441C0", VA = "0x181B457C0")]
        public BallisticData(Vector3 position, Vector3 velocity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C49 token=0x6006C49 RVA=0x1B457C0");
        }
    }

    [Token(Token = "0x2001037")]
    public struct MeasurementData
    {
        [Token(Token = "0x40064D1")]
        [FieldOffset(Offset = "0x0")]
        public float Distance;

        [Token(Token = "0x40064D2")]
        [FieldOffset(Offset = "0x4")]
        public float Velocity;

        [Token(Token = "0x40064D3")]
        [FieldOffset(Offset = "0x8")]
        public float Drop;

        [Token(Token = "0x6006C4A")]
        [Address(RVA = "0x6E30C0", Offset = "0x6E1AC0", VA = "0x1806E30C0")]
        public MeasurementData(float distance, float velocity, float drop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C4A token=0x6006C4A RVA=0x6E30C0");
        }
    }

    [Token(Token = "0x40064C8")]
    [FieldOffset(Offset = "0x0")]
    private static BallisticCalculatorToolCore instance;

    [Token(Token = "0x40064C9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private List<BallisticData> currentBallisticData__BackingField;

    [Token(Token = "0x40064CA")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private List<MeasurementData> currentMeasurementData__BackingField;

    [Token(Token = "0x1700107E")]
    public List<BallisticData> currentBallisticData
    {
        [Token(Token = "0x6006C3F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006C3F nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.currentBallisticData__BackingField;
        }
        [Token(Token = "0x6006C40")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C40 token=0x6006C40 RVA=0x700780"); }
    }

    [Token(Token = "0x1700107F")]
    public List<MeasurementData> currentMeasurementData
    {
        [Token(Token = "0x6006C41")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006C41 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.currentMeasurementData__BackingField;
        }
        [Token(Token = "0x6006C42")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C42 token=0x6006C42 RVA=0x759C30"); }
    }

    [Token(Token = "0x6006C43")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private BallisticCalculatorToolCore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C43 token=0x6006C43 RVA=0x6C2000");
    }

    [Token(Token = "0x6006C44")]
    [Address(RVA = "0x2180C60", Offset = "0x217F660", VA = "0x182180C60")]
    public static BallisticCalculatorToolCore getInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C44 token=0x6006C44 RVA=0x2180C60");
    }

    [Token(Token = "0x6006C45")]
    [Address(RVA = "0x2180D20", Offset = "0x217F720", VA = "0x182180D20")]
    private List<BallisticData> GetBallisticData(int shootingHeight, int shootingRangeLimit, AmmoData ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C45 token=0x6006C45 RVA=0x2180D20");
    }

    [Token(Token = "0x6006C46")]
    [Address(RVA = "0x2181630", Offset = "0x2180030", VA = "0x182181630")]
    private List<MeasurementData> TakeMeasurement(List<BallisticData> trajectory, int step, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C46 token=0x6006C46 RVA=0x2181630");
    }

    [Token(Token = "0x6006C47")]
    [Address(RVA = "0x2181AB0", Offset = "0x21804B0", VA = "0x182181AB0")]
    public void Calculate(int shootingHeight, int shootingRangeLimit, int measurementStep, AmmoData ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C47 token=0x6006C47 RVA=0x2181AB0");
    }
}
