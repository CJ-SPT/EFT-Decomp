// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003891")]
public class CharacteristicPanel : CompactCharacteristicPanel
{
    [Token(Token = "0x401236C")]
    private const float COMPARE_BLINK_PERIOD = 0.5f;

    [Token(Token = "0x401236D")]
    private const float COMPARE_BLINK_MIN_ALPHA = 0.2f;

    [Token(Token = "0x401236E")]
    private const float COMPARE_BLINK_MAX_ALPHA = 0.6f;

    [Token(Token = "0x401236F")]
    private const float COMPARE_BLINK_DELTA_ALPHA = 0.40000004f;

    [Token(Token = "0x4012370")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    protected Image Border;

    [Token(Token = "0x4012371")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    protected Image Current;

    [Token(Token = "0x4012372")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    protected Image Delta;

    [Token(Token = "0x4012373")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    protected Image CompareDelta;

    [Token(Token = "0x4012374")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    protected Color CurrentColor;

    [Token(Token = "0x4012375")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    protected Color LowColor;

    [Token(Token = "0x4012376")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    protected Color SubColor;

    [Token(Token = "0x4012377")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    protected Color AddColor;

    [Token(Token = "0x4012378")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    protected Sprite AddSprite;

    [Token(Token = "0x4012379")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    protected Sprite SubSprite;

    [Token(Token = "0x401237A")]
    [FieldOffset(Offset = "0x160")]
    private Color _actualCompareColor;

    [Token(Token = "0x401237B")]
    [FieldOffset(Offset = "0x170")]
    private float _compareAlpha;

    [Token(Token = "0x401237C")]
    [FieldOffset(Offset = "0x174")]
    private float _compareAlphaBackup;

    [Token(Token = "0x6015A7C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Show(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7C token=0x6015A7C RVA=0x6C2000");
    }

    [Token(Token = "0x6015A7D")]
    [Address(RVA = "0x1525240", Offset = "0x1523C40", VA = "0x181525240", Slot = "22")]
    public override void SetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7D token=0x6015A7D RVA=0x1525240");
    }

    [Token(Token = "0x6015A7E")]
    [Address(RVA = "0x1526020", Offset = "0x1524A20", VA = "0x181526020")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7E token=0x6015A7E RVA=0x1526020");
    }

    [Token(Token = "0x6015A7F")]
    [Address(RVA = "0x1526210", Offset = "0x1524C10", VA = "0x181526210")]
    public CharacteristicPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A7F token=0x6015A7F RVA=0x1526210");
    }
}
