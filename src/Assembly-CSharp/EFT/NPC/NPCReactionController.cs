// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cutscene;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NPC;

[Token(Token = "0x2002301")]
public class NPCReactionController : MonoBehaviour
{
    [Token(Token = "0x2002302")]
    private enum EProcessQueueState
    {
        [Token(Token = "0x400C8B6")]
        Waiting,

        [Token(Token = "0x400C8B7")]
        HandlingQueue,
    }

    [Serializable]
    [Token(Token = "0x2002303")]
    public class ObjectWithID
    {
        [Token(Token = "0x400C8B8")]
        [FieldOffset(Offset = "0x10")]
        public int ID;

        [Token(Token = "0x400C8B9")]
        [FieldOffset(Offset = "0x18")]
        public GameObject gameObject;

        [Token(Token = "0x600E00C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ObjectWithID()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00C token=0x600E00C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2002304")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C8BA")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C8BB")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Reaction> _003C_003E9__27_0;

        [Token(Token = "0x600E00D")]
        [Address(RVA = "0xC66B60", Offset = "0xC65560", VA = "0x180C66B60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00D token=0x600E00D RVA=0xC66B60");
        }

        [Token(Token = "0x600E00E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00E token=0x600E00E RVA=0x6C2000");
        }

        [Token(Token = "0x600E00F")]
        [Address(RVA = "0xC66C00", Offset = "0xC65600", VA = "0x180C66C00")]
        internal Reaction _003C_002Ector_003Eb__27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00F token=0x600E00F RVA=0xC66C00");
        }
    }

    [Token(Token = "0x2002305")]
    [CompilerGenerated]
    private sealed class _003CReactionsStateMachine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C8BC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C8BD")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400C8BE")]
        [FieldOffset(Offset = "0x20")]
        public NPCReactionController _003C_003E4__this;

        [Token(Token = "0x17001FEA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600E013")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E013 token=0x600E013 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001FEB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E015")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E015 token=0x600E015 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E010")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReactionsStateMachine_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E010 token=0x600E010 RVA=0x6C2010");
        }

        [Token(Token = "0x600E011")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E011 token=0x600E011 RVA=0x6C2000");
        }

        [Token(Token = "0x600E012")]
        [Address(RVA = "0xC66D70", Offset = "0xC65770", VA = "0x180C66D70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E012 token=0x600E012 RVA=0xC66D70");
        }

        [Token(Token = "0x600E014")]
        [Address(RVA = "0xC673F0", Offset = "0xC65DF0", VA = "0x180C673F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E014 token=0x600E014 RVA=0xC673F0");
        }
    }

    [Token(Token = "0x400C8A6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _npcAnimator;

    [Token(Token = "0x400C8A7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private NPCGlobalEventsReacting _eventsReacting;

    [Token(Token = "0x400C8A8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private NPCAnimationsEventReceiver _animatorEventsReceiver;

    [Token(Token = "0x400C8A9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<ObjectWithID> _objectsForToggleVisibility;

    [Token(Token = "0x400C8AA")]
    [FieldOffset(Offset = "0x40")]
    private LipSyncPlayer _lipSyncPlayer;

    [Token(Token = "0x400C8AB")]
    [FieldOffset(Offset = "0x48")]
    private ObjectPool<Reaction> _reactionsPool;

    [Token(Token = "0x400C8AC")]
    [FieldOffset(Offset = "0x50")]
    private Queue<Reaction> _reactionsQueue;

    [Token(Token = "0x400C8AD")]
    [FieldOffset(Offset = "0x58")]
    private EProcessQueueState _currentState;

    [Token(Token = "0x400C8AE")]
    [FieldOffset(Offset = "0x60")]
    private WaitForEndOfFrame _waitEndFrame;

    [Token(Token = "0x400C8AF")]
    [FieldOffset(Offset = "0x68")]
    private Reaction _currentReaction;

    [Token(Token = "0x400C8B0")]
    [FieldOffset(Offset = "0x70")]
    private Coroutine _reactionsStateMachineCoroutine;

    [Token(Token = "0x400C8B1")]
    [FieldOffset(Offset = "0x78")]
    private Dictionary<int, GameObject> _objectsForToggleVisibilityDict;

    [Token(Token = "0x400C8B2")]
    [FieldOffset(Offset = "0x80")]
    private bool _audioReactionIsPlaying;

    [Token(Token = "0x400C8B3")]
    [FieldOffset(Offset = "0x88")]
    private Action _actionOnEndPlayAudioReactionFromAnimation;

    [Token(Token = "0x400C8B4")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public int CurrentIdleAnimationNumber;

    [Token(Token = "0x600DFFD")]
    [Address(RVA = "0xC65150", Offset = "0xC63B50", VA = "0x180C65150")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFD token=0x600DFFD RVA=0xC65150");
    }

    [Token(Token = "0x600DFFE")]
    [Address(RVA = "0xC65B10", Offset = "0xC64510", VA = "0x180C65B10")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFE token=0x600DFFE RVA=0xC65B10");
    }

    [Token(Token = "0x600DFFF")]
    [Address(RVA = "0xC65BD0", Offset = "0xC645D0", VA = "0x180C65BD0")]
    public void AddReactionInQueue(int eventID, ReactionOnEvent eventReaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DFFF token=0x600DFFF RVA=0xC65BD0");
    }

    [Token(Token = "0x600E000")]
    [Address(RVA = "0xC65EC0", Offset = "0xC648C0", VA = "0x180C65EC0")]
    private void OnSomeAudioReactionStartedPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E000 token=0x600E000 RVA=0xC65EC0");
    }

    [Token(Token = "0x600E001")]
    [Address(RVA = "0xC65ED0", Offset = "0xC648D0", VA = "0x180C65ED0")]
    private void OnSomeAudioReactionStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E001 token=0x600E001 RVA=0xC65ED0");
    }

    [Token(Token = "0x600E002")]
    [Address(RVA = "0xC65F60", Offset = "0xC64960", VA = "0x180C65F60")]
    private void OnCurrentAnimationReactionEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E002 token=0x600E002 RVA=0xC65F60");
    }

    [Token(Token = "0x600E003")]
    [Address(RVA = "0xC66200", Offset = "0xC64C00", VA = "0x180C66200")]
    private void OnCurrentAudioReactionEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E003 token=0x600E003 RVA=0xC66200");
    }

    [Token(Token = "0x600E004")]
    [Address(RVA = "0xC66320", Offset = "0xC64D20", VA = "0x180C66320")]
    private void OnNeedChangeObjectVisibility(int objectID, bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E004 token=0x600E004 RVA=0xC66320");
    }

    [Token(Token = "0x600E005")]
    [Address(RVA = "0xC66420", Offset = "0xC64E20", VA = "0x180C66420")]
    [IteratorStateMachine(typeof(_003CReactionsStateMachine_003Ed__23))]
    private IEnumerator ReactionsStateMachine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E005 token=0x600E005 RVA=0xC66420");
    }

    [Token(Token = "0x600E006")]
    [Address(RVA = "0xC664C0", Offset = "0xC64EC0", VA = "0x180C664C0")]
    public void TestChangeIdleAnimationNumber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E006 token=0x600E006 RVA=0xC664C0");
    }

    [Token(Token = "0x600E007")]
    [Address(RVA = "0xC66540", Offset = "0xC64F40", VA = "0x180C66540")]
    public NPCReactionController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E007 token=0x600E007 RVA=0xC66540");
    }

    [Token(Token = "0x600E008")]
    [Address(RVA = "0xC669C0", Offset = "0xC653C0", VA = "0x180C669C0")]
    [CompilerGenerated]
    private void _003COnCurrentAnimationReactionEnded_003Eg__OnEndAnimReaction_007C20_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E008 token=0x600E008 RVA=0xC669C0");
    }

    [Token(Token = "0x600E009")]
    [Address(RVA = "0xC66AE0", Offset = "0xC654E0", VA = "0x180C66AE0")]
    [CompilerGenerated]
    private void _003COnCurrentAnimationReactionEnded_003Eb__20_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E009 token=0x600E009 RVA=0xC66AE0");
    }

    [Token(Token = "0x600E00A")]
    [Address(RVA = "0xC66AF0", Offset = "0xC654F0", VA = "0x180C66AF0")]
    [CompilerGenerated]
    private void _003CReactionsStateMachine_003Eb__23_0(string clipName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00A token=0x600E00A RVA=0xC66AF0");
    }

    [Token(Token = "0x600E00B")]
    [Address(RVA = "0xC66200", Offset = "0xC64C00", VA = "0x180C66200")]
    [CompilerGenerated]
    private void _003CReactionsStateMachine_003Eb__23_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E00B token=0x600E00B RVA=0xC66200");
    }
}
