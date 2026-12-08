// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032CE")]
public class NPCGlobalEventsReacting : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20032CF")]
    public class AnimationInt
    {
        [Token(Token = "0x4010607")]
        [FieldOffset(Offset = "0x10")]
        public string paramName;

        [Token(Token = "0x4010608")]
        [FieldOffset(Offset = "0x18")]
        public bool randomizeValue;

        [Token(Token = "0x4010609")]
        [FieldOffset(Offset = "0x1C")]
        public int paramValue;

        [Token(Token = "0x401060A")]
        [FieldOffset(Offset = "0x20")]
        public int minValue;

        [Token(Token = "0x401060B")]
        [FieldOffset(Offset = "0x24")]
        public int maxValue;

        [Token(Token = "0x6013438")]
        [Address(RVA = "0x1226790", Offset = "0x1225190", VA = "0x181226790")]
        public int GetValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013438 token=0x6013438 RVA=0x1226790");
        }

        [Token(Token = "0x6013439")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AnimationInt()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013439 token=0x6013439 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4010604")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<EventFilterAnimationRelation> eventsFilters;

    [Token(Token = "0x4010605")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<BaseEventFilter, ReactionOnEvent> eventsFiltersDictionary;

    [Token(Token = "0x4010606")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<int, ReactionOnEvent> m_OnNeedReactOnEvent;

    [Token(Token = "0x140003DB")]
    public event Action<int, ReactionOnEvent> OnNeedReactOnEvent
    {
        [Token(Token = "0x6013432")]
        [Address(RVA = "0x1226080", Offset = "0x1224A80", VA = "0x181226080")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013432 token=0x6013432 RVA=0x1226080"); }
        [Token(Token = "0x6013433")]
        [Address(RVA = "0x1226190", Offset = "0x1224B90", VA = "0x181226190")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013433 token=0x6013433 RVA=0x1226190"); }
    }

    [Token(Token = "0x6013434")]
    [Address(RVA = "0x12262A0", Offset = "0x1224CA0", VA = "0x1812262A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013434 token=0x6013434 RVA=0x12262A0");
    }

    [Token(Token = "0x6013435")]
    [Address(RVA = "0x1226500", Offset = "0x1224F00", VA = "0x181226500")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013435 token=0x6013435 RVA=0x1226500");
    }

    [Token(Token = "0x6013436")]
    [Address(RVA = "0x1226560", Offset = "0x1224F60", VA = "0x181226560")]
    private void OnSomeFilterPassed(BaseEventFilter filter, BaseEvent passedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013436 token=0x6013436 RVA=0x1226560");
    }

    [Token(Token = "0x6013437")]
    [Address(RVA = "0x1226600", Offset = "0x1225000", VA = "0x181226600")]
    public NPCGlobalEventsReacting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013437 token=0x6013437 RVA=0x1226600");
    }
}
