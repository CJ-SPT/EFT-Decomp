// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F3D")]
public sealed class FinalsLocalizationResponse
{
    [Token(Token = "0x400B6DE")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Dictionary<string, Dictionary<string, string>> Localization__BackingField;

    [Token(Token = "0x17001D7C")]
    [JsonProperty("localization")]
    public Dictionary<string, Dictionary<string, string>> Localization
    {
        [Token(Token = "0x600CA56")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CA56 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Localization__BackingField;
        }
        [Token(Token = "0x600CA57")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA57 token=0x600CA57 RVA=0x700780"); }
    }

    [Token(Token = "0x600CA58")]
    [Address(RVA = "0xA97A40", Offset = "0xA96440", VA = "0x180A97A40")]
    public FinalsLocalizationResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA58 token=0x600CA58 RVA=0xA97A40");
    }
}
