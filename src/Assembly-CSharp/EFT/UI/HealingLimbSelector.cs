// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036BD")]
public sealed class HealingLimbSelector : UIInputNode
{
    [Serializable]
    [Token(Token = "0x20036BE")]
    private struct LimpViewKVP
    {
        [Token(Token = "0x4011855")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart Key;

        [Token(Token = "0x4011856")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public HealingLimbView View;
    }

    [Token(Token = "0x4011849")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Type[] _medKitValidEffectTypes;

    [Token(Token = "0x401184A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LimpViewKVP[] _views;

    [Token(Token = "0x401184B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _cancelView;

    [Token(Token = "0x401184C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _cancelBackground;

    [Token(Token = "0x401184D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Vector2 _quickUseButtonOffset;

    [Token(Token = "0x401184E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _normalElementColor;

    [Token(Token = "0x401184F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Color _selectedElementColor;

    [Token(Token = "0x4011850")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private int _index;

    [Token(Token = "0x4011851")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private int _modalCount;

    [Token(Token = "0x4011852")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x4011853")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private TaskCompletionSource<EBodyPart?> _taskSource;

    [Token(Token = "0x4011854")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly List<(EBodyPart bodyPart, HealingLimbView view)> _activeBodyPartViews;

    [Token(Token = "0x170036E7")]
    public bool IsActive
    {
        [Token(Token = "0x6014F48")]
        [Address(RVA = "0x1444350", Offset = "0x1442D50", VA = "0x181444350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F48 token=0x6014F48 RVA=0x1444350"); }
    }

    [Token(Token = "0x6014F49")]
    [Address(RVA = "0x1449020", Offset = "0x1447A20", VA = "0x181449020")]
    public Task<EBodyPart?> Show(
        Item item,
        IHealthController healthController,
        List<EBodyPart> bodyParts,
        Vector2 sourcePosition,
        [Optional] DamageHistory damageHistory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F49 token=0x6014F49 RVA=0x1449020");
    }

    [Token(Token = "0x6014F4A")]
    [Address(RVA = "0x14498F0", Offset = "0x14482F0", VA = "0x1814498F0")]
    public static bool TryGetLimbsToHealByItem(Item item, IHealthController healthController, out List<EBodyPart> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4A token=0x6014F4A RVA=0x14498F0");
    }

    [Token(Token = "0x6014F4B")]
    [Address(RVA = "0x144A0E0", Offset = "0x1448AE0", VA = "0x18144A0E0")]
    [CanBeNull]
    public EBodyPart? GetSelectedLimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4B token=0x6014F4B RVA=0x144A0E0");
    }

    [Token(Token = "0x6014F4C")]
    [Address(RVA = "0x144A1B0", Offset = "0x1448BB0", VA = "0x18144A1B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4C token=0x6014F4C RVA=0x144A1B0");
    }

    [Token(Token = "0x6014F4D")]
    [Address(RVA = "0x144A3E0", Offset = "0x1448DE0", VA = "0x18144A3E0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4D token=0x6014F4D RVA=0x144A3E0");
    }

    [Token(Token = "0x6014F4E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4E token=0x6014F4E RVA=0x6C2000");
    }

    [Token(Token = "0x6014F4F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F4F token=0x6014F4F RVA=0x6C36F0");
    }

    [Token(Token = "0x6014F50")]
    [Address(RVA = "0x144A6C0", Offset = "0x14490C0", VA = "0x18144A6C0")]
    private void SetResult(EBodyPart? result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F50 token=0x6014F50 RVA=0x144A6C0");
    }

    [Token(Token = "0x6014F51")]
    [Address(RVA = "0x144A7A0", Offset = "0x14491A0", VA = "0x18144A7A0")]
    private void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F51 token=0x6014F51 RVA=0x144A7A0");
    }

    [Token(Token = "0x6014F52")]
    [Address(RVA = "0x144A800", Offset = "0x1449200", VA = "0x18144A800")]
    private void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F52 token=0x6014F52 RVA=0x144A800");
    }

    [Token(Token = "0x6014F53")]
    [Address(RVA = "0x144A850", Offset = "0x1449250", VA = "0x18144A850")]
    private void SetIndex(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F53 token=0x6014F53 RVA=0x144A850");
    }

    [Token(Token = "0x6014F54")]
    [Address(RVA = "0x144A8A0", Offset = "0x14492A0", VA = "0x18144A8A0")]
    private Color GetElementColor(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F54 token=0x6014F54 RVA=0x144A8A0");
    }

    [Token(Token = "0x6014F55")]
    [Address(RVA = "0x144A8C0", Offset = "0x14492C0", VA = "0x18144A8C0")]
    private void SetSelection(int index, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F55 token=0x6014F55 RVA=0x144A8C0");
    }

    [Token(Token = "0x6014F56")]
    [Address(RVA = "0x144A9B0", Offset = "0x14493B0", VA = "0x18144A9B0")]
    public HealingLimbSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F56 token=0x6014F56 RVA=0x144A9B0");
    }

    [Token(Token = "0x6014F57")]
    [Address(RVA = "0x144AA80", Offset = "0x1449480", VA = "0x18144AA80")]
    static HealingLimbSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F57 token=0x6014F57 RVA=0x144AA80");
    }

    [Token(Token = "0x6014F58")]
    [Address(RVA = "0x144B140", Offset = "0x1449B40", VA = "0x18144B140")]
    [CompilerGenerated]
    internal static bool _003CTryGetLimbsToHealByItem_003Eg__IsValidEffect_007C16_0(Type effectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F58 token=0x6014F58 RVA=0x144B140");
    }
}
