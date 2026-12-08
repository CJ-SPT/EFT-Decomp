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

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003DAA")]
public class SessionExperiencePanel : MonoBehaviour
{
    [Token(Token = "0x2003DAB")]
    [CompilerGenerated]
    private sealed class _003CAnimateExperience_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013E88")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013E89")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013E8A")]
        [FieldOffset(Offset = "0x20")]
        public SessionExperiencePanel _003C_003E4__this;

        [Token(Token = "0x4013E8B")]
        [FieldOffset(Offset = "0x28")]
        public int target;

        [Token(Token = "0x4013E8C")]
        [FieldOffset(Offset = "0x30")]
        public Profile profile;

        [Token(Token = "0x4013E8D")]
        [FieldOffset(Offset = "0x38")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x17003B3A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60176E0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E0 token=0x60176E0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B3B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60176E2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E2 token=0x60176E2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60176DD")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAnimateExperience_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DD token=0x60176DD RVA=0x6C2010");
        }

        [Token(Token = "0x60176DE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DE token=0x60176DE RVA=0x6C2000");
        }

        [Token(Token = "0x60176DF")]
        [Address(RVA = "0x17C8390", Offset = "0x17C6D90", VA = "0x1817C8390", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DF token=0x60176DF RVA=0x17C8390");
        }

        [Token(Token = "0x60176E1")]
        [Address(RVA = "0x17C8620", Offset = "0x17C7020", VA = "0x1817C8620", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176E1 token=0x60176E1 RVA=0x17C8620");
        }
    }

    [Token(Token = "0x4013E83")]
    private const float ANIMATION_DURATION = 4f;

    [Token(Token = "0x4013E84")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private PlayerExperiencePanel _playerExperiencePanel;

    [Token(Token = "0x4013E85")]
    [FieldOffset(Offset = "0x28")]
    private int _baseTotal;

    [Token(Token = "0x4013E86")]
    [FieldOffset(Offset = "0x2C")]
    private float _currentValue;

    [Token(Token = "0x4013E87")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _animationCoroutine;

    [Token(Token = "0x60176DA")]
    [Address(RVA = "0x17C8020", Offset = "0x17C6A20", VA = "0x1817C8020")]
    public void Set(Profile profile, int baseExperience, int newExperience)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DA token=0x60176DA RVA=0x17C8020");
    }

    [Token(Token = "0x60176DB")]
    [Address(RVA = "0x17C8280", Offset = "0x17C6C80", VA = "0x1817C8280")]
    [IteratorStateMachine(typeof(_003CAnimateExperience_003Ed__6))]
    private IEnumerator AnimateExperience(Profile profile, int target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DB token=0x60176DB RVA=0x17C8280");
    }

    [Token(Token = "0x60176DC")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SessionExperiencePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176DC token=0x60176DC RVA=0x6C3700");
    }
}
