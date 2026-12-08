// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002414")]
public sealed class SingletonMessageNotification : SingletonNotification
{
    [Token(Token = "0x400CCC9")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170020CB")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3FC")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3FC token=0x600E3FC RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170020CC")]
    public override string Description
    {
        [Token(Token = "0x600E3FD")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3FD nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x600E3FE")]
    [Address(RVA = "0xCA1E60", Offset = "0xCA0860", VA = "0x180CA1E60")]
    public SingletonMessageNotification(string description, ENotificationDurationType duration = ENotificationDurationType.Default)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3FE token=0x600E3FE RVA=0xCA1E60");
    }
}
