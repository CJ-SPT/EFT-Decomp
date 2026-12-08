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

[Token(Token = "0x2000871")]
[ExecuteInEditMode]
public class DoorHandle : MonoBehaviour
{
    [Token(Token = "0x2000872")]
    [CompilerGenerated]
    private sealed class _003COpenCoroutine_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4003105")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003106")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4003107")]
        [FieldOffset(Offset = "0x20")]
        public bool playDownSound;

        [Token(Token = "0x4003108")]
        [FieldOffset(Offset = "0x28")]
        public DoorHandle _003C_003E4__this;

        [Token(Token = "0x4003109")]
        [FieldOffset(Offset = "0x30")]
        private bool _003CplayedUp_003E5__2;

        [Token(Token = "0x400310A")]
        [FieldOffset(Offset = "0x34")]
        private float _003CanimationTime_003E5__3;

        [Token(Token = "0x170009A4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003BD9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD9 token=0x6003BD9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009A5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003BDB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDB token=0x6003BDB RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003BD6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003COpenCoroutine_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD6 token=0x6003BD6 RVA=0x6C2010");
        }

        [Token(Token = "0x6003BD7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD7 token=0x6003BD7 RVA=0x6C2000");
        }

        [Token(Token = "0x6003BD8")]
        [Address(RVA = "0x1CBFE80", Offset = "0x1CBE880", VA = "0x181CBFE80", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD8 token=0x6003BD8 RVA=0x1CBFE80");
        }

        [Token(Token = "0x6003BDA")]
        [Address(RVA = "0x1CC0860", Offset = "0x1CBF260", VA = "0x181CC0860", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDA token=0x6003BDA RVA=0x1CC0860");
        }
    }

    [Token(Token = "0x40030F9")]
    private const int ROLL_OFF = 14;

    [Token(Token = "0x40030FA")]
    [FieldOffset(Offset = "0x20")]
    public Quaternion OpenRotation;

    [Token(Token = "0x40030FB")]
    [FieldOffset(Offset = "0x30")]
    public Quaternion DefaultRotation;

    [Token(Token = "0x40030FC")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve OpenAnimation;

    [Token(Token = "0x40030FD")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve LockedAnimation;

    [Token(Token = "0x40030FE")]
    [FieldOffset(Offset = "0x50")]
    public bool pos;

    [Token(Token = "0x40030FF")]
    [FieldOffset(Offset = "0x54")]
    public Vector3 OpenPosition;

    [Token(Token = "0x4003100")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 DefaultPosition;

    [Token(Token = "0x4003101")]
    [FieldOffset(Offset = "0x70")]
    public AudioClip[] DownSound;

    [Token(Token = "0x4003102")]
    [FieldOffset(Offset = "0x78")]
    public AudioClip[] UpSound;

    [Token(Token = "0x4003103")]
    [FieldOffset(Offset = "0x80")]
    private float _startTime;

    [Token(Token = "0x4003104")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<BetterSource, Vector3> m_OnPlaySound;

    [Token(Token = "0x140000A6")]
    public event Action<BetterSource, Vector3> OnPlaySound
    {
        [Token(Token = "0x6003BCF")]
        [Address(RVA = "0x1CBF5B0", Offset = "0x1CBDFB0", VA = "0x181CBF5B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BCF token=0x6003BCF RVA=0x1CBF5B0"); }
        [Token(Token = "0x6003BD0")]
        [Address(RVA = "0x1CBF6D0", Offset = "0x1CBE0D0", VA = "0x181CBF6D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD0 token=0x6003BD0 RVA=0x1CBF6D0"); }
    }

    [Token(Token = "0x6003BCD")]
    [Address(RVA = "0x1CBF0F0", Offset = "0x1CBDAF0", VA = "0x181CBF0F0")]
    [ContextMenu("Open Position")]
    public void OpenPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BCD token=0x6003BCD RVA=0x1CBF0F0");
    }

    [Token(Token = "0x6003BCE")]
    [Address(RVA = "0x1CBF350", Offset = "0x1CBDD50", VA = "0x181CBF350")]
    [ContextMenu("Default Position")]
    public void DefPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BCE token=0x6003BCE RVA=0x1CBF350");
    }

    [Token(Token = "0x6003BD1")]
    [Address(RVA = "0x1CBF7F0", Offset = "0x1CBE1F0", VA = "0x181CBF7F0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD1 token=0x6003BD1 RVA=0x1CBF7F0");
    }

    [Token(Token = "0x6003BD2")]
    [Address(RVA = "0x1CBF960", Offset = "0x1CBE360", VA = "0x181CBF960")]
    public void Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD2 token=0x6003BD2 RVA=0x1CBF960");
    }

    [Token(Token = "0x6003BD3")]
    [Address(RVA = "0x1CBF990", Offset = "0x1CBE390", VA = "0x181CBF990")]
    [IteratorStateMachine(typeof(_003COpenCoroutine_003Ed__18))]
    public IEnumerator OpenCoroutine(bool playDownSound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD3 token=0x6003BD3 RVA=0x1CBF990");
    }

    [Token(Token = "0x6003BD4")]
    [Address(RVA = "0x1CBFA40", Offset = "0x1CBE440", VA = "0x181CBFA40")]
    public void TryPlayDownSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD4 token=0x6003BD4 RVA=0x1CBFA40");
    }

    [Token(Token = "0x6003BD5")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DoorHandle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BD5 token=0x6003BD5 RVA=0x6C3700");
    }
}
