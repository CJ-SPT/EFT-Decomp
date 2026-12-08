// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x2002771")]
public interface IVolumePropagationSystem : IDisposable
{
    [Token(Token = "0x170023D5")]
    int ActiveSourceCount
    {
        [Token(Token = "0x600F6A3")]
        get;
    }

    [Token(Token = "0x170023D6")]
    IEnumerable<IVolumePropagationSourceReadOnly> ActiveSources
    {
        [Token(Token = "0x600F6A4")]
        get;
    }

    [Token(Token = "0x140002E2")]
    event Action<int, IReadOnlyList<IPlayer>> OnCollisionTick;

    [Token(Token = "0x140002E3")]
    event Action<int> OnSourceExpired;

    [Token(Token = "0x600F6A5")]
    void Tick(float dt);

    [Token(Token = "0x600F6A6")]
    int RegisterSource(IVolumeSourceSettings sourceSettings, Vector3 position);

    [Token(Token = "0x600F6A7")]
    void RemoveSource(int sourceId);

    [Token(Token = "0x600F6A8")]
    void FreezeSource(int sourceId);

    [Token(Token = "0x600F6A9")]
    bool TryGetSource(int sourceId, out IVolumePropagationSourceReadOnly source);

    [Token(Token = "0x600F6AA")]
    bool Contains(int sourceId);

    [Token(Token = "0x600F6AB")]
    void EnumerateSnapshot(List<VolumeInitialSourceState> destination);

    [Token(Token = "0x600F6AC")]
    void ApplyInitialState(VolumeInitialStateMessage message);

    [Token(Token = "0x600F6AD")]
    void ApplySpawn(VolumetricSystemSourceSpawnPacket packet);

    [Token(Token = "0x600F6AE")]
    void ApplyDelta(VolumetricSystemSourceDeltaPacket packet);

    [Token(Token = "0x600F6AF")]
    void ApplyRemove(VolumetricSystemSourceRemovePacket packet);
}
