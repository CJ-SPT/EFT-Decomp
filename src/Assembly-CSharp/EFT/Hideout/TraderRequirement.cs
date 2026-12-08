// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002668")]
public abstract class TraderRequirement : Requirement
{
    [Token(Token = "0x400D746")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Profile.TraderInfo Trader__BackingField;

    [Token(Token = "0x170022E4")]
    [JsonIgnore]
    public Profile.TraderInfo Trader
    {
        [Token(Token = "0x600F0AF")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0AF nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Trader__BackingField;
        }
        [Token(Token = "0x600F0B0")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B0 token=0x600F0B0 RVA=0x72C160"); }
    }

    [Token(Token = "0x600F0B1")]
    public abstract void Test(IEnumerable<Profile.TraderInfo> tradersList);

    [Token(Token = "0x600F0B2")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    protected TraderRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0B2 token=0x600F0B2 RVA=0xDBE1E0");
    }
}
