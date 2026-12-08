// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003553")]
public class KeycardDoor : Door
{
    [Token(Token = "0x2003554")]
    [CompilerGenerated]
    private sealed class _003CObservedUnlockVisualCoroutine_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40110FB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110FC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40110FD")]
        [FieldOffset(Offset = "0x20")]
        public KeycardDoor _003C_003E4__this;

        [Token(Token = "0x40110FE")]
        [FieldOffset(Offset = "0x28")]
        public bool playSounds;

        [Token(Token = "0x40110FF")]
        [FieldOffset(Offset = "0x29")]
        public bool succeed;

        [Token(Token = "0x17003564")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601472C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472C token=0x601472C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003565")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601472E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472E token=0x601472E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014729")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CObservedUnlockVisualCoroutine_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014729 token=0x6014729 RVA=0x6C2010");
        }

        [Token(Token = "0x601472A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472A token=0x601472A RVA=0x6C2000");
        }

        [Token(Token = "0x601472B")]
        [Address(RVA = "0x1382DC0", Offset = "0x13817C0", VA = "0x181382DC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472B token=0x601472B RVA=0x1382DC0");
        }

        [Token(Token = "0x601472D")]
        [Address(RVA = "0x1382FB0", Offset = "0x13819B0", VA = "0x181382FB0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472D token=0x601472D RVA=0x1382FB0");
        }
    }

    [Token(Token = "0x2003555")]
    [CompilerGenerated]
    private sealed class _003CPlayResultSound_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011100")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011101")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011102")]
        [FieldOffset(Offset = "0x20")]
        public bool success;

        [Token(Token = "0x4011103")]
        [FieldOffset(Offset = "0x28")]
        public KeycardDoor _003C_003E4__this;

        [Token(Token = "0x17003566")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014732")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014732 token=0x6014732 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003567")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014734")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014734 token=0x6014734 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601472F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayResultSound_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601472F token=0x601472F RVA=0x6C2010");
        }

        [Token(Token = "0x6014730")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014730 token=0x6014730 RVA=0x6C2000");
        }

        [Token(Token = "0x6014731")]
        [Address(RVA = "0x1382FF0", Offset = "0x13819F0", VA = "0x181382FF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014731 token=0x6014731 RVA=0x1382FF0");
        }

        [Token(Token = "0x6014733")]
        [Address(RVA = "0x13838A0", Offset = "0x13822A0", VA = "0x1813838A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014733 token=0x6014733 RVA=0x13838A0");
        }
    }

    [Token(Token = "0x2003556")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011104")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011105")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011106")]
        [FieldOffset(Offset = "0x20")]
        public KeycardDoor _003C_003E4__this;

        [Token(Token = "0x4011107")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x4011108")]
        [FieldOffset(Offset = "0x29")]
        public bool isLocalInteraction;

        [Token(Token = "0x4011109")]
        [FieldOffset(Offset = "0x2C")]
        public float speed;

        [Token(Token = "0x17003568")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014738")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014738 token=0x6014738 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003569")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601473A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473A token=0x601473A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014735")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014735 token=0x6014735 RVA=0x6C2010");
        }

        [Token(Token = "0x6014736")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014736 token=0x6014736 RVA=0x6C2000");
        }

        [Token(Token = "0x6014737")]
        [Address(RVA = "0x13838E0", Offset = "0x13822E0", VA = "0x1813838E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014737 token=0x6014737 RVA=0x13838E0");
        }

        [Token(Token = "0x6014739")]
        [Address(RVA = "0x13839C0", Offset = "0x13823C0", VA = "0x1813839C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014739 token=0x6014739 RVA=0x13839C0");
        }
    }

    [Token(Token = "0x2003557")]
    [CompilerGenerated]
    private sealed class _003CUnlockCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401110A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401110B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401110C")]
        [FieldOffset(Offset = "0x20")]
        public KeycardDoor _003C_003E4__this;

        [Token(Token = "0x1700356A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601473E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473E token=0x601473E RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700356B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014740")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014740 token=0x6014740 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601473B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnlockCoroutine_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473B token=0x601473B RVA=0x6C2010");
        }

        [Token(Token = "0x601473C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473C token=0x601473C RVA=0x6C2000");
        }

        [Token(Token = "0x601473D")]
        [Address(RVA = "0x1383A00", Offset = "0x1382400", VA = "0x181383A00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473D token=0x601473D RVA=0x1383A00");
        }

        [Token(Token = "0x601473F")]
        [Address(RVA = "0x1383CA0", Offset = "0x13826A0", VA = "0x181383CA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601473F token=0x601473F RVA=0x1383CA0");
        }
    }

    [Token(Token = "0x2003558")]
    [CompilerGenerated]
    private sealed class _003CUnlockFail_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401110D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401110E")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401110F")]
        [FieldOffset(Offset = "0x20")]
        public KeycardDoor _003C_003E4__this;

        [Token(Token = "0x1700356C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014744")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014744 token=0x6014744 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700356D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014746")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014746 token=0x6014746 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014741")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnlockFail_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014741 token=0x6014741 RVA=0x6C2010");
        }

        [Token(Token = "0x6014742")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014742 token=0x6014742 RVA=0x6C2000");
        }

        [Token(Token = "0x6014743")]
        [Address(RVA = "0x1383CE0", Offset = "0x13826E0", VA = "0x181383CE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014743 token=0x6014743 RVA=0x1383CE0");
        }

        [Token(Token = "0x6014745")]
        [Address(RVA = "0x1383EE0", Offset = "0x13828E0", VA = "0x181383EE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014745 token=0x6014745 RVA=0x1383EE0");
        }
    }

    [Token(Token = "0x40110F1")]
    [FieldOffset(Offset = "0x268")]
    [SerializeField]
    private string[] _additionalKeys;

    [Token(Token = "0x40110F2")]
    [FieldOffset(Offset = "0x270")]
    [SerializeField]
    private bool _openOnUnlock;

    [Token(Token = "0x40110F3")]
    [FieldOffset(Offset = "0x271")]
    [SerializeField]
    private bool _lockOperationsAfterOpen;

    [Token(Token = "0x40110F4")]
    [FieldOffset(Offset = "0x272")]
    [SerializeField]
    private bool _lockOnShut;

    [Token(Token = "0x40110F5")]
    [FieldOffset(Offset = "0x278")]
    public AudioClip DeniedBeep;

    [Token(Token = "0x40110F6")]
    [FieldOffset(Offset = "0x280")]
    public AudioClip GrantedBeep;

    [Token(Token = "0x40110F7")]
    [FieldOffset(Offset = "0x288")]
    public AudioClip UnlockSound;

    [Token(Token = "0x40110F8")]
    [FieldOffset(Offset = "0x290")]
    private GripPose _lastGrip;

    [Token(Token = "0x40110F9")]
    [FieldOffset(Offset = "0x298")]
    private bool _playedUnlockForObservers;

    [Token(Token = "0x40110FA")]
    [FieldOffset(Offset = "0x2A0")]
    public InteractiveProxy[] Proxies;

    [Token(Token = "0x6014717")]
    [Address(RVA = "0x1380C40", Offset = "0x137F640", VA = "0x181380C40", Slot = "60")]
    public override void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014717 token=0x6014717 RVA=0x1380C40");
    }

    [Token(Token = "0x6014718")]
    [Address(RVA = "0x1380E00", Offset = "0x137F800", VA = "0x181380E00", Slot = "63")]
    public override void PlayObservedUnlock(bool succeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014718 token=0x6014718 RVA=0x1380E00");
    }

    [Token(Token = "0x6014719")]
    [Address(RVA = "0x1381030", Offset = "0x137FA30", VA = "0x181381030")]
    [IteratorStateMachine(typeof(_003CObservedUnlockVisualCoroutine_003Ed__11))]
    private IEnumerator ObservedUnlockVisualCoroutine(bool succeed, bool playSounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014719 token=0x6014719 RVA=0x1381030");
    }

    [Token(Token = "0x601471A")]
    [Address(RVA = "0x13810F0", Offset = "0x137FAF0", VA = "0x1813810F0")]
    [IteratorStateMachine(typeof(_003CUnlockFail_003Ed__12))]
    private IEnumerator UnlockFail()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471A token=0x601471A RVA=0x13810F0");
    }

    [Token(Token = "0x601471B")]
    [Address(RVA = "0x1381190", Offset = "0x137FB90", VA = "0x181381190", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__13))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471B token=0x601471B RVA=0x1381190");
    }

    [Token(Token = "0x601471C")]
    [Address(RVA = "0x1381260", Offset = "0x137FC60", VA = "0x181381260", Slot = "64")]
    [IteratorStateMachine(typeof(_003CUnlockCoroutine_003Ed__14))]
    protected override IEnumerator UnlockCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471C token=0x601471C RVA=0x1381260");
    }

    [Token(Token = "0x601471D")]
    [Address(RVA = "0x1381300", Offset = "0x137FD00", VA = "0x181381300")]
    [IteratorStateMachine(typeof(_003CPlayResultSound_003Ed__15))]
    private IEnumerator PlayResultSound(bool success)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471D token=0x601471D RVA=0x1381300");
    }

    [Token(Token = "0x601471E")]
    [Address(RVA = "0x13813B0", Offset = "0x137FDB0", VA = "0x1813813B0", Slot = "42")]
    public override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471E token=0x601471E RVA=0x13813B0");
    }

    [Token(Token = "0x601471F")]
    [Address(RVA = "0x1381590", Offset = "0x137FF90", VA = "0x181381590")]
    public DoorHandle GetHandle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601471F token=0x601471F RVA=0x1381590");
    }

    [Token(Token = "0x6014720")]
    [Address(RVA = "0x13817A0", Offset = "0x13801A0", VA = "0x1813817A0", Slot = "58")]
    public override InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014720 token=0x6014720 RVA=0x13817A0");
    }

    [Token(Token = "0x6014721")]
    [Address(RVA = "0x1381CF0", Offset = "0x13806F0", VA = "0x181381CF0")]
    private GripPose GetClosesGripFromProxy(InteractiveProxy proxy, Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014721 token=0x6014721 RVA=0x1381CF0");
    }

    [Token(Token = "0x6014722")]
    [Address(RVA = "0x1381FD0", Offset = "0x13809D0", VA = "0x181381FD0")]
    private InteractiveProxy GetClosesProxy(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014722 token=0x6014722 RVA=0x1381FD0");
    }

    [Token(Token = "0x6014723")]
    [Address(RVA = "0x1382210", Offset = "0x1380C10", VA = "0x181382210", Slot = "68")]
    public override Option<UnlockResult> UnlockOperation(KeyComponent key, Player player, WorldInteractiveObject wio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014723 token=0x6014723 RVA=0x1382210");
    }

    [Token(Token = "0x6014724")]
    [Address(RVA = "0x1382A20", Offset = "0x1381420", VA = "0x181382A20", Slot = "50")]
    public override void SyncInteractState(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014724 token=0x6014724 RVA=0x1382A20");
    }

    [Token(Token = "0x6014725")]
    [Address(RVA = "0x1382BE0", Offset = "0x13815E0", VA = "0x181382BE0")]
    private void TryPlayObservedUnlockSound(EDoorState prevState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014725 token=0x6014725 RVA=0x1382BE0");
    }

    [Token(Token = "0x6014726")]
    [Address(RVA = "0x137D7F0", Offset = "0x137C1F0", VA = "0x18137D7F0")]
    public KeycardDoor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014726 token=0x6014726 RVA=0x137D7F0");
    }

    [Token(Token = "0x6014727")]
    [Address(RVA = "0x137D800", Offset = "0x137C200", VA = "0x18137D800")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014727 token=0x6014727 RVA=0x137D800");
    }

    [Token(Token = "0x6014728")]
    [Address(RVA = "0x1382D60", Offset = "0x1381760", VA = "0x181382D60")]
    [CompilerGenerated]
    private bool _003CGetHandle_003Eb__17_0(InteractiveProxy x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014728 token=0x6014728 RVA=0x1382D60");
    }
}
