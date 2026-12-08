// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035A1")]
public class TreeInteractive : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
    [Token(Token = "0x20035A2")]
    private struct BushSoundState
    {
        [Token(Token = "0x40112C2")]
        [FieldOffset(Offset = "0x0")]
        public BetterSource Source;

        [Token(Token = "0x40112C3")]
        [FieldOffset(Offset = "0x8")]
        public IObserverToPlayerBridge Player;

        [Token(Token = "0x40112C4")]
        [FieldOffset(Offset = "0x10")]
        public float LastVolume;
    }

    [Token(Token = "0x40112B8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public SoundBank _soundBank;

    [Token(Token = "0x40112B9")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<Collider, IObserverToPlayerBridge> _enteredPlayers;

    [Token(Token = "0x40112BA")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<Collider, BushSoundState> _states;

    [Token(Token = "0x40112BB")]
    private const float FADE_TIME = 1f;

    [Token(Token = "0x40112BC")]
    private const float MAGNITUDE_AT_MIN = -0.33f;

    [Token(Token = "0x40112BD")]
    private const float MAGNITUDE_AT_MAX = 4.5f;

    [Token(Token = "0x40112BE")]
    private const float RANDOM_PITCH = 0.1f;

    [Token(Token = "0x40112BF")]
    private const float LOWER_VOLUME_SPEED = 0.0233f;

    [Token(Token = "0x40112C0")]
    private const float PLAY_NEXT_SOUND_IF_DELTA_IS_BIGGER_THEN = 0.5f;

    [Token(Token = "0x40112C1")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170035CE")]
    public string Description
    {
        [Token(Token = "0x6014931")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014931 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x6014932")]
    [Address(RVA = "0x13A71E0", Offset = "0x13A5BE0", VA = "0x1813A71E0", Slot = "5")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014932 token=0x6014932 RVA=0x13A71E0");
    }

    [Token(Token = "0x6014933")]
    [Address(RVA = "0x13A78B0", Offset = "0x13A62B0", VA = "0x1813A78B0", Slot = "6")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014933 token=0x6014933 RVA=0x13A78B0");
    }

    [Token(Token = "0x6014934")]
    [Address(RVA = "0x13A7B90", Offset = "0x13A6590", VA = "0x1813A7B90", Slot = "4")]
    private void IPhysicsTriggerWithStay_002EOnTriggerStayCustom(Collider col, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014934 token=0x6014934 RVA=0x13A7B90");
    }

    [Token(Token = "0x6014935")]
    [Address(RVA = "0x13A84A0", Offset = "0x13A6EA0", VA = "0x1813A84A0")]
    private float GetEffectiveRolloff(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014935 token=0x6014935 RVA=0x13A84A0");
    }

    [Token(Token = "0x6014936")]
    [Address(RVA = "0x13A8540", Offset = "0x13A6F40", VA = "0x1813A8540")]
    private void PlaySoundBank(Vector3 soundPosition, BushSoundState state, float effectiveRolloff, bool forceStereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014936 token=0x6014936 RVA=0x13A8540");
    }

    [Token(Token = "0x6014937")]
    [Address(RVA = "0x13A88F0", Offset = "0x13A72F0", VA = "0x1813A88F0")]
    private void EnterBush(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014937 token=0x6014937 RVA=0x13A88F0");
    }

    [Token(Token = "0x6014938")]
    [Address(RVA = "0x13A8A20", Offset = "0x13A7420", VA = "0x1813A8A20")]
    private void ExitBush(IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014938 token=0x6014938 RVA=0x13A8A20");
    }

    [Token(Token = "0x6014939")]
    [Address(RVA = "0x13A8B60", Offset = "0x13A7560", VA = "0x1813A8B60")]
    public TreeInteractive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014939 token=0x6014939 RVA=0x13A8B60");
    }

    [Token(Token = "0x601493A")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "7")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601493A token=0x601493A RVA=0x8209B0");
    }

    [Token(Token = "0x601493B")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "8")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601493B token=0x601493B RVA=0x820A50");
    }
}
