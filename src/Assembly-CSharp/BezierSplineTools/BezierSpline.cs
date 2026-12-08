// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Vehicle;
using Il2CppDummyDll;
using UnityEngine;

namespace BezierSplineTools;

[Token(Token = "0x200139D")]
public class BezierSpline : MonoBehaviour
{
    [Token(Token = "0x200139E")]
    public delegate void SelectedSplineEvent(PathSpline spline);

    [Token(Token = "0x200139F")]
    public delegate void DeselectedSplineEvent(PathSpline spline);

    [Token(Token = "0x4007859")]
    [FieldOffset(Offset = "0x20")]
    public SelectedSplineEvent SplineSelectedEvent;

    [Token(Token = "0x400785A")]
    [FieldOffset(Offset = "0x28")]
    public DeselectedSplineEvent SplineDeselectedEvent;

    [Token(Token = "0x400785B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Vector3[] points;

    [Token(Token = "0x400785C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BezierControlPointMode[] modes;

    [Token(Token = "0x400785D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool loop;

    [Token(Token = "0x400785E")]
    [FieldOffset(Offset = "0x48")]
    private List<float> _curvesLengthCache;

    [Token(Token = "0x400785F")]
    [FieldOffset(Offset = "0x50")]
    private float _totalCurvesLength;

    [Token(Token = "0x170012C8")]
    public Vector3[] Points
    {
        [Token(Token = "0x6007F06")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06007F06 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.points;
        }
    }

    [Token(Token = "0x170012C9")]
    public bool Loop
    {
        [Token(Token = "0x6007F07")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x06007F07 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.loop;
        }
        [Token(Token = "0x6007F08")]
        [Address(RVA = "0x231C750", Offset = "0x231B150", VA = "0x18231C750")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F08 token=0x6007F08 RVA=0x231C750"); }
    }

    [Token(Token = "0x170012CA")]
    public int ControlPointCount
    {
        [Token(Token = "0x6007F09")]
        [Address(RVA = "0x231C7D0", Offset = "0x231B1D0", VA = "0x18231C7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F09 token=0x6007F09 RVA=0x231C7D0"); }
    }

    [Token(Token = "0x170012CB")]
    public int CurveCount
    {
        [Token(Token = "0x6007F10")]
        [Address(RVA = "0x231D2C0", Offset = "0x231BCC0", VA = "0x18231D2C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F10 token=0x6007F10 RVA=0x231D2C0"); }
    }

    [Token(Token = "0x6007F0A")]
    [Address(RVA = "0x231C7F0", Offset = "0x231B1F0", VA = "0x18231C7F0")]
    public Vector3 GetControlPoint(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0A token=0x6007F0A RVA=0x231C7F0");
    }

    [Token(Token = "0x6007F0B")]
    [Address(RVA = "0x231C840", Offset = "0x231B240", VA = "0x18231C840")]
    public float ClosestTimeOnBezier(Vector3 aP, float min, float step, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0B token=0x6007F0B RVA=0x231C840");
    }

    [Token(Token = "0x6007F0C")]
    [Address(RVA = "0x231CAC0", Offset = "0x231B4C0", VA = "0x18231CAC0")]
    public void SetControlPoint(int index, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0C token=0x6007F0C RVA=0x231CAC0");
    }

    [Token(Token = "0x6007F0D")]
    [Address(RVA = "0x231CE30", Offset = "0x231B830", VA = "0x18231CE30")]
    public BezierControlPointMode GetControlPointMode(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0D token=0x6007F0D RVA=0x231CE30");
    }

    [Token(Token = "0x6007F0E")]
    [Address(RVA = "0x231CE70", Offset = "0x231B870", VA = "0x18231CE70")]
    public void SetControlPointMode(int index, BezierControlPointMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0E token=0x6007F0E RVA=0x231CE70");
    }

    [Token(Token = "0x6007F0F")]
    [Address(RVA = "0x231CF20", Offset = "0x231B920", VA = "0x18231CF20")]
    private void EnforceMode(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F0F token=0x6007F0F RVA=0x231CF20");
    }

    [Token(Token = "0x6007F11")]
    [Address(RVA = "0x231D2F0", Offset = "0x231BCF0", VA = "0x18231D2F0")]
    public Vector3 GetPoint(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F11 token=0x6007F11 RVA=0x231D2F0");
    }

    [Token(Token = "0x6007F12")]
    [Address(RVA = "0x231D2F0", Offset = "0x231BCF0", VA = "0x18231D2F0")]
    public Vector3 GetPointByOneSpeed(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F12 token=0x6007F12 RVA=0x231D2F0");
    }

    [Token(Token = "0x6007F13")]
    [Address(RVA = "0x231D670", Offset = "0x231C070", VA = "0x18231D670")]
    public Vector3 GetVelocity(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F13 token=0x6007F13 RVA=0x231D670");
    }

    [Token(Token = "0x6007F14")]
    [Address(RVA = "0x231DAE0", Offset = "0x231C4E0", VA = "0x18231DAE0")]
    public Tuple<Vector3, Vector3> GetPointAndDirection(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F14 token=0x6007F14 RVA=0x231DAE0");
    }

    [Token(Token = "0x6007F15")]
    [Address(RVA = "0x231E240", Offset = "0x231CC40", VA = "0x18231E240")]
    public Vector3 GetDirection(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F15 token=0x6007F15 RVA=0x231E240");
    }

    [Token(Token = "0x6007F16")]
    [Address(RVA = "0x231E2F0", Offset = "0x231CCF0", VA = "0x18231E2F0")]
    public void AddCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F16 token=0x6007F16 RVA=0x231E2F0");
    }

    [Token(Token = "0x6007F17")]
    [Address(RVA = "0x231E550", Offset = "0x231CF50", VA = "0x18231E550")]
    public void AddCurveNearPoint(int pointIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F17 token=0x6007F17 RVA=0x231E550");
    }

    [Token(Token = "0x6007F18")]
    [Address(RVA = "0x231EA80", Offset = "0x231D480", VA = "0x18231EA80")]
    public void AddCurveToStartLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F18 token=0x6007F18 RVA=0x231EA80");
    }

    [Token(Token = "0x6007F19")]
    [Address(RVA = "0x231EF30", Offset = "0x231D930", VA = "0x18231EF30")]
    public void AddCurve(Vector3 position, bool toEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F19 token=0x6007F19 RVA=0x231EF30");
    }

    [Token(Token = "0x6007F1A")]
    [Address(RVA = "0x231F190", Offset = "0x231DB90", VA = "0x18231F190")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F1A token=0x6007F1A RVA=0x231F190");
    }

    [Token(Token = "0x6007F1B")]
    [Address(RVA = "0x231F340", Offset = "0x231DD40", VA = "0x18231F340")]
    public void CreateCurvesLengthCache(float sensitivity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F1B token=0x6007F1B RVA=0x231F340");
    }

    [Token(Token = "0x6007F1C")]
    [Address(RVA = "0x231F4A0", Offset = "0x231DEA0", VA = "0x18231F4A0")]
    private float GetCurveLengthApproximately(int index, float sensitivity, ref float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F1C token=0x6007F1C RVA=0x231F4A0");
    }

    [Token(Token = "0x6007F1D")]
    [Address(RVA = "0x231F670", Offset = "0x231E070", VA = "0x18231F670")]
    public float GetLengthApproximately(float sensitivity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F1D token=0x6007F1D RVA=0x231F670");
    }

    [Token(Token = "0x6007F1E")]
    [Address(RVA = "0x231F720", Offset = "0x231E120", VA = "0x18231F720")]
    private Vector3 GetCurvePoint(int index, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F1E token=0x6007F1E RVA=0x231F720");
    }

    [Token(Token = "0x6007F1F")]
    [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
    public float GetLengthFromChache()
    {
        // Reimplemented token=0x06007F1F nativeRVA=0x8613C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._totalCurvesLength;
    }

    [Token(Token = "0x6007F20")]
    [Address(RVA = "0x231FA30", Offset = "0x231E430", VA = "0x18231FA30")]
    private void GetCurveIndexAndTime(float t, out int index, out float curveTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F20 token=0x6007F20 RVA=0x231FA30");
    }

    [Token(Token = "0x6007F21")]
    [Address(RVA = "0x231FB80", Offset = "0x231E580", VA = "0x18231FB80")]
    public Vector3 GetPointForBackwardsHomogeneousMovement(
        float currentDistance,
        float targetDistance,
        float precision,
        ref float currentTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F21 token=0x6007F21 RVA=0x231FB80");
    }

    [Token(Token = "0x6007F22")]
    [Address(RVA = "0x2320050", Offset = "0x231EA50", VA = "0x182320050")]
    public Vector3 GetPointForHomogeneousMovement(float currentDistance, float targetDistance, float precision, ref float currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F22 token=0x6007F22 RVA=0x2320050");
    }

    [Token(Token = "0x6007F23")]
    [Address(RVA = "0x23205E0", Offset = "0x231EFE0", VA = "0x1823205E0")]
    public Vector3 GetPointWithCurvesLengthCache(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F23 token=0x6007F23 RVA=0x23205E0");
    }

    [Token(Token = "0x6007F24")]
    [Address(RVA = "0x2320930", Offset = "0x231F330", VA = "0x182320930")]
    public Vector3 GetVelocityWithCurvesLengthCache(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F24 token=0x6007F24 RVA=0x2320930");
    }

    [Token(Token = "0x6007F25")]
    [Address(RVA = "0x2320D40", Offset = "0x231F740", VA = "0x182320D40")]
    public Vector3 GetDirectionWithCurvesLengthCache(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F25 token=0x6007F25 RVA=0x2320D40");
    }

    [Token(Token = "0x6007F26")]
    [Address(RVA = "0x2320DF0", Offset = "0x231F7F0", VA = "0x182320DF0")]
    public void DeletePoint(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F26 token=0x6007F26 RVA=0x2320DF0");
    }

    [Token(Token = "0x6007F27")]
    [Address(RVA = "0x2320F80", Offset = "0x231F980", VA = "0x182320F80")]
    public BezierSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007F27 token=0x6007F27 RVA=0x2320F80");
    }
}
