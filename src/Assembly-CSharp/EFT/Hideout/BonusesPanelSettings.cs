// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20025FE")]
public sealed class BonusesPanelSettings : ScriptableObject, ISerializationCallbackReceiver
{
    [Token(Token = "0x400D582")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<EBonusType> _bonusTypeMapKeys;

    [Token(Token = "0x400D583")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _bonusTypeMap;

    [Token(Token = "0x400D584")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private List<ESkillClass> _skillTypeMapKeys;

    [Token(Token = "0x400D585")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _skillTypeMap;

    [Token(Token = "0x400D586")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private List<ESkillId> _skillIdMapKeys;

    [Token(Token = "0x400D587")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _skillIdMap;

    [NonSerialized]
    [Token(Token = "0x400D588")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<EBonusType, Sprite> BonusTypeMap;

    [NonSerialized]
    [Token(Token = "0x400D589")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<ESkillClass, Sprite> SkillTypeMap;

    [NonSerialized]
    [Token(Token = "0x400D58A")]
    [FieldOffset(Offset = "0x58")]
    public Dictionary<ESkillId, Sprite> SkillIdMap;

    [Token(Token = "0x17002296")]
    public Sprite this[Enum status]
    {
        [Token(Token = "0x600EED9")]
        [Address(RVA = "0xD740F0", Offset = "0xD72AF0", VA = "0x180D740F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EED9 token=0x600EED9 RVA=0xD740F0"); }
    }

    [Token(Token = "0x600EEDA")]
    [Address(RVA = "0xD74220", Offset = "0xD72C20", VA = "0x180D74220", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDA token=0x600EEDA RVA=0xD74220");
    }

    [Token(Token = "0x600EEDB")]
    [Address(RVA = "0xD74850", Offset = "0xD73250", VA = "0x180D74850", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDB token=0x600EEDB RVA=0xD74850");
    }

    [Token(Token = "0x600EEDC")]
    [Address(RVA = "0xD74F70", Offset = "0xD73970", VA = "0x180D74F70")]
    public BonusesPanelSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EEDC token=0x600EEDC RVA=0xD74F70");
    }
}
