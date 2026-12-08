// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002587")]
public sealed class ProductionSchemesCollection
{
    [Token(Token = "0x400D369")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ProductionScheme[] ProductionSchemes__BackingField;

    [Token(Token = "0x400D36A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ScavCaseScheme[] ScavCaseSchemes__BackingField;

    [Token(Token = "0x400D36B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private CultistsScheme[] CultistsSchemes__BackingField;

    [Token(Token = "0x1700221B")]
    [JsonProperty("recipes")]
    public ProductionScheme[] ProductionSchemes
    {
        [Token(Token = "0x600EC3F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC3F nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProductionSchemes__BackingField;
        }
        [Token(Token = "0x600EC40")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC40 token=0x600EC40 RVA=0x700780"); }
    }

    [Token(Token = "0x1700221C")]
    [JsonProperty("scavRecipes")]
    public ScavCaseScheme[] ScavCaseSchemes
    {
        [Token(Token = "0x600EC41")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC41 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScavCaseSchemes__BackingField;
        }
        [Token(Token = "0x600EC42")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC42 token=0x600EC42 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700221D")]
    [JsonProperty("cultistRecipes")]
    public CultistsScheme[] CultistsSchemes
    {
        [Token(Token = "0x600EC43")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC43 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CultistsSchemes__BackingField;
        }
        [Token(Token = "0x600EC44")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC44 token=0x600EC44 RVA=0x710A20"); }
    }

    [Token(Token = "0x600EC45")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProductionSchemesCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC45 token=0x600EC45 RVA=0x6C2000");
    }
}
