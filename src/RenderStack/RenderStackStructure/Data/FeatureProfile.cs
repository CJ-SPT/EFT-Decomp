// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.Data;

[Token(Token = "0x200039E")]
public abstract class FeatureProfile<T> : FeatureProfileBase
    where T : class, IFeature
{
    [Token(Token = "0x6001862")]
    public sealed override IFeature Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001862 token=0x6001862 RVA=unavailable");
    }

    [Token(Token = "0x6001863")]
    protected abstract T CreateInternal();

    [Token(Token = "0x6001864")]
    protected FeatureProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001864 token=0x6001864 RVA=unavailable");
    }
}
