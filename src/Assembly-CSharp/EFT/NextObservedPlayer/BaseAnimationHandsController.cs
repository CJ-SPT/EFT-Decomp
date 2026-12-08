// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using EFT.GlobalEvents;
using EFT.NextObservedPlayer.Operations;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A55")]
public abstract class BaseAnimationHandsController : MonoBehaviour, IEventsConsumer
{
    [Token(Token = "0x400E947")]
    [FieldOffset(Offset = "0x20")]
    protected EHandsControllerType _handsControllerType;

    [Token(Token = "0x400E948")]
    [FieldOffset(Offset = "0x28")]
    private IAnimator _bodyAnimator;

    [Token(Token = "0x400E949")]
    [FieldOffset(Offset = "0x30")]
    private FirearmsAnimator _handsAnimator;

    [Token(Token = "0x400E94A")]
    [FieldOffset(Offset = "0x38")]
    private AnimationEventsEmitter _handsAnimationEventsEmitter;

    [Token(Token = "0x400E94B")]
    [FieldOffset(Offset = "0x40")]
    private Func<bool> _needFastForward;

    [Token(Token = "0x400E94C")]
    [FieldOffset(Offset = "0x48")]
    private Func<bool> _isPlayerCulled;

    [Token(Token = "0x400E94D")]
    [FieldOffset(Offset = "0x50")]
    private Action _unsubscribeFromEvent;

    [Token(Token = "0x400E94E")]
    [FieldOffset(Offset = "0x58")]
    private BundleAnimationBones _bundleAnimationBones;

    [Token(Token = "0x400E94F")]
    [FieldOffset(Offset = "0x60")]
    private HandsOperationAnimatorCallbacks _emptyCallbacks;

    [Token(Token = "0x400E950")]
    [FieldOffset(Offset = "0x68")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x400E951")]
    [FieldOffset(Offset = "0x70")]
    protected IHandOperation _currentHandsOperation;

    [Token(Token = "0x400E952")]
    [FieldOffset(Offset = "0x78")]
    public bool IsCompleted;

    [Token(Token = "0x170027FA")]
    protected HandsOperationAnimatorCallbacks CurrentHandsOperationCallbacks
    {
        [Token(Token = "0x601082C")]
        [Address(RVA = "0xF47D70", Offset = "0xF46770", VA = "0x180F47D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601082C token=0x601082C RVA=0xF47D70"); }
    }

    [Token(Token = "0x170027FB")]
    protected abstract Dictionary<Type, Func<IHandOperation>> HandsOperationFactories
    {
        [Token(Token = "0x601082D")]
        get;
    }

    [Token(Token = "0x170027FC")]
    public IAnimator BodyAnimator
    {
        [Token(Token = "0x601082E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0601082E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bodyAnimator;
        }
    }

    [Token(Token = "0x170027FD")]
    public FirearmsAnimator HandsAnimator
    {
        [Token(Token = "0x601082F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0601082F nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsAnimator;
        }
    }

    [Token(Token = "0x170027FE")]
    public AnimationEventsEmitter AnimationEventsEmitter
    {
        [Token(Token = "0x6010830")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06010830 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsAnimationEventsEmitter;
        }
        [Token(Token = "0x6010831")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010831 token=0x6010831 RVA=0x72C160"); }
    }

    [Token(Token = "0x6010832")]
    [Address(RVA = "0xF47DC0", Offset = "0xF467C0", VA = "0x180F47DC0")]
    public void Setup(
        IAnimator bodyAnimator,
        FirearmsAnimator handsAnimator,
        AnimationEventsEmitter animationEventsEmitter,
        EHandsControllerType controllerType,
        BundleAnimationBones bundleAnimationBones,
        Func<bool> NeedFastForward,
        Func<bool> isPlayerCulled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010832 token=0x6010832 RVA=0xF47DC0");
    }

    [Token(Token = "0x6010833")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetHandsAnimator(FirearmsAnimator firearmsAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010833 token=0x6010833 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6010834")]
    [Address(RVA = "0xF48160", Offset = "0xF46B60", VA = "0x180F48160")]
    public Task Spawn(float animationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010834 token=0x6010834 RVA=0xF48160");
    }

    [Token(Token = "0x6010835")]
    [Address(RVA = "0xF481E0", Offset = "0xF46BE0", VA = "0x180F481E0")]
    public Task Unspawn(RemoveHandsOperation.Input input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010835 token=0x6010835 RVA=0xF481E0");
    }

    [Token(Token = "0x6010836")]
    [Address(RVA = "0xF48260", Offset = "0xF46C60", VA = "0x180F48260")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010836 token=0x6010836 RVA=0xF48260");
    }

    [Token(Token = "0x6010837")]
    [Address(RVA = "0xF48270", Offset = "0xF46C70", VA = "0x180F48270", Slot = "55")]
    public virtual void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010837 token=0x6010837 RVA=0xF48270");
    }

    [Token(Token = "0x6010838")]
    public TO InitiateOperation<TCreateOperation, TI, TO>(TI input)
        where TCreateOperation : BaseHandsOperation<TI, TO>
        where TO : IHandsOperationResult
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010838 token=0x6010838 RVA=unavailable");
    }

    [Token(Token = "0x6010839")]
    [Address(RVA = "0xF482C0", Offset = "0xF46CC0", VA = "0x180F482C0")]
    private void OnSomePlayerCullingChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010839 token=0x6010839 RVA=0xF482C0");
    }

    [Token(Token = "0x601083A")]
    [Address(RVA = "0xF48310", Offset = "0xF46D10", VA = "0x180F48310")]
    public void FastForwardCurrentOperation(bool ignoreAllAndForce = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083A token=0x601083A RVA=0xF48310");
    }

    [Token(Token = "0x601083B")]
    [Address(RVA = "0xF483E0", Offset = "0xF46DE0", VA = "0x180F483E0")]
    public void CheckAbortCurrentOperation(CommandMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083B token=0x601083B RVA=0xF483E0");
    }

    [Token(Token = "0x601083C")]
    [Address(RVA = "0xF48440", Offset = "0xF46E40", VA = "0x180F48440")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083C token=0x601083C RVA=0xF48440");
    }

    [Token(Token = "0x601083D")]
    [Address(RVA = "0xF48460", Offset = "0xF46E60", VA = "0x180F48460")]
    public void ResetAimingAnimationsFlags()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083D token=0x601083D RVA=0xF48460");
    }

    [Token(Token = "0x601083E")]
    [Address(RVA = "0xF484B0", Offset = "0xF46EB0", VA = "0x180F484B0")]
    public void SetAimingInAnimator(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083E token=0x601083E RVA=0xF484B0");
    }

    [Token(Token = "0x601083F")]
    [Address(RVA = "0xF48530", Offset = "0xF46F30", VA = "0x180F48530", Slot = "56")]
    public virtual void OnAddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601083F token=0x601083F RVA=0xF48530");
    }

    [Token(Token = "0x6010840")]
    [Address(RVA = "0xF485B0", Offset = "0xF46FB0", VA = "0x180F485B0", Slot = "57")]
    public virtual void OnAddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010840 token=0x6010840 RVA=0xF485B0");
    }

    [Token(Token = "0x6010841")]
    [Address(RVA = "0xF48630", Offset = "0xF47030", VA = "0x180F48630", Slot = "58")]
    public virtual void OnCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010841 token=0x6010841 RVA=0xF48630");
    }

    [Token(Token = "0x6010842")]
    [Address(RVA = "0xF486A0", Offset = "0xF470A0", VA = "0x180F486A0", Slot = "59")]
    public virtual void OnDelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010842 token=0x6010842 RVA=0xF486A0");
    }

    [Token(Token = "0x6010843")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "60")]
    public virtual void OnDelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010843 token=0x6010843 RVA=0x6C2000");
    }

    [Token(Token = "0x6010844")]
    [Address(RVA = "0xF48720", Offset = "0xF47120", VA = "0x180F48720", Slot = "61")]
    public virtual void OnArm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010844 token=0x6010844 RVA=0xF48720");
    }

    [Token(Token = "0x6010845")]
    [Address(RVA = "0xF48750", Offset = "0xF47150", VA = "0x180F48750", Slot = "62")]
    public virtual void OnDisarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010845 token=0x6010845 RVA=0xF48750");
    }

    [Token(Token = "0x6010846")]
    [Address(RVA = "0xF487E0", Offset = "0xF471E0", VA = "0x180F487E0", Slot = "63")]
    public virtual void OnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010846 token=0x6010846 RVA=0xF487E0");
    }

    [Token(Token = "0x6010847")]
    [Address(RVA = "0xF48870", Offset = "0xF47270", VA = "0x180F48870", Slot = "64")]
    public virtual void OnFiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010847 token=0x6010847 RVA=0xF48870");
    }

    [Token(Token = "0x6010848")]
    [Address(RVA = "0xF488E0", Offset = "0xF472E0", VA = "0x180F488E0", Slot = "65")]
    public virtual void OnFoldOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010848 token=0x6010848 RVA=0xF488E0");
    }

    [Token(Token = "0x6010849")]
    [Address(RVA = "0xF48950", Offset = "0xF47350", VA = "0x180F48950", Slot = "66")]
    public virtual void OnFoldOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010849 token=0x6010849 RVA=0xF48950");
    }

    [Token(Token = "0x601084A")]
    [Address(RVA = "0xF489C0", Offset = "0xF473C0", VA = "0x180F489C0", Slot = "67")]
    public virtual void OnIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084A token=0x601084A RVA=0xF489C0");
    }

    [Token(Token = "0x601084B")]
    [Address(RVA = "0xF48B00", Offset = "0xF47500", VA = "0x180F48B00", Slot = "68")]
    public virtual void OnLauncherAppeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084B token=0x601084B RVA=0xF48B00");
    }

    [Token(Token = "0x601084C")]
    [Address(RVA = "0xF48B80", Offset = "0xF47580", VA = "0x180F48B80", Slot = "69")]
    public virtual void OnLauncherDisappeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084C token=0x601084C RVA=0xF48B80");
    }

    [Token(Token = "0x601084D")]
    [Address(RVA = "0xF48C00", Offset = "0xF47600", VA = "0x180F48C00", Slot = "70")]
    public virtual void OnMagHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084D token=0x601084D RVA=0xF48C00");
    }

    [Token(Token = "0x601084E")]
    [Address(RVA = "0xF48C70", Offset = "0xF47670", VA = "0x180F48C70", Slot = "71")]
    public virtual void OnMagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084E token=0x601084E RVA=0xF48C70");
    }

    [Token(Token = "0x601084F")]
    [Address(RVA = "0xF48CE0", Offset = "0xF476E0", VA = "0x180F48CE0", Slot = "72")]
    public virtual void OnMagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601084F token=0x601084F RVA=0xF48CE0");
    }

    [Token(Token = "0x6010850")]
    [Address(RVA = "0xF48D50", Offset = "0xF47750", VA = "0x180F48D50", Slot = "73")]
    public virtual void OnMagShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010850 token=0x6010850 RVA=0xF48D50");
    }

    [Token(Token = "0x6010851")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "74")]
    public virtual void OnMessageName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010851 token=0x6010851 RVA=0x6C2000");
    }

    [Token(Token = "0x6010852")]
    [Address(RVA = "0xF48DC0", Offset = "0xF477C0", VA = "0x180F48DC0", Slot = "75")]
    public virtual void OnMalfunctionOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010852 token=0x6010852 RVA=0xF48DC0");
    }

    [Token(Token = "0x6010853")]
    [Address(RVA = "0xF48E30", Offset = "0xF47830", VA = "0x180F48E30", Slot = "76")]
    public virtual void OnModChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010853 token=0x6010853 RVA=0xF48E30");
    }

    [Token(Token = "0x6010854")]
    [Address(RVA = "0xF48EA0", Offset = "0xF478A0", VA = "0x180F48EA0", Slot = "77")]
    public virtual void OnOffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010854 token=0x6010854 RVA=0xF48EA0");
    }

    [Token(Token = "0x6010855")]
    [Address(RVA = "0xF48ED0", Offset = "0xF478D0", VA = "0x180F48ED0", Slot = "78")]
    public virtual void OnOnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010855 token=0x6010855 RVA=0xF48ED0");
    }

    [Token(Token = "0x6010856")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "79")]
    public virtual void OnPutMagToRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010856 token=0x6010856 RVA=0x6C2000");
    }

    [Token(Token = "0x6010857")]
    [Address(RVA = "0xF48F00", Offset = "0xF47900", VA = "0x180F48F00", Slot = "80")]
    public virtual void OnRemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010857 token=0x6010857 RVA=0xF48F00");
    }

    [Token(Token = "0x6010858")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "81")]
    public virtual void OnReplaceSecondMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010858 token=0x6010858 RVA=0x6C2000");
    }

    [Token(Token = "0x6010859")]
    [Address(RVA = "0xF48F80", Offset = "0xF47980", VA = "0x180F48F80", Slot = "82")]
    public virtual void OnShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010859 token=0x6010859 RVA=0xF48F80");
    }

    [Token(Token = "0x601085A")]
    [Address(RVA = "0xF49000", Offset = "0xF47A00", VA = "0x180F49000", Slot = "83")]
    public virtual void OnShowAmmo(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085A token=0x601085A RVA=0xF49000");
    }

    [Token(Token = "0x601085B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "84")]
    public virtual void OnShowMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085B token=0x601085B RVA=0x6C2000");
    }

    [Token(Token = "0x601085C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "85")]
    public virtual void OnSliderOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085C token=0x601085C RVA=0x6C2000");
    }

    [Token(Token = "0x601085D")]
    [Address(RVA = "0xF49070", Offset = "0xF47A70", VA = "0x180F49070", Slot = "50")]
    private void IEventsConsumer_002EOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085D token=0x601085D RVA=0xF49070");
    }

    [Token(Token = "0x601085E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "86")]
    protected virtual void OnAnimatorOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085E token=0x601085E RVA=0x6C2000");
    }

    [Token(Token = "0x601085F")]
    [Address(RVA = "0xF49090", Offset = "0xF47A90", VA = "0x180F49090", Slot = "87")]
    public virtual void OnSound(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601085F token=0x601085F RVA=0xF49090");
    }

    [Token(Token = "0x6010860")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "88")]
    public virtual void OnSoundAtPoint(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010860 token=0x6010860 RVA=0x6C2000");
    }

    [Token(Token = "0x6010861")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "89")]
    public virtual void OnStartUtilityOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010861 token=0x6010861 RVA=0x6C2000");
    }

    [Token(Token = "0x6010862")]
    [Address(RVA = "0xF49110", Offset = "0xF47B10", VA = "0x180F49110", Slot = "90")]
    public virtual void OnThirdAction(int IntParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010862 token=0x6010862 RVA=0xF49110");
    }

    [Token(Token = "0x6010863")]
    [Address(RVA = "0xF491C0", Offset = "0xF47BC0", VA = "0x180F491C0", Slot = "91")]
    public virtual void OnUseProp(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010863 token=0x6010863 RVA=0xF491C0");
    }

    [Token(Token = "0x6010864")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "92")]
    public virtual void OnUseSecondMagForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010864 token=0x6010864 RVA=0x6C2000");
    }

    [Token(Token = "0x6010865")]
    [Address(RVA = "0xF491E0", Offset = "0xF47BE0", VA = "0x180F491E0", Slot = "93")]
    public virtual void OnWeapIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010865 token=0x6010865 RVA=0xF491E0");
    }

    [Token(Token = "0x6010866")]
    [Address(RVA = "0xF49250", Offset = "0xF47C50", VA = "0x180F49250", Slot = "94")]
    public virtual void OnWeapOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010866 token=0x6010866 RVA=0xF49250");
    }

    [Token(Token = "0x6010867")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "95")]
    public virtual void OnBackpackDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010867 token=0x6010867 RVA=0x6C2000");
    }

    [Token(Token = "0x6010868")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "96")]
    public virtual void OnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010868 token=0x6010868 RVA=0x6C2000");
    }

    [Token(Token = "0x6010869")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "97")]
    public virtual void OnCurrentAnimStateEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010869 token=0x6010869 RVA=0x6C2000");
    }

    [Token(Token = "0x601086A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "98")]
    public virtual void OnSetActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086A token=0x601086A RVA=0x6C2000");
    }

    [Token(Token = "0x601086B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "99")]
    public virtual void OnDeactivateObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086B token=0x601086B RVA=0x6C2000");
    }

    [Token(Token = "0x601086C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public void ReloadTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086C token=0x601086C RVA=0x6C2000");
    }

    [Token(Token = "0x601086D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    public void BipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086D token=0x601086D RVA=0x6C2000");
    }

    [Token(Token = "0x601086E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "49")]
    public void BipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086E token=0x601086E RVA=0x6C2000");
    }

    [Token(Token = "0x601086F")]
    [Address(RVA = "0xF492C0", Offset = "0xF47CC0", VA = "0x180F492C0", Slot = "51")]
    public void AimReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601086F token=0x601086F RVA=0xF492C0");
    }

    [Token(Token = "0x6010870")]
    [Address(RVA = "0xF492F0", Offset = "0xF47CF0", VA = "0x180F492F0", Slot = "52")]
    public void IdleReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010870 token=0x6010870 RVA=0xF492F0");
    }

    [Token(Token = "0x6010871")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void DropWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010871 token=0x6010871 RVA=0x6C2000");
    }

    [Token(Token = "0x6010872")]
    [Address(RVA = "0xF49320", Offset = "0xF47D20", VA = "0x180F49320")]
    protected BaseAnimationHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010872 token=0x6010872 RVA=0xF49320");
    }

    [Token(Token = "0x6010873")]
    [Address(RVA = "0xF494C0", Offset = "0xF47EC0", VA = "0x180F494C0")]
    [CompilerGenerated]
    private void _003CSetup_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010873 token=0x6010873 RVA=0xF494C0");
    }

    [Token(Token = "0x6010874")]
    [Address(RVA = "0xF482C0", Offset = "0xF46CC0", VA = "0x180F482C0")]
    [CompilerGenerated]
    private void _003CSetup_003Eb__22_1(ObservedPlayerCullingChangedEvent raisedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010874 token=0x6010874 RVA=0xF482C0");
    }
}
