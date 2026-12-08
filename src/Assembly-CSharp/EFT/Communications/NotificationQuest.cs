// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x20023EA")]
public sealed class NotificationQuest : NotificationWithText
{
    [Token(Token = "0x400CC8C")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool ShowImmediately__BackingField;

    [Token(Token = "0x17002086")]
    public override Color? BackgroundColor
    {
        [Token(Token = "0x600E36A")]
        [Address(RVA = "0xC9D930", Offset = "0xC9C330", VA = "0x180C9D930", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E36A token=0x600E36A RVA=0xC9D930"); }
    }

    [Token(Token = "0x17002087")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E36B")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E36B token=0x600E36B RVA=0xB5BC10"); }
    }

    [Token(Token = "0x17002088")]
    public override bool ShowImmediately
    {
        [Token(Token = "0x600E36C")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E36C nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowImmediately__BackingField;
        }
        [Token(Token = "0x600E36D")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E36D nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowImmediately__BackingField = value;
        }
    }

    [Token(Token = "0x600E36E")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E36E token=0x600E36E RVA=0xC9AB50");
    }
}
