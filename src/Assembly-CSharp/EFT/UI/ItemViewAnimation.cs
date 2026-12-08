// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003734")]
public sealed class ItemViewAnimation : SerializedMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003735")]
    [CompilerGenerated]
    private struct _003C_003CStartBackgroundBlinking_003Eg__BlinkingAnimation_007C22_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4011B1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011B20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011B21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemViewAnimation _003C_003E4__this;

        [Token(Token = "0x4011B22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x601528E")]
        [Address(RVA = "0x1482A50", Offset = "0x1481450", VA = "0x181482A50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528E token=0x601528E RVA=0x1482A50");
        }

        [Token(Token = "0x601528F")]
        [Address(RVA = "0x1482EB0", Offset = "0x14818B0", VA = "0x181482EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528F token=0x601528F RVA=0x1482EB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003736")]
    [CompilerGenerated]
    private struct _003C_003CStartBlinking_003Eg__BlinkingAnimation_007C24_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4011B23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011B24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011B25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemViewAnimation _003C_003E4__this;

        [Token(Token = "0x4011B26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6015290")]
        [Address(RVA = "0x1482F10", Offset = "0x1481910", VA = "0x181482F10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015290 token=0x6015290 RVA=0x1482F10");
        }

        [Token(Token = "0x6015291")]
        [Address(RVA = "0x14833C0", Offset = "0x1481DC0", VA = "0x1814833C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015291 token=0x6015291 RVA=0x14833C0");
        }
    }

    [Token(Token = "0x4011B10")]
    private const float BLINKING_CYCLE_SECONDS = 1f;

    [Token(Token = "0x4011B11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Transform _itemView;

    [Token(Token = "0x4011B12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Image _mainImage;

    [Token(Token = "0x4011B13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _colorPanel;

    [Token(Token = "0x4011B14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _notExaminedPanel;

    [Token(Token = "0x4011B15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ItemViewExamineComponent _examineComponentTemplate;

    [Token(Token = "0x4011B16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ItemViewLoadAmmoComponent _loadAmmoComponentTemplate;

    [Token(Token = "0x4011B17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private bool _searched;

    [Token(Token = "0x4011B18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    private bool _examined;

    [Token(Token = "0x4011B19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x92")]
    private bool _dragged;

    [Token(Token = "0x4011B1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x93")]
    private bool _blinking;

    [Token(Token = "0x4011B1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private bool _backgroundBlinking;

    [Token(Token = "0x4011B1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private ItemViewExamineComponent _examineComponent;

    [Token(Token = "0x4011B1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private ItemViewLoadAmmoComponent _loadAmmoComponent;

    [Token(Token = "0x4011B1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x6015275")]
    [Address(RVA = "0x1481180", Offset = "0x147FB80", VA = "0x181481180")]
    public void Init(Color backgroundColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015275 token=0x6015275 RVA=0x1481180");
    }

    [Token(Token = "0x6015276")]
    [Address(RVA = "0x1481190", Offset = "0x147FB90", VA = "0x181481190")]
    public void SetSearchedState(bool searched)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015276 token=0x6015276 RVA=0x1481190");
    }

    [Token(Token = "0x6015277")]
    [Address(RVA = "0x14811A0", Offset = "0x147FBA0", VA = "0x1814811A0")]
    public void SetBlinkingState(bool blinking)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015277 token=0x6015277 RVA=0x14811A0");
    }

    [Token(Token = "0x6015278")]
    [Address(RVA = "0x14811C0", Offset = "0x147FBC0", VA = "0x1814811C0")]
    public void SetDragState(bool beingDragged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015278 token=0x6015278 RVA=0x14811C0");
    }

    [Token(Token = "0x6015279")]
    [Address(RVA = "0x14811F0", Offset = "0x147FBF0", VA = "0x1814811F0")]
    public void SetExaminedState(bool examined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015279 token=0x6015279 RVA=0x14811F0");
    }

    [Token(Token = "0x601527A")]
    [Address(RVA = "0x1481220", Offset = "0x147FC20", VA = "0x181481220")]
    public void StartExamination(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527A token=0x601527A RVA=0x1481220");
    }

    [Token(Token = "0x601527B")]
    [Address(RVA = "0x1481330", Offset = "0x147FD30", VA = "0x181481330")]
    public void StopExamination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527B token=0x601527B RVA=0x1481330");
    }

    [Token(Token = "0x601527C")]
    [Address(RVA = "0x1481340", Offset = "0x147FD40", VA = "0x181481340")]
    private void StartBackgroundBlinking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527C token=0x601527C RVA=0x1481340");
    }

    [Token(Token = "0x601527D")]
    [Address(RVA = "0x1481580", Offset = "0x147FF80", VA = "0x181481580")]
    private void StopBackgroundBlinking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527D token=0x601527D RVA=0x1481580");
    }

    [Token(Token = "0x601527E")]
    [Address(RVA = "0x1481650", Offset = "0x1480050", VA = "0x181481650")]
    private void StartBlinking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527E token=0x601527E RVA=0x1481650");
    }

    [Token(Token = "0x601527F")]
    [Address(RVA = "0x1481890", Offset = "0x1480290", VA = "0x181481890")]
    private void StopBlinking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601527F token=0x601527F RVA=0x1481890");
    }

    [Token(Token = "0x6015280")]
    [Address(RVA = "0x1481970", Offset = "0x1480370", VA = "0x181481970")]
    public void StartSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015280 token=0x6015280 RVA=0x1481970");
    }

    [Token(Token = "0x6015281")]
    [Address(RVA = "0x1481A10", Offset = "0x1480410", VA = "0x181481A10")]
    private void StopSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015281 token=0x6015281 RVA=0x1481A10");
    }

    [Token(Token = "0x6015282")]
    [Address(RVA = "0x1481A20", Offset = "0x1480420", VA = "0x181481A20")]
    public void StartLoading(float oneAmmoDuration, int ammoTotal, int startCount = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015282 token=0x6015282 RVA=0x1481A20");
    }

    [Token(Token = "0x6015283")]
    [Address(RVA = "0x1481B60", Offset = "0x1480560", VA = "0x181481B60")]
    public void StopLoading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015283 token=0x6015283 RVA=0x1481B60");
    }

    [Token(Token = "0x6015284")]
    [Address(RVA = "0x1481B90", Offset = "0x1480590", VA = "0x181481B90", Slot = "10")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015284 token=0x6015284 RVA=0x1481B90");
    }

    [Token(Token = "0x6015285")]
    [Address(RVA = "0x1481C80", Offset = "0x1480680", VA = "0x181481C80", Slot = "11")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015285 token=0x6015285 RVA=0x1481C80");
    }

    [Token(Token = "0x6015286")]
    [Address(RVA = "0x1481D70", Offset = "0x1480770", VA = "0x181481D70")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015286 token=0x6015286 RVA=0x1481D70");
    }

    [Token(Token = "0x6015287")]
    [Address(RVA = "0x1481DE0", Offset = "0x14807E0", VA = "0x181481DE0")]
    private void UpdateMainImageAlpha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015287 token=0x6015287 RVA=0x1481DE0");
    }

    [Token(Token = "0x6015288")]
    [Address(RVA = "0x1481F10", Offset = "0x1480910", VA = "0x181481F10")]
    private void UpdateNotExaminedPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015288 token=0x6015288 RVA=0x1481F10");
    }

    [Token(Token = "0x6015289")]
    [Address(RVA = "0x1482010", Offset = "0x1480A10", VA = "0x181482010")]
    private void SetLoadingStatus(bool loading)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015289 token=0x6015289 RVA=0x1482010");
    }

    [Token(Token = "0x601528A")]
    [Address(RVA = "0x1482380", Offset = "0x1480D80", VA = "0x181482380")]
    private void SetExaminationStatus(bool examining)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528A token=0x601528A RVA=0x1482380");
    }

    [Token(Token = "0x601528B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ItemViewAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528B token=0x601528B RVA=0x6C3700");
    }

    [Token(Token = "0x601528C")]
    [Address(RVA = "0x14826F0", Offset = "0x14810F0", VA = "0x1814826F0")]
    [AsyncStateMachine(typeof(_003C_003CStartBackgroundBlinking_003Eg__BlinkingAnimation_007C22_0_003Ed))]
    [CompilerGenerated]
    private Task _003CStartBackgroundBlinking_003Eg__BlinkingAnimation_007C22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528C token=0x601528C RVA=0x14826F0");
    }

    [Token(Token = "0x601528D")]
    [Address(RVA = "0x14828A0", Offset = "0x14812A0", VA = "0x1814828A0")]
    [AsyncStateMachine(typeof(_003C_003CStartBlinking_003Eg__BlinkingAnimation_007C24_0_003Ed))]
    [CompilerGenerated]
    private Task _003CStartBlinking_003Eg__BlinkingAnimation_007C24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601528D token=0x601528D RVA=0x14828A0");
    }
}
