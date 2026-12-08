// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001171")]
public sealed class ContinuousSpatialAudioOccluder : SpatialAudioOccluder
{
    [Token(Token = "0x4006B14")]
    [FieldOffset(Offset = "0x70")]
    private readonly HashSet<EntityId> _processedSources;

    [Token(Token = "0x4006B15")]
    [FieldOffset(Offset = "0x78")]
    private AbstractSpatialAudioCalculator _obstructionCalculator;

    [Token(Token = "0x4006B16")]
    [FieldOffset(Offset = "0x80")]
    private AbstractSpatialAudioCalculator _propagationCalculator;

    [Token(Token = "0x4006B17")]
    [FieldOffset(Offset = "0x88")]
    private Vector3 _prevSourcePos;

    [Token(Token = "0x4006B18")]
    [FieldOffset(Offset = "0x94")]
    private Vector3 _prevListenerPos;

    [Token(Token = "0x4006B19")]
    [FieldOffset(Offset = "0xA0")]
    private bool _isPositionIdentical;

    [Token(Token = "0x4006B1A")]
    [FieldOffset(Offset = "0xA1")]
    private bool _forceUpdate;

    [Token(Token = "0x4006B1B")]
    [FieldOffset(Offset = "0xA2")]
    private bool _updateInProgress;

    [Token(Token = "0x4006B1C")]
    [FieldOffset(Offset = "0xA8")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x6007317")]
    [Address(RVA = "0x21F5EF0", Offset = "0x21F48F0", VA = "0x1821F5EF0")]
    public ContinuousSpatialAudioOccluder(
        SpatialAudioSystem spatialSystem,
        Transform listenerTransform,
        AbstractSpatialAudioCalculator obstructionCalculator,
        AbstractSpatialAudioCalculator propagationCalculator,
        AbstractLogger logger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007317 token=0x6007317 RVA=0x21F5EF0");
    }

    [Token(Token = "0x6007318")]
    [Address(RVA = "0x21F6200", Offset = "0x21F4C00", VA = "0x1821F6200", Slot = "11")]
    public override void SetAudioSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007318 token=0x6007318 RVA=0x21F6200");
    }

    [Token(Token = "0x6007319")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    private void OnPortalStatusChanged(PortalDataUpdateEvent stateChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007319 token=0x6007319 RVA=0x117FE70");
    }

    [Token(Token = "0x600731A")]
    [Address(RVA = "0x21F6380", Offset = "0x21F4D80", VA = "0x1821F6380", Slot = "10")]
    protected override void OnForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731A token=0x600731A RVA=0x21F6380");
    }

    [Token(Token = "0x600731B")]
    [Address(RVA = "0x21F6390", Offset = "0x21F4D90", VA = "0x1821F6390", Slot = "14")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731B token=0x600731B RVA=0x21F6390");
    }

    [Token(Token = "0x600731C")]
    [Address(RVA = "0x21F65E0", Offset = "0x21F4FE0", VA = "0x1821F65E0", Slot = "15")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731C token=0x600731C RVA=0x21F65E0");
    }

    [Token(Token = "0x600731D")]
    [Address(RVA = "0x21F6740", Offset = "0x21F5140", VA = "0x1821F6740", Slot = "13")]
    protected override void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731D token=0x600731D RVA=0x21F6740");
    }

    [Token(Token = "0x600731E")]
    [Address(RVA = "0x21F6CF0", Offset = "0x21F56F0", VA = "0x1821F6CF0")]
    private bool ComparePositions(Vector3 soundPos, Vector3 listenerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731E token=0x600731E RVA=0x21F6CF0");
    }

    [Token(Token = "0x600731F")]
    [Address(RVA = "0x21F6DD0", Offset = "0x21F57D0", VA = "0x1821F6DD0", Slot = "19")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600731F token=0x600731F RVA=0x21F6DD0");
    }
}
