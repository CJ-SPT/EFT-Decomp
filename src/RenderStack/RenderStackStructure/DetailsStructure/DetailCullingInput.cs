// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x200030C")]
internal readonly struct DetailCullingInput
{
    [Token(Token = "0x4001463")]
    [FieldOffset(Offset = "0x0")]
    public readonly DetailResidentBuffers Resident;

    [Token(Token = "0x4001464")]
    [FieldOffset(Offset = "0x10")]
    public readonly GraphicsBuffer Prototypes;

    [Token(Token = "0x4001465")]
    [FieldOffset(Offset = "0x18")]
    public readonly GraphicsBuffer Routing;

    [Token(Token = "0x4001466")]
    [FieldOffset(Offset = "0x20")]
    public readonly GraphicsBuffer Ranges;

    [Token(Token = "0x4001467")]
    [FieldOffset(Offset = "0x28")]
    public readonly uint[] ArgsTemplate;

    [Token(Token = "0x4001468")]
    [FieldOffset(Offset = "0x30")]
    public readonly int DrawCount;

    [Token(Token = "0x4001469")]
    [FieldOffset(Offset = "0x34")]
    public readonly int RangeCount;

    [Token(Token = "0x400146A")]
    [FieldOffset(Offset = "0x38")]
    public readonly int VisibleCapacity;

    [Token(Token = "0x60014A2")]
    [Address(RVA = "0x4B9EF10", Offset = "0x4B9D910", VA = "0x184B9EF10")]
    public DetailCullingInput(
        DetailResidentBuffers resident,
        GraphicsBuffer prototypes,
        GraphicsBuffer routing,
        GraphicsBuffer ranges,
        uint[] argsTemplate,
        int drawCount,
        int rangeCount,
        int visibleCapacity
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A2 token=0x60014A2 RVA=0x4B9EF10");
    }
}
