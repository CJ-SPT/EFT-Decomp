// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x2001196")]
[RequireComponent(typeof(BoxCollider))]
public class MultiWindowPortal : BaseSpatialAudioPortal, IIdentifiable
{
    [Serializable]
    [Token(Token = "0x2001197")]
    public class WindowData
    {
        [Token(Token = "0x4006C0C")]
        [FieldOffset(Offset = "0x10")]
        public string windowID;

        [Token(Token = "0x4006C0D")]
        [FieldOffset(Offset = "0x18")]
        public float occupiedRatio;

        [Token(Token = "0x4006C0E")]
        [FieldOffset(Offset = "0x1C")]
        public float traversalCost;

        [Token(Token = "0x4006C0F")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 size;

        [Token(Token = "0x4006C10")]
        [FieldOffset(Offset = "0x28")]
        public float area;

        [Token(Token = "0x4006C11")]
        [FieldOffset(Offset = "0x2C")]
        public float depth;

        [Token(Token = "0x4006C12")]
        [FieldOffset(Offset = "0x30")]
        [HideInInspector]
        public Vector3 colliderCenter;

        [Token(Token = "0x4006C13")]
        [FieldOffset(Offset = "0x3C")]
        [HideInInspector]
        public Quaternion colliderRotation;

        [Token(Token = "0x60074C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WindowData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C7 token=0x60074C7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4006C00")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private List<WindowData> _serializedWindowsData;

    [Token(Token = "0x4006C01")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private float _totalOccupiedArea;

    [Token(Token = "0x4006C02")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    private float _totalOccupiedRatio;

    [Token(Token = "0x4006C03")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _freeAreaTraversalCost;

    [Token(Token = "0x4006C04")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private float _totalTraversalMaxCost;

    [Token(Token = "0x4006C05")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private float _totalDepth;

    [Token(Token = "0x4006C06")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private float _freeAreaDepth;

    [Token(Token = "0x4006C07")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Vector2 _freeAreaSize;

    [Token(Token = "0x4006C08")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private float _freeArea;

    [Token(Token = "0x4006C09")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private float _totalArea;

    [Token(Token = "0x4006C0A")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Vector2 _totalAreaSize;

    [Token(Token = "0x4006C0B")]
    [FieldOffset(Offset = "0xC0")]
    private Dictionary<string, WindowData> _windowsMap;

    [Token(Token = "0x170011D2")]
    public IReadOnlyCollection<string> Ids
    {
        [Token(Token = "0x60074BC")]
        [Address(RVA = "0x220E010", Offset = "0x220CA10", VA = "0x18220E010", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074BC token=0x60074BC RVA=0x220E010"); }
    }

    [Token(Token = "0x60074BD")]
    [Address(RVA = "0x220E060", Offset = "0x220CA60", VA = "0x18220E060", Slot = "7")]
    protected override void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074BD token=0x60074BD RVA=0x220E060");
    }

    [Token(Token = "0x60074BE")]
    [Address(RVA = "0x220E100", Offset = "0x220CB00", VA = "0x18220E100", Slot = "9")]
    protected override void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074BE token=0x60074BE RVA=0x220E100");
    }

    [Token(Token = "0x60074BF")]
    [Address(RVA = "0x220E1A0", Offset = "0x220CBA0", VA = "0x18220E1A0", Slot = "8")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074BF token=0x60074BF RVA=0x220E1A0");
    }

    [Token(Token = "0x60074C0")]
    [Address(RVA = "0x220E350", Offset = "0x220CD50", VA = "0x18220E350", Slot = "6")]
    public override void Sync(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C0 token=0x60074C0 RVA=0x220E350");
    }

    [Token(Token = "0x60074C1")]
    [Address(RVA = "0x220E790", Offset = "0x220D190", VA = "0x18220E790")]
    private void RiseChangedEventOnHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C1 token=0x60074C1 RVA=0x220E790");
    }

    [Token(Token = "0x60074C2")]
    [Address(RVA = "0x220E810", Offset = "0x220D210", VA = "0x18220E810")]
    private void OnWindowHit(WindowBreaker breaker, DamageInfo info, WindowBreakingConfig.Crack crack, float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C2 token=0x60074C2 RVA=0x220E810");
    }

    [Token(Token = "0x60074C3")]
    [Address(RVA = "0x220EB80", Offset = "0x220D580", VA = "0x18220EB80")]
    private void UpdateTraversalCostOnWindowHit(WindowData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C3 token=0x60074C3 RVA=0x220EB80");
    }

    [Token(Token = "0x60074C4")]
    [Address(RVA = "0x220EC40", Offset = "0x220D640", VA = "0x18220EC40")]
    private void UpdateDepthOnWindowHit(WindowData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C4 token=0x60074C4 RVA=0x220EC40");
    }

    [Token(Token = "0x60074C5")]
    [Address(RVA = "0x220ED00", Offset = "0x220D700", VA = "0x18220ED00")]
    private void UpdateFreeAreaSizeOnHit(WindowData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C5 token=0x60074C5 RVA=0x220ED00");
    }

    [Token(Token = "0x60074C6")]
    [Address(RVA = "0x220ED90", Offset = "0x220D790", VA = "0x18220ED90")]
    public MultiWindowPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074C6 token=0x60074C6 RVA=0x220ED90");
    }
}
