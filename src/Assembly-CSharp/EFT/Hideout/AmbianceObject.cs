// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024A7")]
public abstract class AmbianceObject<T> : SerializedMonoBehaviour, IAmbianceObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024A8")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AmbianceObject<T> _003C_003E4__this;

        [Token(Token = "0x400CF49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ELightStatus status;

        [Token(Token = "0x400CF4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E6F6")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F6 token=0x600E6F6 RVA=unavailable");
        }

        [Token(Token = "0x600E6F7")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F7 token=0x600E6F7 RVA=unavailable");
        }
    }

    [Token(Token = "0x400CF42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private bool _isActive;

    [Token(Token = "0x400CF43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private EAreaType _areaType;

    [Token(Token = "0x400CF44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Dictionary<ELightStatus, Pattern<T>> Patterns;

    [Token(Token = "0x400CF45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Dictionary<ELightStatus, float> _defaultDelays;

    [Token(Token = "0x17002160")]
    public EAreaType AreaType
    {
        [Token(Token = "0x600E6F1")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F1 token=0x600E6F1 RVA=unavailable"); }
    }

    [Token(Token = "0x600E6F2")]
    public void Init(AreaTemplate areaTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F2 token=0x600E6F2 RVA=unavailable");
    }

    [Token(Token = "0x600E6F3")]
    protected virtual bool ImmediateInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F3 token=0x600E6F3 RVA=unavailable");
    }

    [Token(Token = "0x600E6F4")]
    [AsyncStateMachine(typeof(AmbianceObject<>._003CPerformInteraction_003Ed__8))]
    public virtual Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F4 token=0x600E6F4 RVA=unavailable");
    }

    [Token(Token = "0x600E6F5")]
    protected AmbianceObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6F5 token=0x600E6F5 RVA=unavailable");
    }
}
