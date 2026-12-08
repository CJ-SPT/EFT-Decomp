// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022E0")]
public class RetractableStockView : MonoBehaviour, IDress
{
    [Serializable]
    [Token(Token = "0x20022E1")]
    public struct BonePosition
    {
        [Token(Token = "0x400C840")]
        [FieldOffset(Offset = "0x0")]
        public string BoneName;

        [Token(Token = "0x400C841")]
        [FieldOffset(Offset = "0x8")]
        public Transform Bone;

        [Token(Token = "0x400C842")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 RetractedPosition;

        [Token(Token = "0x400C843")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 NormalPosition;
    }

    [Token(Token = "0x400C83D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BonePosition[] _bonePositions;

    [Token(Token = "0x400C83E")]
    [FieldOffset(Offset = "0x28")]
    private FoldableComponent _foldable;

    [Token(Token = "0x400C83F")]
    [FieldOffset(Offset = "0x30")]
    private Action _subscription;

    [Token(Token = "0x600DF4B")]
    [Address(RVA = "0xC5EA90", Offset = "0xC5D490", VA = "0x180C5EA90", Slot = "4")]
    public void Init(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF4B token=0x600DF4B RVA=0xC5EA90");
    }

    [Token(Token = "0x600DF4C")]
    [Address(RVA = "0xC5B5C0", Offset = "0xC59FC0", VA = "0x180C5B5C0", Slot = "5")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF4C token=0x600DF4C RVA=0xC5B5C0");
    }

    [Token(Token = "0x600DF4D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public RetractableStockView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF4D token=0x600DF4D RVA=0x6C3700");
    }

    [Token(Token = "0x600DF4E")]
    [Address(RVA = "0xC5ECC0", Offset = "0xC5D6C0", VA = "0x180C5ECC0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__4_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF4E token=0x600DF4E RVA=0xC5ECC0");
    }
}
