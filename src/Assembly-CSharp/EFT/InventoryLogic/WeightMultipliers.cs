// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Serializable]
[Token(Token = "0x2002F37")]
public class WeightMultipliers
{
    [Token(Token = "0x400F947")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private CurveMultiplier[] multipliers__BackingField;

    [Token(Token = "0x17002DE6")]
    public CurveMultiplier[] multipliers
    {
        [Token(Token = "0x6012150")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012150 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.multipliers__BackingField;
        }
        [Token(Token = "0x6012151")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012151 token=0x6012151 RVA=0x700780"); }
    }

    [Token(Token = "0x6012152")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WeightMultipliers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012152 token=0x6012152 RVA=0x6C2000");
    }
}
