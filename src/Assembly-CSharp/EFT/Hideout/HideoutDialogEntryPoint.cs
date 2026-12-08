// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200268E")]
public sealed class HideoutDialogEntryPoint : HideoutEntryPoint
{
    [Token(Token = "0x400D7E0")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EDialogEntryPoint EntryPoint__BackingField;

    [Token(Token = "0x1700231C")]
    public EDialogEntryPoint EntryPoint
    {
        [Token(Token = "0x600F1B0")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F1B0 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EntryPoint__BackingField;
        }
    }

    [Token(Token = "0x600F1B1")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public HideoutDialogEntryPoint(HideoutData hideoutData, EDialogEntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1B1 token=0x600F1B1 RVA=0xAC5950");
    }
}
