// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EAD")]
public sealed class HideoutAreaContainerTemplate : CompoundItemTemplate, IGridLayoutComponentTemplate
{
    [Token(Token = "0x400F7C0")]
    [FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private string LayoutName__BackingField;

    [Token(Token = "0x17002CE1")]
    [JsonProperty]
    public string LayoutName
    {
        [Token(Token = "0x6011DFD")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011DFD nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LayoutName__BackingField;
        }
        [Token(Token = "0x6011DFE")]
        [Address(RVA = "0x8097F0", Offset = "0x8081F0", VA = "0x1808097F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DFE token=0x6011DFE RVA=0x8097F0"); }
    }

    [Token(Token = "0x6011DFF")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public HideoutAreaContainerTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DFF token=0x6011DFF RVA=0x1099E60");
    }
}
