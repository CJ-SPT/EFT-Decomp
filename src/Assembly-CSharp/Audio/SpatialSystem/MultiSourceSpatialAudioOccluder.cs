// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AuxiliaryAudioUtils;
using Audio.SpatialSystem.SpatialAudioCalculator;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001177")]
public class MultiSourceSpatialAudioOccluder : SpatialAudioOccluder
{
    [Token(Token = "0x4006B24")]
    [FieldOffset(Offset = "0x70")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006B25")]
    [FieldOffset(Offset = "0x78")]
    private readonly Dictionary<int, ParallelSoundPropagationCalculator> _activePropagationCalculatorsByContID;

    [Token(Token = "0x4006B26")]
    [FieldOffset(Offset = "0x80")]
    private readonly Dictionary<int, IAudioOcclusionCalculator> _activeTransmissionCalculatorsByContID;

    [Token(Token = "0x4006B27")]
    [FieldOffset(Offset = "0x88")]
    private readonly Dictionary<int, AudioSourceContainer> _activeContainersByID;

    [Token(Token = "0x4006B28")]
    [FieldOffset(Offset = "0x90")]
    private readonly Dictionary<int, bool> _updatedContainersByID;

    [Token(Token = "0x4006B29")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<int> _containersToRemove;

    [Token(Token = "0x600732D")]
    [Address(RVA = "0x21F7F60", Offset = "0x21F6960", VA = "0x1821F7F60")]
    public MultiSourceSpatialAudioOccluder(SpatialAudioSystem audioSystem, Transform listenerTransform, AbstractLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732D token=0x600732D RVA=0x21F7F60");
    }

    [Token(Token = "0x600732E")]
    [Address(RVA = "0x21F8350", Offset = "0x21F6D50", VA = "0x1821F8350", Slot = "11")]
    public override void SetAudioSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732E token=0x600732E RVA=0x21F8350");
    }

    [Token(Token = "0x600732F")]
    [Address(RVA = "0x21F8820", Offset = "0x21F7220", VA = "0x1821F8820")]
    private void ProcessPendingRemovals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600732F token=0x600732F RVA=0x21F8820");
    }

    [Token(Token = "0x6007330")]
    [Address(RVA = "0x21F8C10", Offset = "0x21F7610", VA = "0x1821F8C10", Slot = "14")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007330 token=0x6007330 RVA=0x21F8C10");
    }

    [Token(Token = "0x6007331")]
    [Address(RVA = "0x21F9700", Offset = "0x21F8100", VA = "0x1821F9700", Slot = "15")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007331 token=0x6007331 RVA=0x21F9700");
    }

    [Token(Token = "0x6007332")]
    [Address(RVA = "0x21FA240", Offset = "0x21F8C40", VA = "0x1821FA240", Slot = "13")]
    protected override void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007332 token=0x6007332 RVA=0x21FA240");
    }

    [Token(Token = "0x6007333")]
    [Address(RVA = "0x21FA3A0", Offset = "0x21F8DA0", VA = "0x1821FA3A0", Slot = "17")]
    protected override void ApplyOcclusionToSource(BetterSource source, bool snapFilters = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007333 token=0x6007333 RVA=0x21FA3A0");
    }

    [Token(Token = "0x6007334")]
    [Address(RVA = "0x21FA450", Offset = "0x21F8E50", VA = "0x1821FA450")]
    private ESoundOcclusionType GetTargetOcclusionType(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007334 token=0x6007334 RVA=0x21FA450");
    }

    [Token(Token = "0x6007335")]
    [Address(RVA = "0x21FA820", Offset = "0x21F9220", VA = "0x1821FA820", Slot = "19")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007335 token=0x6007335 RVA=0x21FA820");
    }
}
