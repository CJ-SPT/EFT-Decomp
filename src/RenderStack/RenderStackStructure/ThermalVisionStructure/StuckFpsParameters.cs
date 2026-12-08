// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000137")]
public sealed class StuckFpsParameters
{
    [Token(Token = "0x40009B1")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly int MinFramerate__BackingField;

    [Token(Token = "0x40009B2")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly int MaxFramerate__BackingField;

    [Token(Token = "0x170003A6")]
    public int MinFramerate
    {
        [Token(Token = "0x6000899")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000899 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MinFramerate__BackingField;
        }
    }

    [Token(Token = "0x170003A7")]
    public int MaxFramerate
    {
        [Token(Token = "0x600089A")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600089A nativeRVA=0x871A20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MaxFramerate__BackingField;
        }
    }

    [Token(Token = "0x600089B")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    public StuckFpsParameters(int minFramerate, int maxFramerate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089B token=0x600089B RVA=0xCE50F0");
    }
}
