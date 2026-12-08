// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000542")]
public delegate PatrolPointContainer FindNextPointDelegate(
    bool withSetting,
    bool withoutNext,
    [Optional] [DefaultParameterValue(-1)] int minSubTargets,
    [Optional] [DefaultParameterValue(true)] bool canCut,
    [Optional] PatrolPointFilterDelegate pointFilter
);
