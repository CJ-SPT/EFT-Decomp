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
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200352F")]
public sealed class CardReader : WorldInteractiveObject
{
    [Serializable]
    [Token(Token = "0x2003530")]
    private struct KeyTriggerPair
    {
        [Token(Token = "0x4011031")]
        [FieldOffset(Offset = "0x0")]
        public string KeyId;

        [Token(Token = "0x4011032")]
        [FieldOffset(Offset = "0x8")]
        public string TriggerId;

        [Token(Token = "0x4011033")]
        [FieldOffset(Offset = "0x10")]
        public bool Success;
    }

    [Token(Token = "0x2003531")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4011034")]
        [FieldOffset(Offset = "0x10")]
        public KeyComponent key;

        [Token(Token = "0x6014600")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014600 token=0x6014600 RVA=0x6C2000");
        }

        [Token(Token = "0x6014601")]
        [Address(RVA = "0x136D0B0", Offset = "0x136BAB0", VA = "0x18136D0B0")]
        internal bool _003CUnlockOperation_003Eb__0(KeyTriggerPair p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014601 token=0x6014601 RVA=0x136D0B0");
        }

        [Token(Token = "0x6014602")]
        [Address(RVA = "0x136D160", Offset = "0x136BB60", VA = "0x18136D160")]
        internal bool _003CUnlockOperation_003Eb__1(KeyTriggerPair p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014602 token=0x6014602 RVA=0x136D160");
        }
    }

    [Token(Token = "0x2003532")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4011035")]
        [FieldOffset(Offset = "0x10")]
        public string oldId;

        [Token(Token = "0x6014603")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014603 token=0x6014603 RVA=0x6C2000");
        }

        [Token(Token = "0x6014604")]
        [Address(RVA = "0x136D210", Offset = "0x136BC10", VA = "0x18136D210")]
        internal bool _003CTryRenameId_003Eb__0(KeyTriggerPair triggerPair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014604 token=0x6014604 RVA=0x136D210");
        }
    }

    [Token(Token = "0x2003533")]
    [CompilerGenerated]
    private sealed class _003CPlayResultSound_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011036")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011037")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011038")]
        [FieldOffset(Offset = "0x20")]
        public bool success;

        [Token(Token = "0x4011039")]
        [FieldOffset(Offset = "0x28")]
        public CardReader _003C_003E4__this;

        [Token(Token = "0x1700352D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014608")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014608 token=0x6014608 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700352E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601460A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460A token=0x601460A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014605")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayResultSound_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014605 token=0x6014605 RVA=0x6C2010");
        }

        [Token(Token = "0x6014606")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014606 token=0x6014606 RVA=0x6C2000");
        }

        [Token(Token = "0x6014607")]
        [Address(RVA = "0x136D270", Offset = "0x136BC70", VA = "0x18136D270", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014607 token=0x6014607 RVA=0x136D270");
        }

        [Token(Token = "0x6014609")]
        [Address(RVA = "0x136D6B0", Offset = "0x136C0B0", VA = "0x18136D6B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014609 token=0x6014609 RVA=0x136D6B0");
        }
    }

    [Token(Token = "0x2003534")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__16
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401103A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401103B")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401103C")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401103D")]
        [FieldOffset(Offset = "0x28")]
        public CardReader _003C_003E4__this;

        [Token(Token = "0x401103E")]
        [FieldOffset(Offset = "0x30")]
        private KeyTriggerPair[] _003C_003E7__wrap1;

        [Token(Token = "0x401103F")]
        [FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x1700352F")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601460E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460E token=0x601460E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003530")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014610")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014610 token=0x6014610 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601460B")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460B token=0x601460B RVA=0x76B320");
        }

        [Token(Token = "0x601460C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460C token=0x601460C RVA=0x6C2000");
        }

        [Token(Token = "0x601460D")]
        [Address(RVA = "0x136D6F0", Offset = "0x136C0F0", VA = "0x18136D6F0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460D token=0x601460D RVA=0x136D6F0");
        }

        [Token(Token = "0x601460F")]
        [Address(RVA = "0x136D920", Offset = "0x136C320", VA = "0x18136D920", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601460F token=0x601460F RVA=0x136D920");
        }

        [Token(Token = "0x6014611")]
        [Address(RVA = "0x136D960", Offset = "0x136C360", VA = "0x18136D960", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014611 token=0x6014611 RVA=0x136D960");
        }

        [Token(Token = "0x6014612")]
        [Address(RVA = "0x136D960", Offset = "0x136C360", VA = "0x18136D960", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014612 token=0x6014612 RVA=0x136D960");
        }
    }

    [Token(Token = "0x401102A")]
    [FieldOffset(Offset = "0x198")]
    [SerializeField]
    private KeyTriggerPair[] _keyMap;

    [Token(Token = "0x401102B")]
    [FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private string _defaultTriggerId;

    [Token(Token = "0x401102C")]
    [FieldOffset(Offset = "0x1A8")]
    [SerializeField]
    private bool _takeKeyUsage;

    [Token(Token = "0x401102D")]
    [FieldOffset(Offset = "0x1B0")]
    [Header("Audio")]
    public AudioClip DeniedBeep;

    [Token(Token = "0x401102E")]
    [FieldOffset(Offset = "0x1B8")]
    public AudioClip GrantedBeep;

    [Token(Token = "0x401102F")]
    [FieldOffset(Offset = "0x1C0")]
    [Header("Proxy")]
    public InteractiveProxy[] Proxies;

    [Token(Token = "0x4011030")]
    [FieldOffset(Offset = "0x1C8")]
    private GripPose _lastGrip;

    [Token(Token = "0x1700352C")]
    public override IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60145FB")]
        [Address(RVA = "0x136CB80", Offset = "0x136B580", VA = "0x18136CB80", Slot = "72")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__16))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FB token=0x60145FB RVA=0x136CB80"); }
    }

    [Token(Token = "0x60145F4")]
    [Address(RVA = "0x136B550", Offset = "0x1369F50", VA = "0x18136B550", Slot = "42")]
    public override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F4 token=0x60145F4 RVA=0x136B550");
    }

    [Token(Token = "0x60145F5")]
    [Address(RVA = "0x136B720", Offset = "0x136A120", VA = "0x18136B720", Slot = "58")]
    public override InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F5 token=0x60145F5 RVA=0x136B720");
    }

    [Token(Token = "0x60145F6")]
    [Address(RVA = "0x136BCE0", Offset = "0x136A6E0", VA = "0x18136BCE0")]
    public DoorHandle GetHandle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F6 token=0x60145F6 RVA=0x136BCE0");
    }

    [Token(Token = "0x60145F7")]
    [Address(RVA = "0x136BF20", Offset = "0x136A920", VA = "0x18136BF20", Slot = "60")]
    public override void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F7 token=0x60145F7 RVA=0x136BF20");
    }

    [Token(Token = "0x60145F8")]
    [Address(RVA = "0x136C200", Offset = "0x136AC00", VA = "0x18136C200")]
    private (bool, string) ResolveReaction([CanBeNull] KeyComponent key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F8 token=0x60145F8 RVA=0x136C200");
    }

    [Token(Token = "0x60145F9")]
    [Address(RVA = "0x136C460", Offset = "0x136AE60", VA = "0x18136C460", Slot = "68")]
    public override Option<UnlockResult> UnlockOperation(KeyComponent key, Player player, WorldInteractiveObject wio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145F9 token=0x60145F9 RVA=0x136C460");
    }

    [Token(Token = "0x60145FA")]
    [Address(RVA = "0x136CAD0", Offset = "0x136B4D0", VA = "0x18136CAD0")]
    [IteratorStateMachine(typeof(_003CPlayResultSound_003Ed__14))]
    private IEnumerator PlayResultSound(bool success)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FA token=0x60145FA RVA=0x136CAD0");
    }

    [Token(Token = "0x60145FC")]
    [Address(RVA = "0x136CC30", Offset = "0x136B630", VA = "0x18136CC30", Slot = "73")]
    public override bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FC token=0x60145FC RVA=0x136CC30");
    }

    [Token(Token = "0x60145FD")]
    [Address(RVA = "0x136CFE0", Offset = "0x136B9E0", VA = "0x18136CFE0")]
    public CardReader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FD token=0x60145FD RVA=0x136CFE0");
    }

    [Token(Token = "0x60145FE")]
    [Address(RVA = "0x136CFF0", Offset = "0x136B9F0", VA = "0x18136CFF0")]
    [CompilerGenerated]
    private bool _003CGetInteractionParameters_003Eb__9_0(InteractiveProxy p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FE token=0x60145FE RVA=0x136CFF0");
    }

    [Token(Token = "0x60145FF")]
    [Address(RVA = "0x136D050", Offset = "0x136BA50", VA = "0x18136D050")]
    [CompilerGenerated]
    private bool _003CGetHandle_003Eb__10_0(InteractiveProxy x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145FF token=0x60145FF RVA=0x136D050");
    }
}
