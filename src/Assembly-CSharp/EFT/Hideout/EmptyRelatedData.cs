// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200264A")]
public class EmptyRelatedData : RelatedData
{
    [Token(Token = "0x400D6ED")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly EPanelType Type__BackingField;

    [Token(Token = "0x170022B4")]
    public override bool IsActive
    {
        [Token(Token = "0x600F030")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600F030 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170022B5")]
    public override EPanelType Type
    {
        [Token(Token = "0x600F031")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F031 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
    }

    [Token(Token = "0x170022B6")]
    public override object Value
    {
        [Token(Token = "0x600F032")]
        [Address(RVA = "0xDB9490", Offset = "0xDB7E90", VA = "0x180DB9490", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F032 token=0x600F032 RVA=0xDB9490"); }
    }

    [Token(Token = "0x600F033")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EmptyRelatedData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F033 token=0x600F033 RVA=0x6C2000");
    }
}
