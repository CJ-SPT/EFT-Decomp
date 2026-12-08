// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200268B")]
public abstract class HideoutEntryPoint
{
    [Token(Token = "0x400D7DE")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private HideoutData HideoutData__BackingField;

    [Token(Token = "0x1700231A")]
    public HideoutData HideoutData
    {
        [Token(Token = "0x600F1AA")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F1AA nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideoutData__BackingField;
        }
        [Token(Token = "0x600F1AB")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1AB token=0x600F1AB RVA=0x700780"); }
    }

    [Token(Token = "0x600F1AC")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected HideoutEntryPoint(HideoutData hideoutData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1AC token=0x600F1AC RVA=0x700780");
    }
}
