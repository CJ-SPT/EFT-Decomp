// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003795")]
public class UsingPanel : UIElement
{
    [Token(Token = "0x2003796")]
    [CompilerGenerated]
    private sealed class _003CProgress_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DFE")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DFF")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011E00")]
        [FieldOffset(Offset = "0x20")]
        public UsingPanel _003C_003E4__this;

        [Token(Token = "0x4011E01")]
        [FieldOffset(Offset = "0x28")]
        public float duration;

        [Token(Token = "0x170037A3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015517")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015517 token=0x6015517 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170037A4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015519")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015519 token=0x6015519 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015514")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CProgress_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015514 token=0x6015514 RVA=0x6C2010");
        }

        [Token(Token = "0x6015515")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015515 token=0x6015515 RVA=0x6C2000");
        }

        [Token(Token = "0x6015516")]
        [Address(RVA = "0x14B6480", Offset = "0x14B4E80", VA = "0x1814B6480", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015516 token=0x6015516 RVA=0x14B6480");
        }

        [Token(Token = "0x6015518")]
        [Address(RVA = "0x14B6720", Offset = "0x14B5120", VA = "0x1814B6720", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015518 token=0x6015518 RVA=0x14B6720");
        }
    }

    [Token(Token = "0x4011DF5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _caption;

    [Token(Token = "0x4011DF6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _itemName;

    [Token(Token = "0x4011DF7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _progressBarImage;

    [Token(Token = "0x4011DF8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4011DF9")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _examineColor;

    [Token(Token = "0x4011DFA")]
    [FieldOffset(Offset = "0xA8")]
    private DateTime _startTime;

    [Token(Token = "0x4011DFB")]
    [FieldOffset(Offset = "0xB0")]
    private DateTime _endTime;

    [Token(Token = "0x4011DFC")]
    [FieldOffset(Offset = "0xB8")]
    private Coroutine _progressCoroutine;

    [Token(Token = "0x4011DFD")]
    [FieldOffset(Offset = "0xC0")]
    private IHealthEffect _effect;

    [Token(Token = "0x601550B")]
    [Address(RVA = "0x14B5950", Offset = "0x14B4350", VA = "0x1814B5950")]
    public void Init(IHealthController healthController, InventoryController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550B token=0x601550B RVA=0x14B5950");
    }

    [Token(Token = "0x601550C")]
    [Address(RVA = "0x14B5D00", Offset = "0x14B4700", VA = "0x1814B5D00")]
    private void ShowPanel(string itemName, float useTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550C token=0x601550C RVA=0x14B5D00");
    }

    [Token(Token = "0x601550D")]
    [Address(RVA = "0x14B5E90", Offset = "0x14B4890", VA = "0x1814B5E90")]
    private void OnEffectStarted(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550D token=0x601550D RVA=0x14B5E90");
    }

    [Token(Token = "0x601550E")]
    [Address(RVA = "0x14B60C0", Offset = "0x14B4AC0", VA = "0x1814B60C0")]
    private void OnEffectRemoved(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550E token=0x601550E RVA=0x14B60C0");
    }

    [Token(Token = "0x601550F")]
    [Address(RVA = "0x14B6140", Offset = "0x14B4B40", VA = "0x1814B6140")]
    private void OnPlayerExamining(ExamineItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601550F token=0x601550F RVA=0x14B6140");
    }

    [Token(Token = "0x6015510")]
    [Address(RVA = "0x14B62C0", Offset = "0x14B4CC0", VA = "0x1814B62C0")]
    [IteratorStateMachine(typeof(_003CProgress_003Ed__14))]
    private IEnumerator Progress(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015510 token=0x6015510 RVA=0x14B62C0");
    }

    [Token(Token = "0x6015511")]
    [Address(RVA = "0x14B6380", Offset = "0x14B4D80", VA = "0x1814B6380")]
    private void Cleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015511 token=0x6015511 RVA=0x14B6380");
    }

    [Token(Token = "0x6015512")]
    [Address(RVA = "0x14B63E0", Offset = "0x14B4DE0", VA = "0x1814B63E0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015512 token=0x6015512 RVA=0x14B63E0");
    }

    [Token(Token = "0x6015513")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public UsingPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015513 token=0x6015513 RVA=0xBD6320");
    }
}
