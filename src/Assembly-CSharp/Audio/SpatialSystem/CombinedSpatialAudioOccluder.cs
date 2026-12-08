// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.SpatialSystem.Data;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200116F")]
public sealed class CombinedSpatialAudioOccluder : SpatialAudioOccluder
{
    [Token(Token = "0x4006AFE")]
    [FieldOffset(Offset = "0x70")]
    private readonly AudioOcclusionSettings _settings;

    [Token(Token = "0x4006AFF")]
    [FieldOffset(Offset = "0x78")]
    private float _smoothedPropagationEffect;

    [Token(Token = "0x4006B00")]
    [FieldOffset(Offset = "0x7C")]
    private float _smoothedObstructionEffect;

    [Token(Token = "0x4006B01")]
    [FieldOffset(Offset = "0x80")]
    private bool _lastPropagationActive;

    [Token(Token = "0x4006B02")]
    [FieldOffset(Offset = "0x81")]
    private bool _lastIsPropagationActive;

    [Token(Token = "0x4006B03")]
    [FieldOffset(Offset = "0x84")]
    private float _lastPropagationEffect;

    [Token(Token = "0x4006B04")]
    [FieldOffset(Offset = "0x88")]
    private float _lastObstructionEffect;

    [Token(Token = "0x4006B05")]
    [FieldOffset(Offset = "0x90")]
    private readonly HashSet<EntityId> _processedSources;

    [Token(Token = "0x4006B06")]
    [FieldOffset(Offset = "0x98")]
    private AbstractSpatialAudioCalculator _obstructionCalculator;

    [Token(Token = "0x4006B07")]
    [FieldOffset(Offset = "0xA0")]
    private AbstractSpatialAudioCalculator _propagationCalculator;

    [Token(Token = "0x4006B08")]
    [FieldOffset(Offset = "0xA8")]
    private readonly SpatialAudioSystem _audioSystem;

    [Token(Token = "0x4006B09")]
    [FieldOffset(Offset = "0xB0")]
    private bool _forceUpdate;

    [Token(Token = "0x4006B0A")]
    [FieldOffset(Offset = "0xB1")]
    private bool _scoreReady;

    [Token(Token = "0x4006B0B")]
    [FieldOffset(Offset = "0xB8")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x6007302")]
    [Address(RVA = "0x21F3740", Offset = "0x21F2140", VA = "0x1821F3740")]
    public CombinedSpatialAudioOccluder(
        SpatialAudioSystem spatialSystem,
        Transform listenerTransform,
        AudioOcclusionSettings occlusionSettings,
        AbstractSpatialAudioCalculator obstructionCalculator,
        AbstractSpatialAudioCalculator propagationCalculator,
        AbstractLogger logger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007302 token=0x6007302 RVA=0x21F3740");
    }

    [Token(Token = "0x6007303")]
    [Address(RVA = "0x21F3AC0", Offset = "0x21F24C0", VA = "0x1821F3AC0", Slot = "11")]
    public override void SetAudioSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007303 token=0x6007303 RVA=0x21F3AC0");
    }

    [Token(Token = "0x6007304")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    private void OnPortalStatusChanged(PortalDataUpdateEvent stateChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007304 token=0x6007304 RVA=0x117FE70");
    }

    [Token(Token = "0x6007305")]
    [Address(RVA = "0x164EA70", Offset = "0x164D470", VA = "0x18164EA70", Slot = "10")]
    protected override void OnForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007305 token=0x6007305 RVA=0x164EA70");
    }

    [Token(Token = "0x6007306")]
    [Address(RVA = "0x21F3BD0", Offset = "0x21F25D0", VA = "0x1821F3BD0", Slot = "14")]
    protected override void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007306 token=0x6007306 RVA=0x21F3BD0");
    }

    [Token(Token = "0x6007307")]
    [Address(RVA = "0x21F3D10", Offset = "0x21F2710", VA = "0x1821F3D10", Slot = "15")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007307 token=0x6007307 RVA=0x21F3D10");
    }

    [Token(Token = "0x6007308")]
    [Address(RVA = "0x21F3E10", Offset = "0x21F2810", VA = "0x1821F3E10", Slot = "12")]
    public override void ApplyCurrentOcclusionToSource(BetterSource source, bool snapFilters = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007308 token=0x6007308 RVA=0x21F3E10");
    }

    [Token(Token = "0x6007309")]
    [Address(RVA = "0x21F4020", Offset = "0x21F2A20", VA = "0x1821F4020", Slot = "13")]
    protected override void OnUpdateOcclusionEffects(AudioSourceContainer sourceContainer, EOcclusionApply apply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007309 token=0x6007309 RVA=0x21F4020");
    }

    [Token(Token = "0x600730A")]
    [Address(RVA = "0x21F4750", Offset = "0x21F3150", VA = "0x1821F4750")]
    private static void HoldOcclusionClosed(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730A token=0x600730A RVA=0x21F4750");
    }

    [Token(Token = "0x600730B")]
    [Address(RVA = "0x21F48C0", Offset = "0x21F32C0", VA = "0x1821F48C0")]
    private void SmoothEffects(bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730B token=0x600730B RVA=0x21F48C0");
    }

    [Token(Token = "0x600730C")]
    [Address(RVA = "0x21F4B80", Offset = "0x21F3580", VA = "0x1821F4B80")]
    private void GetRawScores(out float rawPropagation, out float rawObstruction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730C token=0x600730C RVA=0x21F4B80");
    }

    [Token(Token = "0x600730D")]
    [Address(RVA = "0x21F4C20", Offset = "0x21F3620", VA = "0x1821F4C20", Slot = "19")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600730D token=0x600730D RVA=0x21F4C20");
    }
}
