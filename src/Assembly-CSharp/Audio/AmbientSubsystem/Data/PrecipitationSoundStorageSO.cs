// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012AF")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/PrecipitationSoundStorageSO", fileName = "PrecipitationSoundStorageSO")]
public class PrecipitationSoundStorageSO : ScriptableObject, ISeasonSoundStorage<ERainIntensity>
{
    [Token(Token = "0x4007154")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private PrecipitationSoundStorage _storage;

    [Token(Token = "0x60079C6")]
    [Address(RVA = "0x225E530", Offset = "0x225CF30", VA = "0x18225E530", Slot = "4")]
    public bool TryGetClip(ESeasonStatus seasonStatus, ERainIntensity type, EnvironmentType environment, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C6 token=0x60079C6 RVA=0x225E530");
    }

    [Token(Token = "0x60079C7")]
    [Address(RVA = "0x225E560", Offset = "0x225CF60", VA = "0x18225E560")]
    public PrecipitationSoundStorageSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C7 token=0x60079C7 RVA=0x225E560");
    }
}
