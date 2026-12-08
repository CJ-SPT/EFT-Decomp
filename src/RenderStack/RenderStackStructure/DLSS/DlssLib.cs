// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace RenderStackStructure.DLSS;

[Token(Token = "0x2000392")]
internal static class DlssLib
{
    [Token(Token = "0x4001830")]
    private const string LibName = "DLSSImporter";

    [PreserveSig]
    [Token(Token = "0x6001818")]
    [Address(RVA = "0x4A71820", Offset = "0x4A70220", VA = "0x184A71820")]
    public static extern int Initialize();

    [PreserveSig]
    [Token(Token = "0x6001819")]
    [Address(RVA = "0x4A71890", Offset = "0x4A70290", VA = "0x184A71890")]
    public static extern bool GetRenderSize(int outputWidth, int outputHeight, int quality, out int renderWidth, out int renderHeight);

    [PreserveSig]
    [Token(Token = "0x600181A")]
    [Address(RVA = "0x4A71950", Offset = "0x4A70350", VA = "0x184A71950")]
    public static extern int CreateHandle(int renderWidth, int renderHeight, int outputWidth, int outputHeight, int quality);

    [PreserveSig]
    [Token(Token = "0x600181B")]
    [Address(RVA = "0x4A71A00", Offset = "0x4A70400", VA = "0x184A71A00")]
    public static extern bool HasFeatureFailed(int handle);

    [PreserveSig]
    [Token(Token = "0x600181C")]
    [Address(RVA = "0x4A71A80", Offset = "0x4A70480", VA = "0x184A71A80")]
    public static extern IntPtr GetEvaluateData(int handle);

    [PreserveSig]
    [Token(Token = "0x600181D")]
    [Address(RVA = "0x4A71B00", Offset = "0x4A70500", VA = "0x184A71B00")]
    public static extern int GetEvaluateDataSlotCount();

    [PreserveSig]
    [Token(Token = "0x600181E")]
    [Address(RVA = "0x4A71B70", Offset = "0x4A70570", VA = "0x184A71B70")]
    public static extern IntPtr GetEvaluateFunc();

    [PreserveSig]
    [Token(Token = "0x600181F")]
    [Address(RVA = "0x4A71BE0", Offset = "0x4A705E0", VA = "0x184A71BE0")]
    public static extern IntPtr GetReleaseFunc();

    [PreserveSig]
    [Token(Token = "0x6001820")]
    [Address(RVA = "0x4A6F2C0", Offset = "0x4A6DCC0", VA = "0x184A6F2C0")]
    public static extern void SetPreset(uint preset);
}
