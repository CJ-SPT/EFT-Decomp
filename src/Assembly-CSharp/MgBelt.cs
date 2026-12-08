// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BA0")]
public class MgBelt : MonoBehaviour
{
    [Token(Token = "0x2000BA1")]
    public class WaveInfo
    {
        [Token(Token = "0x40045B0")]
        [FieldOffset(Offset = "0x10")]
        public float Shift;

        [Token(Token = "0x40045B1")]
        [FieldOffset(Offset = "0x14")]
        public float Decay;

        [Token(Token = "0x40045B2")]
        public const float Cap = 3f;

        [Token(Token = "0x600528E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WaveInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600528E token=0x600528E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40045A0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BezierCurve Curve1;

    [Token(Token = "0x40045A1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _sleepCooldown;

    [Token(Token = "0x40045A2")]
    [FieldOffset(Offset = "0x30")]
    public Rigidbody[] KeyElemetns;

    [Token(Token = "0x40045A3")]
    [FieldOffset(Offset = "0x38")]
    public Collider[] KeyElementsColliders;

    [Token(Token = "0x40045A4")]
    [FieldOffset(Offset = "0x40")]
    public List<Transform> Links;

    [Token(Token = "0x40045A5")]
    [FieldOffset(Offset = "0x48")]
    public float WaveAmplitude;

    [Token(Token = "0x40045A6")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve AmplitudeCurve;

    [Token(Token = "0x40045A7")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve WeightCurve;

    [Token(Token = "0x40045A8")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<WaveInfo> _waves;

    [Token(Token = "0x40045A9")]
    [FieldOffset(Offset = "0x68")]
    private float _terminateTimer;

    [Token(Token = "0x40045AA")]
    [FieldOffset(Offset = "0x6C")]
    private bool _termination;

    [Token(Token = "0x40045AB")]
    [FieldOffset(Offset = "0x6D")]
    private bool _on;

    [Token(Token = "0x40045AC")]
    [FieldOffset(Offset = "0x70")]
    private Transform _beltPivot;

    [Token(Token = "0x40045AD")]
    [FieldOffset(Offset = "0x78")]
    private int _lastDisplayedElement;

    [Token(Token = "0x40045AE")]
    [FieldOffset(Offset = "0x7C")]
    private bool _isVisible;

    [Token(Token = "0x40045AF")]
    [FieldOffset(Offset = "0x7D")]
    private bool _physicsAlreadyRegistered;

    [Token(Token = "0x17000CC0")]
    public bool On
    {
        [Token(Token = "0x6005284")]
        [Address(RVA = "0x8F0EA0", Offset = "0x8EF8A0", VA = "0x1808F0EA0")]
        get
        {
            // Reimplemented token=0x06005284 nativeRVA=0x8F0EA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._on;
        }
        [Token(Token = "0x6005283")]
        [Address(RVA = "0x1EA8A10", Offset = "0x1EA7410", VA = "0x181EA8A10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005283 token=0x6005283 RVA=0x1EA8A10"); }
    }

    [Token(Token = "0x6005285")]
    [Address(RVA = "0x1EA8A90", Offset = "0x1EA7490", VA = "0x181EA8A90")]
    private void SetPhysicsPartsEnabled(bool isPhysicsEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005285 token=0x6005285 RVA=0x1EA8A90");
    }

    [Token(Token = "0x6005286")]
    [Address(RVA = "0x1EA8BD0", Offset = "0x1EA75D0", VA = "0x181EA8BD0")]
    public void SetVisible(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005286 token=0x6005286 RVA=0x1EA8BD0");
    }

    [Token(Token = "0x6005287")]
    [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
    public void SetPivotPoint(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005287 token=0x6005287 RVA=0x7228A0");
    }

    [Token(Token = "0x6005288")]
    [Address(RVA = "0x1EA8BF0", Offset = "0x1EA75F0", VA = "0x181EA8BF0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005288 token=0x6005288 RVA=0x1EA8BF0");
    }

    [Token(Token = "0x6005289")]
    [Address(RVA = "0x1EA9020", Offset = "0x1EA7A20", VA = "0x181EA9020")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005289 token=0x6005289 RVA=0x1EA9020");
    }

    [Token(Token = "0x600528A")]
    [Address(RVA = "0x1EA9EA0", Offset = "0x1EA88A0", VA = "0x181EA9EA0")]
    public void AddWave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600528A token=0x600528A RVA=0x1EA9EA0");
    }

    [Token(Token = "0x600528B")]
    [Address(RVA = "0x1EA9FC0", Offset = "0x1EA89C0", VA = "0x181EA9FC0")]
    public void DisplayAll(int displayElements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600528B token=0x600528B RVA=0x1EA9FC0");
    }

    [Token(Token = "0x600528C")]
    [Address(RVA = "0x1EAA1E0", Offset = "0x1EA8BE0", VA = "0x181EAA1E0")]
    public void DisplayDelta(int displayElements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600528C token=0x600528C RVA=0x1EAA1E0");
    }

    [Token(Token = "0x600528D")]
    [Address(RVA = "0x1EAA340", Offset = "0x1EA8D40", VA = "0x181EAA340")]
    public MgBelt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600528D token=0x600528D RVA=0x1EAA340");
    }
}
