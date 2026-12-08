// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20017EC")]
internal abstract class World : MonoBehaviour
{
    [Token(Token = "0x4008FDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected readonly int[] COUNT_BIT_RANGES;

    [Token(Token = "0x4008FDD")]
    protected const int ID_MAX_VALUE = 2700;

    [Token(Token = "0x4008FDE")]
    public const int SERIALIZATION_BUFFER_SIZE = 59392;

    [Token(Token = "0x4008FDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Dictionary<string, int> _interactables;

    [Token(Token = "0x4008FE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected WorldInteractiveObject[] _interactableObjectsForNetSync;

    [Token(Token = "0x4008FE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Dictionary<string, WorldInteractiveObject> _interactiveObjectsDictionary;

    [Token(Token = "0x4008FE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected GameWorldPacket _packet;

    [Token(Token = "0x1700176B")]
    public IReadOnlyDictionary<string, int> Interactables
    {
        [Token(Token = "0x600999C")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600999C token=0x600999C RVA=0x7246A0"); }
    }

    [Token(Token = "0x600999D")]
    protected static T Create<T>(GameWorld gameWorld, IDictionary<string, int> interactables)
        where T : World
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600999D token=0x600999D RVA=unavailable");
    }

    [Token(Token = "0x600999E")]
    [Address(RVA = "0x25340B0", Offset = "0x2532AB0", VA = "0x1825340B0")]
    public IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600999E token=0x600999E RVA=0x25340B0");
    }

    [Token(Token = "0x600999F")]
    [Address(RVA = "0x2534100", Offset = "0x2532B00", VA = "0x182534100")]
    private void RegisterNetworkInteractionObjects([Optional] IDictionary<string, int> interactables)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600999F token=0x600999F RVA=0x2534100");
    }

    [Token(Token = "0x60099A0")]
    [Address(RVA = "0x2534810", Offset = "0x2533210", VA = "0x182534810")]
    public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A0 token=0x60099A0 RVA=0x2534810");
    }

    [Token(Token = "0x60099A1")]
    [Address(RVA = "0x2534A30", Offset = "0x2533430", VA = "0x182534A30")]
    public WorldInteractiveObject FindDoor(string doorId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A1 token=0x60099A1 RVA=0x2534A30");
    }

    [Token(Token = "0x60099A2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void AddLampChangeStatePacket(int netId, Turnable.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A2 token=0x60099A2 RVA=0x6C2000");
    }

    [Token(Token = "0x60099A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void OnExfiltrationPointUpdate(ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A3 token=0x60099A3 RVA=0x6C2000");
    }

    [Token(Token = "0x60099A4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void SubscribeToBorderZones(BorderZone[] zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A4 token=0x60099A4 RVA=0x6C2000");
    }

    [Token(Token = "0x60099A5")]
    [Address(RVA = "0x2534AC0", Offset = "0x25334C0", VA = "0x182534AC0", Slot = "7")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A5 token=0x60099A5 RVA=0x2534AC0");
    }

    [Token(Token = "0x60099A6")]
    [Address(RVA = "0x2534BD0", Offset = "0x25335D0", VA = "0x182534BD0")]
    protected World()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099A6 token=0x60099A6 RVA=0x2534BD0");
    }
}
