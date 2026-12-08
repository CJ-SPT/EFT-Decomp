// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035CE")]
public class LootPointViewer : MonoBehaviour
{
    [Token(Token = "0x40113CF")]
    [FieldOffset(Offset = "0x20")]
    private LootPoint _lootPoint;

    [Token(Token = "0x40113D0")]
    [FieldOffset(Offset = "0x28")]
    private List<GameObject> _views;

    [Token(Token = "0x40113D1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Item CurrentItem__BackingField;

    [Token(Token = "0x17003625")]
    private LootPoint LootPoint
    {
        [Token(Token = "0x6014A91")]
        [Address(RVA = "0x13BCDB0", Offset = "0x13BB7B0", VA = "0x1813BCDB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A91 token=0x6014A91 RVA=0x13BCDB0"); }
    }

    [Token(Token = "0x17003626")]
    public Item CurrentItem
    {
        [Token(Token = "0x6014A92")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014A92 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentItem__BackingField;
        }
        [Token(Token = "0x6014A93")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A93 token=0x6014A93 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6014A94")]
    [Address(RVA = "0x13BCE50", Offset = "0x13BB850", VA = "0x1813BCE50")]
    public void ShowItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A94 token=0x6014A94 RVA=0x13BCE50");
    }

    [Token(Token = "0x6014A95")]
    [Address(RVA = "0x13BD9B0", Offset = "0x13BC3B0", VA = "0x1813BD9B0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A95 token=0x6014A95 RVA=0x13BD9B0");
    }

    [Token(Token = "0x6014A96")]
    [Address(RVA = "0x13BE120", Offset = "0x13BCB20", VA = "0x1813BE120")]
    public LootPointViewer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A96 token=0x6014A96 RVA=0x13BE120");
    }
}
