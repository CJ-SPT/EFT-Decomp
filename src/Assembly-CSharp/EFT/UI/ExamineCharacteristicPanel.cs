// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20038DE")]
public sealed class ExamineCharacteristicPanel : UIElement
{
    [Token(Token = "0x20038DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4012465")]
        [FieldOffset(Offset = "0x10")]
        public ItemController itemController;

        [Token(Token = "0x4012466")]
        [FieldOffset(Offset = "0x18")]
        public ExamineCharacteristicPanel _003C_003E4__this;

        [Token(Token = "0x6015C09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C09 token=0x6015C09 RVA=0x6C2000");
        }

        [Token(Token = "0x6015C0A")]
        [Address(RVA = "0x1546010", Offset = "0x1544A10", VA = "0x181546010")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C0A token=0x6015C0A RVA=0x1546010");
        }
    }

    [Token(Token = "0x401245D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Slider _examineProgressSlider;

    [Token(Token = "0x401245E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _examineLabel;

    [Token(Token = "0x401245F")]
    [FieldOffset(Offset = "0x80")]
    private readonly Color32 _defaultColor;

    [Token(Token = "0x4012460")]
    [FieldOffset(Offset = "0x84")]
    private readonly Color32 _progressColor;

    [Token(Token = "0x4012461")]
    [FieldOffset(Offset = "0x88")]
    private Item _item;

    [Token(Token = "0x4012462")]
    [FieldOffset(Offset = "0x90")]
    private bool _isBeingExamined;

    [Token(Token = "0x4012463")]
    [FieldOffset(Offset = "0x98")]
    private DateTime _examinationStartTime;

    [Token(Token = "0x4012464")]
    [FieldOffset(Offset = "0xA0")]
    private float _examinationTime;

    [Token(Token = "0x6015C05")]
    [Address(RVA = "0x15457D0", Offset = "0x15441D0", VA = "0x1815457D0")]
    public void Show(Item item, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C05 token=0x6015C05 RVA=0x15457D0");
    }

    [Token(Token = "0x6015C06")]
    [Address(RVA = "0x1545B80", Offset = "0x1544580", VA = "0x181545B80")]
    private void OnExaminationHandler(ExamineItemEventArgs examineArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C06 token=0x6015C06 RVA=0x1545B80");
    }

    [Token(Token = "0x6015C07")]
    [Address(RVA = "0x1545C20", Offset = "0x1544620", VA = "0x181545C20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C07 token=0x6015C07 RVA=0x1545C20");
    }

    [Token(Token = "0x6015C08")]
    [Address(RVA = "0x1545FC0", Offset = "0x15449C0", VA = "0x181545FC0")]
    public ExamineCharacteristicPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C08 token=0x6015C08 RVA=0x1545FC0");
    }
}
