// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002689")]
public sealed class HideoutCameraFlashlight : MonoBehaviour, IHideoutCameraFlashlight
{
    [Serializable]
    [Token(Token = "0x200268A")]
    public struct TransitionSettings
    {
        [Token(Token = "0x400D7DC")]
        [FieldOffset(Offset = "0x0")]
        public float TransitionTime;

        [Token(Token = "0x400D7DD")]
        [FieldOffset(Offset = "0x4")]
        public Ease TransitionType;
    }

    [Token(Token = "0x400D7D5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Light _flashlight;

    [Token(Token = "0x400D7D6")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TransitionSettings _turnOnTransition;

    [Token(Token = "0x400D7D7")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TransitionSettings _turnOffTransition;

    [Token(Token = "0x400D7D8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _startsActivated;

    [Token(Token = "0x400D7D9")]
    [FieldOffset(Offset = "0x39")]
    private bool _flashlightState;

    [Token(Token = "0x400D7DA")]
    [FieldOffset(Offset = "0x3C")]
    private float _flashlightIntensity;

    [Token(Token = "0x400D7DB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x17002319")]
    public bool IsActive
    {
        [Token(Token = "0x600F1A4")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F1A4 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x600F1A5")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F1A5 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x600F1A6")]
    [Address(RVA = "0xDCAE50", Offset = "0xDC9850", VA = "0x180DCAE50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A6 token=0x600F1A6 RVA=0xDCAE50");
    }

    [Token(Token = "0x600F1A7")]
    [Address(RVA = "0xDCAF20", Offset = "0xDC9920", VA = "0x180DCAF20")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A7 token=0x600F1A7 RVA=0xDCAF20");
    }

    [Token(Token = "0x600F1A8")]
    [Address(RVA = "0xDCAF30", Offset = "0xDC9930", VA = "0x180DCAF30", Slot = "4")]
    public void SetState(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A8 token=0x600F1A8 RVA=0xDCAF30");
    }

    [Token(Token = "0x600F1A9")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HideoutCameraFlashlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1A9 token=0x600F1A9 RVA=0x6C3700");
    }
}
