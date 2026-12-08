// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000873")]
public class InteractiveProxy : MonoBehaviour
{
    [Token(Token = "0x2000874")]
    [CompilerGenerated]
    private sealed class _003CFlick_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4003113")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003114")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4003115")]
        [FieldOffset(Offset = "0x20")]
        public InteractiveProxy _003C_003E4__this;

        [Token(Token = "0x4003116")]
        [FieldOffset(Offset = "0x28")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x170009A6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003BE8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE8 token=0x6003BE8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009A7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003BEA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BEA token=0x6003BEA RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003BE5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFlick_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE5 token=0x6003BE5 RVA=0x6C2010");
        }

        [Token(Token = "0x6003BE6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE6 token=0x6003BE6 RVA=0x6C2000");
        }

        [Token(Token = "0x6003BE7")]
        [Address(RVA = "0x1CC1330", Offset = "0x1CBFD30", VA = "0x181CC1330", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE7 token=0x6003BE7 RVA=0x1CC1330");
        }

        [Token(Token = "0x6003BE9")]
        [Address(RVA = "0x1CC1600", Offset = "0x1CC0000", VA = "0x181CC1600", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE9 token=0x6003BE9 RVA=0x1CC1600");
        }
    }

    [Token(Token = "0x400310B")]
    [FieldOffset(Offset = "0x20")]
    public WorldInteractiveObject Link;

    [Token(Token = "0x400310C")]
    [FieldOffset(Offset = "0x28")]
    public GripPose[] Grips;

    [Token(Token = "0x400310D")]
    [FieldOffset(Offset = "0x30")]
    public DoorHandle Handle;

    [Token(Token = "0x400310E")]
    [FieldOffset(Offset = "0x38")]
    public Light StatusLight;

    [Token(Token = "0x400310F")]
    [FieldOffset(Offset = "0x40")]
    public Light FlickerLight;

    [Token(Token = "0x4003110")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve FlickCurve;

    [Token(Token = "0x4003111")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector3 _viewTarget;

    [Token(Token = "0x4003112")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private Vector3 _interactionPosition;

    [Token(Token = "0x6003BDC")]
    [Address(RVA = "0x1CC08A0", Offset = "0x1CBF2A0", VA = "0x181CC08A0")]
    public Vector3 GetInteractionPosition(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDC token=0x6003BDC RVA=0x1CC08A0");
    }

    [Token(Token = "0x6003BDD")]
    [Address(RVA = "0x1CC09B0", Offset = "0x1CBF3B0", VA = "0x181CC09B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDD token=0x6003BDD RVA=0x1CC09B0");
    }

    [Token(Token = "0x6003BDE")]
    [Address(RVA = "0x1CC0B60", Offset = "0x1CBF560", VA = "0x181CC0B60")]
    private void OnDoorStateChanged(WorldInteractiveObject obj, EDoorState prevstate, EDoorState nextstate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDE token=0x6003BDE RVA=0x1CC0B60");
    }

    [Token(Token = "0x6003BDF")]
    [Address(RVA = "0x1CC0C70", Offset = "0x1CBF670", VA = "0x181CC0C70")]
    [IteratorStateMachine(typeof(_003CFlick_003Ed__11))]
    private IEnumerator Flick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BDF token=0x6003BDF RVA=0x1CC0C70");
    }

    [Token(Token = "0x6003BE0")]
    [Address(RVA = "0x1CC0D10", Offset = "0x1CBF710", VA = "0x181CC0D10")]
    public void StartFlicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE0 token=0x6003BE0 RVA=0x1CC0D10");
    }

    [Token(Token = "0x6003BE1")]
    [Address(RVA = "0x1CC0DC0", Offset = "0x1CBF7C0", VA = "0x181CC0DC0")]
    public Vector3 GetViewDirection(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE1 token=0x6003BE1 RVA=0x1CC0DC0");
    }

    [Token(Token = "0x6003BE2")]
    [Address(RVA = "0x1CC0EC0", Offset = "0x1CBF8C0", VA = "0x181CC0EC0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE2 token=0x6003BE2 RVA=0x1CC0EC0");
    }

    [Token(Token = "0x6003BE3")]
    [Address(RVA = "0x1CC1210", Offset = "0x1CBFC10", VA = "0x181CC1210")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE3 token=0x6003BE3 RVA=0x1CC1210");
    }

    [Token(Token = "0x6003BE4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public InteractiveProxy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BE4 token=0x6003BE4 RVA=0x6C3700");
    }
}
