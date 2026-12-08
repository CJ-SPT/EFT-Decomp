// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F4")]
[CreateAssetMenu(menuName = "RenderStack/Features/Wboit Smoke")]
public class WboitSmokeProfile : FeatureProfile<WboitSmoke>
{
    [Token(Token = "0x4000771")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000772")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private WboitSmokeSettings _settings;

    [Token(Token = "0x170002BF")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6000680")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000680 token=0x6000680 RVA=0x710A10"); }
    }

    [Token(Token = "0x170002C0")]
    public WboitSmokeSettings Settings
    {
        [Token(Token = "0x6000681")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000681 token=0x6000681 RVA=0x7246A0"); }
    }

    [Token(Token = "0x6000682")]
    [Address(RVA = "0x4ABB660", Offset = "0x4ABA060", VA = "0x184ABB660", Slot = "5")]
    protected override WboitSmoke CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000682 token=0x6000682 RVA=0x4ABB660");
    }

    [Token(Token = "0x6000683")]
    [Address(RVA = "0x4ABB6C0", Offset = "0x4ABA0C0", VA = "0x184ABB6C0")]
    public WboitSmokeProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000683 token=0x6000683 RVA=0x4ABB6C0");
    }
}
