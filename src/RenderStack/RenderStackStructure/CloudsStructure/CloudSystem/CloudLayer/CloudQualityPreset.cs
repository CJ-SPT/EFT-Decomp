// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;

[Token(Token = "0x2000368")]
public readonly struct CloudQualityPreset
{
    [Token(Token = "0x40016CC")]
    [FieldOffset(Offset = "0x0")]
    public static readonly CloudQualityPreset Low;

    [Token(Token = "0x40016CD")]
    [FieldOffset(Offset = "0x10")]
    public static readonly CloudQualityPreset Medium;

    [Token(Token = "0x40016CE")]
    [FieldOffset(Offset = "0x20")]
    public static readonly CloudQualityPreset High;

    [Token(Token = "0x40016CF")]
    [FieldOffset(Offset = "0x30")]
    public static readonly CloudQualityPreset Ultra;

    [Token(Token = "0x40016D0")]
    [FieldOffset(Offset = "0x0")]
    public readonly CloudResolution Resolution;

    [Token(Token = "0x40016D1")]
    [FieldOffset(Offset = "0x4")]
    public readonly CloudShadowsResolution ShadowResolution;

    [Token(Token = "0x40016D2")]
    [FieldOffset(Offset = "0x8")]
    public readonly int RaycastSteps;

    [Token(Token = "0x40016D3")]
    [FieldOffset(Offset = "0xC")]
    public readonly bool CastShadow;

    [Token(Token = "0x6001702")]
    [Address(RVA = "0x1FA4660", Offset = "0x1FA3060", VA = "0x181FA4660")]
    public void Apply(CloudLayer settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001702 token=0x6001702 RVA=0x1FA4660");
    }

    [Token(Token = "0x6001703")]
    [Address(RVA = "0x1FA46A0", Offset = "0x1FA30A0", VA = "0x181FA46A0")]
    public CloudQualityPreset(CloudResolution resolution, CloudShadowsResolution shadowResolution, int raycastSteps, bool castShadow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001703 token=0x6001703 RVA=0x1FA46A0");
    }

    [Token(Token = "0x6001704")]
    [Address(RVA = "0x4A58DC0", Offset = "0x4A577C0", VA = "0x184A58DC0")]
    static CloudQualityPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001704 token=0x6001704 RVA=0x4A58DC0");
    }
}
