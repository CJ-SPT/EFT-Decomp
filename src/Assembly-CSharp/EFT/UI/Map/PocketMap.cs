// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Map;

[Token(Token = "0x20040E4")]
[Obfuscation(Exclude = true)]
public sealed class PocketMap : SimplePocketMap
{
    [Token(Token = "0x20040E5")]
    [CompilerGenerated]
    private sealed class _003CAnimateScale_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40151EE")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40151EF")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40151F0")]
        [FieldOffset(Offset = "0x20")]
        public float time;

        [Token(Token = "0x40151F1")]
        [FieldOffset(Offset = "0x28")]
        public PocketMap _003C_003E4__this;

        [Token(Token = "0x40151F2")]
        [FieldOffset(Offset = "0x30")]
        public float from;

        [Token(Token = "0x40151F3")]
        [FieldOffset(Offset = "0x34")]
        public float to;

        [Token(Token = "0x40151F4")]
        [FieldOffset(Offset = "0x38")]
        private float _003CtimePass_003E5__2;

        [Token(Token = "0x40151F5")]
        [FieldOffset(Offset = "0x3C")]
        private float _003Cprogress_003E5__3;

        [Token(Token = "0x17003DB6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6018C1E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1E token=0x6018C1E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003DB7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6018C20")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C20 token=0x6018C20 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6018C1B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAnimateScale_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1B token=0x6018C1B RVA=0x6C2010");
        }

        [Token(Token = "0x6018C1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1C token=0x6018C1C RVA=0x6C2000");
        }

        [Token(Token = "0x6018C1D")]
        [Address(RVA = "0x19A0890", Offset = "0x199F290", VA = "0x1819A0890", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1D token=0x6018C1D RVA=0x19A0890");
        }

        [Token(Token = "0x6018C1F")]
        [Address(RVA = "0x19A0A70", Offset = "0x199F470", VA = "0x1819A0A70", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1F token=0x6018C1F RVA=0x19A0A70");
        }
    }

    [Token(Token = "0x40151E7")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Scrollbar _scrollbar;

    [Token(Token = "0x40151E8")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Button _increaseScaleButton;

    [Token(Token = "0x40151E9")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Button _decreaseScaleButton;

    [Token(Token = "0x40151EA")]
    [FieldOffset(Offset = "0xF0")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _scaleStep;

    [Token(Token = "0x40151EB")]
    [FieldOffset(Offset = "0xF4")]
    [SerializeField]
    private float _inputScaleSensitivity;

    [Token(Token = "0x40151EC")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private float _animationSpeed;

    [Token(Token = "0x40151ED")]
    [FieldOffset(Offset = "0x100")]
    private IEnumerator _scaleAnimation;

    [Token(Token = "0x17003DB4")]
    private float MinScale
    {
        [Token(Token = "0x6018C0B")]
        [Address(RVA = "0x199F5F0", Offset = "0x199DFF0", VA = "0x18199F5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0B token=0x6018C0B RVA=0x199F5F0"); }
    }

    [Token(Token = "0x17003DB5")]
    private float MaxScale
    {
        [Token(Token = "0x6018C0C")]
        [Address(RVA = "0x199F660", Offset = "0x199E060", VA = "0x18199F660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0C token=0x6018C0C RVA=0x199F660"); }
    }

    [Token(Token = "0x6018C0D")]
    [Address(RVA = "0x199F6D0", Offset = "0x199E0D0", VA = "0x18199F6D0", Slot = "19")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0D token=0x6018C0D RVA=0x199F6D0");
    }

    [Token(Token = "0x6018C0E")]
    [Address(RVA = "0x199F8F0", Offset = "0x199E2F0", VA = "0x18199F8F0", Slot = "20")]
    public override void Show(MapComponent map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0E token=0x6018C0E RVA=0x199F8F0");
    }

    [Token(Token = "0x6018C0F")]
    [Address(RVA = "0x199F920", Offset = "0x199E320", VA = "0x18199F920")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C0F token=0x6018C0F RVA=0x199F920");
    }

    [Token(Token = "0x6018C10")]
    [Address(RVA = "0x199FB20", Offset = "0x199E520", VA = "0x18199FB20")]
    private void SetScale(float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C10 token=0x6018C10 RVA=0x199FB20");
    }

    [Token(Token = "0x6018C11")]
    [Address(RVA = "0x199FEF0", Offset = "0x199E8F0", VA = "0x18199FEF0")]
    [IteratorStateMachine(typeof(_003CAnimateScale_003Ed__15))]
    private IEnumerator AnimateScale(float from, float to, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C11 token=0x6018C11 RVA=0x199FEF0");
    }

    [Token(Token = "0x6018C12")]
    [Address(RVA = "0x199FFC0", Offset = "0x199E9C0", VA = "0x18199FFC0")]
    private void AnimateScaleStart(float from, float to, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C12 token=0x6018C12 RVA=0x199FFC0");
    }

    [Token(Token = "0x6018C13")]
    [Address(RVA = "0x19A0120", Offset = "0x199EB20", VA = "0x1819A0120")]
    private void AnimateScaleStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C13 token=0x6018C13 RVA=0x19A0120");
    }

    [Token(Token = "0x6018C14")]
    [Address(RVA = "0x19A01A0", Offset = "0x199EBA0", VA = "0x1819A01A0")]
    private void UpdateScrollbar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C14 token=0x6018C14 RVA=0x19A01A0");
    }

    [Token(Token = "0x6018C15")]
    [Address(RVA = "0x19A02F0", Offset = "0x199ECF0", VA = "0x1819A02F0")]
    private void SetScaleFromBar(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C15 token=0x6018C15 RVA=0x19A02F0");
    }

    [Token(Token = "0x6018C16")]
    [Address(RVA = "0x19A0380", Offset = "0x199ED80", VA = "0x1819A0380")]
    private void IncreaseScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C16 token=0x6018C16 RVA=0x19A0380");
    }

    [Token(Token = "0x6018C17")]
    [Address(RVA = "0x19A0530", Offset = "0x199EF30", VA = "0x1819A0530")]
    private void DecreaseScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C17 token=0x6018C17 RVA=0x19A0530");
    }

    [Token(Token = "0x6018C18")]
    [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
    public List<PocketMapTile> GetTiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C18 token=0x6018C18 RVA=0x722CA0");
    }

    [Token(Token = "0x6018C19")]
    [Address(RVA = "0x19A06E0", Offset = "0x199F0E0", VA = "0x1819A06E0")]
    public Vector2 GetSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C19 token=0x6018C19 RVA=0x19A06E0");
    }

    [Token(Token = "0x6018C1A")]
    [Address(RVA = "0x19A0700", Offset = "0x199F100", VA = "0x1819A0700")]
    public PocketMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C1A token=0x6018C1A RVA=0x19A0700");
    }
}
