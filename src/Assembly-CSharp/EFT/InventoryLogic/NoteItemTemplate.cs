// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F01")]
public sealed class NoteItemTemplate : CompletableTemplate
{
    [Token(Token = "0x400F91B")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private string NoteTemplatePrefab__BackingField;

    [Token(Token = "0x17002DBE")]
    [JsonProperty("NoteTemplatePrefab")]
    public string NoteTemplatePrefab
    {
        [Token(Token = "0x60120D4")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060120D4 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoteTemplatePrefab__BackingField;
        }
        [Token(Token = "0x60120D5")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060120D5 token=0x60120D5 RVA=0x809780"); }
    }

    [Token(Token = "0x60120D6")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public NoteItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060120D6 token=0x60120D6 RVA=0x10B9FC0");
    }
}
