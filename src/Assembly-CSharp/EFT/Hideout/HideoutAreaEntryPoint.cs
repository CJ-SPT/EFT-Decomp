// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200268D")]
public sealed class HideoutAreaEntryPoint : HideoutEntryPoint
{
    [Token(Token = "0x400D7DF")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EAreaType AreaType__BackingField;

    [Token(Token = "0x1700231B")]
    public EAreaType AreaType
    {
        [Token(Token = "0x600F1AE")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F1AE nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AreaType__BackingField;
        }
    }

    [Token(Token = "0x600F1AF")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public HideoutAreaEntryPoint(HideoutData hideoutData, EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1AF token=0x600F1AF RVA=0xAC5950");
    }
}
