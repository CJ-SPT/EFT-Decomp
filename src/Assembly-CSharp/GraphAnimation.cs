// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using ChartAndGraph;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000D0")]
public class GraphAnimation : MonoBehaviour
{
    [Token(Token = "0x20000D1")]
    private class InnerAnimation
    {
        [Token(Token = "0x40004BA")]
        [FieldOffset(Offset = "0x10")]
        public float maxX;

        [Token(Token = "0x40004BB")]
        [FieldOffset(Offset = "0x14")]
        public float minX;

        [Token(Token = "0x40004BC")]
        [FieldOffset(Offset = "0x18")]
        public float maxY;

        [Token(Token = "0x40004BD")]
        [FieldOffset(Offset = "0x1C")]
        public float minY;

        [Token(Token = "0x40004BE")]
        [FieldOffset(Offset = "0x20")]
        public float totalTime;

        [Token(Token = "0x40004BF")]
        [FieldOffset(Offset = "0x24")]
        public float next;

        [Token(Token = "0x40004C0")]
        [FieldOffset(Offset = "0x28")]
        public string category;

        [Token(Token = "0x40004C1")]
        [FieldOffset(Offset = "0x30")]
        public List<Vector2> points;

        [Token(Token = "0x40004C2")]
        [FieldOffset(Offset = "0x38")]
        public int index;

        [Token(Token = "0x6000556")]
        [Address(RVA = "0x73B250", Offset = "0x739C50", VA = "0x18073B250")]
        public void Update(GraphChartBase graphChart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000556 token=0x6000556 RVA=0x73B250");
        }

        [Token(Token = "0x6000557")]
        [Address(RVA = "0x73B420", Offset = "0x739E20", VA = "0x18073B420")]
        public InnerAnimation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000557 token=0x6000557 RVA=0x73B420");
        }
    }

    [Token(Token = "0x40004B6")]
    [FieldOffset(Offset = "0x20")]
    private GraphChartBase graphChart;

    [Token(Token = "0x40004B7")]
    [FieldOffset(Offset = "0x28")]
    public float AnimationTime;

    [Token(Token = "0x40004B8")]
    [FieldOffset(Offset = "0x2C")]
    public bool ModifyRange;

    [Token(Token = "0x40004B9")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<string, InnerAnimation> mAnimations;

    [Token(Token = "0x6000551")]
    [Address(RVA = "0x73A2E0", Offset = "0x738CE0", VA = "0x18073A2E0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000551 token=0x6000551 RVA=0x73A2E0");
    }

    [Token(Token = "0x6000552")]
    [Address(RVA = "0x73A370", Offset = "0x738D70", VA = "0x18073A370")]
    private bool IsValidFloat(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000552 token=0x6000552 RVA=0x73A370");
    }

    [Token(Token = "0x6000553")]
    [Address(RVA = "0x73A3A0", Offset = "0x738DA0", VA = "0x18073A3A0")]
    public void Animate(string category, List<Vector2> points, float totalTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000553 token=0x6000553 RVA=0x73A3A0");
    }

    [Token(Token = "0x6000554")]
    [Address(RVA = "0x73AE60", Offset = "0x739860", VA = "0x18073AE60")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000554 token=0x6000554 RVA=0x73AE60");
    }

    [Token(Token = "0x6000555")]
    [Address(RVA = "0x73B150", Offset = "0x739B50", VA = "0x18073B150")]
    public GraphAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000555 token=0x6000555 RVA=0x73B150");
    }
}
