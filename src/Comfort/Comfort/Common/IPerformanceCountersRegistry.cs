// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x200000B")]
public interface IPerformanceCountersRegistry
{
    [Token(Token = "0x17000009")]
    string InstanceName
    {
        [Token(Token = "0x6000049")]
        get;
    }

    [Token(Token = "0x600004A")]
    bool IsInstalled(Type categoryType);

    [Token(Token = "0x600004B")]
    void SetInstalled(Type categoryType);
}
