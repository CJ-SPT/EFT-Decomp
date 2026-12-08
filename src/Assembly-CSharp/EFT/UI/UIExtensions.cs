// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C93")]
public static class UIExtensions
{
    [Token(Token = "0x2003C94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x401390F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialogWindowContext messageContext;

        [Token(Token = "0x601708B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708B token=0x601708B RVA=0x6C2000");
        }

        [Token(Token = "0x601708C")]
        [Address(RVA = "0x1757F90", Offset = "0x1756990", VA = "0x181757F90")]
        internal void _003CTryShowDestroyItemsDialog_003Eg__RemoveHandler_007C0(RemoveItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708C token=0x601708C RVA=0x1757F90");
        }

        [Token(Token = "0x601708D")]
        [Address(RVA = "0x1757F90", Offset = "0x1756990", VA = "0x181757F90")]
        internal void _003CTryShowDestroyItemsDialog_003Eg__AddHandler_007C1(AddItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708D token=0x601708D RVA=0x1757F90");
        }

        [Token(Token = "0x601708E")]
        [Address(RVA = "0x1757F90", Offset = "0x1756990", VA = "0x181757F90")]
        internal void _003CTryShowDestroyItemsDialog_003Eg__RefreshHandler_007C2(RefreshItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708E token=0x601708E RVA=0x1757F90");
        }

        [Token(Token = "0x601708F")]
        [Address(RVA = "0x1757F90", Offset = "0x1756990", VA = "0x181757F90")]
        internal void _003CTryShowDestroyItemsDialog_003Eg__CloseMessage_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708F token=0x601708F RVA=0x1757F90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C95")]
    [CompilerGenerated]
    private struct _003CTryShowDestroyItemsDialog_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4013910")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013911")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4013912")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IOperationResult operationResult;

        [Token(Token = "0x4013913")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

        [Token(Token = "0x4013914")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IItemOwner _003CfromController_003E5__2;

        [Token(Token = "0x4013915")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IItemOwner _003CtoController_003E5__3;

        [Token(Token = "0x4013916")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6017090")]
        [Address(RVA = "0x1757FC0", Offset = "0x17569C0", VA = "0x181757FC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017090 token=0x6017090 RVA=0x1757FC0");
        }

        [Token(Token = "0x6017091")]
        [Address(RVA = "0x1758900", Offset = "0x1757300", VA = "0x181758900", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017091 token=0x6017091 RVA=0x1758900");
        }
    }

    [Token(Token = "0x6017086")]
    [Address(RVA = "0x1756F40", Offset = "0x1755940", VA = "0x181756F40")]
    public static Vector3 ClampMousePositionToScreenRect(this Vector3 mousePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017086 token=0x6017086 RVA=0x1756F40");
    }

    [Token(Token = "0x6017087")]
    [Address(RVA = "0x1757030", Offset = "0x1755A30", VA = "0x181757030")]
    public static bool GetIsScrollActive(this ScrollRect scroll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017087 token=0x6017087 RVA=0x1757030");
    }

    [Token(Token = "0x6017088")]
    [Address(RVA = "0x17571E0", Offset = "0x1755BE0", VA = "0x1817571E0")]
    public static void KeepChildInScrollViewPort(
        this ScrollRect scrollRect,
        RectTransform child,
        [Optional] [DefaultParameterValue(0)] EMoveDirection moveDirection,
        [Optional] Vector2 margin
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017088 token=0x6017088 RVA=0x17571E0");
    }

    [Token(Token = "0x6017089")]
    [Address(RVA = "0x1757C40", Offset = "0x1756640", VA = "0x181757C40")]
    [AsyncStateMachine(typeof(_003CTryShowDestroyItemsDialog_003Ed__3))]
    public static Task<bool> TryShowDestroyItemsDialog(this IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017089 token=0x6017089 RVA=0x1757C40");
    }

    [Token(Token = "0x601708A")]
    [Address(RVA = "0x1757DE0", Offset = "0x17567E0", VA = "0x181757DE0")]
    public static Task<bool> TryShowDestroyItemsDialog(this Error operationError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601708A token=0x601708A RVA=0x1757DE0");
    }
}
