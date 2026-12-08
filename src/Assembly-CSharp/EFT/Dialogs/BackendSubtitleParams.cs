// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Dialogs;

[Token(Token = "0x20033E2")]
public sealed class BackendSubtitleParams : SubtitleParams
{
    [Token(Token = "0x4010A0F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<string, string> Locale__BackingField;

    [Token(Token = "0x17003339")]
    [JsonProperty("locale")]
    public Dictionary<string, string> Locale
    {
        [Token(Token = "0x6013ABF")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013ABF nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locale__BackingField;
        }
        [Token(Token = "0x6013AC0")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC0 token=0x6013AC0 RVA=0x710A20"); }
    }

    [Token(Token = "0x6013AC1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BackendSubtitleParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013AC1 token=0x6013AC1 RVA=0x6C2000");
    }
}
