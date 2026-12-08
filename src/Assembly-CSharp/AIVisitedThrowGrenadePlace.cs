// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20005E6")]
public class AIVisitedThrowGrenadePlace
{
    [Token(Token = "0x4002036")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private IAIDataGrenedaThrowPlace GrenedaThrowPlace__BackingField;

    [Token(Token = "0x4002037")]
    [FieldOffset(Offset = "0x18")]
    public float VisitedTime;

    [Token(Token = "0x1700070E")]
    public IAIDataGrenedaThrowPlace GrenedaThrowPlace
    {
        [Token(Token = "0x6002C51")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002C51 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GrenedaThrowPlace__BackingField;
        }
        [Token(Token = "0x6002C52")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C52 token=0x6002C52 RVA=0x700780"); }
    }

    [Token(Token = "0x6002C53")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AIVisitedThrowGrenadePlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C53 token=0x6002C53 RVA=0x6C2000");
    }
}
