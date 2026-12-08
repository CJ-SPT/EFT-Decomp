// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AB token=0x60018AB RVA=0x6C2000");
    }

    [Token(Token = "0x60018AC")]
    void EarlyUpdate();

    [Token(Token = "0x60018AD")]
    void LateUpdate();

    [Token(Token = "0x60018AE")]
    void Dispose();
}
