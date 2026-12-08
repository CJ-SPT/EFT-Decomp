// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x2001688")]
internal class CanvasChartMesh : ChartMeshBase
{
    [Token(Token = "0x4008708")]
    [FieldOffset(Offset = "0x58")]
    private VertexHelper mVHWrapAround;

    [Token(Token = "0x4008709")]
    [FieldOffset(Offset = "0x60")]
    private List<UIVertex> mListWrapAround;

    [Token(Token = "0x400870A")]
    [FieldOffset(Offset = "0x68")]
    private UIVertex[] mTmpQuad;

    [Token(Token = "0x400870B")]
    [FieldOffset(Offset = "0x70")]
    private bool mTextOnly;

    [Token(Token = "0x6009209")]
    [Address(RVA = "0x24BEE50", Offset = "0x24BD850", VA = "0x1824BEE50")]
    public CanvasChartMesh(bool forText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009209 token=0x6009209 RVA=0x24BEE50");
    }

    [Token(Token = "0x600920A")]
    [Address(RVA = "0x24BEF00", Offset = "0x24BD900", VA = "0x1824BEF00")]
    public CanvasChartMesh(VertexHelper wrapAround)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920A token=0x600920A RVA=0x24BEF00");
    }

    [Token(Token = "0x600920B")]
    [Address(RVA = "0x24BF010", Offset = "0x24BDA10", VA = "0x1824BF010", Slot = "19")]
    public override BillboardText AddText(
        AnyChart chart,
        Text prefab,
        Transform parentTransform,
        int fontSize,
        float fontScale,
        string text,
        float x,
        float y,
        float z,
        float angle,
        object userData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920B token=0x600920B RVA=0x24BF010");
    }

    [Token(Token = "0x600920C")]
    [Address(RVA = "0x24BF030", Offset = "0x24BDA30", VA = "0x1824BF030", Slot = "20")]
    public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920C token=0x600920C RVA=0x24BF030");
    }

    [Token(Token = "0x600920D")]
    [Address(RVA = "0x24BF460", Offset = "0x24BDE60", VA = "0x1824BF460", Slot = "21")]
    public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920D token=0x600920D RVA=0x24BF460");
    }

    [Token(Token = "0x600920E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920E token=0x600920E RVA=0x6C2000");
    }

    [Token(Token = "0x600920F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600920F token=0x600920F RVA=0x6C2000");
    }
}
