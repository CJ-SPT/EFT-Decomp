// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x200168A")]
internal interface IChartMesh
{
    [Token(Token = "0x17001587")]
    List<BillboardText> TextObjects
    {
        [Token(Token = "0x6009227")]
        get;
    }

    [Token(Token = "0x17001588")]
    float Tile
    {
        [Token(Token = "0x6009228")]
        get;
        [Token(Token = "0x6009229")]
        set;
    }

    [Token(Token = "0x17001589")]
    float Offset
    {
        [Token(Token = "0x600922A")]
        get;
        [Token(Token = "0x600922B")]
        set;
    }

    [Token(Token = "0x1700158A")]
    float Length
    {
        [Token(Token = "0x600922C")]
        get;
        [Token(Token = "0x600922D")]
        set;
    }

    [Token(Token = "0x600922E")]
    [CanBeNull]
    BillboardText AddText(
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
    );

    [Token(Token = "0x600922F")]
    void AddYZRect(Rect rect, int subMeshGroup, float xPosition);

    [Token(Token = "0x6009230")]
    void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

    [Token(Token = "0x6009231")]
    void AddXYRect(Rect rect, int subMeshGroup, float depth);

    [Token(Token = "0x6009232")]
    void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);
}
