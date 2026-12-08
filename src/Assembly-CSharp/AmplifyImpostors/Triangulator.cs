// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AmplifyImpostors;

[Token(Token = "0x200430B")]
public class Triangulator
{
    [Token(Token = "0x4015A6B")]
    [FieldOffset(Offset = "0x10")]
    private List<Vector2> m_points;

    [Token(Token = "0x17003F5D")]
    public List<Vector2> Points
    {
        [Token(Token = "0x6019638")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06019638 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_points;
        }
    }

    [Token(Token = "0x6019639")]
    [Address(RVA = "0x1A64C50", Offset = "0x1A63650", VA = "0x181A64C50")]
    public Triangulator(Vector2[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019639 token=0x6019639 RVA=0x1A64C50");
    }

    [Token(Token = "0x601963A")]
    [Address(RVA = "0x1A64DC0", Offset = "0x1A637C0", VA = "0x181A64DC0")]
    public Triangulator(Vector2[] points, bool invertY = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601963A token=0x601963A RVA=0x1A64DC0");
    }

    [Token(Token = "0x601963B")]
    [Address(RVA = "0x1A65080", Offset = "0x1A63A80", VA = "0x181A65080")]
    public int[] Triangulate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601963B token=0x601963B RVA=0x1A65080");
    }

    [Token(Token = "0x601963C")]
    [Address(RVA = "0x1A655E0", Offset = "0x1A63FE0", VA = "0x181A655E0")]
    private float Area()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601963C token=0x601963C RVA=0x1A655E0");
    }

    [Token(Token = "0x601963D")]
    [Address(RVA = "0x1A656D0", Offset = "0x1A640D0", VA = "0x181A656D0")]
    private bool Snip(int u, int v, int w, int n, int[] V)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601963D token=0x601963D RVA=0x1A656D0");
    }

    [Token(Token = "0x601963E")]
    [Address(RVA = "0x1A65980", Offset = "0x1A64380", VA = "0x181A65980")]
    private bool InsideTriangle(Vector2 pt, Vector2 v1, Vector2 v2, Vector2 v3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601963E token=0x601963E RVA=0x1A65980");
    }
}
