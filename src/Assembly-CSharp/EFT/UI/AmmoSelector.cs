// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036B6")]
public sealed class AmmoSelector : UIInputNode
{
    [Token(Token = "0x20036B7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4011835")]
        [FieldOffset(Offset = "0x10")]
        public Weapon weapon;

        [Token(Token = "0x4011836")]
        [FieldOffset(Offset = "0x18")]
        public InventoryController controller;

        [Token(Token = "0x4011837")]
        [FieldOffset(Offset = "0x20")]
        public Magazine currentMagazine;

        [Token(Token = "0x6014F22")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F22 token=0x6014F22 RVA=0x6C2000");
        }

        [Token(Token = "0x6014F23")]
        [Address(RVA = "0x1445FD0", Offset = "0x14449D0", VA = "0x181445FD0")]
        internal IEnumerable<Item> _003CFindAmmoForWeapon_003Eg__GetMagazines_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F23 token=0x6014F23 RVA=0x1445FD0");
        }

        [Token(Token = "0x6014F24")]
        [Address(RVA = "0x1446180", Offset = "0x1444B80", VA = "0x181446180")]
        internal IEnumerable<Item> _003CFindAmmoForWeapon_003Eg__GetChamberAmmo_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F24 token=0x6014F24 RVA=0x1446180");
        }

        [Token(Token = "0x6014F25")]
        [Address(RVA = "0xDA7760", Offset = "0xDA6160", VA = "0x180DA7760")]
        internal bool _003CFindAmmoForWeapon_003Eb__6(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F25 token=0x6014F25 RVA=0xDA7760");
        }

        [Token(Token = "0x6014F26")]
        [Address(RVA = "0x1446230", Offset = "0x1444C30", VA = "0x181446230")]
        internal IEnumerable<Item> _003CFindAmmoForWeapon_003Eg__GetRevolverAmmo_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F26 token=0x6014F26 RVA=0x1446230");
        }

        [Token(Token = "0x6014F27")]
        [Address(RVA = "0x14462E0", Offset = "0x1444CE0", VA = "0x1814462E0")]
        internal bool _003CFindAmmoForWeapon_003Eb__7(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F27 token=0x6014F27 RVA=0x14462E0");
        }

        [Token(Token = "0x6014F28")]
        [Address(RVA = "0x1446340", Offset = "0x1444D40", VA = "0x181446340")]
        internal IEnumerable<Item> _003CFindAmmoForWeapon_003Eg__GetUnderbarrelAmmo_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F28 token=0x6014F28 RVA=0x1446340");
        }

        [Token(Token = "0x6014F29")]
        [Address(RVA = "0x14464A0", Offset = "0x1444EA0", VA = "0x1814464A0")]
        internal IEnumerable<Ammo> _003CFindAmmoForWeapon_003Eg__GetUsableAmmo_007C4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F29 token=0x6014F29 RVA=0x14464A0");
        }

        [Token(Token = "0x6014F2A")]
        [Address(RVA = "0x1446570", Offset = "0x1444F70", VA = "0x181446570")]
        internal bool _003CFindAmmoForWeapon_003Eb__9(Ammo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2A token=0x6014F2A RVA=0x1446570");
        }
    }

    [Token(Token = "0x20036B8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_1
    {
        [Token(Token = "0x4011838")]
        [FieldOffset(Offset = "0x10")]
        public Slot magazineSlot;

        [Token(Token = "0x4011839")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6014F2B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2B token=0x6014F2B RVA=0x6C2000");
        }

        [Token(Token = "0x6014F2C")]
        [Address(RVA = "0x14465B0", Offset = "0x1444FB0", VA = "0x1814465B0")]
        internal bool _003CFindAmmoForWeapon_003Eb__5(Magazine mag)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2C token=0x6014F2C RVA=0x14465B0");
        }
    }

    [Token(Token = "0x20036B9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_2
    {
        [Token(Token = "0x401183A")]
        [FieldOffset(Offset = "0x10")]
        public Launcher ubWeapon;

        [Token(Token = "0x6014F2D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2D token=0x6014F2D RVA=0x6C2000");
        }

        [Token(Token = "0x6014F2E")]
        [Address(RVA = "0x14466E0", Offset = "0x14450E0", VA = "0x1814466E0")]
        internal bool _003CFindAmmoForWeapon_003Eb__8(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2E token=0x6014F2E RVA=0x14466E0");
        }
    }

    [Token(Token = "0x401182C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LayoutElement _cancelView;

    [Token(Token = "0x401182D")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _cancelBackground;

    [Token(Token = "0x401182E")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Vector2 _arrowOffset;

    [Token(Token = "0x401182F")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _normalCancelColor;

    [Token(Token = "0x4011830")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _selectedCancelColor;

    [Token(Token = "0x4011831")]
    [FieldOffset(Offset = "0xB8")]
    private readonly List<GridItemView> _magazinesViews;

    [Token(Token = "0x4011832")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<Item> _magazines;

    [Token(Token = "0x4011833")]
    [FieldOffset(Offset = "0xC8")]
    private int _selectedMagIndex;

    [Token(Token = "0x4011834")]
    [FieldOffset(Offset = "0xD0")]
    private TaskCompletionSource<Item> _taskSource;

    [Token(Token = "0x170036E3")]
    public bool IsShown
    {
        [Token(Token = "0x6014F0F")]
        [Address(RVA = "0x1444350", Offset = "0x1442D50", VA = "0x181444350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0F token=0x6014F0F RVA=0x1444350"); }
    }

    [Token(Token = "0x170036E4")]
    private int SelectedMagIndex
    {
        [Token(Token = "0x6014F10")]
        [Address(RVA = "0x7299F0", Offset = "0x7283F0", VA = "0x1807299F0")]
        get
        {
            // Reimplemented token=0x06014F10 nativeRVA=0x7299F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedMagIndex;
        }
        [Token(Token = "0x6014F11")]
        [Address(RVA = "0x1444360", Offset = "0x1442D60", VA = "0x181444360")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F11 token=0x6014F11 RVA=0x1444360"); }
    }

    [Token(Token = "0x6014F12")]
    [Address(RVA = "0x14443B0", Offset = "0x1442DB0", VA = "0x1814443B0")]
    public Task<Item> ShowAcceptableMags(
        IEnumerable<Item> foundMags,
        InventoryController inventoryController,
        Vector2 screenPosition,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F12 token=0x6014F12 RVA=0x14443B0");
    }

    [Token(Token = "0x6014F13")]
    [Address(RVA = "0x1444AF0", Offset = "0x14434F0", VA = "0x181444AF0")]
    [CanBeNull]
    public Item GetSelectedMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F13 token=0x6014F13 RVA=0x1444AF0");
    }

    [Token(Token = "0x6014F14")]
    [Address(RVA = "0x1444B90", Offset = "0x1443590", VA = "0x181444B90", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F14 token=0x6014F14 RVA=0x1444B90");
    }

    [Token(Token = "0x6014F15")]
    [Address(RVA = "0x1444DA0", Offset = "0x14437A0", VA = "0x181444DA0")]
    public static bool TryFindAmmoForWeapon(InventoryController controller, Weapon weapon, out IEnumerable<Item> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F15 token=0x6014F15 RVA=0x1444DA0");
    }

    [Token(Token = "0x6014F16")]
    [Address(RVA = "0x1444EB0", Offset = "0x14438B0", VA = "0x181444EB0")]
    private void SetResult(Item result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F16 token=0x6014F16 RVA=0x1444EB0");
    }

    [Token(Token = "0x6014F17")]
    [Address(RVA = "0x1444FB0", Offset = "0x14439B0", VA = "0x181444FB0")]
    private static IEnumerable<Item> FindAmmoForWeapon(InventoryController controller, Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F17 token=0x6014F17 RVA=0x1444FB0");
    }

    [Token(Token = "0x6014F18")]
    [Address(RVA = "0x1445450", Offset = "0x1443E50", VA = "0x181445450", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F18 token=0x6014F18 RVA=0x1445450");
    }

    [Token(Token = "0x6014F19")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F19 token=0x6014F19 RVA=0x6C2000");
    }

    [Token(Token = "0x6014F1A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1A token=0x6014F1A RVA=0x6C36F0");
    }

    [Token(Token = "0x6014F1B")]
    [Address(RVA = "0x1445680", Offset = "0x1444080", VA = "0x181445680")]
    private void UpdateSelection(int prevSelectionIndex, int currentSelectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1B token=0x6014F1B RVA=0x1445680");
    }

    [Token(Token = "0x6014F1C")]
    [Address(RVA = "0x14456C0", Offset = "0x14440C0", VA = "0x1814456C0")]
    private void SetSelectedState(int index, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1C token=0x6014F1C RVA=0x14456C0");
    }

    [Token(Token = "0x6014F1D")]
    [Address(RVA = "0x1445810", Offset = "0x1444210", VA = "0x181445810")]
    private void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1D token=0x6014F1D RVA=0x1445810");
    }

    [Token(Token = "0x6014F1E")]
    [Address(RVA = "0x14458A0", Offset = "0x14442A0", VA = "0x1814458A0")]
    private void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1E token=0x6014F1E RVA=0x14458A0");
    }

    [Token(Token = "0x6014F1F")]
    [Address(RVA = "0x1445940", Offset = "0x1444340", VA = "0x181445940")]
    private void AddMagView(GridItemView view, Item magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F1F token=0x6014F1F RVA=0x1445940");
    }

    [Token(Token = "0x6014F20")]
    [Address(RVA = "0x1445BC0", Offset = "0x14445C0", VA = "0x181445BC0")]
    private void RemoveMagView(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F20 token=0x6014F20 RVA=0x1445BC0");
    }

    [Token(Token = "0x6014F21")]
    [Address(RVA = "0x1445E40", Offset = "0x1444840", VA = "0x181445E40")]
    public AmmoSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F21 token=0x6014F21 RVA=0x1445E40");
    }
}
