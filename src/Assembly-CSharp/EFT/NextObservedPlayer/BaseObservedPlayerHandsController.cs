// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A9A")]
public abstract class BaseObservedPlayerHandsController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A9B")]
    [CompilerGenerated]
    private struct _003CUnspawn_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400EBA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EBA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EBA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseObservedPlayerHandsController _003C_003E4__this;

        [Token(Token = "0x400EBA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float animationSpeed;

        [Token(Token = "0x400EBA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool fastHide;

        [Token(Token = "0x400EBAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010AB7")]
        [Address(RVA = "0xF89B50", Offset = "0xF88550", VA = "0x180F89B50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB7 token=0x6010AB7 RVA=0xF89B50");
        }

        [Token(Token = "0x6010AB8")]
        [Address(RVA = "0xF89EF0", Offset = "0xF888F0", VA = "0x180F89EF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB8 token=0x6010AB8 RVA=0xF89EF0");
        }
    }

    [Token(Token = "0x400EBA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly TimeSpan _executeCommandTimeout;

    [Token(Token = "0x400EBA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private BaseAnimationHandsController _handsAnimationController;

    [Token(Token = "0x400EBA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ObservedPlayerHandsController _handsController;

    [Token(Token = "0x17002868")]
    public FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x6010AAC")]
        [Address(RVA = "0xF89080", Offset = "0xF87A80", VA = "0x180F89080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AAC token=0x6010AAC RVA=0xF89080"); }
    }

    [Token(Token = "0x17002869")]
    public BaseAnimationHandsController HandsAnimationController
    {
        [Token(Token = "0x6010AAD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06010AAD nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsAnimationController;
        }
    }

    [Token(Token = "0x6010AAE")]
    [Address(RVA = "0xF890A0", Offset = "0xF87AA0", VA = "0x180F890A0")]
    public static BaseObservedPlayerHandsController CreateInstance(
        EHandsControllerType controllerType,
        GameObject gameObject,
        IPlayer player,
        PlayerBones bones,
        ObservedPlayerHandsController handsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AAE token=0x6010AAE RVA=0xF890A0");
    }

    [Token(Token = "0x6010AAF")]
    [Address(RVA = "0xF89550", Offset = "0xF87F50", VA = "0x180F89550")]
    protected BaseObservedPlayerHandsController(BaseAnimationHandsController handsAnimationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AAF token=0x6010AAF RVA=0xF89550");
    }

    [Token(Token = "0x6010AB0")]
    [Address(RVA = "0xF89640", Offset = "0xF88040", VA = "0x180F89640")]
    public void Setup(
        ObservedPlayerHandsController handsController,
        IAnimator playerAnimator,
        FirearmsAnimator weaponPrefabFirearmsAnimator,
        AnimationEventsEmitter weaponPrefabAnimationEventsEmitter,
        EHandsControllerType handsControllerType,
        Func<bool> needFastForward,
        Func<bool> isPlayerCulled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB0 token=0x6010AB0 RVA=0xF89640");
    }

    [Token(Token = "0x6010AB1")]
    [Address(RVA = "0xF89720", Offset = "0xF88120", VA = "0x180F89720", Slot = "4")]
    public virtual Task Spawn(float animationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB1 token=0x6010AB1 RVA=0xF89720");
    }

    [Token(Token = "0x6010AB2")]
    [Address(RVA = "0xF897B0", Offset = "0xF881B0", VA = "0x180F897B0", Slot = "5")]
    [AsyncStateMachine(typeof(_003CUnspawn_003Ed__11))]
    public virtual Task Unspawn(float animationSpeed, bool fastHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB2 token=0x6010AB2 RVA=0xF897B0");
    }

    [Token(Token = "0x6010AB3")]
    [Address(RVA = "0xF89990", Offset = "0xF88390", VA = "0x180F89990", Slot = "6")]
    public virtual void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB3 token=0x6010AB3 RVA=0xF89990");
    }

    [Token(Token = "0x6010AB4")]
    [Address(RVA = "0xF89A40", Offset = "0xF88440", VA = "0x180F89A40")]
    public Task ChangeMod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB4 token=0x6010AB4 RVA=0xF89A40");
    }

    [Token(Token = "0x6010AB5")]
    public abstract Task Execute(ICommandMessage command);

    [Token(Token = "0x6010AB6")]
    [Address(RVA = "0xF89AC0", Offset = "0xF884C0", VA = "0x180F89AC0")]
    public void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AB6 token=0x6010AB6 RVA=0xF89AC0");
    }
}
