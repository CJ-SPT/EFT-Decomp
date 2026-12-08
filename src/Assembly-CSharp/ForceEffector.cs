// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B69")]
public class ForceEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x2000B6A")]
    public class Val
    {
        [Token(Token = "0x4004466")]
        [FieldOffset(Offset = "0x10")]
        public ComponentType From;

        [Token(Token = "0x4004467")]
        [FieldOffset(Offset = "0x14")]
        public Target To;

        [Token(Token = "0x4004468")]
        [FieldOffset(Offset = "0x18")]
        public ComponentType Component;

        [Token(Token = "0x4004469")]
        [FieldOffset(Offset = "0x1C")]
        public float Intensity;

        [Token(Token = "0x400446A")]
        [FieldOffset(Offset = "0x20")]
        private Spring _target;

        [Token(Token = "0x400446B")]
        [FieldOffset(Offset = "0x28")]
        private int _component;

        [Token(Token = "0x400446C")]
        [FieldOffset(Offset = "0x2C")]
        private int _fromComponent;

        [Token(Token = "0x6005121")]
        [Address(RVA = "0x1E8EF40", Offset = "0x1E8D940", VA = "0x181E8EF40")]
        public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005121 token=0x6005121 RVA=0x1E8EF40");
        }

        [Token(Token = "0x6005122")]
        [Address(RVA = "0x1E8F0B0", Offset = "0x1E8DAB0", VA = "0x181E8F0B0")]
        public void Process(Vector3 force)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005122 token=0x6005122 RVA=0x1E8F0B0");
        }

        [Token(Token = "0x6005123")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Val()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005123 token=0x6005123 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000B6B")]
    [CompilerGenerated]
    private sealed class _003CCustomExplosionShake_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400446D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400446E")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400446F")]
        [FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x4004470")]
        [FieldOffset(Offset = "0x24")]
        public float rotationStrength;

        [Token(Token = "0x4004471")]
        [FieldOffset(Offset = "0x28")]
        public float positionStrength;

        [Token(Token = "0x4004472")]
        [FieldOffset(Offset = "0x30")]
        public ForceEffector _003C_003E4__this;

        [Token(Token = "0x4004473")]
        [FieldOffset(Offset = "0x38")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x4004474")]
        [FieldOffset(Offset = "0x3C")]
        private float _003CrotStr_003E5__3;

        [Token(Token = "0x4004475")]
        [FieldOffset(Offset = "0x40")]
        private float _003CposStr_003E5__4;

        [Token(Token = "0x4004476")]
        [FieldOffset(Offset = "0x44")]
        private float _003Cdt_003E5__5;

        [Token(Token = "0x17000C95")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005127")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005127 token=0x6005127 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C96")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005129")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005129 token=0x6005129 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005124")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCustomExplosionShake_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005124 token=0x6005124 RVA=0x6C2010");
        }

        [Token(Token = "0x6005125")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005125 token=0x6005125 RVA=0x6C2000");
        }

        [Token(Token = "0x6005126")]
        [Address(RVA = "0x1E8F130", Offset = "0x1E8DB30", VA = "0x181E8F130", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005126 token=0x6005126 RVA=0x1E8F130");
        }

        [Token(Token = "0x6005128")]
        [Address(RVA = "0x1E8F4A0", Offset = "0x1E8DEA0", VA = "0x181E8F4A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005128 token=0x6005128 RVA=0x1E8F4A0");
        }
    }

    [Token(Token = "0x2000B6C")]
    [CompilerGenerated]
    private sealed class _003CGrenadeShake_CO_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004477")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004478")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004479")]
        [FieldOffset(Offset = "0x20")]
        public float strength;

        [Token(Token = "0x400447A")]
        [FieldOffset(Offset = "0x28")]
        public ForceEffector _003C_003E4__this;

        [Token(Token = "0x400447B")]
        [FieldOffset(Offset = "0x30")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x400447C")]
        [FieldOffset(Offset = "0x34")]
        private float _003Cstr_003E5__3;

        [Token(Token = "0x400447D")]
        [FieldOffset(Offset = "0x38")]
        private float _003Cdt_003E5__4;

        [Token(Token = "0x17000C97")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600512D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512D token=0x600512D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C98")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600512F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512F token=0x600512F RVA=0x765DD0"); }
        }

        [Token(Token = "0x600512A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CGrenadeShake_CO_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512A token=0x600512A RVA=0x6C2010");
        }

        [Token(Token = "0x600512B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512B token=0x600512B RVA=0x6C2000");
        }

        [Token(Token = "0x600512C")]
        [Address(RVA = "0x1E8F4E0", Offset = "0x1E8DEE0", VA = "0x181E8F4E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512C token=0x600512C RVA=0x1E8F4E0");
        }

        [Token(Token = "0x600512E")]
        [Address(RVA = "0x1E8F710", Offset = "0x1E8E110", VA = "0x181E8F710", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600512E token=0x600512E RVA=0x1E8F710");
        }
    }

    [Token(Token = "0x2000B6D")]
    [CompilerGenerated]
    private sealed class _003CLinearExplosionShake_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400447E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400447F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004480")]
        [FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x4004481")]
        [FieldOffset(Offset = "0x28")]
        public ForceEffector _003C_003E4__this;

        [Token(Token = "0x4004482")]
        [FieldOffset(Offset = "0x30")]
        public float rotationStrength;

        [Token(Token = "0x4004483")]
        [FieldOffset(Offset = "0x34")]
        public float positionStrength;

        [Token(Token = "0x4004484")]
        [FieldOffset(Offset = "0x38")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x4004485")]
        [FieldOffset(Offset = "0x3C")]
        private float _003Cdt_003E5__3;

        [Token(Token = "0x17000C99")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005133")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005133 token=0x6005133 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C9A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005135")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005135 token=0x6005135 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005130")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLinearExplosionShake_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005130 token=0x6005130 RVA=0x6C2010");
        }

        [Token(Token = "0x6005131")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005131 token=0x6005131 RVA=0x6C2000");
        }

        [Token(Token = "0x6005132")]
        [Address(RVA = "0x1E8F750", Offset = "0x1E8E150", VA = "0x181E8F750", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005132 token=0x6005132 RVA=0x1E8F750");
        }

        [Token(Token = "0x6005134")]
        [Address(RVA = "0x1E8FA80", Offset = "0x1E8E480", VA = "0x181E8FA80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005134 token=0x6005134 RVA=0x1E8FA80");
        }
    }

    [Token(Token = "0x4004459")]
    [FieldOffset(Offset = "0x10")]
    public float Intensity;

    [Token(Token = "0x400445A")]
    [FieldOffset(Offset = "0x18")]
    [UberDraw("From 60;To 120;Component 60;Intensity 80", false)]
    public Val[] Vals;

    [Token(Token = "0x400445B")]
    [FieldOffset(Offset = "0x20")]
    private bool _initialized;

    [Token(Token = "0x400445C")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _force;

    [Token(Token = "0x400445D")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _forceSum;

    [Token(Token = "0x400445E")]
    [FieldOffset(Offset = "0x3C")]
    private int _framesLeft;

    [Token(Token = "0x400445F")]
    [FieldOffset(Offset = "0x40")]
    private Spring CameraRotationSpring;

    [Token(Token = "0x4004460")]
    [FieldOffset(Offset = "0x48")]
    private Spring CameraPositionSpring;

    [Token(Token = "0x4004461")]
    [FieldOffset(Offset = "0x50")]
    private Spring HandsRotationSpring;

    [Token(Token = "0x4004462")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _eulersNoiseXYMaxValue;

    [Token(Token = "0x4004463")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _eulersNoiseZMaxValue;

    [Token(Token = "0x4004464")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _deltaRandom;

    [Token(Token = "0x4004465")]
    [FieldOffset(Offset = "0x64")]
    public float WiggleMagnitude;

    [Token(Token = "0x6005114")]
    [Address(RVA = "0x1E8DB20", Offset = "0x1E8C520", VA = "0x181E8DB20", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005114 token=0x6005114 RVA=0x1E8DB20");
    }

    [Token(Token = "0x6005115")]
    [Address(RVA = "0x1E8DE40", Offset = "0x1E8C840", VA = "0x181E8DE40", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005115 token=0x6005115 RVA=0x1E8DE40");
    }

    [Token(Token = "0x6005116")]
    [Address(RVA = "0x1E8E0C0", Offset = "0x1E8CAC0", VA = "0x181E8E0C0", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005116 token=0x6005116 RVA=0x1E8E0C0");
    }

    [Token(Token = "0x6005117")]
    [Address(RVA = "0x1E8E100", Offset = "0x1E8CB00", VA = "0x181E8E100")]
    public void AddForce(Vector3 direction, float strength = 1f, float hands = 1f, float camera = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005117 token=0x6005117 RVA=0x1E8E100");
    }

    [Token(Token = "0x6005118")]
    [Address(RVA = "0x1E8E270", Offset = "0x1E8CC70", VA = "0x181E8E270")]
    public void AddForce(float strength = 1f, float hands = 1f, float camera = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005118 token=0x6005118 RVA=0x1E8E270");
    }

    [Token(Token = "0x6005119")]
    [Address(RVA = "0x1E8E470", Offset = "0x1E8CE70", VA = "0x181E8E470")]
    private void GrenadeShake(Vector3 force, float hitPower = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005119 token=0x6005119 RVA=0x1E8E470");
    }

    [Token(Token = "0x600511A")]
    [Address(RVA = "0x1E8E660", Offset = "0x1E8D060", VA = "0x181E8E660")]
    [IteratorStateMachine(typeof(_003CGrenadeShake_CO_003Ed__19))]
    public IEnumerator GrenadeShake_CO(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511A token=0x600511A RVA=0x1E8E660");
    }

    [Token(Token = "0x600511B")]
    [Address(RVA = "0x1E8E720", Offset = "0x1E8D120", VA = "0x181E8E720")]
    public IEnumerator CustomExplosionShake(CustomExplosionShakeSettings settings, float Multiplier = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511B token=0x600511B RVA=0x1E8E720");
    }

    [Token(Token = "0x600511C")]
    [Address(RVA = "0x1E8E810", Offset = "0x1E8D210", VA = "0x181E8E810")]
    [IteratorStateMachine(typeof(_003CCustomExplosionShake_003Ed__21))]
    public IEnumerator CustomExplosionShake(float rotationStrength, float positionStrength, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511C token=0x600511C RVA=0x1E8E810");
    }

    [Token(Token = "0x600511D")]
    [Address(RVA = "0x1E8E8E0", Offset = "0x1E8D2E0", VA = "0x181E8E8E0")]
    [IteratorStateMachine(typeof(_003CLinearExplosionShake_003Ed__22))]
    public IEnumerator LinearExplosionShake(float rotationStrength, float positionStrength, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511D token=0x600511D RVA=0x1E8E8E0");
    }

    [Token(Token = "0x600511E")]
    [Address(RVA = "0x1E8E9B0", Offset = "0x1E8D3B0", VA = "0x181E8E9B0")]
    public void HardShake(float rotationStrength, float positionStrength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511E token=0x600511E RVA=0x1E8E9B0");
    }

    [Token(Token = "0x600511F")]
    [Address(RVA = "0x1E8EC70", Offset = "0x1E8D670", VA = "0x181E8EC70")]
    public void HardShake(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600511F token=0x600511F RVA=0x1E8EC70");
    }

    [Token(Token = "0x6005120")]
    [Address(RVA = "0x1E8EF20", Offset = "0x1E8D920", VA = "0x181E8EF20")]
    public ForceEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005120 token=0x6005120 RVA=0x1E8EF20");
    }
}
