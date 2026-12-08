// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003A86")]
public class SimpleContextMenu : UIElement, IPointerExitHandler, IEventSystemHandler
{
    [Token(Token = "0x2003A87")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0<T>
        where T : struct, Enum
    {
        [Token(Token = "0x4012E53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SimpleContextMenu _003C_003E4__this;

        [Token(Token = "0x4012E54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ContextInteractions<T> contextInteractions;

        [Token(Token = "0x6016588")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016588 token=0x6016588 RVA=unavailable");
        }

        [Token(Token = "0x6016589")]
        internal void _003CShowMenu_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016589 token=0x6016589 RVA=unavailable");
        }

        [Token(Token = "0x601658A")]
        internal void _003CShowMenu_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601658A token=0x601658A RVA=unavailable");
        }
    }

    [Token(Token = "0x4012E50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private InteractionButtonsContainer _interactionButtonsContainer;

    [Token(Token = "0x4012E51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<PointerEventData> m_OnMouseExit;

    [NonSerialized]
    [Token(Token = "0x4012E52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public readonly BindableEvent OnMenuClosed;

    [Token(Token = "0x17003993")]
    public SimpleContextMenu SubMenuTemplate
    {
        [Token(Token = "0x601657F")]
        [Address(RVA = "0x163AB10", Offset = "0x1639510", VA = "0x18163AB10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657F token=0x601657F RVA=0x163AB10"); }
    }

    [Token(Token = "0x1400047A")]
    public event Action<PointerEventData> OnMouseExit
    {
        [Token(Token = "0x601657D")]
        [Address(RVA = "0x163A8F0", Offset = "0x16392F0", VA = "0x18163A8F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657D token=0x601657D RVA=0x163A8F0"); }
        [Token(Token = "0x601657E")]
        [Address(RVA = "0x163AA00", Offset = "0x1639400", VA = "0x18163AA00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657E token=0x601657E RVA=0x163AA00"); }
    }

    [Token(Token = "0x6016580")]
    public virtual void Show<T>(
        Vector2 position,
        ContextInteractions<T> contextInteractions,
        [Optional] IReadOnlyDictionary<T, string> names,
        [Optional] Item item
    )
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016580 token=0x6016580 RVA=unavailable");
    }

    [Token(Token = "0x6016581")]
    public virtual void Show<T>(
        Vector2 position,
        ContextInteractions<T> contextInteractions,
        IReadOnlyDictionary<T, string> names,
        IReadOnlyDictionary<T, Sprite> icons
    )
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016581 token=0x6016581 RVA=unavailable");
    }

    [Token(Token = "0x6016582")]
    [Address(RVA = "0x163AB80", Offset = "0x1639580", VA = "0x18163AB80", Slot = "19")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016582 token=0x6016582 RVA=0x163AB80");
    }

    [Token(Token = "0x6016583")]
    private void ShowMenu<T>(
        Vector2 position,
        ContextInteractions<T> contextInteractions,
        IReadOnlyDictionary<T, string> names,
        IReadOnlyDictionary<T, Sprite> icons,
        Item item
    )
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016583 token=0x6016583 RVA=unavailable");
    }

    [Token(Token = "0x6016584")]
    [Address(RVA = "0x163ABA0", Offset = "0x16395A0", VA = "0x18163ABA0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016584 token=0x6016584 RVA=0x163ABA0");
    }

    [Token(Token = "0x6016585")]
    [Address(RVA = "0x163ACA0", Offset = "0x16396A0", VA = "0x18163ACA0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016585 token=0x6016585 RVA=0x163ACA0");
    }

    [Token(Token = "0x6016586")]
    [Address(RVA = "0x163AD10", Offset = "0x1639710", VA = "0x18163AD10", Slot = "16")]
    protected override void CorrectPosition([Optional] MarginsRect margins)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016586 token=0x6016586 RVA=0x163AD10");
    }

    [Token(Token = "0x6016587")]
    [Address(RVA = "0x163AF30", Offset = "0x1639930", VA = "0x18163AF30")]
    public SimpleContextMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016587 token=0x6016587 RVA=0x163AF30");
    }
}
