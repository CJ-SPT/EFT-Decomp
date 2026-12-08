// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ED9")]
public sealed class GridSortPanel : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003EDA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014576")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014577")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__10_0;

        [Token(Token = "0x6017EF0")]
        [Address(RVA = "0x1855180", Offset = "0x1853B80", VA = "0x181855180")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF0 token=0x6017EF0 RVA=0x1855180");
        }

        [Token(Token = "0x6017EF1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF1 token=0x6017EF1 RVA=0x6C2000");
        }

        [Token(Token = "0x6017EF2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CButtonClickHandler_003Eb__10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF2 token=0x6017EF2 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EDB")]
    [CompilerGenerated]
    private struct _003CSortAsync_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4014578")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014579")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401457A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GridSortPanel _003C_003E4__this;

        [Token(Token = "0x401457B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6017EF3")]
        [Address(RVA = "0x1855220", Offset = "0x1853C20", VA = "0x181855220", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF3 token=0x6017EF3 RVA=0x1855220");
        }

        [Token(Token = "0x6017EF4")]
        [Address(RVA = "0x18556B0", Offset = "0x18540B0", VA = "0x1818556B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF4 token=0x6017EF4 RVA=0x18556B0");
        }
    }

    [Token(Token = "0x401456F")]
    private const string SORT_ACCEPT_CONFIRMATION = "UI/Inventory/SortAcceptConfirmation";

    [Token(Token = "0x4014570")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4014571")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _loaderPanel;

    [Token(Token = "0x4014572")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4014573")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _inProgress;

    [Token(Token = "0x4014574")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private InventoryController _controller;

    [Token(Token = "0x4014575")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private CompoundItem _item;

    [Token(Token = "0x6017EE8")]
    [Address(RVA = "0x18547E0", Offset = "0x18531E0", VA = "0x1818547E0")]
    public void SetUnlockStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE8 token=0x6017EE8 RVA=0x18547E0");
    }

    [Token(Token = "0x6017EE9")]
    [Address(RVA = "0x1854880", Offset = "0x1853280", VA = "0x181854880")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE9 token=0x6017EE9 RVA=0x1854880");
    }

    [Token(Token = "0x6017EEA")]
    [Address(RVA = "0x1854930", Offset = "0x1853330", VA = "0x181854930")]
    public void Show(InventoryController controller, CompoundItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EEA token=0x6017EEA RVA=0x1854930");
    }

    [Token(Token = "0x6017EEB")]
    [Address(RVA = "0x18549E0", Offset = "0x18533E0", VA = "0x1818549E0")]
    private void ButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EEB token=0x6017EEB RVA=0x18549E0");
    }

    [Token(Token = "0x6017EEC")]
    [Address(RVA = "0x1854C80", Offset = "0x1853680", VA = "0x181854C80")]
    private void Sort()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EEC token=0x6017EEC RVA=0x1854C80");
    }

    [Token(Token = "0x6017EED")]
    [Address(RVA = "0x1854EC0", Offset = "0x18538C0", VA = "0x181854EC0")]
    [AsyncStateMachine(typeof(_003CSortAsync_003Ed__12))]
    private Task SortAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EED token=0x6017EED RVA=0x1854EC0");
    }

    [Token(Token = "0x6017EEE")]
    [Address(RVA = "0x1855070", Offset = "0x1853A70", VA = "0x181855070")]
    private void ChangeProgress(bool inProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EEE token=0x6017EEE RVA=0x1855070");
    }

    [Token(Token = "0x6017EEF")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GridSortPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EEF token=0x6017EEF RVA=0x6C3700");
    }
}
