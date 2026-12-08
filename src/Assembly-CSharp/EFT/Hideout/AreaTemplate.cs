// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025EC")]
public sealed class AreaTemplate : ScriptableObject, ISerializationCallbackReceiver
{
    [Token(Token = "0x400D4FB")]
    [FieldOffset(Offset = "0x18")]
    public string Id;

    [Token(Token = "0x400D4FC")]
    [FieldOffset(Offset = "0x20")]
    public bool Enabled;

    [Token(Token = "0x400D4FD")]
    [FieldOffset(Offset = "0x21")]
    public bool NeedsFuel;

    [Token(Token = "0x400D4FE")]
    [FieldOffset(Offset = "0x22")]
    public bool CraftGivesExp;

    [Token(Token = "0x400D4FF")]
    [FieldOffset(Offset = "0x23")]
    public bool TakeFromSlotLocked;

    [Token(Token = "0x400D500")]
    [FieldOffset(Offset = "0x24")]
    public EAreaType Type;

    [Token(Token = "0x400D501")]
    [FieldOffset(Offset = "0x28")]
    public bool DisplayLevel;

    [Token(Token = "0x400D502")]
    [FieldOffset(Offset = "0x30")]
    public string ParentAreaId;

    [Token(Token = "0x400D503")]
    [FieldOffset(Offset = "0x38")]
    public float stashGridStep;

    [Token(Token = "0x400D504")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [JsonIgnore]
    public AreaBehaviour AreaBehaviour;

    [Token(Token = "0x400D505")]
    [FieldOffset(Offset = "0x48")]
    [JsonIgnore]
    public Sprite AreaIcon;

    [Token(Token = "0x400D506")]
    [FieldOffset(Offset = "0x50")]
    [JsonIgnore]
    public int CameraTimePosition;

    [Token(Token = "0x400D507")]
    [FieldOffset(Offset = "0x54")]
    [JsonIgnore]
    public bool IsElite;

    [Token(Token = "0x400D508")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [HideInInspector]
    private List<ELightStatus> _powerDelaysKeys;

    [Token(Token = "0x400D509")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [HideInInspector]
    private List<float> _powerDelays;

    [Token(Token = "0x400D50A")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [HideInInspector]
    private List<EAreaActivityType> _defaultSoundsKeys;

    [Token(Token = "0x400D50B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [HideInInspector]
    private List<AudioClip> _defaultSounds;

    [Token(Token = "0x400D50C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [HideInInspector]
    private List<int> _stagesKeys;

    [Token(Token = "0x400D50D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [HideInInspector]
    private List<Stage> _stages;

    [NonSerialized]
    [Token(Token = "0x400D50E")]
    [FieldOffset(Offset = "0x88")]
    [JsonIgnore]
    public readonly Dictionary<ELightStatus, float> PowerDelays;

    [NonSerialized]
    [Token(Token = "0x400D50F")]
    [FieldOffset(Offset = "0x90")]
    [JsonIgnore]
    public Dictionary<EAreaActivityType, AudioClip> DefaultSounds;

    [Token(Token = "0x400D510")]
    [FieldOffset(Offset = "0x98")]
    [HideInInspector]
    public RelatedRequirements Requirements;

    [NonSerialized]
    [Token(Token = "0x400D511")]
    [FieldOffset(Offset = "0xA0")]
    public Dictionary<int, Stage> Stages;

    [Token(Token = "0x17002294")]
    public int MaxLevel
    {
        [Token(Token = "0x600EE6F")]
        [Address(RVA = "0xD68E20", Offset = "0xD67820", VA = "0x180D68E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE6F token=0x600EE6F RVA=0xD68E20"); }
    }

    [Token(Token = "0x17002295")]
    public string Name
    {
        [Token(Token = "0x600EE70")]
        [Address(RVA = "0xD68E80", Offset = "0xD67880", VA = "0x180D68E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE70 token=0x600EE70 RVA=0xD68E80"); }
    }

    [Token(Token = "0x600EE71")]
    [Address(RVA = "0xD68E90", Offset = "0xD67890", VA = "0x180D68E90")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE71 token=0x600EE71 RVA=0xD68E90");
    }

    [Token(Token = "0x600EE72")]
    [Address(RVA = "0xD69180", Offset = "0xD67B80", VA = "0x180D69180")]
    public void UpdateData(AreaTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE72 token=0x600EE72 RVA=0xD69180");
    }

    [Token(Token = "0x600EE73")]
    [Address(RVA = "0xD692E0", Offset = "0xD67CE0", VA = "0x180D692E0", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE73 token=0x600EE73 RVA=0xD692E0");
    }

    [Token(Token = "0x600EE74")]
    [Address(RVA = "0xD698F0", Offset = "0xD682F0", VA = "0x180D698F0", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE74 token=0x600EE74 RVA=0xD698F0");
    }

    [Token(Token = "0x600EE75")]
    [Address(RVA = "0xD6A090", Offset = "0xD68A90", VA = "0x180D6A090")]
    public AreaTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE75 token=0x600EE75 RVA=0xD6A090");
    }
}
