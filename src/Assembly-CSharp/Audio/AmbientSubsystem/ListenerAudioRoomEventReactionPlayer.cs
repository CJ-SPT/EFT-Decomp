// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using EFT;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200125F")]
public class ListenerAudioRoomEventReactionPlayer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001260")]
    private class PanSettings
    {
        [Token(Token = "0x4006FE9")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Vector2 _lChannelPanRange;

        [Token(Token = "0x4006FEA")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Vector2 _rChannelPanRange;

        [Token(Token = "0x600785D")]
        [Address(RVA = "0x2245FA0", Offset = "0x22449A0", VA = "0x182245FA0")]
        public float GetRandomPanValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785D token=0x600785D RVA=0x2245FA0");
        }

        [Token(Token = "0x600785E")]
        [Address(RVA = "0x2246030", Offset = "0x2244A30", VA = "0x182246030")]
        public PanSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785E token=0x600785E RVA=0x2246030");
        }
    }

    [Token(Token = "0x2001261")]
    [CompilerGenerated]
    private sealed class _003CCO_ReactionCoroutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006FEB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006FEC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006FED")]
        [FieldOffset(Offset = "0x20")]
        public ListenerAudioRoomEventReactionPlayer _003C_003E4__this;

        [Token(Token = "0x4006FEE")]
        [FieldOffset(Offset = "0x28")]
        public BetterAudio betterAudio;

        [Token(Token = "0x4006FEF")]
        [FieldOffset(Offset = "0x30")]
        public EAudioRoomTypeMask listenerRoomType;

        [Token(Token = "0x4006FF0")]
        [FieldOffset(Offset = "0x34")]
        private int _003CreactionCount_003E5__2;

        [Token(Token = "0x4006FF1")]
        [FieldOffset(Offset = "0x38")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x1700123B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007862")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007862 token=0x6007862 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700123C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007864")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007864 token=0x6007864 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600785F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCO_ReactionCoroutine_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785F token=0x600785F RVA=0x6C2010");
        }

        [Token(Token = "0x6007860")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007860 token=0x6007860 RVA=0x6C2000");
        }

        [Token(Token = "0x6007861")]
        [Address(RVA = "0x2246050", Offset = "0x2244A50", VA = "0x182246050", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007861 token=0x6007861 RVA=0x2246050");
        }

        [Token(Token = "0x6007863")]
        [Address(RVA = "0x2246490", Offset = "0x2244E90", VA = "0x182246490", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007863 token=0x6007863 RVA=0x2246490");
        }
    }

    [Token(Token = "0x4006FE0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BaseEventFilter[] _filtersToReact;

    [Token(Token = "0x4006FE1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SoundBank _reactionsSounds;

    [Token(Token = "0x4006FE2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private EAudioRoomTypeMask _audioRoomTypeMask;

    [Token(Token = "0x4006FE3")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Vector2Int _reactionsCountRange;

    [Token(Token = "0x4006FE4")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private PanSettings _panSettings;

    [Token(Token = "0x4006FE5")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Vector2 _delaySecRange;

    [Token(Token = "0x4006FE6")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AudioMixerGroup _audioMixerGroup;

    [Token(Token = "0x4006FE7")]
    [FieldOffset(Offset = "0x58")]
    private bool _initialized;

    [Token(Token = "0x4006FE8")]
    [FieldOffset(Offset = "0x60")]
    private Coroutine _reactionCoroutine;

    [Token(Token = "0x6007853")]
    [Address(RVA = "0x2245500", Offset = "0x2243F00", VA = "0x182245500")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007853 token=0x6007853 RVA=0x2245500");
    }

    [Token(Token = "0x6007854")]
    [Address(RVA = "0x22456C0", Offset = "0x22440C0", VA = "0x1822456C0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007854 token=0x6007854 RVA=0x22456C0");
    }

    [Token(Token = "0x6007855")]
    [Address(RVA = "0x2245500", Offset = "0x2243F00", VA = "0x182245500")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007855 token=0x6007855 RVA=0x2245500");
    }

    [Token(Token = "0x6007856")]
    [Address(RVA = "0x22456D0", Offset = "0x22440D0", VA = "0x1822456D0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007856 token=0x6007856 RVA=0x22456D0");
    }

    [Token(Token = "0x6007857")]
    [Address(RVA = "0x2245850", Offset = "0x2244250", VA = "0x182245850")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007857 token=0x6007857 RVA=0x2245850");
    }

    [Token(Token = "0x6007858")]
    [Address(RVA = "0x22459D0", Offset = "0x22443D0", VA = "0x1822459D0")]
    private void FilterPassedHandler(BaseEventFilter filter, BaseEvent eventToReact)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007858 token=0x6007858 RVA=0x22459D0");
    }

    [Token(Token = "0x6007859")]
    [Address(RVA = "0x2245BF0", Offset = "0x22445F0", VA = "0x182245BF0")]
    [IteratorStateMachine(typeof(_003CCO_ReactionCoroutine_003Ed__16))]
    private IEnumerator CO_ReactionCoroutine(BetterAudio betterAudio, EAudioRoomTypeMask listenerRoomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007859 token=0x6007859 RVA=0x2245BF0");
    }

    [Token(Token = "0x600785A")]
    [Address(RVA = "0x22456C0", Offset = "0x22440C0", VA = "0x1822456C0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785A token=0x600785A RVA=0x22456C0");
    }

    [Token(Token = "0x600785B")]
    [Address(RVA = "0x2245D00", Offset = "0x2244700", VA = "0x182245D00")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785B token=0x600785B RVA=0x2245D00");
    }

    [Token(Token = "0x600785C")]
    [Address(RVA = "0x2245E90", Offset = "0x2244890", VA = "0x182245E90")]
    public ListenerAudioRoomEventReactionPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600785C token=0x600785C RVA=0x2245E90");
    }
}
