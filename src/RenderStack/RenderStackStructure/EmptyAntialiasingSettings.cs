// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001C")]
[CreateAssetMenu(menuName = "RenderStack/Antialiasing/Empty")]
public class EmptyAntialiasingSettings : AntialiasingSettings
{
    [Token(Token = "0x6000075")]
    [Address(RVA = "0x49F87A0", Offset = "0x49F71A0", VA = "0x1849F87A0", Slot = "4")]
    public override IAntialiasing Create(FeatureContext context)
    {
        // Reimplemented token=0x06000075 nativeRVA=0x49F87A0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        return new EmptyAntialiasing();
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public EmptyAntialiasingSettings()
    {
        // Reimplemented token=0x06000076 nativeRVA=0x9624C0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }
}
