// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000212")]
public class BotZoneDebug : MonoBehaviourSingleton<BotZoneDebug>
{
    [Token(Token = "0x2000213")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40009EE")]
        [FieldOffset(Offset = "0x10")]
        public string groupName;

        [Token(Token = "0x6000B89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B89 token=0x6000B89 RVA=0x6C2000");
        }

        [Token(Token = "0x6000B8A")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAddLine_003Eb__0(BotZoneDebugLinesGroup p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8A token=0x6000B8A RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2000214")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40009EF")]
        [FieldOffset(Offset = "0x10")]
        public string groupName;

        [Token(Token = "0x6000B8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8B token=0x6000B8B RVA=0x6C2000");
        }

        [Token(Token = "0x6000B8C")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAdd_003Eb__0(BotZoneDebugPointsGroup p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8C token=0x6000B8C RVA=0x966AF0");
        }
    }

    [Token(Token = "0x40009EC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<BotZoneDebugPointsGroup> _points;

    [Token(Token = "0x40009ED")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<BotZoneDebugLinesGroup> _lines;

    [Token(Token = "0x170002B4")]
    public List<BotZoneDebugPointsGroup> Points
    {
        [Token(Token = "0x6000B7F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000B7F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._points;
        }
    }

    [Token(Token = "0x170002B5")]
    public List<BotZoneDebugLinesGroup> Lines
    {
        [Token(Token = "0x6000B80")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000B80 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lines;
        }
    }

    [Token(Token = "0x6000B81")]
    [Address(RVA = "0x1FE1DD0", Offset = "0x1FE07D0", VA = "0x181FE1DD0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B81 token=0x6000B81 RVA=0x1FE1DD0");
    }

    [Token(Token = "0x6000B82")]
    [Address(RVA = "0x1FE1E70", Offset = "0x1FE0870", VA = "0x181FE1E70")]
    public void Add(string groupName, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B82 token=0x6000B82 RVA=0x1FE1E70");
    }

    [Token(Token = "0x6000B83")]
    [Address(RVA = "0x1FE1EF0", Offset = "0x1FE08F0", VA = "0x181FE1EF0")]
    public void Add(string groupName, string label, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B83 token=0x6000B83 RVA=0x1FE1EF0");
    }

    [Token(Token = "0x6000B84")]
    [Address(RVA = "0x1FE2100", Offset = "0x1FE0B00", VA = "0x181FE2100")]
    public void AddLine(string groupName, Vector3 pointA, Vector3 pointB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B84 token=0x6000B84 RVA=0x1FE2100");
    }

    [Token(Token = "0x6000B85")]
    [Address(RVA = "0x1FE21B0", Offset = "0x1FE0BB0", VA = "0x181FE21B0")]
    public void AddLine(string groupName, string label, Vector3 pointA, Vector3 pointB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B85 token=0x6000B85 RVA=0x1FE21B0");
    }

    [Token(Token = "0x6000B86")]
    [Address(RVA = "0x1FE23E0", Offset = "0x1FE0DE0", VA = "0x181FE23E0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B86 token=0x6000B86 RVA=0x1FE23E0");
    }

    [Token(Token = "0x6000B87")]
    [Address(RVA = "0x1FE27C0", Offset = "0x1FE11C0", VA = "0x181FE27C0")]
    public void DrawPoints(List<Vector3> points, Color color, float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B87 token=0x6000B87 RVA=0x1FE27C0");
    }

    [Token(Token = "0x6000B88")]
    [Address(RVA = "0x1FE2A70", Offset = "0x1FE1470", VA = "0x181FE2A70")]
    public BotZoneDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B88 token=0x6000B88 RVA=0x1FE2A70");
    }
}
