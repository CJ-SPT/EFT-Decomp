// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200123F")]
[RequireComponent(typeof(BaseAmbientSoundPlayer))]
public class SoundPlayerRandomPointComponent : MonoBehaviour
{
    [Token(Token = "0x4006F81")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<SoundPoint> _worldSoundPoints;

    [Token(Token = "0x4006F82")]
    [FieldOffset(Offset = "0x28")]
    private BaseRandomAmbientSoundPlayer _randomPlayer;

    [Token(Token = "0x4006F83")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EntityId, SoundPoint> _pointsByID;

    [Token(Token = "0x4006F84")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<EntityId> _freePoints;

    [Token(Token = "0x4006F85")]
    [FieldOffset(Offset = "0x40")]
    private SoundPoint _currentPoint;

    [Token(Token = "0x60077AF")]
    [Address(RVA = "0x223D720", Offset = "0x223C120", VA = "0x18223D720")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AF token=0x60077AF RVA=0x223D720");
    }

    [Token(Token = "0x60077B0")]
    [Address(RVA = "0x223E290", Offset = "0x223CC90", VA = "0x18223E290")]
    private void ValidatePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B0 token=0x60077B0 RVA=0x223E290");
    }

    [Token(Token = "0x60077B1")]
    [Address(RVA = "0x223E430", Offset = "0x223CE30", VA = "0x18223E430")]
    private void MoveToRandomPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B1 token=0x60077B1 RVA=0x223E430");
    }

    [Token(Token = "0x60077B2")]
    [Address(RVA = "0x223E7F0", Offset = "0x223D1F0", VA = "0x18223E7F0")]
    private bool TryGetRandomPoint(out SoundPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B2 token=0x60077B2 RVA=0x223E7F0");
    }

    [Token(Token = "0x60077B3")]
    [Address(RVA = "0x223E9A0", Offset = "0x223D3A0", VA = "0x18223E9A0")]
    private void OnPointOccupied(EntityId pointEntityId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B3 token=0x60077B3 RVA=0x223E9A0");
    }

    [Token(Token = "0x60077B4")]
    [Address(RVA = "0x223EA00", Offset = "0x223D400", VA = "0x18223EA00")]
    private void OnPointReleased(EntityId pointEntityId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B4 token=0x60077B4 RVA=0x223EA00");
    }

    [Token(Token = "0x60077B5")]
    [Address(RVA = "0x223EAA0", Offset = "0x223D4A0", VA = "0x18223EAA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B5 token=0x60077B5 RVA=0x223EAA0");
    }

    [Token(Token = "0x60077B6")]
    [Address(RVA = "0x223F070", Offset = "0x223DA70", VA = "0x18223F070")]
    public SoundPlayerRandomPointComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077B6 token=0x60077B6 RVA=0x223F070");
    }
}
