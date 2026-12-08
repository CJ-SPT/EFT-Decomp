// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002DF")]
[ExecuteAlways]
[AddComponentMenu("RenderStack/Detail Authoring")]
public sealed class DetailAuthoring : RenderStackObject<DetailAuthoring, IDetails>
{
    [Token(Token = "0x40012F7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DetailBakeData _data;

    [Token(Token = "0x40012F8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private bool _unbaked;

    [Token(Token = "0x6001350")]
    [Address(RVA = "0x4B7F900", Offset = "0x4B7E300", VA = "0x184B7F900", Slot = "6")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001350 token=0x6001350 RVA=0x4B7F900");
    }

    [Token(Token = "0x6001351")]
    [Address(RVA = "0x4B7FA20", Offset = "0x4B7E420", VA = "0x184B7FA20")]
    internal bool TryGetBakeData(out DetailBakeData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001351 token=0x6001351 RVA=0x4B7FA20");
    }

    [Token(Token = "0x6001352")]
    [Address(RVA = "0x4B7FB60", Offset = "0x4B7E560", VA = "0x184B7FB60")]
    public DetailAuthoring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001352 token=0x6001352 RVA=0x4B7FB60");
    }
}
