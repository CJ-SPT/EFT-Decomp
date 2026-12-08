// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace MultiFlare;

[Token(Token = "0x2000F4F")]
public interface IFlareRenderer
{
    [Token(Token = "0x17001008")]
    bool IsDebugModeEnabled
    {
        [Token(Token = "0x600678F")]
        get;
        [Token(Token = "0x6006790")]
        set;
    }

    [Token(Token = "0x6006791")]
    IEnumerable<Camera> GetCameras();

    [Token(Token = "0x6006792")]
    IEnumerable<IFlareBatch> GetBatches();
}
