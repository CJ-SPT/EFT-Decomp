// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x200028F")]
[CreateAssetMenu(menuName = "RenderStack/Features/Flares")]
public class FlaresProfile : FeatureProfile<Flares>
{
    [Token(Token = "0x400114A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ProFlareAtlas _atlas;

    [Token(Token = "0x400114B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x400114C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private BatchSettings _normalBatch;

    [Token(Token = "0x400114D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BatchSettings _shitBatch;

    [Token(Token = "0x400114E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private FlareOverlapSettings _flareOverlapSettings;

    [Token(Token = "0x170006DE")]
    public BatchSettings NormalBatch
    {
        [Token(Token = "0x6001143")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001143 token=0x6001143 RVA=0x78C440"); }
    }

    [Token(Token = "0x170006DF")]
    public BatchSettings ShitBatch
    {
        [Token(Token = "0x6001144")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001144 token=0x6001144 RVA=0x72C150"); }
    }

    [Token(Token = "0x170006E0")]
    public FlareOverlapSettings FlareOverlapSettings
    {
        [Token(Token = "0x6001145")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001145 token=0x6001145 RVA=0x7397A0"); }
    }

    [Token(Token = "0x170006E1")]
    public ProFlareAtlas Atlas
    {
        [Token(Token = "0x6001146")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001146 token=0x6001146 RVA=0x710A10"); }
    }

    [Token(Token = "0x170006E2")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001147")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001147 token=0x6001147 RVA=0x7246A0"); }
    }

    [Token(Token = "0x6001148")]
    [Address(RVA = "0x4B62500", Offset = "0x4B60F00", VA = "0x184B62500", Slot = "5")]
    protected override Flares CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001148 token=0x6001148 RVA=0x4B62500");
    }

    [Token(Token = "0x6001149")]
    [Address(RVA = "0x4B62560", Offset = "0x4B60F60", VA = "0x184B62560")]
    public FlaresProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001149 token=0x6001149 RVA=0x4B62560");
    }
}
