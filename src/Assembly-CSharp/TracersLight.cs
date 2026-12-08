// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E5A")]
public class TracersLight : MonoBehaviour
{
    [Token(Token = "0x2000E5B")]
    private class TracerInfo
    {
        [Token(Token = "0x4005841")]
        [FieldOffset(Offset = "0x10")]
        public readonly Color BackCurrentTracerColor;

        [Token(Token = "0x4005842")]
        [FieldOffset(Offset = "0x20")]
        public readonly Color CurrentTracerColor;

        [Token(Token = "0x4005843")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 Direction;

        [Token(Token = "0x4005844")]
        [FieldOffset(Offset = "0x3C")]
        public readonly Vector3 PositionShift;

        [Token(Token = "0x4005845")]
        [FieldOffset(Offset = "0x48")]
        public readonly float SizePercent;

        [Token(Token = "0x4005846")]
        [FieldOffset(Offset = "0x4C")]
        public readonly float Speed;

        [Token(Token = "0x600617C")]
        [Address(RVA = "0x2036850", Offset = "0x2035250", VA = "0x182036850")]
        public TracerInfo(
            Vector3 positionShift,
            Vector3 direction,
            Color currentTracerColor,
            Color backCurrentTracerColor,
            float sizePercent,
            float speed
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600617C token=0x600617C RVA=0x2036850");
        }
    }

    [Token(Token = "0x4005833")]
    [FieldOffset(Offset = "0x20")]
    [ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
    public Color Color;

    [Token(Token = "0x4005834")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _maxFlyingTime;

    [Token(Token = "0x4005835")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _sizeTimeCurve;

    [Token(Token = "0x4005836")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _colorAlphaCurve;

    [Token(Token = "0x4005837")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _grenadeFlyingMaxTime;

    [Token(Token = "0x4005838")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _grenadeSizeCoef;

    [Token(Token = "0x4005839")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private MeshFilter _tracersMF;

    [Token(Token = "0x400583A")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _speedModifier;

    [Token(Token = "0x400583B")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _grenadeSpeedModifier;

    [Token(Token = "0x400583C")]
    [FieldOffset(Offset = "0x60")]
    private List<IBallisticsCalculator> _ballisticCalculators;

    [Token(Token = "0x400583D")]
    [FieldOffset(Offset = "0x68")]
    private List<TracerInfo> TracerInfos;

    [Token(Token = "0x400583E")]
    [FieldOffset(Offset = "0x70")]
    private bool _isMeshShouldBeCleared;

    [Token(Token = "0x400583F")]
    [FieldOffset(Offset = "0x71")]
    private bool _particlesIsDirty;

    [Token(Token = "0x4005840")]
    [FieldOffset(Offset = "0x0")]
    private static readonly float FIRSTSTEPMINSQRDISTANCE;

    [Token(Token = "0x6006171")]
    [Address(RVA = "0x2034B60", Offset = "0x2033560", VA = "0x182034B60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006171 token=0x6006171 RVA=0x2034B60");
    }

    [Token(Token = "0x6006172")]
    [Address(RVA = "0x2034C20", Offset = "0x2033620", VA = "0x182034C20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006172 token=0x6006172 RVA=0x2034C20");
    }

    [Token(Token = "0x6006173")]
    [Address(RVA = "0x2034C90", Offset = "0x2033690", VA = "0x182034C90")]
    private void WorkCycle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006173 token=0x6006173 RVA=0x2034C90");
    }

    [Token(Token = "0x6006174")]
    [Address(RVA = "0x2034F80", Offset = "0x2033980", VA = "0x182034F80")]
    private void ProcessShots(IBallisticsCalculator ballisticsCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006174 token=0x6006174 RVA=0x2034F80");
    }

    [Token(Token = "0x6006175")]
    [Address(RVA = "0x2035160", Offset = "0x2033B60", VA = "0x182035160")]
    private void CreateTracer(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006175 token=0x6006175 RVA=0x2035160");
    }

    [Token(Token = "0x6006176")]
    [Address(RVA = "0x20354B0", Offset = "0x2033EB0", VA = "0x1820354B0")]
    private void CreateShotTracer(Shot shot, Vector3 p0, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006176 token=0x6006176 RVA=0x20354B0");
    }

    [Token(Token = "0x6006177")]
    [Address(RVA = "0x20357C0", Offset = "0x20341C0", VA = "0x1820357C0")]
    private void CreateGrenadeTracer(Shot shot, Vector3 p0, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006177 token=0x6006177 RVA=0x20357C0");
    }

    [Token(Token = "0x6006178")]
    [Address(RVA = "0x2035A50", Offset = "0x2034450", VA = "0x182035A50")]
    private void UpdateTracers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006178 token=0x6006178 RVA=0x2035A50");
    }

    [Token(Token = "0x6006179")]
    [Address(RVA = "0x2036770", Offset = "0x2035170", VA = "0x182036770")]
    private void ClearTracersMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006179 token=0x6006179 RVA=0x2036770");
    }

    [Token(Token = "0x600617A")]
    [Address(RVA = "0x20367A0", Offset = "0x20351A0", VA = "0x1820367A0")]
    public TracersLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600617A token=0x600617A RVA=0x20367A0");
    }

    [Token(Token = "0x600617B")]
    [Address(RVA = "0x2036810", Offset = "0x2035210", VA = "0x182036810")]
    static TracersLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600617B token=0x600617B RVA=0x2036810");
    }
}
