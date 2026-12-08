// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x20032F8")]
public class HandlerPlayerCameraShake : BaseTriggerHandler
{
    [Serializable]
    [Token(Token = "0x20032F9")]
    public struct CustomExplosionShakeSettingsWithTime
    {
        [Token(Token = "0x4010681")]
        [FieldOffset(Offset = "0x0")]
        public float OnSecond;

        [Token(Token = "0x4010682")]
        [FieldOffset(Offset = "0x4")]
        public float RotationShakeStrength;

        [Token(Token = "0x4010683")]
        [FieldOffset(Offset = "0x8")]
        public float PositionShakeStrength;
    }

    [Serializable]
    [Token(Token = "0x20032FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010684")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010685")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CustomExplosionShakeSettingsWithTime, float> _003C_003E9__5_0;

        [Token(Token = "0x601356C")]
        [Address(RVA = "0x122BDF0", Offset = "0x122A7F0", VA = "0x18122BDF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356C token=0x601356C RVA=0x122BDF0");
        }

        [Token(Token = "0x601356D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356D token=0x601356D RVA=0x6C2000");
        }

        [Token(Token = "0x601356E")]
        [Address(RVA = "0xE4A840", Offset = "0xE49240", VA = "0x180E4A840")]
        internal float _003CStart_003Eb__5_0(CustomExplosionShakeSettingsWithTime x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356E token=0x601356E RVA=0xE4A840");
        }
    }

    [Token(Token = "0x20032FB")]
    [CompilerGenerated]
    private sealed class _003COnTriggerCoroutine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4010686")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010687")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4010688")]
        [FieldOffset(Offset = "0x20")]
        public HandlerPlayerCameraShake _003C_003E4__this;

        [Token(Token = "0x170031E4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013572")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013572 token=0x6013572 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170031E5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013574")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013574 token=0x6013574 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601356F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003COnTriggerCoroutine_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356F token=0x601356F RVA=0x6C2010");
        }

        [Token(Token = "0x6013570")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013570 token=0x6013570 RVA=0x6C2000");
        }

        [Token(Token = "0x6013571")]
        [Address(RVA = "0x122BE90", Offset = "0x122A890", VA = "0x18122BE90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013571 token=0x6013571 RVA=0x122BE90");
        }

        [Token(Token = "0x6013573")]
        [Address(RVA = "0x122C130", Offset = "0x122AB30", VA = "0x18122C130", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013573 token=0x6013573 RVA=0x122C130");
        }
    }

    [Token(Token = "0x401067C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CustomExplosionShakeSettings _linearShakeSettings;

    [Token(Token = "0x401067D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<CustomExplosionShakeSettingsWithTime> _linearShakeSettingsWithTime;

    [Token(Token = "0x401067E")]
    [FieldOffset(Offset = "0x38")]
    private List<CustomExplosionShakeSettingsWithTime> _orderedLinearShakeSettingsWithTime;

    [Token(Token = "0x401067F")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _linearCameraShakeCoroutine;

    [Token(Token = "0x4010680")]
    [FieldOffset(Offset = "0x48")]
    private float _coroutineTimer;

    [Token(Token = "0x6013567")]
    [Address(RVA = "0x122B7A0", Offset = "0x122A1A0", VA = "0x18122B7A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013567 token=0x6013567 RVA=0x122B7A0");
    }

    [Token(Token = "0x6013568")]
    [Address(RVA = "0xC64BE0", Offset = "0xC635E0", VA = "0x180C64BE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013568 token=0x6013568 RVA=0xC64BE0");
    }

    [Token(Token = "0x6013569")]
    [Address(RVA = "0x122BB40", Offset = "0x122A540", VA = "0x18122BB40")]
    private void OnTrigger(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013569 token=0x6013569 RVA=0x122BB40");
    }

    [Token(Token = "0x601356A")]
    [Address(RVA = "0x122BD50", Offset = "0x122A750", VA = "0x18122BD50")]
    [IteratorStateMachine(typeof(_003COnTriggerCoroutine_003Ed__8))]
    private IEnumerator OnTriggerCoroutine(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356A token=0x601356A RVA=0x122BD50");
    }

    [Token(Token = "0x601356B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerPlayerCameraShake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601356B token=0x601356B RVA=0x6C3700");
    }
}
