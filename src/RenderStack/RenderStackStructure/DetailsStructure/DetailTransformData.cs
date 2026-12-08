// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002DD")]
public sealed class DetailTransformData : DetailBakeData
{
    [Token(Token = "0x40012ED")]
    internal const int Version = 2;

    [Token(Token = "0x40012EE")]
    [FieldOffset(Offset = "0x0")]
    internal static readonly int Magic;

    [Token(Token = "0x40012EF")]
    internal const int TransformStride = 48;

    [Token(Token = "0x40012F0")]
    internal const int CullStride = 16;

    [NonSerialized]
    [Token(Token = "0x40012F1")]
    [FieldOffset(Offset = "0x40")]
    private int _instanceCount;

    [NonSerialized]
    [Token(Token = "0x40012F2")]
    [FieldOffset(Offset = "0x44")]
    private bool _parseFailed;

    [Token(Token = "0x1700078A")]
    public int InstanceCount
    {
        [Token(Token = "0x6001342")]
        [Address(RVA = "0x4B7F480", Offset = "0x4B7DE80", VA = "0x184B7F480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001342 token=0x6001342 RVA=0x4B7F480"); }
    }

    [Token(Token = "0x6001343")]
    [Address(RVA = "0x4B7F4A0", Offset = "0x4B7DEA0", VA = "0x184B7F4A0")]
    internal byte[] GetUploadBytes(out int rowsOffset, out int cullOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001343 token=0x6001343 RVA=0x4B7F4A0");
    }

    [Token(Token = "0x6001344")]
    [Address(RVA = "0x4B7F4F0", Offset = "0x4B7DEF0", VA = "0x184B7F4F0")]
    public void CopyPrototypeCountsTo(int[] counts, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001344 token=0x6001344 RVA=0x4B7F4F0");
    }

    [Token(Token = "0x6001345")]
    [Address(RVA = "0x4B7F500", Offset = "0x4B7DF00", VA = "0x184B7F500")]
    internal bool TryCopyPrototypeCountsTo(int[] counts, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001345 token=0x6001345 RVA=0x4B7F500");
    }

    [Token(Token = "0x6001346")]
    [Address(RVA = "0x4B7F700", Offset = "0x4B7E100", VA = "0x184B7F700", Slot = "6")]
    protected override void OnPayloadChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001346 token=0x6001346 RVA=0x4B7F700");
    }

    [Token(Token = "0x6001347")]
    [Address(RVA = "0x4B7F710", Offset = "0x4B7E110", VA = "0x184B7F710", Slot = "7")]
    protected override bool ValidateData(DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001347 token=0x6001347 RVA=0x4B7F710");
    }

    [Token(Token = "0x6001348")]
    [Address(RVA = "0x4B7F730", Offset = "0x4B7E130", VA = "0x184B7F730")]
    private void EnsureParsed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001348 token=0x6001348 RVA=0x4B7F730");
    }

    [Token(Token = "0x6001349")]
    [Address(RVA = "0x4B7F890", Offset = "0x4B7E290", VA = "0x184B7F890")]
    public DetailTransformData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001349 token=0x6001349 RVA=0x4B7F890");
    }

    [Token(Token = "0x600134A")]
    [Address(RVA = "0x4B7F8A0", Offset = "0x4B7E2A0", VA = "0x184B7F8A0")]
    static DetailTransformData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134A token=0x600134A RVA=0x4B7F8A0");
    }
}
