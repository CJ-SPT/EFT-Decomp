// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.Data;

[Token(Token = "0x20003A0")]
public abstract class ImageEffectProfile<TEffect> : ImageEffectProfileBase
    where TEffect : class, IImageEffect
{
    [Token(Token = "0x17000904")]
    public sealed override Type EffectType
    {
        [Token(Token = "0x6001869")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001869 token=0x6001869 RVA=unavailable"); }
    }

    [Token(Token = "0x600186A")]
    public sealed override IImageEffect Create(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186A token=0x600186A RVA=unavailable");
    }

    [Token(Token = "0x600186B")]
    protected abstract TEffect CreateInternal(ImageEffectContext context);

    [Token(Token = "0x600186C")]
    protected ImageEffectProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186C token=0x600186C RVA=unavailable");
    }
}
