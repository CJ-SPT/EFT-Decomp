// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character;

[Token(Token = "0x2002474")]
public class ObservedPlayerAudioSourceLimiter : IDisposable
{
    [Token(Token = "0x2002475")]
    private sealed class Entry
    {
        [Token(Token = "0x400CE7E")]
        [FieldOffset(Offset = "0x10")]
        public AudioSourceContainer container;

        [Token(Token = "0x400CE7F")]
        [FieldOffset(Offset = "0x18")]
        public bool inBudget;

        [Token(Token = "0x400CE80")]
        [FieldOffset(Offset = "0x19")]
        public bool? audibleApplied;

        [Token(Token = "0x400CE81")]
        [FieldOffset(Offset = "0x1B")]
        public bool occlusionPaused;

        [Token(Token = "0x400CE82")]
        [FieldOffset(Offset = "0x1C")]
        public float sqrDistance;

        [Token(Token = "0x400CE83")]
        [FieldOffset(Offset = "0x20")]
        public bool withinRange;

        [Token(Token = "0x600E64B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Entry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64B token=0x600E64B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002476")]
    [CompilerGenerated]
    private sealed class _003CWorkCoroutine_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400CE84")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400CE85")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400CE86")]
        [FieldOffset(Offset = "0x20")]
        public ObservedPlayerAudioSourceLimiter _003C_003E4__this;

        [Token(Token = "0x17002149")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600E64F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64F token=0x600E64F RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700214A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600E651")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E651 token=0x600E651 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600E64C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWorkCoroutine_003Ed__22(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64C token=0x600E64C RVA=0x6C2010");
        }

        [Token(Token = "0x600E64D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64D token=0x600E64D RVA=0x6C2000");
        }

        [Token(Token = "0x600E64E")]
        [Address(RVA = "0xCD1BE0", Offset = "0xCD05E0", VA = "0x180CD1BE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64E token=0x600E64E RVA=0xCD1BE0");
        }

        [Token(Token = "0x600E650")]
        [Address(RVA = "0xCD1D80", Offset = "0xCD0780", VA = "0x180CD1D80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E650 token=0x600E650 RVA=0xCD1D80");
        }
    }

    [Token(Token = "0x400CE71")]
    private const int PLAYBACK_LIMIT = 13;

    [Token(Token = "0x400CE72")]
    private const float SWAP_DEADBAND = 0.3f;

    [Token(Token = "0x400CE73")]
    private const float SWAP_DEADBAND_SQR = 0.09f;

    [Token(Token = "0x400CE74")]
    private const float FOUR_DEADBAND_SQR = 0.36f;

    [Token(Token = "0x400CE75")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _listenerTransform;

    [Token(Token = "0x400CE76")]
    [FieldOffset(Offset = "0x18")]
    private readonly SpatialAudioSystem _spatialSystem;

    [Token(Token = "0x400CE77")]
    [FieldOffset(Offset = "0x20")]
    private int _playersLimit;

    [Token(Token = "0x400CE78")]
    [FieldOffset(Offset = "0x24")]
    private float _sqrSourceCullingDistance;

    [Token(Token = "0x400CE79")]
    [FieldOffset(Offset = "0x28")]
    private bool _isWorked;

    [Token(Token = "0x400CE7A")]
    [FieldOffset(Offset = "0x30")]
    private Coroutine _workCoroutine;

    [Token(Token = "0x400CE7B")]
    [FieldOffset(Offset = "0x38")]
    private StaticManager _workRunner;

    [Token(Token = "0x400CE7C")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<Entry> _entries;

    [Token(Token = "0x400CE7D")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<int, Entry> _entriesByPlayerId;

    [Token(Token = "0x600E633")]
    [Address(RVA = "0xCCF740", Offset = "0xCCE140", VA = "0x180CCF740")]
    public ObservedPlayerAudioSourceLimiter(SpatialAudioSystem spatialSystem, Transform listenerTransform, float maxDistance = 100f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E633 token=0x600E633 RVA=0xCCF740");
    }

    [Token(Token = "0x600E634")]
    [Address(RVA = "0xCCF980", Offset = "0xCCE380", VA = "0x180CCF980")]
    public void StartWork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E634 token=0x600E634 RVA=0xCCF980");
    }

    [Token(Token = "0x600E635")]
    [Address(RVA = "0xCCFD30", Offset = "0xCCE730", VA = "0x180CCFD30")]
    public void StopWork()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E635 token=0x600E635 RVA=0xCCFD30");
    }

    [Token(Token = "0x600E636")]
    [Address(RVA = "0xCCFEE0", Offset = "0xCCE8E0", VA = "0x180CCFEE0")]
    public void RegisterPlayer(IPlayer observer, bool forceActivate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E636 token=0x600E636 RVA=0xCCFEE0");
    }

    [Token(Token = "0x600E637")]
    [Address(RVA = "0xCD01E0", Offset = "0xCCEBE0", VA = "0x180CD01E0")]
    public void UnregisterPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E637 token=0x600E637 RVA=0xCD01E0");
    }

    [Token(Token = "0x600E638")]
    [Address(RVA = "0xCD03B0", Offset = "0xCCEDB0", VA = "0x180CD03B0")]
    public void RegisterContainer(int playerID, AudioSourceContainer container, bool forceActivate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E638 token=0x600E638 RVA=0xCD03B0");
    }

    [Token(Token = "0x600E639")]
    [Address(RVA = "0xCD0590", Offset = "0xCCEF90", VA = "0x180CD0590")]
    public void UnregisterContainer(int playerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E639 token=0x600E639 RVA=0xCD0590");
    }

    [Token(Token = "0x600E63A")]
    [Address(RVA = "0xCD06B0", Offset = "0xCCF0B0", VA = "0x180CD06B0")]
    private void PlayerDeadOrUnspawnHandler(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63A token=0x600E63A RVA=0xCD06B0");
    }

    [Token(Token = "0x600E63B")]
    [Address(RVA = "0xCD06C0", Offset = "0xCCF0C0", VA = "0x180CD06C0")]
    [IteratorStateMachine(typeof(_003CWorkCoroutine_003Ed__22))]
    private IEnumerator WorkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63B token=0x600E63B RVA=0xCD06C0");
    }

    [Token(Token = "0x600E63C")]
    [Address(RVA = "0xCD0760", Offset = "0xCCF160", VA = "0x180CD0760")]
    private void UpdateAudibleSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63C token=0x600E63C RVA=0xCD0760");
    }

    [Token(Token = "0x600E63D")]
    [Address(RVA = "0xCD0C00", Offset = "0xCCF600", VA = "0x180CD0C00")]
    private void RefreshDistances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63D token=0x600E63D RVA=0xCD0C00");
    }

    [Token(Token = "0x600E63E")]
    [Address(RVA = "0xCD0CF0", Offset = "0xCCF6F0", VA = "0x180CD0CF0")]
    private int CountBudget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63E token=0x600E63E RVA=0xCD0CF0");
    }

    [Token(Token = "0x600E63F")]
    [Address(RVA = "0xCD0DB0", Offset = "0xCCF7B0", VA = "0x180CD0DB0")]
    private bool IsOrderDetermined(Entry outsider, Entry farthest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E63F token=0x600E63F RVA=0xCD0DB0");
    }

    [Token(Token = "0x600E640")]
    [Address(RVA = "0xCD0E10", Offset = "0xCCF810", VA = "0x180CD0E10")]
    private bool TryFindNearestOutsider(out Entry nearest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E640 token=0x600E640 RVA=0xCD0E10");
    }

    [Token(Token = "0x600E641")]
    [Address(RVA = "0xCD0FB0", Offset = "0xCCF9B0", VA = "0x180CD0FB0")]
    private bool TryFindFarthestMember(out Entry farthest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E641 token=0x600E641 RVA=0xCD0FB0");
    }

    [Token(Token = "0x600E642")]
    [Address(RVA = "0xCD1150", Offset = "0xCCFB50", VA = "0x180CD1150")]
    private static bool IsNearer(Entry candidate, Entry current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E642 token=0x600E642 RVA=0xCD1150");
    }

    [Token(Token = "0x600E643")]
    [Address(RVA = "0xCD11B0", Offset = "0xCCFBB0", VA = "0x180CD11B0")]
    private bool IsWithinRange(Entry entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E643 token=0x600E643 RVA=0xCD11B0");
    }

    [Token(Token = "0x600E644")]
    [Address(RVA = "0xCD13F0", Offset = "0xCCFDF0", VA = "0x180CD13F0")]
    private void ApplyAudibleState(Entry entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E644 token=0x600E644 RVA=0xCD13F0");
    }

    [Token(Token = "0x600E645")]
    [Address(RVA = "0xCD14A0", Offset = "0xCCFEA0", VA = "0x180CD14A0")]
    private void ApplyOcclusionState(Entry entry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E645 token=0x600E645 RVA=0xCD14A0");
    }

    [Token(Token = "0x600E646")]
    [Address(RVA = "0xCD15E0", Offset = "0xCCFFE0", VA = "0x180CD15E0")]
    private static bool HasSourceOutsideLimiter(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E646 token=0x600E646 RVA=0xCD15E0");
    }

    [Token(Token = "0x600E647")]
    [Address(RVA = "0xCD1690", Offset = "0xCD0090", VA = "0x180CD1690")]
    private void UpdateLimitedSource(AudioSourceContainer container, bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E647 token=0x600E647 RVA=0xCD1690");
    }

    [Token(Token = "0x600E648")]
    [Address(RVA = "0xCD1880", Offset = "0xCD0280", VA = "0x180CD1880")]
    private float GetSqrDistanceToListener(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E648 token=0x600E648 RVA=0xCD1880");
    }

    [Token(Token = "0x600E649")]
    [Address(RVA = "0xCD19A0", Offset = "0xCD03A0", VA = "0x180CD19A0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E649 token=0x600E649 RVA=0xCD19A0");
    }

    [Token(Token = "0x600E64A")]
    [Address(RVA = "0xCD1AF0", Offset = "0xCD04F0", VA = "0x180CD1AF0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E64A token=0x600E64A RVA=0xCD1AF0");
    }
}
