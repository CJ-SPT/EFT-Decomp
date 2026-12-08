// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Serializable]
[Token(Token = "0x20011F2")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/BtrDriverSoundBankContainer", fileName = "BtrDriverSoundBankContainer")]
public class BtrDriverSoundBankContainer : SoundBankContainerBase<EBtrDriverPhraseTrigger>
{
    [Serializable]
    [Token(Token = "0x20011F3")]
    public class BtrDriverPhrasesByTrigger : SerializableEnumDictionary<EBtrDriverPhraseTrigger, SoundBankWithSettings>
    {
        [Token(Token = "0x60075F9")]
        [Address(RVA = "0x2227090", Offset = "0x2225A90", VA = "0x182227090")]
        public BtrDriverPhrasesByTrigger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075F9 token=0x60075F9 RVA=0x2227090");
        }
    }

    [Token(Token = "0x4006E58")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private BtrDriverPhrasesByTrigger _phraseData;

    [Token(Token = "0x60075F7")]
    [Address(RVA = "0x2226FE0", Offset = "0x22259E0", VA = "0x182226FE0", Slot = "4")]
    public override bool TryGetBank(EBtrDriverPhraseTrigger soundType, out SoundBankWithSettings bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075F7 token=0x60075F7 RVA=0x2226FE0");
    }

    [Token(Token = "0x60075F8")]
    [Address(RVA = "0x2227050", Offset = "0x2225A50", VA = "0x182227050")]
    public BtrDriverSoundBankContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075F8 token=0x60075F8 RVA=0x2227050");
    }
}
