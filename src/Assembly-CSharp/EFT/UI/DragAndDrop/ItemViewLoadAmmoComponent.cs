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
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE6")]
public class ItemViewLoadAmmoComponent : SerializedMonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EE7")]
    [CompilerGenerated]
    private struct _003CStartAnimation_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x40145A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40145A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40145A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemViewLoadAmmoComponent _003C_003E4__this;

        [Token(Token = "0x40145A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private float _003Cprogress_003E5__2;

        [Token(Token = "0x40145A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017F3F")]
        [Address(RVA = "0x185B840", Offset = "0x185A240", VA = "0x18185B840", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3F token=0x6017F3F RVA=0x185B840");
        }

        [Token(Token = "0x6017F40")]
        [Address(RVA = "0x185BD80", Offset = "0x185A780", VA = "0x18185BD80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F40 token=0x6017F40 RVA=0x185BD80");
        }
    }

    [Token(Token = "0x401459C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Image _loadMagazineLoader;

    [Token(Token = "0x401459D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private GameObject _loadStopImage;

    [Token(Token = "0x401459E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ProgressSpinner _loadProgressSpinner;

    [Token(Token = "0x401459F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private float _oneAmmoDuration;

    [Token(Token = "0x40145A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private double _durationSeconds;

    [Token(Token = "0x40145A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private double _startTime;

    [Token(Token = "0x40145A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private double _startProgress;

    [Token(Token = "0x40145A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private CancellationTokenSource _taskCancellation;

    [Token(Token = "0x6017F3A")]
    [Address(RVA = "0x185AE30", Offset = "0x1859830", VA = "0x18185AE30")]
    public void Show(float oneAmmoDuration, int ammoTotal, int ammoDone = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3A token=0x6017F3A RVA=0x185AE30");
    }

    [Token(Token = "0x6017F3B")]
    [Address(RVA = "0x185B3F0", Offset = "0x1859DF0", VA = "0x18185B3F0")]
    [AsyncStateMachine(typeof(_003CStartAnimation_003Ed__9))]
    private Task StartAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3B token=0x6017F3B RVA=0x185B3F0");
    }

    [Token(Token = "0x6017F3C")]
    [Address(RVA = "0x185B5A0", Offset = "0x1859FA0", VA = "0x18185B5A0")]
    public void SetStopButtonStatus(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3C token=0x6017F3C RVA=0x185B5A0");
    }

    [Token(Token = "0x6017F3D")]
    [Address(RVA = "0x185B740", Offset = "0x185A140", VA = "0x18185B740")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3D token=0x6017F3D RVA=0x185B740");
    }

    [Token(Token = "0x6017F3E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ItemViewLoadAmmoComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F3E token=0x6017F3E RVA=0x6C3700");
    }
}
