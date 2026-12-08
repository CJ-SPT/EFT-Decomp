// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002624")]
public sealed class HideoutCustomizationIcons : ScriptableObject, ISerializationCallbackReceiver
{
    [Token(Token = "0x400D615")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<string> _areasKeys;

    [Token(Token = "0x400D616")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _areas;

    [Token(Token = "0x400D617")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private List<string> _floorsKeys;

    [Token(Token = "0x400D618")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _floors;

    [Token(Token = "0x400D619")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private List<string> _wallsKeys;

    [Token(Token = "0x400D61A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _walls;

    [Token(Token = "0x400D61B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    private List<string> _ceilingsKeys;

    [Token(Token = "0x400D61C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _ceilings;

    [Token(Token = "0x400D61D")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [HideInInspector]
    private List<string> _shootingRangeMarksKeys;

    [Token(Token = "0x400D61E")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _shootingRangeMarks;

    [Token(Token = "0x400D61F")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [HideInInspector]
    private List<string> _shootingRangeMarkTexturesKeys;

    [Token(Token = "0x400D620")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [HideInInspector]
    private List<Texture> _shootingRangeMarkTextures;

    [NonSerialized]
    [Token(Token = "0x400D621")]
    [FieldOffset(Offset = "0x78")]
    public Dictionary<string, Sprite> Areas;

    [NonSerialized]
    [Token(Token = "0x400D622")]
    [FieldOffset(Offset = "0x80")]
    public Dictionary<string, Sprite> Floors;

    [NonSerialized]
    [Token(Token = "0x400D623")]
    [FieldOffset(Offset = "0x88")]
    public Dictionary<string, Sprite> Walls;

    [NonSerialized]
    [Token(Token = "0x400D624")]
    [FieldOffset(Offset = "0x90")]
    public Dictionary<string, Sprite> Ceilings;

    [NonSerialized]
    [Token(Token = "0x400D625")]
    [FieldOffset(Offset = "0x98")]
    public Dictionary<string, Sprite> ShootingRangeMarks;

    [NonSerialized]
    [Token(Token = "0x400D626")]
    [FieldOffset(Offset = "0xA0")]
    public Dictionary<string, Texture> ShootingRangeMarkTextures;

    [Token(Token = "0x400D627")]
    [FieldOffset(Offset = "0xA8")]
    private Dictionary<string, Sprite> _allSprites;

    [Token(Token = "0x600EF60")]
    [Address(RVA = "0xD848A0", Offset = "0xD832A0", VA = "0x180D848A0")]
    public Sprite GetSprite(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF60 token=0x600EF60 RVA=0xD848A0");
    }

    [Token(Token = "0x600EF61")]
    [Address(RVA = "0xD84A20", Offset = "0xD83420", VA = "0x180D84A20", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF61 token=0x600EF61 RVA=0xD84A20");
    }

    [Token(Token = "0x600EF62")]
    [Address(RVA = "0xD85140", Offset = "0xD83B40", VA = "0x180D85140", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF62 token=0x600EF62 RVA=0xD85140");
    }

    [Token(Token = "0x600EF63")]
    [Address(RVA = "0xD85D40", Offset = "0xD84740", VA = "0x180D85D40")]
    public HideoutCustomizationIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF63 token=0x600EF63 RVA=0xD85D40");
    }
}
