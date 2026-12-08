// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200127D")]
public class EventGameObjectChanger : MonoBehaviour, IEventSoundContentChanger
{
    [Serializable]
    [Token(Token = "0x200127E")]
    public class EventGameObjects : SerializableEnumDictionary<EEventType, GameObject>
    {
        [Token(Token = "0x6007918")]
        [Address(RVA = "0x2253270", Offset = "0x2251C70", VA = "0x182253270")]
        public EventGameObjects()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007918 token=0x6007918 RVA=0x2253270");
        }
    }

    [Token(Token = "0x40070AF")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _originalContent;

    [Token(Token = "0x40070B0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _isOriginalGoEnabledByDefault;

    [Token(Token = "0x40070B1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private EventGameObjects _eventGameObjects;

    [Token(Token = "0x17001253")]
    private EventGameObjects EventObjects
    {
        [Token(Token = "0x6007913")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06007913 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._eventGameObjects;
        }
        [Token(Token = "0x6007914")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007914 token=0x6007914 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6007915")]
    [Address(RVA = "0x2252E60", Offset = "0x2251860", VA = "0x182252E60")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007915 token=0x6007915 RVA=0x2252E60");
    }

    [Token(Token = "0x6007916")]
    [Address(RVA = "0x2253140", Offset = "0x2251B40", VA = "0x182253140", Slot = "4")]
    public void ChangeSoundContent(EEventType eventType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007916 token=0x6007916 RVA=0x2253140");
    }

    [Token(Token = "0x6007917")]
    [Address(RVA = "0x122C830", Offset = "0x122B230", VA = "0x18122C830")]
    public EventGameObjectChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007917 token=0x6007917 RVA=0x122C830");
    }
}
