// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AE2")]
public class Gag
{
    [Token(Token = "0x40041BA")]
    private const float MIN_RADIUS_INTERPOLATION_DISTANCE = 5f;

    [Token(Token = "0x40041BB")]
    private const float MIN_RADIUS_INTERPOLATION_DISTANCE_SQR = 25f;

    [Token(Token = "0x40041BC")]
    private const float DISTANCE_TOWARDS_PLAYER = 0.2f;

    [Token(Token = "0x40041BD")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Position;

    [Token(Token = "0x40041BE")]
    [FieldOffset(Offset = "0x20")]
    public double EndTime;

    [Token(Token = "0x40041BF")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _radius;

    [Token(Token = "0x40041C0")]
    [FieldOffset(Offset = "0x30")]
    private float _rolloff;

    [Token(Token = "0x40041C1")]
    [FieldOffset(Offset = "0x34")]
    private float _sqrRolloff;

    [Token(Token = "0x17000BEB")]
    public bool IsActive
    {
        [Token(Token = "0x6004CA5")]
        [Address(RVA = "0x1E2F680", Offset = "0x1E2E080", VA = "0x181E2F680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CA5 token=0x6004CA5 RVA=0x1E2F680"); }
    }

    [Token(Token = "0x17000BEC")]
    public Vector2 Radius
    {
        [Token(Token = "0x6004CA6")]
        [Address(RVA = "0xFCDC30", Offset = "0xFCC630", VA = "0x180FCDC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CA6 token=0x6004CA6 RVA=0xFCDC30"); }
        [Token(Token = "0x6004CA7")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CA7 token=0x6004CA7 RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x17000BED")]
    public float Rolloff
    {
        [Token(Token = "0x6004CA8")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06004CA8 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rolloff;
        }
        [Token(Token = "0x6004CA9")]
        [Address(RVA = "0x1E2F6E0", Offset = "0x1E2E0E0", VA = "0x181E2F6E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CA9 token=0x6004CA9 RVA=0x1E2F6E0"); }
    }

    [Token(Token = "0x6004CAA")]
    [Address(RVA = "0x1E2F700", Offset = "0x1E2E100", VA = "0x181E2F700")]
    public bool IsChoked(Vector3 newPosition, Vector3 listener, float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAA token=0x6004CAA RVA=0x1E2F700");
    }

    [Token(Token = "0x6004CAB")]
    [Address(RVA = "0x1E2FA50", Offset = "0x1E2E450", VA = "0x181E2FA50")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAB token=0x6004CAB RVA=0x1E2FA50");
    }

    [Token(Token = "0x6004CAC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Gag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CAC token=0x6004CAC RVA=0x6C2000");
    }
}
