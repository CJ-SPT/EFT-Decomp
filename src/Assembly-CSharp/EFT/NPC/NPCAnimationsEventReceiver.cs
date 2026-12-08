// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x20022FD")]
public class NPCAnimationsEventReceiver : MonoBehaviour, IEventsConsumer
{
    [Token(Token = "0x400C896")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnCurrentAnimationEnded;

    [Token(Token = "0x400C897")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<int, bool> m_OnNeedChangeObjectVisibility;

    [Token(Token = "0x400C898")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<string> m_OnNeedToPlaySomeSound;

    [Token(Token = "0x400C899")]
    [FieldOffset(Offset = "0x38")]
    private AnimationEventsEmitter _animEventEmitter;

    [Token(Token = "0x400C89A")]
    [FieldOffset(Offset = "0x40")]
    private IAnimator _animator;

    [Token(Token = "0x400C89B")]
    [FieldOffset(Offset = "0x48")]
    private List<IEventsConsumer> _eventsConsumers;

    [Token(Token = "0x14000286")]
    public event Action OnCurrentAnimationEnded
    {
        [Token(Token = "0x600DFB2")]
        [Address(RVA = "0xC63DF0", Offset = "0xC627F0", VA = "0x180C63DF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB2 token=0x600DFB2 RVA=0xC63DF0"); }
        [Token(Token = "0x600DFB3")]
        [Address(RVA = "0xC63EE0", Offset = "0xC628E0", VA = "0x180C63EE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB3 token=0x600DFB3 RVA=0xC63EE0"); }
    }

    [Token(Token = "0x14000287")]
    public event Action<int, bool> OnNeedChangeObjectVisibility
    {
        [Token(Token = "0x600DFB4")]
        [Address(RVA = "0xC63FD0", Offset = "0xC629D0", VA = "0x180C63FD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB4 token=0x600DFB4 RVA=0xC63FD0"); }
        [Token(Token = "0x600DFB5")]
        [Address(RVA = "0xC640E0", Offset = "0xC62AE0", VA = "0x180C640E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB5 token=0x600DFB5 RVA=0xC640E0"); }
    }

    [Token(Token = "0x14000288")]
    public event Action<string> OnNeedToPlaySomeSound
    {
        [Token(Token = "0x600DFB6")]
        [Address(RVA = "0xC641F0", Offset = "0xC62BF0", VA = "0x180C641F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB6 token=0x600DFB6 RVA=0xC641F0"); }
        [Token(Token = "0x600DFB7")]
        [Address(RVA = "0xC64300", Offset = "0xC62D00", VA = "0x180C64300")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB7 token=0x600DFB7 RVA=0xC64300"); }
    }

    [Token(Token = "0x600DFB8")]
    [Address(RVA = "0xC64410", Offset = "0xC62E10", VA = "0x180C64410")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB8 token=0x600DFB8 RVA=0xC64410");
    }

    [Token(Token = "0x600DFB9")]
    [Address(RVA = "0xC64460", Offset = "0xC62E60", VA = "0x180C64460")]
    public void Initialize(Animator npcAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFB9 token=0x600DFB9 RVA=0xC64460");
    }

    [Token(Token = "0x600DFBA")]
    [Address(RVA = "0xC64660", Offset = "0xC63060", VA = "0x180C64660")]
    private void OnEventAction(int functionHashName, AnimationEventParameter parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBA token=0x600DFBA RVA=0xC64660");
    }

    [Token(Token = "0x600DFBB")]
    [Address(RVA = "0x90A3C0", Offset = "0x908DC0", VA = "0x18090A3C0", Slot = "44")]
    private void IEventsConsumer_002EOnCurrentAnimStateEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBB token=0x600DFBB RVA=0x90A3C0");
    }

    [Token(Token = "0x600DFBC")]
    [Address(RVA = "0xC646D0", Offset = "0xC630D0", VA = "0x180C646D0", Slot = "45")]
    private void IEventsConsumer_002EOnSetActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBC token=0x600DFBC RVA=0xC646D0");
    }

    [Token(Token = "0x600DFBD")]
    [Address(RVA = "0xC646F0", Offset = "0xC630F0", VA = "0x180C646F0", Slot = "46")]
    private void IEventsConsumer_002EOnDeactivateObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBD token=0x600DFBD RVA=0xC646F0");
    }

    [Token(Token = "0x600DFBE")]
    [Address(RVA = "0x75C8C0", Offset = "0x75B2C0", VA = "0x18075C8C0", Slot = "34")]
    private void IEventsConsumer_002EOnSound(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBE token=0x600DFBE RVA=0x75C8C0");
    }

    [Token(Token = "0x600DFBF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "50")]
    private void IEventsConsumer_002EOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFBF token=0x600DFBF RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    private void IEventsConsumer_002EOnAddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC0 token=0x600DFC0 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    private void IEventsConsumer_002EOnAddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC1 token=0x600DFC1 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    private void IEventsConsumer_002EOnArm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC2 token=0x600DFC2 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    private void IEventsConsumer_002EOnCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC3 token=0x600DFC3 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    private void IEventsConsumer_002EOnDelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC4 token=0x600DFC4 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    private void IEventsConsumer_002EOnDelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC5 token=0x600DFC5 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    private void IEventsConsumer_002EOnDisarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC6 token=0x600DFC6 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    private void IEventsConsumer_002EOnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC7 token=0x600DFC7 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    private void IEventsConsumer_002EOnFiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC8 token=0x600DFC8 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFC9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    private void IEventsConsumer_002EOnFoldOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFC9 token=0x600DFC9 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    private void IEventsConsumer_002EOnFoldOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCA token=0x600DFCA RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    private void IEventsConsumer_002EOnIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCB token=0x600DFCB RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    private void IEventsConsumer_002EOnMagHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCC token=0x600DFCC RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    private void IEventsConsumer_002EOnMagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCD token=0x600DFCD RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    private void IEventsConsumer_002EOnMagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCE token=0x600DFCE RVA=0x6C2000");
    }

    [Token(Token = "0x600DFCF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    private void IEventsConsumer_002EOnMagShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFCF token=0x600DFCF RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    private void IEventsConsumer_002EOnMessageName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD0 token=0x600DFD0 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void IEventsConsumer_002EOnMalfunctionOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD1 token=0x600DFD1 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    private void IEventsConsumer_002EOnModChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD2 token=0x600DFD2 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    private void IEventsConsumer_002EOnOffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD3 token=0x600DFD3 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    private void IEventsConsumer_002EOnOnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD4 token=0x600DFD4 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    private void IEventsConsumer_002EOnPutMagToRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD5 token=0x600DFD5 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    private void IEventsConsumer_002EOnRemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD6 token=0x600DFD6 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    private void IEventsConsumer_002EOnReplaceSecondMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD7 token=0x600DFD7 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    private void IEventsConsumer_002EOnShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD8 token=0x600DFD8 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFD9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    private void IEventsConsumer_002EOnShowAmmo(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFD9 token=0x600DFD9 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    private void IEventsConsumer_002EOnSoundAtPoint(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDA token=0x600DFDA RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    private void IEventsConsumer_002EOnStartUtilityOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDB token=0x600DFDB RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    private void IEventsConsumer_002EOnUseSecondMagForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDC token=0x600DFDC RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    private void IEventsConsumer_002EOnWeapIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDD token=0x600DFDD RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    private void IEventsConsumer_002EOnWeapOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDE token=0x600DFDE RVA=0x6C2000");
    }

    [Token(Token = "0x600DFDF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void IEventsConsumer_002EOnLauncherAppeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFDF token=0x600DFDF RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    private void IEventsConsumer_002EOnLauncherDisappeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE0 token=0x600DFE0 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    private void IEventsConsumer_002EOnShowMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE1 token=0x600DFE1 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    private void IEventsConsumer_002EOnSliderOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE2 token=0x600DFE2 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    private void IEventsConsumer_002EOnUseProp(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE3 token=0x600DFE3 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    private void IEventsConsumer_002EOnBackpackDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE4 token=0x600DFE4 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    private void IEventsConsumer_002EOnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE5 token=0x600DFE5 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    private void IEventsConsumer_002EOnThirdAction(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE6 token=0x600DFE6 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "51")]
    public void AimReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE7 token=0x600DFE7 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    public void IdleReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE8 token=0x600DFE8 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFE9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void DropWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFE9 token=0x600DFE9 RVA=0x6C2000");
    }

    [Token(Token = "0x600DFEA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public void ReloadTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFEA token=0x600DFEA RVA=0x6C2000");
    }

    [Token(Token = "0x600DFEB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    public void BipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFEB token=0x600DFEB RVA=0x6C2000");
    }

    [Token(Token = "0x600DFEC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "49")]
    public void BipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFEC token=0x600DFEC RVA=0x6C2000");
    }

    [Token(Token = "0x600DFED")]
    [Address(RVA = "0xC64710", Offset = "0xC63110", VA = "0x180C64710")]
    public NPCAnimationsEventReceiver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFED token=0x600DFED RVA=0xC64710");
    }
}
