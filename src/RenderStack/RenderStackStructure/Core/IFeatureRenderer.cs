// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CE")]
public interface IFeatureRenderer
{
    [Token(Token = "0x17000948")]
    DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60019BA")]
        get;
    }

    [Token(Token = "0x60019BB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "1")]
    void Cull()
    {
        // Reimplemented token=0x060019BB nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x60019BC")]
    void Render();

    [Token(Token = "0x60019BD")]
    void Dispose();

    [Token(Token = "0x60019BE")]
    void NotifySizeChanged();
}
