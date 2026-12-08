// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F61")]
public class TapeItemTemplate : CompletableTemplate
{
    [Token(Token = "0x400F97F")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private string TapeId__BackingField;

    [Token(Token = "0x400F980")]
    [FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private string TranscriptText__BackingField;

    [Token(Token = "0x400F981")]
    [FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private string Subtitles__BackingField;

    [Token(Token = "0x17002E18")]
    [JsonProperty("TapeID")]
    public string TapeId
    {
        [Token(Token = "0x60121D5")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060121D5 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TapeId__BackingField;
        }
        [Token(Token = "0x60121D6")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121D6 token=0x60121D6 RVA=0x809780"); }
    }

    [Token(Token = "0x17002E19")]
    [JsonProperty("Transcript")]
    public string TranscriptText
    {
        [Token(Token = "0x60121D7")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060121D7 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TranscriptText__BackingField;
        }
        [Token(Token = "0x60121D8")]
        [Address(RVA = "0x8097F0", Offset = "0x8081F0", VA = "0x1808097F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121D8 token=0x60121D8 RVA=0x8097F0"); }
    }

    [Token(Token = "0x17002E1A")]
    [JsonProperty("Subtitles")]
    public string Subtitles
    {
        [Token(Token = "0x60121D9")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060121D9 nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Subtitles__BackingField;
        }
        [Token(Token = "0x60121DA")]
        [Address(RVA = "0x809850", Offset = "0x808250", VA = "0x180809850")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DA token=0x60121DA RVA=0x809850"); }
    }

    [Token(Token = "0x60121DB")]
    [Address(RVA = "0x10F2440", Offset = "0x10F0E40", VA = "0x1810F2440")]
    public TapeItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121DB token=0x60121DB RVA=0x10F2440");
    }
}
