// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Collections.LowLevel.Unsafe;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000315")]
internal struct DetailUploadItem
{
    [Token(Token = "0x4001489")]
    [FieldOffset(Offset = "0x0")]
    [NativeDisableUnsafePtrRestriction]
    public unsafe byte* Payload;

    [Token(Token = "0x400148A")]
    [FieldOffset(Offset = "0x8")]
    public int PayloadBytes;

    [Token(Token = "0x400148B")]
    [FieldOffset(Offset = "0xC")]
    public int Kind;

    [Token(Token = "0x400148C")]
    [FieldOffset(Offset = "0x10")]
    public int InstanceCount;

    [Token(Token = "0x400148D")]
    [FieldOffset(Offset = "0x14")]
    public int SourceInstanceCount;

    [Token(Token = "0x400148E")]
    [FieldOffset(Offset = "0x18")]
    public int BakedPrototypeCount;

    [Token(Token = "0x400148F")]
    [FieldOffset(Offset = "0x1C")]
    public int CountsOffset;

    [Token(Token = "0x4001490")]
    [FieldOffset(Offset = "0x20")]
    public int StageStart;

    [Token(Token = "0x4001491")]
    [FieldOffset(Offset = "0x24")]
    public int CullByteOffset;

    [Token(Token = "0x4001492")]
    [FieldOffset(Offset = "0x28")]
    public int WorkItemStart;

    [Token(Token = "0x4001493")]
    [FieldOffset(Offset = "0x2C")]
    public int WorkItemCount;

    [Token(Token = "0x4001494")]
    [FieldOffset(Offset = "0x30")]
    public int HeightsStart;

    [Token(Token = "0x4001495")]
    [FieldOffset(Offset = "0x34")]
    public int MetaIndex;

    [Token(Token = "0x4001496")]
    [FieldOffset(Offset = "0x38")]
    public int ResidentStart;

    [Token(Token = "0x4001497")]
    [FieldOffset(Offset = "0x3C")]
    public int BakeParamsStart;

    [Token(Token = "0x4001498")]
    [FieldOffset(Offset = "0x40")]
    public int Texels;

    [Token(Token = "0x4001499")]
    [FieldOffset(Offset = "0x44")]
    public float OriginX;

    [Token(Token = "0x400149A")]
    [FieldOffset(Offset = "0x48")]
    public float OriginZ;

    [Token(Token = "0x400149B")]
    [FieldOffset(Offset = "0x4C")]
    public float TexelSize;

    [Token(Token = "0x400149C")]
    [FieldOffset(Offset = "0x50")]
    public float MinY;
}
