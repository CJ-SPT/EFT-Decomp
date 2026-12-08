// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003706")]
public sealed class CaptchaWindow : HandoverSelectItemsWindow
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003707")]
    [CompilerGenerated]
    private struct _003CShowCorrectSelection_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x40119E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40119E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40119E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CaptchaWindow _003C_003E4__this;

        [Token(Token = "0x40119E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015160")]
        [Address(RVA = "0x1467460", Offset = "0x1465E60", VA = "0x181467460", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015160 token=0x6015160 RVA=0x1467460");
        }

        [Token(Token = "0x6015161")]
        [Address(RVA = "0x14677C0", Offset = "0x14661C0", VA = "0x1814677C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015161 token=0x6015161 RVA=0x14677C0");
        }
    }

    [Token(Token = "0x40119DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40119DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private ScrollRect _scroll;

    [Token(Token = "0x40119E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Action<IReadOnlyList<Item>> m_OnSubmitted;

    [Token(Token = "0x17003738")]
    protected override int GridWidth
    {
        [Token(Token = "0x601514B")]
        [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "47")]
        get
        {
            // Reimplemented token=0x0601514B nativeRVA=0xB5BCB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 6;
        }
    }

    [Token(Token = "0x17003739")]
    protected override int GridHeight
    {
        [Token(Token = "0x601514C")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "48")]
        get
        {
            // Reimplemented token=0x0601514C nativeRVA=0xB5BC10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 5;
        }
    }

    [Token(Token = "0x1700373A")]
    protected override bool CanStretchHorizontally
    {
        [Token(Token = "0x601514D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "50")]
        get
        {
            // Reimplemented token=0x0601514D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700373B")]
    protected override bool CloseOnAccept
    {
        [Token(Token = "0x601514E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "41")]
        get
        {
            // Reimplemented token=0x0601514E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700373C")]
    protected override bool IsModal
    {
        [Token(Token = "0x601514F")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "28")]
        get
        {
            // Reimplemented token=0x0601514F nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x14000429")]
    public event Action<IReadOnlyList<Item>> OnSubmitted
    {
        [Token(Token = "0x6015149")]
        [Address(RVA = "0x14663B0", Offset = "0x1464DB0", VA = "0x1814663B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015149 token=0x6015149 RVA=0x14663B0"); }
        [Token(Token = "0x601514A")]
        [Address(RVA = "0x14664D0", Offset = "0x1464ED0", VA = "0x1814664D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601514A token=0x601514A RVA=0x14664D0"); }
    }

    [Token(Token = "0x6015150")]
    [Address(RVA = "0x14665F0", Offset = "0x1464FF0", VA = "0x1814665F0")]
    public DialogWindowContext Show(
        string title,
        string description,
        ICollection<Item> items,
        Profile profile,
        ItemController controller,
        bool canShowCloseButton
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015150 token=0x6015150 RVA=0x14665F0");
    }

    [Token(Token = "0x6015151")]
    [Address(RVA = "0x1466730", Offset = "0x1465130", VA = "0x181466730")]
    public void UpdateCaptcha(string title, string description, ICollection<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015151 token=0x6015151 RVA=0x1466730");
    }

    [Token(Token = "0x6015152")]
    [Address(RVA = "0x14667F0", Offset = "0x14651F0", VA = "0x1814667F0", Slot = "60")]
    protected override bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015152 token=0x6015152 RVA=0x14667F0");
    }

    [Token(Token = "0x6015153")]
    [Address(RVA = "0x1466850", Offset = "0x1465250", VA = "0x181466850", Slot = "61")]
    protected override bool IsActive(Item item, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015153 token=0x6015153 RVA=0x1466850");
    }

    [Token(Token = "0x6015154")]
    [Address(RVA = "0x14668B0", Offset = "0x14652B0", VA = "0x1814668B0", Slot = "45")]
    protected override void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015154 token=0x6015154 RVA=0x14668B0");
    }

    [Token(Token = "0x6015155")]
    [Address(RVA = "0x1466940", Offset = "0x1465340", VA = "0x181466940")]
    public void ShowWrongSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015155 token=0x6015155 RVA=0x1466940");
    }

    [Token(Token = "0x6015156")]
    [Address(RVA = "0x1466A30", Offset = "0x1465430", VA = "0x181466A30")]
    [AsyncStateMachine(typeof(_003CShowCorrectSelection_003Ed__21))]
    public Task ShowCorrectSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015156 token=0x6015156 RVA=0x1466A30");
    }

    [Token(Token = "0x6015157")]
    [Address(RVA = "0x1466BE0", Offset = "0x14655E0", VA = "0x181466BE0", Slot = "51")]
    protected override void UpdateItems(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015157 token=0x6015157 RVA=0x1466BE0");
    }

    [Token(Token = "0x6015158")]
    [Address(RVA = "0x1466C30", Offset = "0x1465630", VA = "0x181466C30", Slot = "59")]
    protected override void TrySelectItemToHandover(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015158 token=0x6015158 RVA=0x1466C30");
    }

    [Token(Token = "0x6015159")]
    [Address(RVA = "0x1466D30", Offset = "0x1465730", VA = "0x181466D30", Slot = "44")]
    protected override void SetAcceptActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015159 token=0x6015159 RVA=0x1466D30");
    }

    [Token(Token = "0x601515A")]
    [Address(RVA = "0x1466EA0", Offset = "0x14658A0", VA = "0x181466EA0")]
    private void AddToSelection(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515A token=0x601515A RVA=0x1466EA0");
    }

    [Token(Token = "0x601515B")]
    [Address(RVA = "0x1466F20", Offset = "0x1465920", VA = "0x181466F20")]
    private void RemoveFromSelection(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515B token=0x601515B RVA=0x1466F20");
    }

    [Token(Token = "0x601515C")]
    [Address(RVA = "0x1466FA0", Offset = "0x14659A0", VA = "0x181466FA0", Slot = "62")]
    protected override void ClearSelectedList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515C token=0x601515C RVA=0x1466FA0");
    }

    [Token(Token = "0x601515D")]
    [Address(RVA = "0x1467270", Offset = "0x1465C70", VA = "0x181467270")]
    private void ResetScroll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515D token=0x601515D RVA=0x1467270");
    }

    [Token(Token = "0x601515E")]
    [Address(RVA = "0x14673A0", Offset = "0x1465DA0", VA = "0x1814673A0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515E token=0x601515E RVA=0x14673A0");
    }

    [Token(Token = "0x601515F")]
    [Address(RVA = "0x1467450", Offset = "0x1465E50", VA = "0x181467450")]
    public CaptchaWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601515F token=0x601515F RVA=0x1467450");
    }
}
