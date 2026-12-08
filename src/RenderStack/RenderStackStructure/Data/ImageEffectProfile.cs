// NATIVE-BACKED GAME SOURCE. Generic profile factories and quality serialization; abstract contracts retained.
// Evidence: evidence/renderstack-profile-factories-recovery.json.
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
        get
        {
            // Reimplemented token=0x06001869; native variants in evidence/renderstack-profile-factories-native.json.
            // Evidence: evidence/renderstack-profile-factories-recovery.json.
            return typeof(TEffect);
        }
    }

    [Token(Token = "0x600186A")]
    public sealed override IImageEffect Create(ImageEffectContext context)
    {
        // Reimplemented token=0x0600186A; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
        return CreateInternal(context);
    }

    [Token(Token = "0x600186B")]
    protected abstract TEffect CreateInternal(ImageEffectContext context);

    [Token(Token = "0x600186C")]
    protected ImageEffectProfile()
    {
        // Reimplemented token=0x0600186C; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
    }
}
