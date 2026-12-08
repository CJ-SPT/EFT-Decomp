// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.MovingPlatforms;

[Token(Token = "0x20033B2")]
public class Carriage : MovingPlatform
{
    [Token(Token = "0x20033B3")]
    public enum CarriageMoveType
    {
        [Token(Token = "0x401093E")]
        LegacyBySelfRoute,

        [Token(Token = "0x401093F")]
        BasedOnLocomotivePos,
    }

    [Serializable]
    [Token(Token = "0x20033B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010940")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010941")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Keyframe, float> _003C_003E9__33_0;

        [Token(Token = "0x60139CB")]
        [Address(RVA = "0x1276770", Offset = "0x1275170", VA = "0x181276770")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139CB token=0x60139CB RVA=0x1276770");
        }

        [Token(Token = "0x60139CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139CC token=0x60139CC RVA=0x6C2000");
        }

        [Token(Token = "0x60139CD")]
        [Address(RVA = "0x1276810", Offset = "0x1275210", VA = "0x181276810")]
        internal float _003CLegacyPlaceAtEndPosition_003Eb__33_0(Keyframe x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139CD token=0x60139CD RVA=0x1276810");
        }
    }

    [Token(Token = "0x401092C")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _suspensionStiffness;

    [Token(Token = "0x401092D")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private Vector2 _suspension;

    [Token(Token = "0x401092E")]
    [FieldOffset(Offset = "0xF4")]
    [SerializeField]
    private float _shiftDelta;

    [Token(Token = "0x401092F")]
    [FieldOffset(Offset = "0xF8")]
    public CarriageMoveType carriageMoveType;

    [Token(Token = "0x4010930")]
    [FieldOffset(Offset = "0x100")]
    public Locomotive Locomotive;

    [Token(Token = "0x4010931")]
    [FieldOffset(Offset = "0x108")]
    public Vector3 LocomotivePivot;

    [Token(Token = "0x4010932")]
    [FieldOffset(Offset = "0x114")]
    public Vector3 LocalPivot;

    [Token(Token = "0x4010933")]
    [FieldOffset(Offset = "0x120")]
    [Header("Trailer shift and jitter")]
    [Tooltip("Смещение вагона относительно локомотива")]
    public float Shift;

    [Token(Token = "0x4010934")]
    [FieldOffset(Offset = "0x124")]
    [Tooltip("Диапозон тряски вагона назад/вперед")]
    public Vector3 ShiftRange;

    [Token(Token = "0x4010935")]
    [FieldOffset(Offset = "0x130")]
    [Tooltip("Объект в направлении которого вагон смотрит (локомотив или след. вагон)")]
    public Transform RotationTarget;

    [Token(Token = "0x4010936")]
    [FieldOffset(Offset = "0x138")]
    [Tooltip("Смещение вагона, использовать чтобы выровнять его (менять крайне аккуратно)")]
    public Vector3 CarriagePosOffset;

    [Token(Token = "0x4010937")]
    [FieldOffset(Offset = "0x148")]
    private Transform _parentPlatform;

    [Token(Token = "0x4010938")]
    [FieldOffset(Offset = "0x150")]
    private float _currentShift;

    [Token(Token = "0x4010939")]
    [FieldOffset(Offset = "0x154")]
    private Vector2 _shiftRange;

    [Token(Token = "0x401093A")]
    [FieldOffset(Offset = "0x15C")]
    private float _shiftT;

    [Token(Token = "0x401093B")]
    [FieldOffset(Offset = "0x160")]
    private bool _shiftReverse;

    [Token(Token = "0x401093C")]
    [FieldOffset(Offset = "0x164")]
    private float _jitterRnd;

    [Token(Token = "0x170032F3")]
    public override Vector3[] CachedDirections
    {
        [Token(Token = "0x60139BE")]
        [Address(RVA = "0x12739F0", Offset = "0x12723F0", VA = "0x1812739F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BE token=0x60139BE RVA=0x12739F0"); }
    }

    [Token(Token = "0x170032F4")]
    public override float CurveApproxLength
    {
        [Token(Token = "0x60139BF")]
        [Address(RVA = "0x1273A20", Offset = "0x1272420", VA = "0x181273A20", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139BF token=0x60139BF RVA=0x1273A20"); }
    }

    [Token(Token = "0x170032F5")]
    public override BezierSpline Spline
    {
        [Token(Token = "0x60139C0")]
        [Address(RVA = "0x1273A50", Offset = "0x1272450", VA = "0x181273A50", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C0 token=0x60139C0 RVA=0x1273A50"); }
    }

    [Token(Token = "0x170032F6")]
    public Transform ParentPlatform
    {
        [Token(Token = "0x60139C1")]
        [Address(RVA = "0x1273A80", Offset = "0x1272480", VA = "0x181273A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C1 token=0x60139C1 RVA=0x1273A80"); }
    }

    [Token(Token = "0x60139C2")]
    [Address(RVA = "0x1273D10", Offset = "0x1272710", VA = "0x181273D10", Slot = "14")]
    public override void Init(DateTime depart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C2 token=0x60139C2 RVA=0x1273D10");
    }

    [Token(Token = "0x60139C3")]
    [Address(RVA = "0x1273E60", Offset = "0x1272860", VA = "0x181273E60", Slot = "18")]
    public override void Move(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C3 token=0x60139C3 RVA=0x1273E60");
    }

    [Token(Token = "0x60139C4")]
    [Address(RVA = "0x12740D0", Offset = "0x1272AD0", VA = "0x1812740D0")]
    private void RefreshPositionBasedOnRoute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C4 token=0x60139C4 RVA=0x12740D0");
    }

    [Token(Token = "0x60139C5")]
    [Address(RVA = "0x1274900", Offset = "0x1273300", VA = "0x181274900")]
    private void RefreshPositionBasedOnLoco(float currentDistance, float locomotiveDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C5 token=0x60139C5 RVA=0x1274900");
    }

    [Token(Token = "0x60139C6")]
    [Address(RVA = "0x1275720", Offset = "0x1274120", VA = "0x181275720", Slot = "16")]
    [ContextMenu("Start_Position")]
    public override void PlaceAtStartPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C6 token=0x60139C6 RVA=0x1275720");
    }

    [Token(Token = "0x60139C7")]
    [Address(RVA = "0x12757B0", Offset = "0x12741B0", VA = "0x1812757B0", Slot = "17")]
    [ContextMenu("End_Position")]
    public override void PlaceAtEndPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C7 token=0x60139C7 RVA=0x12757B0");
    }

    [Token(Token = "0x60139C8")]
    [Address(RVA = "0x1275900", Offset = "0x1274300", VA = "0x181275900")]
    private void LegacyPlaceAtStartPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C8 token=0x60139C8 RVA=0x1275900");
    }

    [Token(Token = "0x60139C9")]
    [Address(RVA = "0x1275F50", Offset = "0x1274950", VA = "0x181275F50")]
    private void LegacyPlaceAtEndPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139C9 token=0x60139C9 RVA=0x1275F50");
    }

    [Token(Token = "0x60139CA")]
    [Address(RVA = "0x1276720", Offset = "0x1275120", VA = "0x181276720")]
    public Carriage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060139CA token=0x60139CA RVA=0x1276720");
    }
}
