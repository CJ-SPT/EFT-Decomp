// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001170")]
public class ContinuousPropagatedSpatialAudioOccluder : SpatialAudioOccluder
{
    [Token(Token = "0x4006B0C")]
    [FieldOffset(Offset = "0x70")]
    private readonly HashSet<EntityId> _processedSources;

    [Token(Token = "0x4006B0D")]
    [FieldOffset(Offset = "0x78")]
    private AbstractSpatialAudioCalculator _propagationCalculator;

    [Token(Token = "0x4006B0E")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _prevSourcePos;

    [Token(Token = "0x4006B0F")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 _prevListenerPos;

    [Token(Token = "0x4006B10")]
    [FieldOffset(Offset = "0x98")]
    private bool _isPositionIdentical;

    [Token(Token = "0x4006B11")]
    [FieldOffset(Offset = "0x99")]
    private bool _forceUpdate;

    [Token(Token = "0x4006B12")]
    [FieldOffset(Offset = "0x9A")]
    private bool _updateInProgress;

    [Token(Token = "0x4006B13")]
    [FieldOffset(Offset = "0xA0")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x600730E")]
    [Address(RVA = "0x21F4F60", Offset = "0x21F3960", VA = "0x1821F4F60")]
    public ContinuousPropagatedSpatialAudioOccluder(
        SpatialAudioSystem spatialSystem,
        Transform listenerTransform,
        AbstractSpatialAudioCalculator propagationCalculator,
        AbstractLogger logger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730E token=0x600730E RVA=0x21F4F60");
    }

    [Token(Token = "0x600730F")]
    [Address(RVA = "0x21F5220", Offset = "0x21F3C20", VA = "0x1821F5220", Slot = "11")]
    public override void SetAudioSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730F token=0x600730F RVA=0x21F5220");
    }

    [Token(Token = "0x6007310")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    private void OnPortalStatusChanged(PortalDataUpdateEvent stateChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007310 token=0x6007310 RVA=0x117FE70");
    }

    [Token(Token = "0x6007311")]
    [Address(RVA = "0xF68FD0", Offset = "0xF679D0", VA = "0x180F68FD0", Slot = "10")]
    protected override void OnForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007311 token=0x6007311 RVA=0xF68FD0");
    }

    [Token(Token = "0x6007312")]
    [Address(RVA = "0x21F53A0", Offset = "0x21F3DA0", VA = "0x1821F53A0", Slot = "14")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007312 token=0x6007312 RVA=0x21F53A0");
    }

    [Token(Token = "0x6007313")]
    [Address(RVA = "0x21F55A0", Offset = "0x21F3FA0", VA = "0x1821F55A0", Slot = "15")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007313 token=0x6007313 RVA=0x21F55A0");
    }

    [Token(Token = "0x6007314")]
    [Address(RVA = "0x21F56C0", Offset = "0x21F40C0", VA = "0x1821F56C0", Slot = "13")]
    protected override void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007314 token=0x6007314 RVA=0x21F56C0");
    }

    [Token(Token = "0x6007315")]
    [Address(RVA = "0x21F5C30", Offset = "0x21F4630", VA = "0x1821F5C30")]
    private bool ComparePositions(Vector3 soundPos, Vector3 listenerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007315 token=0x6007315 RVA=0x21F5C30");
    }

    [Token(Token = "0x6007316")]
    [Address(RVA = "0x21F5D10", Offset = "0x21F4710", VA = "0x1821F5D10", Slot = "19")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007316 token=0x6007316 RVA=0x21F5D10");
    }
}
