// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000AA7")]
public class TrajectoryDebugPointsGroup
{
    [Token(Token = "0x2000AA8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x400403C")]
        [FieldOffset(Offset = "0x10")]
        public string label;

        [Token(Token = "0x6004B29")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B29 token=0x6004B29 RVA=0x6C2000");
        }

        [Token(Token = "0x6004B2A")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAdd_003Eb__0(TrajectoryDebugPoints p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2A token=0x6004B2A RVA=0x966AF0");
        }
    }

    [Token(Token = "0x4004031")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    protected string _label;

    [Token(Token = "0x4004032")]
    [FieldOffset(Offset = "0x18")]
    public bool IsDraw;

    [Token(Token = "0x4004033")]
    [FieldOffset(Offset = "0x1C")]
    public Color Color;

    [Token(Token = "0x4004034")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Offset;

    [Token(Token = "0x4004035")]
    [FieldOffset(Offset = "0x38")]
    public float Radius;

    [Token(Token = "0x4004036")]
    [FieldOffset(Offset = "0x40")]
    private List<Color> _colors;

    [Token(Token = "0x4004037")]
    [FieldOffset(Offset = "0x0")]
    private static int _colorIndex;

    [Token(Token = "0x4004038")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    protected List<TrajectoryDebugPoints> _points;

    [Token(Token = "0x4004039")]
    [FieldOffset(Offset = "0x50")]
    public int ActivePointsIndex;

    [Token(Token = "0x400403A")]
    [FieldOffset(Offset = "0x54")]
    public float MinTime;

    [Token(Token = "0x400403B")]
    [FieldOffset(Offset = "0x58")]
    public float MaxTime;

    [Token(Token = "0x17000BCC")]
    public string Label
    {
        [Token(Token = "0x6004B1E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06004B1E nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x17000BCD")]
    public List<TrajectoryDebugPoints> Points
    {
        [Token(Token = "0x6004B1F")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06004B1F nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._points;
        }
    }

    [Token(Token = "0x17000BCE")]
    public TrajectoryDebugPoints List
    {
        [Token(Token = "0x6004B20")]
        [Address(RVA = "0x1E0F200", Offset = "0x1E0DC00", VA = "0x181E0F200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B20 token=0x6004B20 RVA=0x1E0F200"); }
    }

    [Token(Token = "0x17000BCF")]
    public float MinTimeLimit
    {
        [Token(Token = "0x6004B21")]
        [Address(RVA = "0x1E0F290", Offset = "0x1E0DC90", VA = "0x181E0F290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B21 token=0x6004B21 RVA=0x1E0F290"); }
    }

    [Token(Token = "0x17000BD0")]
    public float MaxTimeLimit
    {
        [Token(Token = "0x6004B22")]
        [Address(RVA = "0x1E0F450", Offset = "0x1E0DE50", VA = "0x181E0F450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B22 token=0x6004B22 RVA=0x1E0F450"); }
    }

    [Token(Token = "0x6004B23")]
    [Address(RVA = "0x1E0F590", Offset = "0x1E0DF90", VA = "0x181E0F590")]
    public TrajectoryDebugPointsGroup(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B23 token=0x6004B23 RVA=0x1E0F590");
    }

    [Token(Token = "0x6004B24")]
    [Address(RVA = "0x1E0FC00", Offset = "0x1E0E600", VA = "0x181E0FC00")]
    public string[] GetElementsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B24 token=0x6004B24 RVA=0x1E0FC00");
    }

    [Token(Token = "0x6004B25")]
    [Address(RVA = "0x1E0FEC0", Offset = "0x1E0E8C0", VA = "0x181E0FEC0")]
    protected Color NextColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B25 token=0x6004B25 RVA=0x1E0FEC0");
    }

    [Token(Token = "0x6004B26")]
    [Address(RVA = "0x1E0FF90", Offset = "0x1E0E990", VA = "0x181E0FF90")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B26 token=0x6004B26 RVA=0x1E0FF90");
    }

    [Token(Token = "0x6004B27")]
    [Address(RVA = "0x1E0FFD0", Offset = "0x1E0E9D0", VA = "0x181E0FFD0", Slot = "4")]
    public virtual void Add(string label, Vector3 point, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B27 token=0x6004B27 RVA=0x1E0FFD0");
    }

    [Token(Token = "0x6004B28")]
    [Address(RVA = "0x1E10450", Offset = "0x1E0EE50", VA = "0x181E10450", Slot = "5")]
    public virtual void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B28 token=0x6004B28 RVA=0x1E10450");
    }
}
