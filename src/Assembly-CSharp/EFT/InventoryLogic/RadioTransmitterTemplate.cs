// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F1D")]
public class RadioTransmitterTemplate : SpecItemTemplate, IRecodableItemTemplate
{
    [Token(Token = "0x400F922")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private bool IsEncoded__BackingField;

    [Token(Token = "0x17002DC6")]
    [JsonProperty("IsEncoded")]
    public bool IsEncoded
    {
        [Token(Token = "0x6012104")]
        [Address(RVA = "0x10EC6B0", Offset = "0x10EB0B0", VA = "0x1810EC6B0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012104 nativeRVA=0x10EC6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEncoded__BackingField;
        }
        [Token(Token = "0x6012105")]
        [Address(RVA = "0x10EC6C0", Offset = "0x10EB0C0", VA = "0x1810EC6C0", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06012105 nativeRVA=0x10EC6C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEncoded__BackingField = value;
        }
    }

    [Token(Token = "0x6012106")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public RadioTransmitterTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012106 token=0x6012106 RVA=0x10B9FC0");
    }
}
