// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000AA6")]
public class TrajectoryDebugPoints
{
    [Token(Token = "0x400402D")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string _label;

    [Token(Token = "0x400402E")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<Vector3> Points;

    [Token(Token = "0x400402F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<float> Times;

    [Token(Token = "0x4004030")]
    [FieldOffset(Offset = "0x28")]
    public int Count;

    [Token(Token = "0x17000BC9")]
    public string Label
    {
        [Token(Token = "0x6004B17")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06004B17 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x17000BCA")]
    public float MinTime
    {
        [Token(Token = "0x6004B18")]
        [Address(RVA = "0x1E0E980", Offset = "0x1E0D380", VA = "0x181E0E980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B18 token=0x6004B18 RVA=0x1E0E980"); }
    }

    [Token(Token = "0x17000BCB")]
    public float MaxTime
    {
        [Token(Token = "0x6004B19")]
        [Address(RVA = "0x1E0EA10", Offset = "0x1E0D410", VA = "0x181E0EA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B19 token=0x6004B19 RVA=0x1E0EA10"); }
    }

    [Token(Token = "0x6004B1A")]
    [Address(RVA = "0x1E0EAB0", Offset = "0x1E0D4B0", VA = "0x181E0EAB0")]
    public TrajectoryDebugPoints(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B1A token=0x6004B1A RVA=0x1E0EAB0");
    }

    [Token(Token = "0x6004B1B")]
    [Address(RVA = "0x1E0EC80", Offset = "0x1E0D680", VA = "0x181E0EC80")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B1B token=0x6004B1B RVA=0x1E0EC80");
    }

    [Token(Token = "0x6004B1C")]
    [Address(RVA = "0x1E0ECD0", Offset = "0x1E0D6D0", VA = "0x181E0ECD0")]
    public void AddPoint(Vector3 point, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B1C token=0x6004B1C RVA=0x1E0ECD0");
    }

    [Token(Token = "0x6004B1D")]
    [Address(RVA = "0x1E0EE20", Offset = "0x1E0D820", VA = "0x181E0EE20")]
    public void Draw(bool isDraw, Color color, Vector3 offset, float radius, float minTime, float maxTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B1D token=0x6004B1D RVA=0x1E0EE20");
    }
}
