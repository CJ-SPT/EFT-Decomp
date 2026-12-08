// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200262C")]
public sealed class InteractionPanel : AbstractPanel<List<InteractionAction>>
{
    [Token(Token = "0x200262D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400D659")]
        [FieldOffset(Offset = "0x10")]
        public ItemsProducerBase producer;

        [Token(Token = "0x400D65A")]
        [FieldOffset(Offset = "0x18")]
        public InteractionPanel _003C_003E4__this;

        [Token(Token = "0x600EFA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA5 token=0x600EFA5 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFA6")]
        [Address(RVA = "0xD8C3E0", Offset = "0xD8ADE0", VA = "0x180D8C3E0")]
        internal void _003CShowContents_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA6 token=0x600EFA6 RVA=0xD8C3E0");
        }
    }

    [Token(Token = "0x200262E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400D65B")]
        [FieldOffset(Offset = "0x10")]
        public InteractionAction action;

        [Token(Token = "0x600EFA7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA7 token=0x600EFA7 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFA8")]
        [Address(RVA = "0xD8C480", Offset = "0xD8AE80", VA = "0x180D8C480")]
        internal void _003CInitButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA8 token=0x600EFA8 RVA=0xD8C480");
        }
    }

    [Token(Token = "0x400D655")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _interactionButtonTemplate;

    [Token(Token = "0x400D656")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _interactionButtonsContainer;

    [Token(Token = "0x400D657")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Dictionary<EAreaType, GameObject> _additionalInfo;

    [Token(Token = "0x400D658")]
    [FieldOffset(Offset = "0xC0")]
    private ViewList<InteractionAction, DefaultUIButton> _viewList;

    [Token(Token = "0x600EF9E")]
    [Address(RVA = "0xD8B420", Offset = "0xD89E20", VA = "0x180D8B420", Slot = "21")]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF9E token=0x600EF9E RVA=0xD8B420");
    }

    [Token(Token = "0x600EF9F")]
    [Address(RVA = "0xD8BA90", Offset = "0xD8A490", VA = "0x180D8BA90")]
    private void OnProductionComplete(ItemsProducerBase _, Item[] items, ProducingItemController producingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF9F token=0x600EF9F RVA=0xD8BA90");
    }

    [Token(Token = "0x600EFA0")]
    [Address(RVA = "0xD8BAB0", Offset = "0xD8A4B0", VA = "0x180D8BAB0")]
    private void InitButton(InteractionAction action, DefaultUIButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA0 token=0x600EFA0 RVA=0xD8BAB0");
    }

    [Token(Token = "0x600EFA1")]
    [Address(RVA = "0xD8BE10", Offset = "0xD8A810", VA = "0x180D8BE10", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA1 token=0x600EFA1 RVA=0xD8BE10");
    }

    [Token(Token = "0x600EFA2")]
    [Address(RVA = "0xD8C3A0", Offset = "0xD8ADA0", VA = "0x180D8C3A0")]
    public InteractionPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA2 token=0x600EFA2 RVA=0xD8C3A0");
    }

    [Token(Token = "0x600EFA3")]
    [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
    [CompilerGenerated]
    private DefaultUIButton _003CShowContents_003Eb__4_0(InteractionAction template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA3 token=0x600EFA3 RVA=0x702D20");
    }

    [Token(Token = "0x600EFA4")]
    [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
    [CompilerGenerated]
    private Transform _003CShowContents_003Eb__4_1(InteractionAction container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFA4 token=0x600EFA4 RVA=0x722BC0");
    }
}
