// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x2002407")]
public sealed class CustomNotification : Notification
{
    [Token(Token = "0x400CCAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x400CCB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ENotificationIconType Icon__BackingField;

    [Token(Token = "0x400CCB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private readonly Color? TextColor__BackingField;

    [Token(Token = "0x170020B9")]
    public override string Description
    {
        [Token(Token = "0x600E3D1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3D1 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x170020BA")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E3D2")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E3D2 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
    }

    [Token(Token = "0x170020BB")]
    public override Color? TextColor
    {
        [Token(Token = "0x600E3D3")]
        [Address(RVA = "0xCA02D0", Offset = "0xC9ECD0", VA = "0x180CA02D0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3D3 token=0x600E3D3 RVA=0xCA02D0"); }
    }

    [Token(Token = "0x600E3D4")]
    [Address(RVA = "0xCA02F0", Offset = "0xC9ECF0", VA = "0x180CA02F0")]
    public CustomNotification(
        string description,
        [Optional] [DefaultParameterValue(0)] ENotificationDurationType duration,
        [Optional] [DefaultParameterValue(0)] ENotificationIconType icon,
        [Optional] Color? textColor,
        bool rawText = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3D4 token=0x600E3D4 RVA=0xCA02F0");
    }
}
