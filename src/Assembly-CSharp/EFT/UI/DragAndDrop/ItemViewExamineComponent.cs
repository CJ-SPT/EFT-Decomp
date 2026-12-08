// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE4")]
public sealed class ItemViewExamineComponent : SerializedMonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EE5")]
    [CompilerGenerated]
    private struct _003CStartAnimation_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4014596")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014597")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014598")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemViewExamineComponent _003C_003E4__this;

        [Token(Token = "0x4014599")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task _003Ctimer_003E5__2;

        [Token(Token = "0x401459A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private double _003CstartTime_003E5__3;

        [Token(Token = "0x401459B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017F38")]
        [Address(RVA = "0x185A880", Offset = "0x1859280", VA = "0x18185A880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F38 token=0x6017F38 RVA=0x185A880");
        }

        [Token(Token = "0x6017F39")]
        [Address(RVA = "0x185ADD0", Offset = "0x18597D0", VA = "0x18185ADD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F39 token=0x6017F39 RVA=0x185ADD0");
        }
    }

    [Token(Token = "0x4014592")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private TextMeshProUGUI _progressLabel;

    [Token(Token = "0x4014593")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Slider _progressSlider;

    [Token(Token = "0x4014594")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private float _duration;

    [Token(Token = "0x4014595")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private CancellationTokenSource _taskCancellation;

    [Token(Token = "0x6017F33")]
    [Address(RVA = "0x185A230", Offset = "0x1858C30", VA = "0x18185A230")]
    public void Show(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F33 token=0x6017F33 RVA=0x185A230");
    }

    [Token(Token = "0x6017F34")]
    [Address(RVA = "0x185A4D0", Offset = "0x1858ED0", VA = "0x18185A4D0")]
    [AsyncStateMachine(typeof(_003CStartAnimation_003Ed__5))]
    private Task StartAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F34 token=0x6017F34 RVA=0x185A4D0");
    }

    [Token(Token = "0x6017F35")]
    [Address(RVA = "0x185A680", Offset = "0x1859080", VA = "0x18185A680")]
    private void SetProgress(float progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F35 token=0x6017F35 RVA=0x185A680");
    }

    [Token(Token = "0x6017F36")]
    [Address(RVA = "0x185A790", Offset = "0x1859190", VA = "0x18185A790")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F36 token=0x6017F36 RVA=0x185A790");
    }

    [Token(Token = "0x6017F37")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ItemViewExamineComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F37 token=0x6017F37 RVA=0x6C3700");
    }
}
