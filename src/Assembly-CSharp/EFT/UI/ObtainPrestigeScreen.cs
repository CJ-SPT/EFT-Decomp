// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039F8")]
public sealed class ObtainPrestigeScreen : StatedEftScreen<ObtainPrestigeScreen.ObtainPrestigeScreenController, ObtainPrestigeScreen>
{
    [Token(Token = "0x20039F9")]
    public sealed class ObtainPrestigeScreenController : EftSequenceScreenController<ObtainPrestigeScreenController, ObtainPrestigeScreen>
    {
        [Token(Token = "0x4012B56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4012B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly IEftSession Session;

        [Token(Token = "0x1700394D")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60162F6")]
            [Address(RVA = "0xF1A870", Offset = "0xF19270", VA = "0x180F1A870", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F6 token=0x60162F6 RVA=0xF1A870"); }
        }

        [Token(Token = "0x1700394E")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60162F7")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F7 token=0x60162F7 RVA=0x90B070"); }
        }

        [Token(Token = "0x60162F5")]
        [Address(RVA = "0x15FA110", Offset = "0x15F8B10", VA = "0x1815FA110")]
        public ObtainPrestigeScreenController(InventoryController inventoryController, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F5 token=0x60162F5 RVA=0x15FA110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20039FA")]
    [CompilerGenerated]
    private struct _003CHandleNextScreen_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x4012B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012B5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60162F8")]
        [Address(RVA = "0x15FA210", Offset = "0x15F8C10", VA = "0x1815FA210", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F8 token=0x60162F8 RVA=0x15FA210");
        }

        [Token(Token = "0x60162F9")]
        [Address(RVA = "0x15FA460", Offset = "0x15F8E60", VA = "0x1815FA460", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F9 token=0x60162F9 RVA=0x15FA460");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20039FB")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4012B5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012B5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012B5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObtainPrestigeScreen _003C_003E4__this;

        [Token(Token = "0x4012B5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEftSession session;

        [Token(Token = "0x4012B5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InventoryController inventoryController;

        [Token(Token = "0x4012B60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60162FA")]
        [Address(RVA = "0x15FA4C0", Offset = "0x15F8EC0", VA = "0x1815FA4C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162FA token=0x60162FA RVA=0x15FA4C0");
        }

        [Token(Token = "0x60162FB")]
        [Address(RVA = "0x15FAE20", Offset = "0x15F9820", VA = "0x1815FAE20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162FB token=0x60162FB RVA=0x15FAE20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20039FC")]
    [CompilerGenerated]
    private struct _003CShowAnotherState_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x4012B61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012B62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObtainPrestigeScreen _003C_003E4__this;

        [Token(Token = "0x4012B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int stateIndex;

        [Token(Token = "0x4012B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x4012B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60162FC")]
        [Address(RVA = "0x15FAE80", Offset = "0x15F9880", VA = "0x1815FAE80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162FC token=0x60162FC RVA=0x15FAE80");
        }

        [Token(Token = "0x60162FD")]
        [Address(RVA = "0x15FB750", Offset = "0x15FA150", VA = "0x1815FB750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162FD token=0x60162FD RVA=0x15FB750");
        }
    }

    [Token(Token = "0x4012B46")]
    private const float REFERENCE_BACKGROUND_WIDTH = 4280f;

    [Token(Token = "0x4012B47")]
    private const int RECT_WIDTH = 1920;

    [Token(Token = "0x4012B48")]
    private const int OFFSET = 250;

    [Token(Token = "0x4012B49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private PrestigeConformationState _confirmationState;

    [Token(Token = "0x4012B4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private PrestigeTransferItemsState _transferItemsState;

    [Token(Token = "0x4012B4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private PrestigeObtainAnimationState _obtainAnimationState;

    [Token(Token = "0x4012B4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private RectTransform _background;

    [Token(Token = "0x4012B4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _animationDuration;

    [Token(Token = "0x4012B4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private Ease _animationEase;

    [Token(Token = "0x4012B4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    [Range(1f, 20f)]
    private int _debugPrestigeLevel;

    [Token(Token = "0x4012B50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    [SerializeField]
    private bool _debugAnimation;

    [Token(Token = "0x4012B51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private EGameMode _debugGameMode;

    [Token(Token = "0x4012B52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private Tween _backgroundTween;

    [Token(Token = "0x4012B53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012B54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private IEftSession _session;

    [Token(Token = "0x4012B55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private int _prestigeToOpen;

    [Token(Token = "0x60162E7")]
    [Address(RVA = "0x15F8E30", Offset = "0x15F7830", VA = "0x1815F8E30", Slot = "25")]
    public override void Show(ObtainPrestigeScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162E7 token=0x60162E7 RVA=0x15F8E30");
    }

    [Token(Token = "0x60162E8")]
    [Address(RVA = "0x15F8F00", Offset = "0x15F7900", VA = "0x1815F8F00")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__18))]
    private Task Show(InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162E8 token=0x60162E8 RVA=0x15F8F00");
    }

    [Token(Token = "0x60162E9")]
    [Address(RVA = "0x15F9170", Offset = "0x15F7B70", VA = "0x1815F9170", Slot = "29")]
    protected override Task PrepareRegisteredStatesAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162E9 token=0x60162E9 RVA=0x15F9170");
    }

    [Token(Token = "0x60162EA")]
    [Address(RVA = "0x15F9480", Offset = "0x15F7E80", VA = "0x1815F9480")]
    private void AnimateBackground(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162EA token=0x60162EA RVA=0x15F9480");
    }

    [Token(Token = "0x60162EB")]
    [Address(RVA = "0x15F9770", Offset = "0x15F8170", VA = "0x1815F9770")]
    private float CalculateAnimationTime(float backgroundWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162EB token=0x60162EB RVA=0x15F9770");
    }

    [Token(Token = "0x60162EC")]
    [Address(RVA = "0x15F97A0", Offset = "0x15F81A0", VA = "0x1815F97A0")]
    private void SetScreenInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162EC token=0x60162EC RVA=0x15F97A0");
    }

    [Token(Token = "0x60162ED")]
    [Address(RVA = "0x15F9810", Offset = "0x15F8210", VA = "0x1815F9810", Slot = "30")]
    [AsyncStateMachine(typeof(_003CShowAnotherState_003Ed__23))]
    protected override Task ShowAnotherState(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162ED token=0x60162ED RVA=0x15F9810");
    }

    [Token(Token = "0x60162EE")]
    [Address(RVA = "0x15F99E0", Offset = "0x15F83E0", VA = "0x1815F99E0")]
    private void HandleAnimationComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162EE token=0x60162EE RVA=0x15F99E0");
    }

    [Token(Token = "0x60162EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    protected override void ShowNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162EF token=0x60162EF RVA=0x6C2000");
    }

    [Token(Token = "0x60162F0")]
    [Address(RVA = "0x15F9BD0", Offset = "0x15F85D0", VA = "0x1815F9BD0")]
    [AsyncStateMachine(typeof(_003CHandleNextScreen_003Ed__26))]
    private Task HandleNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F0 token=0x60162F0 RVA=0x15F9BD0");
    }

    [Token(Token = "0x60162F1")]
    [Address(RVA = "0x15F9D10", Offset = "0x15F8710", VA = "0x1815F9D10")]
    public ObtainPrestigeScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F1 token=0x60162F1 RVA=0x15F9D10");
    }

    [Token(Token = "0x60162F2")]
    [Address(RVA = "0x15F9D70", Offset = "0x15F8770", VA = "0x1815F9D70")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F2 token=0x60162F2 RVA=0x15F9D70");
    }

    [Token(Token = "0x60162F3")]
    [Address(RVA = "0x15F9DB0", Offset = "0x15F87B0", VA = "0x1815F9DB0")]
    [CompilerGenerated]
    private void _003CPrepareRegisteredStatesAsync_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F3 token=0x60162F3 RVA=0x15F9DB0");
    }

    [Token(Token = "0x60162F4")]
    [Address(RVA = "0x15F9F30", Offset = "0x15F8930", VA = "0x1815F9F30")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162F4 token=0x60162F4 RVA=0x15F9F30");
    }
}
