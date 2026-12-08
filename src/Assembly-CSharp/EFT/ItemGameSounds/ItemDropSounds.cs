// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ItemGameSounds;

[Token(Token = "0x200246F")]
[CreateAssetMenu(fileName = "ItemDropSounds", menuName = "Audio/Item Drop Sounds")]
public class ItemDropSounds : ScriptableObject
{
    [Token(Token = "0x400CE65")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private BaseBallistic.ESurfaceSound _fallbackSurface;

    [Token(Token = "0x400CE66")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public AnimationCurve ImpactToVolumeCurve;

    [Token(Token = "0x400CE67")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<ItemImpactSoundProfile> _profiles;

    [Token(Token = "0x400CE68")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<string, ItemImpactSoundProfile> _lookupMap;

    [Token(Token = "0x600E5FF")]
    [Address(RVA = "0xCCD580", Offset = "0xCCBF80", VA = "0x180CCD580")]
    private void ValidateAndClean(bool remove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E5FF token=0x600E5FF RVA=0xCCD580");
    }

    [Token(Token = "0x600E600")]
    [Address(RVA = "0xCCD770", Offset = "0xCCC170", VA = "0x180CCD770")]
    public void RebuildLookupMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E600 token=0x600E600 RVA=0xCCD770");
    }

    [Token(Token = "0x600E601")]
    [Address(RVA = "0xCCD960", Offset = "0xCCC360", VA = "0x180CCD960")]
    public bool TryGetImpactBank(BaseBallistic.ESurfaceSound surface, string soundId, out SoundBank soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E601 token=0x600E601 RVA=0xCCD960");
    }

    [Token(Token = "0x600E602")]
    [Address(RVA = "0xCCDC50", Offset = "0xCCC650", VA = "0x180CCDC50")]
    public ItemDropSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E602 token=0x600E602 RVA=0xCCDC50");
    }
}
