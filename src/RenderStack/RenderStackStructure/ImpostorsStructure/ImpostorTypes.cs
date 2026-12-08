// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001D0")]
internal sealed class ImpostorTypes : IDisposable
{
    [Token(Token = "0x20001D1")]
    private sealed class Slot
    {
        [Token(Token = "0x4000DE1")]
        [FieldOffset(Offset = "0x10")]
        public int Index;

        [Token(Token = "0x4000DE2")]
        [FieldOffset(Offset = "0x18")]
        public Texture2D Albedo;

        [Token(Token = "0x4000DE3")]
        [FieldOffset(Offset = "0x20")]
        public Texture2D Surface;

        [Token(Token = "0x6000CDF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Slot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDF token=0x6000CDF RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4000DD9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly TextureSamplerState Sampler;

    [Token(Token = "0x4000DDA")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<ImpostorType, Slot> _slots;

    [Token(Token = "0x4000DDB")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<ImpostorTypeData> _data;

    [Token(Token = "0x4000DDC")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<ImpostorVertex> _vertices;

    [Token(Token = "0x4000DDD")]
    [FieldOffset(Offset = "0x28")]
    private readonly ImpostorsResourcesAsset _resources;

    [Token(Token = "0x4000DDE")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x4000DDF")]
    [FieldOffset(Offset = "0x38")]
    private readonly Texture2DAtlas _albedo;

    [Token(Token = "0x4000DE0")]
    [FieldOffset(Offset = "0x40")]
    private readonly Texture2DAtlas _surface;

    [Token(Token = "0x1700056B")]
    public int Count
    {
        [Token(Token = "0x6000CCA")]
        [Address(RVA = "0x4B22EC0", Offset = "0x4B218C0", VA = "0x184B22EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCA token=0x6000CCA RVA=0x4B22EC0"); }
    }

    [Token(Token = "0x1700056C")]
    public long TextureMemory
    {
        [Token(Token = "0x6000CCB")]
        [Address(RVA = "0x4B22F10", Offset = "0x4B21910", VA = "0x184B22F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCB token=0x6000CCB RVA=0x4B22F10"); }
    }

    [Token(Token = "0x1700056D")]
    public GraphicsBuffer DataBuffer
    {
        [Token(Token = "0x6000CCC")]
        [Address(RVA = "0x4B22FA0", Offset = "0x4B219A0", VA = "0x184B22FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCC token=0x6000CCC RVA=0x4B22FA0"); }
    }

    [Token(Token = "0x1700056E")]
    public GraphicsBuffer VertexBuffer
    {
        [Token(Token = "0x6000CCD")]
        [Address(RVA = "0x4B22FF0", Offset = "0x4B219F0", VA = "0x184B22FF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCD token=0x6000CCD RVA=0x4B22FF0"); }
    }

    [Token(Token = "0x1700056F")]
    public int MipLimit
    {
        [Token(Token = "0x6000CCE")]
        [Address(RVA = "0x4B23040", Offset = "0x4B21A40", VA = "0x184B23040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCE token=0x6000CCE RVA=0x4B23040"); }
        [Token(Token = "0x6000CCF")]
        [Address(RVA = "0x4B23060", Offset = "0x4B21A60", VA = "0x184B23060")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CCF token=0x6000CCF RVA=0x4B23060"); }
    }

    [Token(Token = "0x6000CD0")]
    [Address(RVA = "0x4B23090", Offset = "0x4B21A90", VA = "0x184B23090")]
    public ImpostorTypes(ImpostorsResourcesAsset resources, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD0 token=0x6000CD0 RVA=0x4B23090");
    }

    [Token(Token = "0x6000CD1")]
    [Address(RVA = "0x4B23610", Offset = "0x4B22010", VA = "0x184B23610")]
    public uint Add(ImpostorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD1 token=0x6000CD1 RVA=0x4B23610");
    }

    [Token(Token = "0x6000CD2")]
    [Address(RVA = "0x4B23810", Offset = "0x4B22210", VA = "0x184B23810")]
    public bool Refresh(ImpostorType type, ImpostorTypeChange change)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD2 token=0x6000CD2 RVA=0x4B23810");
    }

    [Token(Token = "0x6000CD3")]
    [Address(RVA = "0x4B23BE0", Offset = "0x4B225E0", VA = "0x184B23BE0")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD3 token=0x6000CD3 RVA=0x4B23BE0");
    }

    [Token(Token = "0x6000CD4")]
    [Address(RVA = "0x4B23E20", Offset = "0x4B22820", VA = "0x184B23E20", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD4 token=0x6000CD4 RVA=0x4B23E20");
    }

    [Token(Token = "0x6000CD5")]
    [Address(RVA = "0x4B24130", Offset = "0x4B22B30", VA = "0x184B24130")]
    private int NextIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD5 token=0x6000CD5 RVA=0x4B24130");
    }

    [Token(Token = "0x6000CD6")]
    [Address(RVA = "0x4B242F0", Offset = "0x4B22CF0", VA = "0x184B242F0")]
    private void ReloadTextures(ImpostorType type, Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD6 token=0x6000CD6 RVA=0x4B242F0");
    }

    [Token(Token = "0x6000CD7")]
    [Address(RVA = "0x4B24650", Offset = "0x4B23050", VA = "0x184B24650")]
    private void AddTextures(ImpostorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD7 token=0x6000CD7 RVA=0x4B24650");
    }

    [Token(Token = "0x6000CD8")]
    [Address(RVA = "0x4B24830", Offset = "0x4B23230", VA = "0x184B24830")]
    private void RemoveTextures(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD8 token=0x6000CD8 RVA=0x4B24830");
    }

    [Token(Token = "0x6000CD9")]
    [Address(RVA = "0x4B24880", Offset = "0x4B23280", VA = "0x184B24880")]
    private bool SharesPlacement(ImpostorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CD9 token=0x6000CD9 RVA=0x4B24880");
    }

    [Token(Token = "0x6000CDA")]
    [Address(RVA = "0x4B249A0", Offset = "0x4B233A0", VA = "0x184B249A0")]
    private void Write(ImpostorType type, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDA token=0x6000CDA RVA=0x4B249A0");
    }

    [Token(Token = "0x6000CDB")]
    [Address(RVA = "0x4B24C80", Offset = "0x4B23680", VA = "0x184B24C80")]
    private void Validate(ImpostorType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDB token=0x6000CDB RVA=0x4B24C80");
    }

    [Token(Token = "0x6000CDC")]
    [Address(RVA = "0x4B25090", Offset = "0x4B23A90", VA = "0x184B25090")]
    private static bool SameSize(Texture2D left, Texture2D right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDC token=0x6000CDC RVA=0x4B25090");
    }

    [Token(Token = "0x6000CDD")]
    [Address(RVA = "0x4B25140", Offset = "0x4B23B40", VA = "0x184B25140")]
    private static long Size(Texture2DArray array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDD token=0x6000CDD RVA=0x4B25140");
    }

    [Token(Token = "0x6000CDE")]
    [Address(RVA = "0x4B25400", Offset = "0x4B23E00", VA = "0x184B25400")]
    static ImpostorTypes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDE token=0x6000CDE RVA=0x4B25400");
    }
}
