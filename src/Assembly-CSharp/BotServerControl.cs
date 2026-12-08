// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200035E")]
public class BotServerControl : MonoBehaviour
{
    [Token(Token = "0x40011B8")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _target;

    [Token(Token = "0x40011B9")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BotOwner ControllableBot__BackingField;

    [Token(Token = "0x170004EA")]
    public BotOwner ControllableBot
    {
        [Token(Token = "0x6001609")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001609 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ControllableBot__BackingField;
        }
        [Token(Token = "0x600160A")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160A token=0x600160A RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x600160B")]
    [Address(RVA = "0xC12710", Offset = "0xC11110", VA = "0x180C12710")]
    public void SetSpring(bool sprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160B token=0x600160B RVA=0xC12710");
    }

    [Token(Token = "0x600160C")]
    [Address(RVA = "0xC12750", Offset = "0xC11150", VA = "0x180C12750")]
    public void SetBotUnderControl(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160C token=0x600160C RVA=0xC12750");
    }

    [Token(Token = "0x600160D")]
    [Address(RVA = "0xC128B0", Offset = "0xC112B0", VA = "0x180C128B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160D token=0x600160D RVA=0xC128B0");
    }

    [Token(Token = "0x600160E")]
    [Address(RVA = "0xC128B0", Offset = "0xC112B0", VA = "0x180C128B0")]
    private void UpdateKeyboard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160E token=0x600160E RVA=0xC128B0");
    }

    [Token(Token = "0x600160F")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BotServerControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600160F token=0x600160F RVA=0x6C3700");
    }
}
