// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003409")]
public class TraderDialogTextLine : BaseTraderDialogLine
{
    [Token(Token = "0x4010AAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly DialogMainConditionGroup _trigger;

    [Token(Token = "0x4010AAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly DialogLineTextConstructor LineTextConstructor__BackingField;

    [Token(Token = "0x17003387")]
    public override DialogLineTextConstructor LineTextConstructor
    {
        [Token(Token = "0x6013BE3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BE3 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LineTextConstructor__BackingField;
        }
    }

    [Token(Token = "0x6013BE2")]
    [Address(RVA = "0x12985F0", Offset = "0x1296FF0", VA = "0x1812985F0")]
    public TraderDialogTextLine(
        DialogLineTemplate template,
        IDialogContext dialogContext,
        [Optional] DialogLineTextConstructor lineTextConstructor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BE2 token=0x6013BE2 RVA=0x12985F0");
    }
}
