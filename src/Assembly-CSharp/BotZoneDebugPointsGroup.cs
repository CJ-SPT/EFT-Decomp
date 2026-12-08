// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000219")]
public class BotZoneDebugPointsGroup
{
    [Token(Token = "0x200021A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4000A09")]
        [FieldOffset(Offset = "0x10")]
        public string label;

        [Token(Token = "0x6000BAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BAB token=0x6000BAB RVA=0x6C2000");
        }

        [Token(Token = "0x6000BAC")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAdd_003Eb__0(BotZoneDebugPoints p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BAC token=0x6000BAC RVA=0x966AF0");
        }
    }

    [Token(Token = "0x4000A00")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    protected string _label;

    [Token(Token = "0x4000A01")]
    [FieldOffset(Offset = "0x18")]
    public bool IsDraw;

    [Token(Token = "0x4000A02")]
    [FieldOffset(Offset = "0x1C")]
    public Color Color;

    [Token(Token = "0x4000A03")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Offset;

    [Token(Token = "0x4000A04")]
    [FieldOffset(Offset = "0x38")]
    public float Radius;

    [Token(Token = "0x4000A05")]
    [FieldOffset(Offset = "0x40")]
    private List<Color> _colors;

    [Token(Token = "0x4000A06")]
    [FieldOffset(Offset = "0x0")]
    private static int _colorIndex;

    [Token(Token = "0x4000A07")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    protected List<BotZoneDebugPoints> _points;

    [Token(Token = "0x4000A08")]
    [FieldOffset(Offset = "0x50")]
    public int ActivePointsIndex;

    [Token(Token = "0x170002BB")]
    public string Label
    {
        [Token(Token = "0x6000BA2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000BA2 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x170002BC")]
    public List<BotZoneDebugPoints> Points
    {
        [Token(Token = "0x6000BA3")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000BA3 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._points;
        }
    }

    [Token(Token = "0x170002BD")]
    public BotZoneDebugPoints List
    {
        [Token(Token = "0x6000BA4")]
        [Address(RVA = "0x1FE4680", Offset = "0x1FE3080", VA = "0x181FE4680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA4 token=0x6000BA4 RVA=0x1FE4680"); }
    }

    [Token(Token = "0x6000BA5")]
    [Address(RVA = "0x1FE4710", Offset = "0x1FE3110", VA = "0x181FE4710")]
    public BotZoneDebugPointsGroup(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA5 token=0x6000BA5 RVA=0x1FE4710");
    }

    [Token(Token = "0x6000BA6")]
    [Address(RVA = "0x1FE4D00", Offset = "0x1FE3700", VA = "0x181FE4D00")]
    public string[] GetElementsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA6 token=0x6000BA6 RVA=0x1FE4D00");
    }

    [Token(Token = "0x6000BA7")]
    [Address(RVA = "0x1FE4FC0", Offset = "0x1FE39C0", VA = "0x181FE4FC0")]
    protected Color NextColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA7 token=0x6000BA7 RVA=0x1FE4FC0");
    }

    [Token(Token = "0x6000BA8")]
    [Address(RVA = "0x1FE5090", Offset = "0x1FE3A90", VA = "0x181FE5090")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA8 token=0x6000BA8 RVA=0x1FE5090");
    }

    [Token(Token = "0x6000BA9")]
    [Address(RVA = "0x1FE50D0", Offset = "0x1FE3AD0", VA = "0x181FE50D0")]
    public void Add(string label, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA9 token=0x6000BA9 RVA=0x1FE50D0");
    }

    [Token(Token = "0x6000BAA")]
    [Address(RVA = "0x1FE5450", Offset = "0x1FE3E50", VA = "0x181FE5450", Slot = "4")]
    public virtual void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BAA token=0x6000BAA RVA=0x1FE5450");
    }
}
