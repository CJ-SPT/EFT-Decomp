// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x20031FB")]
public class BTRPlace
{
    [Token(Token = "0x20031FC")]
    public enum EState : byte
    {
        [Token(Token = "0x40102E7")]
        Free,

        [Token(Token = "0x40102E8")]
        Occupied,
    }

    [Token(Token = "0x40102E3")]
    [FieldOffset(Offset = "0x10")]
    public Transform Point;

    [Token(Token = "0x40102E4")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EState State__BackingField;

    [Token(Token = "0x40102E5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnStateChanged;

    [Token(Token = "0x170030CC")]
    public EState State
    {
        [Token(Token = "0x6012F75")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012F75 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x6012F76")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012F76 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x140003D1")]
    public event Action OnStateChanged
    {
        [Token(Token = "0x6012F78")]
        [Address(RVA = "0x11D0FA0", Offset = "0x11CF9A0", VA = "0x1811D0FA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F78 token=0x6012F78 RVA=0x11D0FA0"); }
        [Token(Token = "0x6012F79")]
        [Address(RVA = "0x11D1090", Offset = "0x11CFA90", VA = "0x1811D1090")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F79 token=0x6012F79 RVA=0x11D1090"); }
    }

    [Token(Token = "0x6012F77")]
    [Address(RVA = "0x11D0F70", Offset = "0x11CF970", VA = "0x1811D0F70")]
    public void SyncStateFromServer(byte state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F77 token=0x6012F77 RVA=0x11D0F70");
    }

    [Token(Token = "0x6012F7A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BTRPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F7A token=0x6012F7A RVA=0x6C2000");
    }
}
