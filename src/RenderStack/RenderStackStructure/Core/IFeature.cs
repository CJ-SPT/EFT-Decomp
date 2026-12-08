// REIMPLEMENTED GAME SOURCE. Native-backed feature collection/iterator and default behavior.
// Evidence: evidence/renderstack-feature-set-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AA")]
public interface IFeature
{
    [Token(Token = "0x60018AA")]
    IFeatureRenderer CreateRenderer(FeatureContext context);

    [Token(Token = "0x60018AB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "1")]
    void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        // Reimplemented token=0x060018AB; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
    }

    [Token(Token = "0x60018AC")]
    void EarlyUpdate();

    [Token(Token = "0x60018AD")]
    void LateUpdate();

    [Token(Token = "0x60018AE")]
    void Dispose();
}
