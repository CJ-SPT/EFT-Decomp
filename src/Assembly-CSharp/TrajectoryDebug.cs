// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AA4")]
public class TrajectoryDebug : MonoBehaviour
{
    [Token(Token = "0x2000AA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400402C")]
        [FieldOffset(Offset = "0x10")]
        public string groupName;

        [Token(Token = "0x6004B15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B15 token=0x6004B15 RVA=0x6C2000");
        }

        [Token(Token = "0x6004B16")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAdd_003Eb__0(TrajectoryDebugPointsGroup p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B16 token=0x6004B16 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x400402B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<TrajectoryDebugPointsGroup> _points;

    [Token(Token = "0x17000BC8")]
    public List<TrajectoryDebugPointsGroup> Points
    {
        [Token(Token = "0x6004B0F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06004B0F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._points;
        }
    }

    [Token(Token = "0x6004B10")]
    [Address(RVA = "0x1E0E3F0", Offset = "0x1E0CDF0", VA = "0x181E0E3F0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B10 token=0x6004B10 RVA=0x1E0E3F0");
    }

    [Token(Token = "0x6004B11")]
    [Address(RVA = "0x1E0E460", Offset = "0x1E0CE60", VA = "0x181E0E460")]
    public void Add(string groupName, Vector3 point, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B11 token=0x6004B11 RVA=0x1E0E460");
    }

    [Token(Token = "0x6004B12")]
    [Address(RVA = "0x1E0E4F0", Offset = "0x1E0CEF0", VA = "0x181E0E4F0")]
    public void Add(string groupName, string label, Vector3 point, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B12 token=0x6004B12 RVA=0x1E0E4F0");
    }

    [Token(Token = "0x6004B13")]
    [Address(RVA = "0x1E0E710", Offset = "0x1E0D110", VA = "0x181E0E710")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B13 token=0x6004B13 RVA=0x1E0E710");
    }

    [Token(Token = "0x6004B14")]
    [Address(RVA = "0x1E0E880", Offset = "0x1E0D280", VA = "0x181E0E880")]
    public TrajectoryDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B14 token=0x6004B14 RVA=0x1E0E880");
    }
}
