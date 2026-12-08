// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Hideout;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Hideout;

[Serializable]
[Token(Token = "0x2000FEF")]
public class QteHandleData : QteData, ISerializationCallbackReceiver
{
    [Token(Token = "0x2000FF0")]
    public enum EPropsTarget
    {
        [Token(Token = "0x400634C")]
        LeftPalm,

        [Token(Token = "0x400634D")]
        RightPalm,
    }

    [Serializable]
    [Token(Token = "0x2000FF1")]
    public class PropsVariantData : PropsData
    {
        [Token(Token = "0x400634E")]
        [FieldOffset(Offset = "0x38")]
        public int Trigger;

        [Token(Token = "0x6006B37")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PropsVariantData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B37 token=0x6006B37 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000FF2")]
    public class PropsData
    {
        [Token(Token = "0x400634F")]
        [FieldOffset(Offset = "0x10")]
        public EPropsTarget Target;

        [Token(Token = "0x4006350")]
        [FieldOffset(Offset = "0x18")]
        public GameObject Prefab;

        [Token(Token = "0x4006351")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 Position;

        [Token(Token = "0x4006352")]
        [FieldOffset(Offset = "0x2C")]
        public Vector3 Rotation;

        [Token(Token = "0x6006B38")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PropsData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B38 token=0x6006B38 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4006344")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    public Vector3 PlayerPosition;

    [Token(Token = "0x4006345")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    public Vector3 PlayerRotation;

    [Token(Token = "0x4006346")]
    [FieldOffset(Offset = "0x58")]
    [Space(10f)]
    [SerializeField]
    public List<PropsVariantData> Props;

    [Token(Token = "0x4006347")]
    [FieldOffset(Offset = "0x60")]
    [Space(10f)]
    [SerializeField]
    public RuntimeAnimatorController HideoutAnimatorController;

    [Token(Token = "0x4006348")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [HideInInspector]
    private List<string> _soundsKeys;

    [Token(Token = "0x4006349")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [HideInInspector]
    private List<SoundBank> _sounds;

    [NonSerialized]
    [Token(Token = "0x400634A")]
    [FieldOffset(Offset = "0x78")]
    [Space(10f)]
    public Dictionary<string, SoundBank> Sounds;

    [Token(Token = "0x6006B34")]
    [Address(RVA = "0x2145E00", Offset = "0x2144800", VA = "0x182145E00")]
    public QteHandleData(QteData backendData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B34 token=0x6006B34 RVA=0x2145E00");
    }

    [Token(Token = "0x6006B35")]
    [Address(RVA = "0x21460B0", Offset = "0x2144AB0", VA = "0x1821460B0", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B35 token=0x6006B35 RVA=0x21460B0");
    }

    [Token(Token = "0x6006B36")]
    [Address(RVA = "0x21462F0", Offset = "0x2144CF0", VA = "0x1821462F0", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B36 token=0x6006B36 RVA=0x21462F0");
    }
}
