// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041D9")]
[Obfuscation(Exclude = true)]
public sealed class ConditionTransitionLocation : Condition
{
    [Token(Token = "0x4015533")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private string[] MapNames__BackingField;

    [Token(Token = "0x4015534")]
    [FieldOffset(Offset = "0xE8")]
    private List<int> _identities;

    [Token(Token = "0x17003EA1")]
    [JsonProperty("target")]
    public string[] MapNames
    {
        [Token(Token = "0x60190B1")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060190B1 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MapNames__BackingField;
        }
        [Token(Token = "0x60190B2")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190B2 token=0x60190B2 RVA=0x722E60"); }
    }

    [Token(Token = "0x17003EA2")]
    public override string FormattedDescription
    {
        [Token(Token = "0x60190B4")]
        [Address(RVA = "0x19DFE60", Offset = "0x19DE860", VA = "0x1819DFE60", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190B4 token=0x60190B4 RVA=0x19DFE60"); }
    }

    [Token(Token = "0x60190B3")]
    [Address(RVA = "0x19DFB90", Offset = "0x19DE590", VA = "0x1819DFB90", Slot = "14")]
    public override bool HasIdentity(int identity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190B3 token=0x60190B3 RVA=0x19DFB90");
    }

    [Token(Token = "0x60190B5")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionTransitionLocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190B5 token=0x60190B5 RVA=0x19D0F40");
    }
}
