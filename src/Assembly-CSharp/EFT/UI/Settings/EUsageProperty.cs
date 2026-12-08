// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D59")]
[Flags]
public enum EUsageProperty
{
    [Token(Token = "0x4013CCB")]
    None = 0,

    [Token(Token = "0x4013CCC")]
    Cpu = 1,

    [Token(Token = "0x4013CCD")]
    Gpu = 2,

    [Token(Token = "0x4013CCE")]
    Ram = 4,

    [Token(Token = "0x4013CCF")]
    CpuGpu = Cpu | Gpu,

    [Token(Token = "0x4013CD0")]
    CpuRam = Cpu | Ram,

    [Token(Token = "0x4013CD1")]
    GpuRam = Gpu | Ram,

    [Token(Token = "0x4013CD2")]
    CpuGpuRam = CpuGpu | Ram,
}
