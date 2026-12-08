// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Data;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012B2")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/SeasonSurfaceSetContainer", fileName = "SeasonSurfaceSetContainer")]
public class SeasonSurfaceSetContainer : SoundContainerBase<ESeasonStatus, SurfaceSet>
{
    [Serializable]
    [Token(Token = "0x20012B3")]
    public class SeasonMovementSounds : SerializableEnumDictionary<ESeasonStatus, SurfaceSet>
    {
        [Token(Token = "0x60079D4")]
        [Address(RVA = "0x225F650", Offset = "0x225E050", VA = "0x18225F650")]
        public SeasonMovementSounds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D4 token=0x60079D4 RVA=0x225F650");
        }
    }

    [Token(Token = "0x4007166")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private SeasonMovementSounds SeasonPlayerMovementSounds;

    [Token(Token = "0x60079D2")]
    [Address(RVA = "0x225F5A0", Offset = "0x225DFA0", VA = "0x18225F5A0", Slot = "4")]
    public override bool TryGetContent(ESeasonStatus soundType, out SurfaceSet set)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D2 token=0x60079D2 RVA=0x225F5A0");
    }

    [Token(Token = "0x60079D3")]
    [Address(RVA = "0x225F610", Offset = "0x225E010", VA = "0x18225F610")]
    public SeasonSurfaceSetContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079D3 token=0x60079D3 RVA=0x225F610");
    }
}
