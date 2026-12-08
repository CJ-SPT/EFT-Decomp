// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003408")]
public sealed class SubServicePlayerLine : TraderDialogTextLine
{
    [Token(Token = "0x4010AA9")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly DialogLineTextConstructor LineTextConstructor__BackingField;

    [Token(Token = "0x4010AAA")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly DialogLineTemplate.EDialogLineIconType IconType__BackingField;

    [Token(Token = "0x4010AAB")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly IReadOnlyList<DialogAction> Actions__BackingField;

    [Token(Token = "0x4010AAC")]
    [FieldOffset(Offset = "0x58")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x4010AAD")]
    [FieldOffset(Offset = "0x60")]
    private readonly TraderServiceAvailabilityData _serviceAvailabilityData;

    [Token(Token = "0x17003384")]
    public override DialogLineTextConstructor LineTextConstructor
    {
        [Token(Token = "0x6013BDD")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BDD nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LineTextConstructor__BackingField;
        }
    }

    [Token(Token = "0x17003385")]
    protected override DialogLineTemplate.EDialogLineIconType IconType
    {
        [Token(Token = "0x6013BDE")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BDE nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IconType__BackingField;
        }
    }

    [Token(Token = "0x17003386")]
    public override IReadOnlyList<DialogAction> Actions
    {
        [Token(Token = "0x6013BDF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BDF nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Actions__BackingField;
        }
    }

    [Token(Token = "0x6013BDC")]
    [Address(RVA = "0x12979F0", Offset = "0x12963F0", VA = "0x1812979F0")]
    public SubServicePlayerLine(DialogLineTemplate template, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BDC token=0x6013BDC RVA=0x12979F0");
    }

    [Token(Token = "0x6013BE0")]
    [Address(RVA = "0x12981C0", Offset = "0x1296BC0", VA = "0x1812981C0")]
    private DialogLineTextConstructor CreateLineConstructor(string selectedSubServiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BE0 token=0x6013BE0 RVA=0x12981C0");
    }

    [Token(Token = "0x6013BE1")]
    [Address(RVA = "0x12985D0", Offset = "0x1296FD0", VA = "0x1812985D0")]
    private static DialogLineTemplate.EDialogLineIconType GetSubServiceIconType(ETraderServiceType serviceDataServiceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BE1 token=0x6013BE1 RVA=0x12985D0");
    }
}
