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

[Token(Token = "0x2000ED1")]
public static class CustomCullingCommon
{
    [Token(Token = "0x2000ED2")]
    [CompilerGenerated]
    private sealed class _003CSetComponentsEnabledWorker_003Ed__1 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005C0A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005C0B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005C0C")]
        [FieldOffset(Offset = "0x20")]
        public bool isEnabled;

        [Token(Token = "0x4005C0D")]
        [FieldOffset(Offset = "0x24")]
        public int componentsSwitchPerFrameOnEnable;

        [Token(Token = "0x4005C0E")]
        [FieldOffset(Offset = "0x28")]
        public int objectsSwitchPerFrameOnEnable;

        [Token(Token = "0x4005C0F")]
        [FieldOffset(Offset = "0x2C")]
        public int componentsSwitchPerFrameOnDisable;

        [Token(Token = "0x4005C10")]
        [FieldOffset(Offset = "0x30")]
        public int objectsSwitchPerFrameOnDisable;

        [Token(Token = "0x4005C11")]
        [FieldOffset(Offset = "0x38")]
        public List<Component> componentsToTurnOff;

        [Token(Token = "0x4005C12")]
        [FieldOffset(Offset = "0x40")]
        public List<GameObject> gameObjectsToTurnOff;

        [Token(Token = "0x4005C13")]
        [FieldOffset(Offset = "0x48")]
        private int _003CcomponentsSwitchPerFrame_003E5__2;

        [Token(Token = "0x4005C14")]
        [FieldOffset(Offset = "0x4C")]
        private int _003CobjectsSwitchPerFrame_003E5__3;

        [Token(Token = "0x4005C15")]
        [FieldOffset(Offset = "0x50")]
        private int _003Ccount_003E5__4;

        [Token(Token = "0x4005C16")]
        [FieldOffset(Offset = "0x54")]
        private int _003Cindex_003E5__5;

        [Token(Token = "0x17000F8C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60064B9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B9 token=0x60064B9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000F8D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60064BB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BB token=0x60064BB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60064B6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSetComponentsEnabledWorker_003Ed__1(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B6 token=0x60064B6 RVA=0x6C2010");
        }

        [Token(Token = "0x60064B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B7 token=0x60064B7 RVA=0x6C2000");
        }

        [Token(Token = "0x60064B8")]
        [Address(RVA = "0x2085A60", Offset = "0x2084460", VA = "0x182085A60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B8 token=0x60064B8 RVA=0x2085A60");
        }

        [Token(Token = "0x60064BA")]
        [Address(RVA = "0x2085DB0", Offset = "0x20847B0", VA = "0x182085DB0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064BA token=0x60064BA RVA=0x2085DB0");
        }
    }

    [Token(Token = "0x60064B4")]
    [Address(RVA = "0x2085660", Offset = "0x2084060", VA = "0x182085660")]
    public static void SetComponentsEnabled(
        GameObject gameObject,
        MonoBehaviour component,
        ref IEnumerator setComponentsEnabledWorker,
        List<Component> componentsToTurnOff,
        List<GameObject> gameObjectsToTurnOff,
        int componentsSwitchPerFrameOnEnable,
        int objectsSwitchPerFrameOnEnable,
        int componentsSwitchPerFrameOnDisable,
        int objectsSwitchPerFrameOnDisable,
        bool isEnabled,
        Stopwatch stopwatch
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B4 token=0x60064B4 RVA=0x2085660");
    }

    [Token(Token = "0x60064B5")]
    [Address(RVA = "0x2085920", Offset = "0x2084320", VA = "0x182085920")]
    [IteratorStateMachine(typeof(_003CSetComponentsEnabledWorker_003Ed__1))]
    public static IEnumerator SetComponentsEnabledWorker(
        GameObject gameObject,
        List<Component> componentsToTurnOff,
        List<GameObject> gameObjectsToTurnOff,
        int componentsSwitchPerFrameOnEnable,
        int objectsSwitchPerFrameOnEnable,
        int componentsSwitchPerFrameOnDisable,
        int objectsSwitchPerFrameOnDisable,
        bool isEnabled,
        Stopwatch stopwatch
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064B5 token=0x60064B5 RVA=0x2085920");
    }
}
