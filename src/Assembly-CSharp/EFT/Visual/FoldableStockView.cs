// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022D6")]
public class FoldableStockView : MonoBehaviour, IDress
{
    [Serializable]
    [Token(Token = "0x20022D7")]
    public class BonePosition
    {
        [Token(Token = "0x400C81C")]
        [FieldOffset(Offset = "0x10")]
        public string BoneName;

        [Token(Token = "0x400C81D")]
        [FieldOffset(Offset = "0x18")]
        public Transform Bone;

        [Token(Token = "0x400C81E")]
        [FieldOffset(Offset = "0x20")]
        public Quaternion FoldedRotation;

        [Token(Token = "0x400C81F")]
        [FieldOffset(Offset = "0x30")]
        public Quaternion UnfoldedRotation;

        [Token(Token = "0x600DF15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BonePosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF15 token=0x600DF15 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400C819")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BonePosition[] _bonePositions;

    [Token(Token = "0x400C81A")]
    [FieldOffset(Offset = "0x28")]
    private FoldableComponent _foldable;

    [Token(Token = "0x400C81B")]
    [FieldOffset(Offset = "0x30")]
    private Action _subscription;

    [Token(Token = "0x600DF11")]
    [Address(RVA = "0xC5B390", Offset = "0xC59D90", VA = "0x180C5B390", Slot = "4")]
    public void Init(Item item, bool isAnimated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF11 token=0x600DF11 RVA=0xC5B390");
    }

    [Token(Token = "0x600DF12")]
    [Address(RVA = "0xC5B5C0", Offset = "0xC59FC0", VA = "0x180C5B5C0", Slot = "5")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF12 token=0x600DF12 RVA=0xC5B5C0");
    }

    [Token(Token = "0x600DF13")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FoldableStockView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF13 token=0x600DF13 RVA=0x6C3700");
    }

    [Token(Token = "0x600DF14")]
    [Address(RVA = "0xC5B640", Offset = "0xC5A040", VA = "0x180C5B640")]
    [CompilerGenerated]
    private void _003CInit_003Eb__4_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF14 token=0x600DF14 RVA=0xC5B640");
    }
}
