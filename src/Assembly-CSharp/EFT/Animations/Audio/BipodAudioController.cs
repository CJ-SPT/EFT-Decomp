// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Audio.Data;
using Audio.Weapons;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations.Audio;

[Token(Token = "0x20029AB")]
public class BipodAudioController : MonoBehaviour, IWeaponModAudioController, IEventsConsumer
{
    [Token(Token = "0x400E688")]
    private const float CHECK_SURFACE_RAYCAST_LENGTH = 1f;

    [Token(Token = "0x400E689")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioMultipleClipContainer _bipodOpenSounds;

    [Token(Token = "0x400E68A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioMultipleClipContainer _bipodCloseSounds;

    [Token(Token = "0x400E68B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SurfaceSoundContainers _bipodMountSurfaceSounds;

    [Token(Token = "0x400E68C")]
    [FieldOffset(Offset = "0x38")]
    private IObserverToPlayerBridge _playerBridge;

    [Token(Token = "0x400E68D")]
    [FieldOffset(Offset = "0x40")]
    private FirearmsAnimator _firearmsAnimator;

    [Token(Token = "0x400E68E")]
    [FieldOffset(Offset = "0x48")]
    private IEnumerator _timerCoroutine;

    [Token(Token = "0x60103D0")]
    [Address(RVA = "0xF05300", Offset = "0xF03D00", VA = "0x180F05300", Slot = "4")]
    public void Init(int playerRaidId, FirearmsAnimator firearmsAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D0 token=0x60103D0 RVA=0xF05300");
    }

    [Token(Token = "0x60103D1")]
    [Address(RVA = "0xF05580", Offset = "0xF03F80", VA = "0x180F05580")]
    private void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D1 token=0x60103D1 RVA=0xF05580");
    }

    [Token(Token = "0x60103D2")]
    [Address(RVA = "0xF05580", Offset = "0xF03F80", VA = "0x180F05580")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D2 token=0x60103D2 RVA=0xF05580");
    }

    [Token(Token = "0x60103D3")]
    [Address(RVA = "0xF056E0", Offset = "0xF040E0", VA = "0x180F056E0")]
    private void SubscribeToAnimatorEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D3 token=0x60103D3 RVA=0xF056E0");
    }

    [Token(Token = "0x60103D4")]
    [Address(RVA = "0xF05700", Offset = "0xF04100", VA = "0x180F05700")]
    private void UnsubscribeFromAnimatorEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D4 token=0x60103D4 RVA=0xF05700");
    }

    [Token(Token = "0x60103D5")]
    [Address(RVA = "0xF05760", Offset = "0xF04160", VA = "0x180F05760")]
    private void OnBipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D5 token=0x60103D5 RVA=0xF05760");
    }

    [Token(Token = "0x60103D6")]
    [Address(RVA = "0xF05770", Offset = "0xF04170", VA = "0x180F05770")]
    private void OnBipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D6 token=0x60103D6 RVA=0xF05770");
    }

    [Token(Token = "0x60103D7")]
    [Address(RVA = "0xF05780", Offset = "0xF04180", VA = "0x180F05780")]
    private void EnterMountedStateHandler(float timeToMount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D7 token=0x60103D7 RVA=0xF05780");
    }

    [Token(Token = "0x60103D8")]
    [Address(RVA = "0xF058E0", Offset = "0xF042E0", VA = "0x180F058E0")]
    private void ExitMountedStateHandler(float timeToUnmount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D8 token=0x60103D8 RVA=0xF058E0");
    }

    [Token(Token = "0x60103D9")]
    [Address(RVA = "0xF05980", Offset = "0xF04380", VA = "0x180F05980")]
    private void PlayMountSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103D9 token=0x60103D9 RVA=0xF05980");
    }

    [Token(Token = "0x60103DA")]
    [Address(RVA = "0xF05C20", Offset = "0xF04620", VA = "0x180F05C20")]
    private void PlayAtPoint(IAudioClipContainer clipContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DA token=0x60103DA RVA=0xF05C20");
    }

    [Token(Token = "0x60103DB")]
    [Address(RVA = "0xF06060", Offset = "0xF04A60", VA = "0x180F06060", Slot = "5")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DB token=0x60103DB RVA=0xF06060");
    }

    [Token(Token = "0x60103DC")]
    [Address(RVA = "0xF06240", Offset = "0xF04C40", VA = "0x180F06240")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DC token=0x60103DC RVA=0xF06240");
    }

    [Token(Token = "0x60103DD")]
    [Address(RVA = "0xF063C0", Offset = "0xF04DC0", VA = "0x180F063C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DD token=0x60103DD RVA=0xF063C0");
    }

    [Token(Token = "0x60103DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    private void IEventsConsumer_002EOnUseProp(bool boolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DE token=0x60103DE RVA=0x6C2000");
    }

    [Token(Token = "0x60103DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    private void IEventsConsumer_002EOnAddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103DF token=0x60103DF RVA=0x6C2000");
    }

    [Token(Token = "0x60103E0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    private void IEventsConsumer_002EOnAddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E0 token=0x60103E0 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    private void IEventsConsumer_002EOnArm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E1 token=0x60103E1 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    private void IEventsConsumer_002EOnCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E2 token=0x60103E2 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    private void IEventsConsumer_002EOnDelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E3 token=0x60103E3 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    private void IEventsConsumer_002EOnDelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E4 token=0x60103E4 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    private void IEventsConsumer_002EOnDisarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E5 token=0x60103E5 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    private void IEventsConsumer_002EOnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E6 token=0x60103E6 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    private void IEventsConsumer_002EOnFiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E7 token=0x60103E7 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    private void IEventsConsumer_002EOnFoldOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E8 token=0x60103E8 RVA=0x6C2000");
    }

    [Token(Token = "0x60103E9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void IEventsConsumer_002EOnFoldOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103E9 token=0x60103E9 RVA=0x6C2000");
    }

    [Token(Token = "0x60103EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    private void IEventsConsumer_002EOnIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103EA token=0x60103EA RVA=0x6C2000");
    }

    [Token(Token = "0x60103EB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    private void IEventsConsumer_002EOnMalfunctionOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103EB token=0x60103EB RVA=0x6C2000");
    }

    [Token(Token = "0x60103EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    private void IEventsConsumer_002EOnMagHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103EC token=0x60103EC RVA=0x6C2000");
    }

    [Token(Token = "0x60103ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    private void IEventsConsumer_002EOnMagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103ED token=0x60103ED RVA=0x6C2000");
    }

    [Token(Token = "0x60103EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    private void IEventsConsumer_002EOnMagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103EE token=0x60103EE RVA=0x6C2000");
    }

    [Token(Token = "0x60103EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void IEventsConsumer_002EOnMagShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103EF token=0x60103EF RVA=0x6C2000");
    }

    [Token(Token = "0x60103F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    private void IEventsConsumer_002EOnMessageName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F0 token=0x60103F0 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    private void IEventsConsumer_002EOnModChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F1 token=0x60103F1 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    private void IEventsConsumer_002EOnOffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F2 token=0x60103F2 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    private void IEventsConsumer_002EOnOnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F3 token=0x60103F3 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    private void IEventsConsumer_002EOnPutMagToRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F4 token=0x60103F4 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    private void IEventsConsumer_002EOnRemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F5 token=0x60103F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    private void IEventsConsumer_002EOnReplaceSecondMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F6 token=0x60103F6 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    private void IEventsConsumer_002EOnShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F7 token=0x60103F7 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    private void IEventsConsumer_002EOnShowAmmo(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F8 token=0x60103F8 RVA=0x6C2000");
    }

    [Token(Token = "0x60103F9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public void OnSliderOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103F9 token=0x60103F9 RVA=0x6C2000");
    }

    [Token(Token = "0x60103FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    private void IEventsConsumer_002EOnSound(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FA token=0x60103FA RVA=0x6C2000");
    }

    [Token(Token = "0x60103FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    private void IEventsConsumer_002EOnSoundAtPoint(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FB token=0x60103FB RVA=0x6C2000");
    }

    [Token(Token = "0x60103FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    private void IEventsConsumer_002EOnStartUtilityOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FC token=0x60103FC RVA=0x6C2000");
    }

    [Token(Token = "0x60103FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    private void IEventsConsumer_002EOnThirdAction(int IntParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FD token=0x60103FD RVA=0x6C2000");
    }

    [Token(Token = "0x60103FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    private void IEventsConsumer_002EOnUseSecondMagForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FE token=0x60103FE RVA=0x6C2000");
    }

    [Token(Token = "0x60103FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    private void IEventsConsumer_002EOnWeapIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060103FF token=0x60103FF RVA=0x6C2000");
    }

    [Token(Token = "0x6010400")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    private void IEventsConsumer_002EOnWeapOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010400 token=0x6010400 RVA=0x6C2000");
    }

    [Token(Token = "0x6010401")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    private void IEventsConsumer_002EOnBackpackDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010401 token=0x6010401 RVA=0x6C2000");
    }

    [Token(Token = "0x6010402")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    private void IEventsConsumer_002EOnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010402 token=0x6010402 RVA=0x6C2000");
    }

    [Token(Token = "0x6010403")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    private void IEventsConsumer_002EOnLauncherAppeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010403 token=0x6010403 RVA=0x6C2000");
    }

    [Token(Token = "0x6010404")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    private void IEventsConsumer_002EOnLauncherDisappeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010404 token=0x6010404 RVA=0x6C2000");
    }

    [Token(Token = "0x6010405")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    private void IEventsConsumer_002EOnShowMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010405 token=0x6010405 RVA=0x6C2000");
    }

    [Token(Token = "0x6010406")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    private void IEventsConsumer_002EOnCurrentAnimStateEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010406 token=0x6010406 RVA=0x6C2000");
    }

    [Token(Token = "0x6010407")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    private void IEventsConsumer_002EOnSetActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010407 token=0x6010407 RVA=0x6C2000");
    }

    [Token(Token = "0x6010408")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    private void IEventsConsumer_002EOnDeactivateObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010408 token=0x6010408 RVA=0x6C2000");
    }

    [Token(Token = "0x6010409")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "49")]
    private void IEventsConsumer_002EReloadTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010409 token=0x6010409 RVA=0x6C2000");
    }

    [Token(Token = "0x601040A")]
    [Address(RVA = "0xF05760", Offset = "0xF04160", VA = "0x180F05760", Slot = "50")]
    private void IEventsConsumer_002EBipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040A token=0x601040A RVA=0xF05760");
    }

    [Token(Token = "0x601040B")]
    [Address(RVA = "0xF05770", Offset = "0xF04170", VA = "0x180F05770", Slot = "51")]
    private void IEventsConsumer_002EBipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040B token=0x601040B RVA=0xF05770");
    }

    [Token(Token = "0x601040C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    private void IEventsConsumer_002EOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040C token=0x601040C RVA=0x6C2000");
    }

    [Token(Token = "0x601040D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    private void IEventsConsumer_002EAimReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040D token=0x601040D RVA=0x6C2000");
    }

    [Token(Token = "0x601040E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "54")]
    private void IEventsConsumer_002EIdleReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040E token=0x601040E RVA=0x6C2000");
    }

    [Token(Token = "0x601040F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    private void IEventsConsumer_002EDropWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601040F token=0x601040F RVA=0x6C2000");
    }

    [Token(Token = "0x6010410")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BipodAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010410 token=0x6010410 RVA=0x6C3700");
    }
}
