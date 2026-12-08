// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E3F")]
[ExecuteInEditMode]
public class MuzzleSmoke : MonoBehaviour
{
    [Token(Token = "0x2000E40")]
    private class Point
    {
        [Token(Token = "0x400570D")]
        [FieldOffset(Offset = "0x10")]
        public bool SkipProcess;

        [Token(Token = "0x400570E")]
        [FieldOffset(Offset = "0x14")]
        public Vector3 Position;

        [Token(Token = "0x400570F")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 Velocity;

        [Token(Token = "0x4005710")]
        [FieldOffset(Offset = "0x2C")]
        public Vector3 Turbulence;

        [Token(Token = "0x4005711")]
        [FieldOffset(Offset = "0x38")]
        public Vector3 Direction;

        [Token(Token = "0x4005712")]
        [FieldOffset(Offset = "0x44")]
        public Color32 Color;

        [Token(Token = "0x4005713")]
        [FieldOffset(Offset = "0x48")]
        public float Diffusion;

        [Token(Token = "0x4005714")]
        [FieldOffset(Offset = "0x4C")]
        public float YUv;

        [Token(Token = "0x60060F0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Point()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060F0 token=0x60060F0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40056EB")]
    [FieldOffset(Offset = "0x20")]
    public Material Material;

    [Token(Token = "0x40056EC")]
    [FieldOffset(Offset = "0x28")]
    public float SmokeEnd;

    [Token(Token = "0x40056ED")]
    [FieldOffset(Offset = "0x2C")]
    public float BrakeDistance;

    [Token(Token = "0x40056EE")]
    [FieldOffset(Offset = "0x30")]
    [Space(8f)]
    public float DragValue;

    [Token(Token = "0x40056EF")]
    [FieldOffset(Offset = "0x34")]
    public float Gravity;

    [Token(Token = "0x40056F0")]
    [FieldOffset(Offset = "0x38")]
    public float SmokeVelocity;

    [Token(Token = "0x40056F1")]
    [FieldOffset(Offset = "0x3C")]
    [Space(8f)]
    public float TurbulenceDensity;

    [Token(Token = "0x40056F2")]
    [FieldOffset(Offset = "0x40")]
    public float TurbulenceIntensity;

    [Token(Token = "0x40056F3")]
    [FieldOffset(Offset = "0x44")]
    [Space(8f)]
    public float SmokeDiffusionBySmokeVelocity;

    [Token(Token = "0x40056F4")]
    [FieldOffset(Offset = "0x48")]
    [Header("Driven By Muzzle Speed")]
    public float MuzzleSpeedMultiplier;

    [Token(Token = "0x40056F5")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve SpeedTurbulenceDensity;

    [Token(Token = "0x40056F6")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve SpeedTurbulenceStrength;

    [Token(Token = "0x40056F7")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve SpeedSmokeStrength;

    [Token(Token = "0x40056F8")]
    [FieldOffset(Offset = "0x68")]
    public AnimationCurve SpeedStartDiffusion;

    [Token(Token = "0x40056F9")]
    [FieldOffset(Offset = "0x70")]
    [Header("Driven By Time")]
    public AnimationCurve Smoke;

    [Token(Token = "0x40056FA")]
    [FieldOffset(Offset = "0x78")]
    public float SmokeStrength;

    [Token(Token = "0x40056FB")]
    [FieldOffset(Offset = "0x7C")]
    public float SmokeLength;

    [Token(Token = "0x40056FC")]
    [FieldOffset(Offset = "0x80")]
    public float SmokeLengthRandomness;

    [Token(Token = "0x40056FD")]
    [FieldOffset(Offset = "0x84")]
    public float SmokeIncreasingByShot;

    [Token(Token = "0x40056FE")]
    [FieldOffset(Offset = "0x88")]
    public float ShotFactorDropTime;

    [Token(Token = "0x40056FF")]
    [FieldOffset(Offset = "0x8C")]
    private float ShotFactor;

    [Token(Token = "0x4005700")]
    [FieldOffset(Offset = "0x90")]
    private Transform _cachedTransform;

    [Token(Token = "0x4005701")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private bool Destroyed__BackingField;

    [Token(Token = "0x4005702")]
    [FieldOffset(Offset = "0x9C")]
    private float _smoking;

    [Token(Token = "0x4005703")]
    [FieldOffset(Offset = "0xA0")]
    private LinkedList<Point> _points;

    [Token(Token = "0x4005704")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _pos;

    [Token(Token = "0x4005705")]
    [FieldOffset(Offset = "0xB4")]
    private Vector3 _lastPos;

    [Token(Token = "0x4005706")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _velocity;

    [Token(Token = "0x4005707")]
    [FieldOffset(Offset = "0xCC")]
    private float _velocityMag;

    [Token(Token = "0x4005708")]
    [FieldOffset(Offset = "0xD0")]
    private int _lastYUv;

    [Token(Token = "0x4005709")]
    [FieldOffset(Offset = "0xD4")]
    private float _sqrBrakeDistance;

    [Token(Token = "0x400570A")]
    [FieldOffset(Offset = "0xD8")]
    private float _turPos;

    [Token(Token = "0x400570B")]
    [FieldOffset(Offset = "0xDC")]
    private float _smokeLength;

    [Token(Token = "0x400570C")]
    [FieldOffset(Offset = "0xE0")]
    private int _pointsCount;

    [Token(Token = "0x17000EF5")]
    public bool Destroyed
    {
        [Token(Token = "0x60060E1")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060060E1 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Destroyed__BackingField;
        }
        [Token(Token = "0x60060E2")]
        [Address(RVA = "0x72C1D0", Offset = "0x72ABD0", VA = "0x18072C1D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060060E2 nativeRVA=0x72C1D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Destroyed__BackingField = value;
        }
    }

    [Token(Token = "0x60060E3")]
    [Address(RVA = "0x2022E40", Offset = "0x2021840", VA = "0x182022E40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E3 token=0x60060E3 RVA=0x2022E40");
    }

    [Token(Token = "0x60060E4")]
    [Address(RVA = "0x2022EC0", Offset = "0x20218C0", VA = "0x182022EC0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E4 token=0x60060E4 RVA=0x2022EC0");
    }

    [Token(Token = "0x60060E5")]
    [Address(RVA = "0x2022EE0", Offset = "0x20218E0", VA = "0x182022EE0")]
    public void LateUpdateValues(Camera cam, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E5 token=0x60060E5 RVA=0x2022EE0");
    }

    [Token(Token = "0x60060E6")]
    [Address(RVA = "0x2023340", Offset = "0x2021D40", VA = "0x182023340")]
    private void OnRenderObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E6 token=0x60060E6 RVA=0x2023340");
    }

    [Token(Token = "0x60060E7")]
    [Address(RVA = "0x2023570", Offset = "0x2021F70", VA = "0x182023570")]
    private void StartSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E7 token=0x60060E7 RVA=0x2023570");
    }

    [Token(Token = "0x60060E8")]
    [Address(RVA = "0x2023610", Offset = "0x2022010", VA = "0x182023610")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E8 token=0x60060E8 RVA=0x2023610");
    }

    [Token(Token = "0x60060E9")]
    [Address(RVA = "0x2023760", Offset = "0x2022160", VA = "0x182023760")]
    public void Shot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060E9 token=0x60060E9 RVA=0x2023760");
    }

    [Token(Token = "0x60060EA")]
    [Address(RVA = "0x2023840", Offset = "0x2022240", VA = "0x182023840")]
    private void InitializePoints(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060EA token=0x60060EA RVA=0x2023840");
    }

    [Token(Token = "0x60060EB")]
    [Address(RVA = "0x20241A0", Offset = "0x2022BA0", VA = "0x1820241A0")]
    private static float GetRnd(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060EB token=0x60060EB RVA=0x20241A0");
    }

    [Token(Token = "0x60060EC")]
    [Address(RVA = "0x20242D0", Offset = "0x2022CD0", VA = "0x1820242D0")]
    private void CreatePoint(float velocity, bool skipProcess = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060EC token=0x60060EC RVA=0x20242D0");
    }

    [Token(Token = "0x60060ED")]
    [Address(RVA = "0x2024460", Offset = "0x2022E60", VA = "0x182024460")]
    private void ProcessPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060ED token=0x60060ED RVA=0x2024460");
    }

    [Token(Token = "0x60060EE")]
    [Address(RVA = "0x2024780", Offset = "0x2023180", VA = "0x182024780")]
    private void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060EE token=0x60060EE RVA=0x2024780");
    }

    [Token(Token = "0x60060EF")]
    [Address(RVA = "0x2024FC0", Offset = "0x20239C0", VA = "0x182024FC0")]
    public MuzzleSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060EF token=0x60060EF RVA=0x2024FC0");
    }
}
