// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BB token=0x60019BB RVA=0x6C2000");
    }

    [Token(Token = "0x60019BC")]
    void Render();

    [Token(Token = "0x60019BD")]
    void Dispose();

    [Token(Token = "0x60019BE")]
    void NotifySizeChanged();
}
