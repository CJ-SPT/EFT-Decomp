// NATIVE-BACKED GAME SOURCE. Generic profile factories and quality serialization; abstract contracts retained.
// Evidence: evidence/renderstack-profile-factories-recovery.json.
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
        // Reimplemented token=0x06001862; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
        return CreateInternal();
    }

    [Token(Token = "0x6001863")]
    protected abstract T CreateInternal();

    [Token(Token = "0x6001864")]
    protected FeatureProfile()
    {
        // Reimplemented token=0x06001864; native variants in evidence/renderstack-profile-factories-native.json.
        // Evidence: evidence/renderstack-profile-factories-recovery.json.
    }
}
