// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003523")]
public class TransitRequirement : ITransitRequirement
{
    [Token(Token = "0x4010FD9")]
    [FieldOffset(Offset = "0x10")]
    public string RequirementTip;

    [Token(Token = "0x1700351A")]
    public virtual bool IsEntryStage
    {
        [Token(Token = "0x6014598")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06014598 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6014599")]
    [Address(RVA = "0x1034BC0", Offset = "0x10335C0", VA = "0x181034BC0", Slot = "8")]
    public virtual string GetLocalizedTip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014599 token=0x6014599 RVA=0x1034BC0");
    }

    [Token(Token = "0x601459A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
    public virtual bool Met(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459A token=0x601459A RVA=0x746A10");
    }

    [Token(Token = "0x601459B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransitRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601459B token=0x601459B RVA=0x6C2000");
    }
}
