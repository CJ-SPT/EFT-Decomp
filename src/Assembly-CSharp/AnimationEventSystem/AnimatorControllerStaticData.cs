// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace AnimationEventSystem;

[Token(Token = "0x200148F")]
[CreateAssetMenu]
public class AnimatorControllerStaticData : ScriptableObject
{
    [Token(Token = "0x4007CFE")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<EventsCollection> _stateHashToEventsCollection;

    [Token(Token = "0x4007CFF")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<LActionSetup> _stateHashToLActionSetups;

    [Token(Token = "0x6008447")]
    [Address(RVA = "0x236ACE0", Offset = "0x23696E0", VA = "0x18236ACE0")]
    [CanBeNull]
    public List<AnimationEvent> GetEventsByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008447 token=0x6008447 RVA=0x236ACE0");
    }

    [Token(Token = "0x6008448")]
    [Address(RVA = "0x236AE70", Offset = "0x2369870", VA = "0x18236AE70")]
    public LActionSetup GetLActionSetupById(int lActionSetupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008448 token=0x6008448 RVA=0x236AE70");
    }

    [Token(Token = "0x6008449")]
    [Address(RVA = "0x236AEF0", Offset = "0x23698F0", VA = "0x18236AEF0")]
    public bool IsValidListIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008449 token=0x6008449 RVA=0x236AEF0");
    }

    [Token(Token = "0x600844A")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public AnimatorControllerStaticData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600844A token=0x600844A RVA=0x9624C0");
    }
}
