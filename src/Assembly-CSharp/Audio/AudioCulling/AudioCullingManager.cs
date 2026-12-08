// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x2001224")]
public abstract class AudioCullingManager<T, THandler> : BaseAudioCulling
    where T : Behaviour
    where THandler : ICullingHandler<T>
{
    [Token(Token = "0x2001225")]
    [CompilerGenerated]
    private sealed class _003CWork_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006F17")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006F18")]
        [FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006F19")]
        [FieldOffset(Offset = "0x0")]
        public AudioCullingManager<T, THandler> _003C_003E4__this;

        [Token(Token = "0x17001211")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60076CE")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CE token=0x60076CE RVA=unavailable"); }
        }

        [Token(Token = "0x17001212")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60076D0")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076D0 token=0x60076D0 RVA=unavailable"); }
        }

        [Token(Token = "0x60076CB")]
        [DebuggerHidden]
        public _003CWork_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CB token=0x60076CB RVA=unavailable");
        }

        [Token(Token = "0x60076CC")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CC token=0x60076CC RVA=unavailable");
        }

        [Token(Token = "0x60076CD")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CD token=0x60076CD RVA=unavailable");
        }

        [Token(Token = "0x60076CF")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CF token=0x60076CF RVA=unavailable");
        }
    }

    [Token(Token = "0x4006F12")]
    [FieldOffset(Offset = "0x0")]
    private int _currentMaxUpdatesPerFrame;

    [Token(Token = "0x4006F13")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<AudioCullingData<T>> _objects;

    [Token(Token = "0x4006F14")]
    [FieldOffset(Offset = "0x0")]
    private readonly HashSet<EntityId> _objectsEntityId;

    [Token(Token = "0x4006F15")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<EntityId, int> _entityIdToIndex;

    [Token(Token = "0x4006F16")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private THandler Handler__BackingField;

    [Token(Token = "0x17001210")]
    protected THandler Handler
    {
        [Token(Token = "0x60076C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C0 token=0x60076C0 RVA=unavailable"); }
        [Token(Token = "0x60076C1")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C1 token=0x60076C1 RVA=unavailable"); }
    }

    [Token(Token = "0x60076C2")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C2 token=0x60076C2 RVA=unavailable");
    }

    [Token(Token = "0x60076C3")]
    protected abstract THandler CreateHandler(AudioSourcePriorityCalculator priorityCalculator);

    [Token(Token = "0x60076C4")]
    public void Register(T obj, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C4 token=0x60076C4 RVA=unavailable");
    }

    [Token(Token = "0x60076C5")]
    public void Remove(T obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C5 token=0x60076C5 RVA=unavailable");
    }

    [Token(Token = "0x60076C6")]
    public void CleanRegisteredObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C6 token=0x60076C6 RVA=unavailable");
    }

    [Token(Token = "0x60076C7")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C7 token=0x60076C7 RVA=unavailable");
    }

    [Token(Token = "0x60076C8")]
    [IteratorStateMachine(typeof(AudioCullingManager<,>._003CWork_003Ed__14))]
    protected override IEnumerator Work()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C8 token=0x60076C8 RVA=unavailable");
    }

    [Token(Token = "0x60076C9")]
    protected virtual void OnAfterRegister(T obj, bool wasAlreadyRegistered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076C9 token=0x60076C9 RVA=unavailable");
    }

    [Token(Token = "0x60076CA")]
    protected AudioCullingManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076CA token=0x60076CA RVA=unavailable");
    }
}
