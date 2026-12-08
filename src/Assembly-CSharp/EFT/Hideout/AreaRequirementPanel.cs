// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002641")]
public sealed class AreaRequirementPanel : AreaPanel, IRequirementPanel, IUIView, IDisposable
{
    [Serializable]
    [Token(Token = "0x2002642")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D6C3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D6C4")]
        [FieldOffset(Offset = "0x8")]
        public static Action<AreaPanel> _003C_003E9__4_0;

        [Token(Token = "0x600F009")]
        [Address(RVA = "0xDB73C0", Offset = "0xDB5DC0", VA = "0x180DB73C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F009 token=0x600F009 RVA=0xDB73C0");
        }

        [Token(Token = "0x600F00A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F00A token=0x600F00A RVA=0x6C2000");
        }

        [Token(Token = "0x600F00B")]
        [Address(RVA = "0xDB7460", Offset = "0xDB5E60", VA = "0x180DB7460")]
        internal void _003CShow_003Eb__4_0(AreaPanel arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F00B token=0x600F00B RVA=0xDB7460");
        }
    }

    [Token(Token = "0x400D6BF")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _fulfilledColor;

    [Token(Token = "0x400D6C0")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _failedColor;

    [Token(Token = "0x400D6C1")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private RequirementFulfilledStatus _fulfilledStatus;

    [Token(Token = "0x400D6C2")]
    [FieldOffset(Offset = "0x128")]
    private AreaRequirement _requirement;

    [Token(Token = "0x600F004")]
    [Address(RVA = "0xDB6A40", Offset = "0xDB5440", VA = "0x180DB6A40", Slot = "35")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        Requirement requirement,
        EAreaType areaType,
        bool ignoreFulfillment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F004 token=0x600F004 RVA=0xDB6A40");
    }

    [Token(Token = "0x600F005")]
    [Address(RVA = "0xDB7010", Offset = "0xDB5A10", VA = "0x180DB7010", Slot = "33")]
    protected override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F005 token=0x600F005 RVA=0xDB7010");
    }

    [Token(Token = "0x600F006")]
    [Address(RVA = "0xDB7200", Offset = "0xDB5C00", VA = "0x180DB7200", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F006 token=0x600F006 RVA=0xDB7200");
    }

    [Token(Token = "0x600F007")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public AreaRequirementPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F007 token=0x600F007 RVA=0xD95F80");
    }

    [Token(Token = "0x600F008")]
    [Address(RVA = "0xDB7290", Offset = "0xDB5C90", VA = "0x180DB7290")]
    [CompilerGenerated]
    private void _003CShow_003Eb__4_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F008 token=0x600F008 RVA=0xDB7290");
    }
}
