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

[Token(Token = "0x2001356")]
public class GPUInstancerDrawCallColorDebugger : MonoBehaviour
{
    [Token(Token = "0x2001357")]
    [CompilerGenerated]
    private sealed class _003CColorLODs_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40076E0")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40076E1")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40076E2")]
        [FieldOffset(Offset = "0x20")]
        public GPUInstancerDrawCallColorDebugger _003C_003E4__this;

        [Token(Token = "0x170012B7")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007D89")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D89 token=0x6007D89 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170012B8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007D8B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D8B token=0x6007D8B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007D86")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CColorLODs_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D86 token=0x6007D86 RVA=0x6C2010");
        }

        [Token(Token = "0x6007D87")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D87 token=0x6007D87 RVA=0x6C2000");
        }

        [Token(Token = "0x6007D88")]
        [Address(RVA = "0x22EC230", Offset = "0x22EAC30", VA = "0x1822EC230", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D88 token=0x6007D88 RVA=0x22EC230");
        }

        [Token(Token = "0x6007D8A")]
        [Address(RVA = "0x22EC2F0", Offset = "0x22EACF0", VA = "0x1822EC2F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D8A token=0x6007D8A RVA=0x22EC2F0");
        }
    }

    [Token(Token = "0x40076DB")]
    [FieldOffset(Offset = "0x20")]
    public GPUInstancerManager gPUIManager;

    [Token(Token = "0x40076DC")]
    [FieldOffset(Offset = "0x28")]
    public List<Color> drawCallColors;

    [Token(Token = "0x40076DD")]
    [FieldOffset(Offset = "0x30")]
    public bool removeMainTextureWhenColored;

    [Token(Token = "0x40076DE")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<Material, Color> _previousColors;

    [Token(Token = "0x40076DF")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<Material, Texture> _previousTextures;

    [Token(Token = "0x6007D7F")]
    [Address(RVA = "0x22EA7C0", Offset = "0x22E91C0", VA = "0x1822EA7C0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D7F token=0x6007D7F RVA=0x22EA7C0");
    }

    [Token(Token = "0x6007D80")]
    [Address(RVA = "0x22EA930", Offset = "0x22E9330", VA = "0x1822EA930")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D80 token=0x6007D80 RVA=0x22EA930");
    }

    [Token(Token = "0x6007D81")]
    [Address(RVA = "0x22EAA10", Offset = "0x22E9410", VA = "0x1822EAA10")]
    private void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D81 token=0x6007D81 RVA=0x22EAA10");
    }

    [Token(Token = "0x6007D82")]
    [Address(RVA = "0x22EAB60", Offset = "0x22E9560", VA = "0x1822EAB60")]
    [IteratorStateMachine(typeof(_003CColorLODs_003Ed__8))]
    private IEnumerator ColorLODs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D82 token=0x6007D82 RVA=0x22EAB60");
    }

    [Token(Token = "0x6007D83")]
    [Address(RVA = "0x22EAC00", Offset = "0x22E9600", VA = "0x1822EAC00")]
    public void ChangeDrawCallColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D83 token=0x6007D83 RVA=0x22EAC00");
    }

    [Token(Token = "0x6007D84")]
    [Address(RVA = "0x22EB6C0", Offset = "0x22EA0C0", VA = "0x1822EB6C0")]
    private void ResetColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D84 token=0x6007D84 RVA=0x22EB6C0");
    }

    [Token(Token = "0x6007D85")]
    [Address(RVA = "0x22EBF20", Offset = "0x22EA920", VA = "0x1822EBF20")]
    public GPUInstancerDrawCallColorDebugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D85 token=0x6007D85 RVA=0x22EBF20");
    }
}
