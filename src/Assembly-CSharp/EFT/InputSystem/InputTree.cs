// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InputSystem;

[Token(Token = "0x200234B")]
[RequireComponent(typeof(InputManager))]
public sealed class InputTree : InputNodeAbstract, IInputTree
{
    [Token(Token = "0x400CAA6")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private InputManager InputManager__BackingField;

    [Token(Token = "0x17002008")]
    private InputManager InputManager
    {
        [Token(Token = "0x600E137")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E137 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InputManager__BackingField;
        }
        [Token(Token = "0x600E138")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E138 token=0x600E138 RVA=0x7228A0"); }
    }

    [Token(Token = "0x600E139")]
    [Address(RVA = "0xC7B470", Offset = "0xC79E70", VA = "0x180C7B470")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E139 token=0x600E139 RVA=0xC7B470");
    }

    [Token(Token = "0x600E13A")]
    [Address(RVA = "0xC7B6E0", Offset = "0xC7A0E0", VA = "0x180C7B6E0", Slot = "11")]
    public void AddWithLowPriority(InputNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13A token=0x600E13A RVA=0xC7B6E0");
    }

    [Token(Token = "0x600E13B")]
    [Address(RVA = "0xC7B780", Offset = "0xC7A180", VA = "0x180C7B780", Slot = "12")]
    public void Add(InputNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13B token=0x600E13B RVA=0xC7B780");
    }

    [Token(Token = "0x600E13C")]
    [Address(RVA = "0xC7B810", Offset = "0xC7A210", VA = "0x180C7B810", Slot = "13")]
    public void Remove(InputNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13C token=0x600E13C RVA=0xC7B810");
    }

    [Token(Token = "0x600E13D")]
    [Address(RVA = "0xC7B8A0", Offset = "0xC7A2A0", VA = "0x180C7B8A0", Slot = "14")]
    public bool Contains(InputNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13D token=0x600E13D RVA=0xC7B8A0");
    }

    [Token(Token = "0x600E13E")]
    [Address(RVA = "0xC769B0", Offset = "0xC753B0", VA = "0x180C769B0")]
    public InputTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13E token=0x600E13E RVA=0xC769B0");
    }
}
