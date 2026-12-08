// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000349")]
[CreateAssetMenu(menuName = "RenderStack/Features/Tube Lights")]
public sealed class TubeLightProfile : FeatureProfile<TubeLightFeature>
{
    [Token(Token = "0x4001619")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x400161A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400161B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Mesh _mesh;

    [Token(Token = "0x400161C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _opticCameraType;

    [Token(Token = "0x400161D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _enabledInstancing;

    [Token(Token = "0x17000825")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600161E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161E token=0x600161E RVA=0x710A10"); }
    }

    [Token(Token = "0x17000826")]
    public Shader Shader
    {
        [Token(Token = "0x600161F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600161F token=0x600161F RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000827")]
    public Mesh Mesh
    {
        [Token(Token = "0x6001620")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001620 token=0x6001620 RVA=0x78C440"); }
    }

    [Token(Token = "0x17000828")]
    public RenderStackStructure.Data.CameraType OpticCameraType
    {
        [Token(Token = "0x6001621")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001621 token=0x6001621 RVA=0x72C150"); }
    }

    [Token(Token = "0x17000829")]
    public bool EnabledInstancing
    {
        [Token(Token = "0x6001622")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001622 token=0x6001622 RVA=0x756830"); }
    }

    [Token(Token = "0x6001623")]
    [Address(RVA = "0x4A4B5F0", Offset = "0x4A49FF0", VA = "0x184A4B5F0", Slot = "5")]
    protected override TubeLightFeature CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001623 token=0x6001623 RVA=0x4A4B5F0");
    }

    [Token(Token = "0x6001624")]
    [Address(RVA = "0x4A4B650", Offset = "0x4A4A050", VA = "0x184A4B650")]
    public TubeLightProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001624 token=0x6001624 RVA=0x4A4B650");
    }
}
