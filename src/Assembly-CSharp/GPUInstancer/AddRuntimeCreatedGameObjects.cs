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

namespace GPUInstancer;

[Token(Token = "0x20012FE")]
public class AddRuntimeCreatedGameObjects : MonoBehaviour
{
    [Token(Token = "0x20012FF")]
    [CompilerGenerated]
    private sealed class _003CAddRemoveAtRuntime_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400738B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400738C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400738D")]
        [FieldOffset(Offset = "0x20")]
        public AddRuntimeCreatedGameObjects _003C_003E4__this;

        [Token(Token = "0x400738E")]
        [FieldOffset(Offset = "0x28")]
        private IEnumerator _003C_003E7__wrap1;

        [Token(Token = "0x400738F")]
        [FieldOffset(Offset = "0x30")]
        private PrimitiveType _003CprimitiveType_003E5__3;

        [Token(Token = "0x1700128F")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007B60")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B60 token=0x6007B60 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001290")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007B62")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B62 token=0x6007B62 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007B5C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAddRemoveAtRuntime_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5C token=0x6007B5C RVA=0x6C2010");
        }

        [Token(Token = "0x6007B5D")]
        [Address(RVA = "0x227AA80", Offset = "0x2279480", VA = "0x18227AA80", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5D token=0x6007B5D RVA=0x227AA80");
        }

        [Token(Token = "0x6007B5E")]
        [Address(RVA = "0x227AB60", Offset = "0x2279560", VA = "0x18227AB60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5E token=0x6007B5E RVA=0x227AB60");
        }

        [Token(Token = "0x6007B5F")]
        [Address(RVA = "0x227B510", Offset = "0x2279F10", VA = "0x18227B510")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5F token=0x6007B5F RVA=0x227B510");
        }

        [Token(Token = "0x6007B61")]
        [Address(RVA = "0x227B580", Offset = "0x2279F80", VA = "0x18227B580", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B61 token=0x6007B61 RVA=0x227B580");
        }
    }

    [Token(Token = "0x4007386")]
    [FieldOffset(Offset = "0x20")]
    public GPUInstancerPrefabManager prefabManager;

    [Token(Token = "0x4007387")]
    [FieldOffset(Offset = "0x28")]
    public Material material;

    [Token(Token = "0x4007388")]
    [FieldOffset(Offset = "0x30")]
    private List<GameObject> instanceList;

    [Token(Token = "0x4007389")]
    [FieldOffset(Offset = "0x38")]
    private GPUInstancerPrefabPrototype prototype;

    [Token(Token = "0x400738A")]
    [FieldOffset(Offset = "0x40")]
    private GameObject prototypeGameObject;

    [Token(Token = "0x6007B57")]
    [Address(RVA = "0x227A1F0", Offset = "0x2278BF0", VA = "0x18227A1F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B57 token=0x6007B57 RVA=0x227A1F0");
    }

    [Token(Token = "0x6007B58")]
    [Address(RVA = "0x227A770", Offset = "0x2279170", VA = "0x18227A770")]
    [IteratorStateMachine(typeof(_003CAddRemoveAtRuntime_003Ed__6))]
    private IEnumerator AddRemoveAtRuntime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B58 token=0x6007B58 RVA=0x227A770");
    }

    [Token(Token = "0x6007B59")]
    [Address(RVA = "0x227A810", Offset = "0x2279210", VA = "0x18227A810")]
    public void ClearInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B59 token=0x6007B59 RVA=0x227A810");
    }

    [Token(Token = "0x6007B5A")]
    [Address(RVA = "0x227AA20", Offset = "0x2279420", VA = "0x18227AA20")]
    public void SetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5A token=0x6007B5A RVA=0x227AA20");
    }

    [Token(Token = "0x6007B5B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AddRuntimeCreatedGameObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B5B token=0x6007B5B RVA=0x6C3700");
    }
}
