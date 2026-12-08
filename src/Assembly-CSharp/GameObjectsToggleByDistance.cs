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

[Token(Token = "0x2000865")]
public class GameObjectsToggleByDistance : MonoBehaviour
{
    [Token(Token = "0x2000866")]
    [CompilerGenerated]
    private sealed class _003CCheckForChangeObjectEnabling_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40030DB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40030DC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40030DD")]
        [FieldOffset(Offset = "0x20")]
        public GameObjectsToggleByDistance _003C_003E4__this;

        [Token(Token = "0x17000993")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003BA0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BA0 token=0x6003BA0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000994")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003BA2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BA2 token=0x6003BA2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003B9D")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCheckForChangeObjectEnabling_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9D token=0x6003B9D RVA=0x6C2010");
        }

        [Token(Token = "0x6003B9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9E token=0x6003B9E RVA=0x6C2000");
        }

        [Token(Token = "0x6003B9F")]
        [Address(RVA = "0x1CBCDF0", Offset = "0x1CBB7F0", VA = "0x181CBCDF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9F token=0x6003B9F RVA=0x1CBCDF0");
        }

        [Token(Token = "0x6003BA1")]
        [Address(RVA = "0x1CBCFC0", Offset = "0x1CBB9C0", VA = "0x181CBCFC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BA1 token=0x6003BA1 RVA=0x1CBCFC0");
        }
    }

    [Token(Token = "0x40030D2")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Default state of game objects enable or disable")]
    [SerializeField]
    private bool defaultObjectsState;

    [Token(Token = "0x40030D3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<GameObject> objectsForToggle;

    [Token(Token = "0x40030D4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform pointForCalculation;

    [Token(Token = "0x40030D5")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float distanceForToggle;

    [Token(Token = "0x40030D6")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool autoStart;

    [Token(Token = "0x40030D7")]
    [FieldOffset(Offset = "0x40")]
    private Coroutine _checkForChangeObjectEnablingCoroutine;

    [Token(Token = "0x40030D8")]
    [FieldOffset(Offset = "0x48")]
    private float _sqrDistanceForToggle;

    [Token(Token = "0x40030D9")]
    [FieldOffset(Offset = "0x50")]
    private List<Transform> _objectsForToggleTransforms;

    [Token(Token = "0x40030DA")]
    [FieldOffset(Offset = "0x58")]
    private WaitForEndOfFrame waitForEndOfFrame;

    [Token(Token = "0x6003B96")]
    [Address(RVA = "0x1CBC550", Offset = "0x1CBAF50", VA = "0x181CBC550")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B96 token=0x6003B96 RVA=0x1CBC550");
    }

    [Token(Token = "0x6003B97")]
    [Address(RVA = "0x1CBC810", Offset = "0x1CBB210", VA = "0x181CBC810")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B97 token=0x6003B97 RVA=0x1CBC810");
    }

    [Token(Token = "0x6003B98")]
    [Address(RVA = "0x1CBC810", Offset = "0x1CBB210", VA = "0x181CBC810")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B98 token=0x6003B98 RVA=0x1CBC810");
    }

    [Token(Token = "0x6003B99")]
    [Address(RVA = "0x1CBC820", Offset = "0x1CBB220", VA = "0x181CBC820")]
    public void ToggleCheck(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B99 token=0x6003B99 RVA=0x1CBC820");
    }

    [Token(Token = "0x6003B9A")]
    [Address(RVA = "0x1CBC830", Offset = "0x1CBB230", VA = "0x181CBC830")]
    private void ToggleCheckCoroutine(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9A token=0x6003B9A RVA=0x1CBC830");
    }

    [Token(Token = "0x6003B9B")]
    [Address(RVA = "0x1CBCB40", Offset = "0x1CBB540", VA = "0x181CBCB40")]
    [IteratorStateMachine(typeof(_003CCheckForChangeObjectEnabling_003Ed__14))]
    private IEnumerator CheckForChangeObjectEnabling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9B token=0x6003B9B RVA=0x1CBCB40");
    }

    [Token(Token = "0x6003B9C")]
    [Address(RVA = "0x1CBCBE0", Offset = "0x1CBB5E0", VA = "0x181CBCBE0")]
    public GameObjectsToggleByDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B9C token=0x6003B9C RVA=0x1CBCBE0");
    }
}
