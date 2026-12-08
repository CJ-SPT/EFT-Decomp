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

[Token(Token = "0x20036BA")]
public sealed class GrenadeSelector : UIInputNode
{
    [Token(Token = "0x20036BB")]
    private sealed class GrenadeDictionaryComparator : Comparer<MongoID>
    {
        [Token(Token = "0x6014F42")]
        [Address(RVA = "0x1448DA0", Offset = "0x14477A0", VA = "0x181448DA0", Slot = "6")]
        public override int Compare(MongoID grenadeOne, MongoID grenadeTwo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F42 token=0x6014F42 RVA=0x1448DA0");
        }

        [Token(Token = "0x6014F43")]
        [Address(RVA = "0x1448E80", Offset = "0x1447880", VA = "0x181448E80")]
        public GrenadeDictionaryComparator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F43 token=0x6014F43 RVA=0x1448E80");
        }
    }

    [Serializable]
    [Token(Token = "0x20036BC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011846")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011847")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<ThrowWeapTemplate> _003C_003E9__20_0;

        [Token(Token = "0x4011848")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ThrowWeapTemplate, MongoID> _003C_003E9__20_1;

        [Token(Token = "0x6014F44")]
        [Address(RVA = "0x1448EB0", Offset = "0x14478B0", VA = "0x181448EB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F44 token=0x6014F44 RVA=0x1448EB0");
        }

        [Token(Token = "0x6014F45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F45 token=0x6014F45 RVA=0x6C2000");
        }

        [Token(Token = "0x6014F46")]
        [Address(RVA = "0x1448F50", Offset = "0x1447950", VA = "0x181448F50")]
        internal int _003CGetSortedGrenadeTemplateIds_003Eb__20_0(ThrowWeapTemplate x, ThrowWeapTemplate y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F46 token=0x6014F46 RVA=0x1448F50");
        }

        [Token(Token = "0x6014F47")]
        [Address(RVA = "0x1448FF0", Offset = "0x14479F0", VA = "0x181448FF0")]
        internal MongoID _003CGetSortedGrenadeTemplateIds_003Eb__20_1(ThrowWeapTemplate grenade)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F47 token=0x6014F47 RVA=0x1448FF0");
        }
    }

    [Token(Token = "0x401183B")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LayoutElement _cancelView;

    [Token(Token = "0x401183C")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _cancelBackground;

    [Token(Token = "0x401183D")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Vector2 _arrowOffset;

    [Token(Token = "0x401183E")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _normalCancelColor;

    [Token(Token = "0x401183F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _selectedCancelColor;

    [Token(Token = "0x4011840")]
    [FieldOffset(Offset = "0xB8")]
    private readonly List<GridItemView> _grenadeViews;

    [Token(Token = "0x4011841")]
    [FieldOffset(Offset = "0xC0")]
    private readonly SortedDictionary<MongoID, (ThrowWeap, int)> _grenadesDictionary;

    [Token(Token = "0x4011842")]
    [FieldOffset(Offset = "0xC8")]
    private readonly List<CompoundItem> _containersCache;

    [Token(Token = "0x4011843")]
    [FieldOffset(Offset = "0xD0")]
    private int _selectedGrenadeIndex;

    [Token(Token = "0x4011844")]
    [FieldOffset(Offset = "0xD8")]
    private TaskCompletionSource<ThrowWeap> _taskSource;

    [Token(Token = "0x4011845")]
    [FieldOffset(Offset = "0x0")]
    private static IEnumerable<MongoID> _sortedGrenadeTemplateIds;

    [Token(Token = "0x170036E5")]
    public bool IsShown
    {
        [Token(Token = "0x6014F2F")]
        [Address(RVA = "0x1446770", Offset = "0x1445170", VA = "0x181446770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F2F token=0x6014F2F RVA=0x1446770"); }
    }

    [Token(Token = "0x170036E6")]
    private int SelectedGrenadeIndex
    {
        [Token(Token = "0x6014F30")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        get
        {
            // Reimplemented token=0x06014F30 nativeRVA=0x729A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedGrenadeIndex;
        }
        [Token(Token = "0x6014F31")]
        [Address(RVA = "0x1446780", Offset = "0x1445180", VA = "0x181446780")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F31 token=0x6014F31 RVA=0x1446780"); }
    }

    [Token(Token = "0x6014F32")]
    [Address(RVA = "0x14467D0", Offset = "0x14451D0", VA = "0x1814467D0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F32 token=0x6014F32 RVA=0x14467D0");
    }

    [Token(Token = "0x6014F33")]
    [Address(RVA = "0x14467E0", Offset = "0x14451E0", VA = "0x1814467E0")]
    public Task<ThrowWeap> ShowGrenades(
        ThrowWeap priorityGrenade,
        InventoryController inventoryController,
        Vector2 screenPosition,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F33 token=0x6014F33 RVA=0x14467E0");
    }

    [Token(Token = "0x6014F34")]
    [Address(RVA = "0x14476F0", Offset = "0x14460F0", VA = "0x1814476F0")]
    [CanBeNull]
    public ThrowWeap GetGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F34 token=0x6014F34 RVA=0x14476F0");
    }

    [Token(Token = "0x6014F35")]
    [Address(RVA = "0x14477D0", Offset = "0x14461D0", VA = "0x1814477D0")]
    private void GetSortedGrenadeTemplateIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F35 token=0x6014F35 RVA=0x14477D0");
    }

    [Token(Token = "0x6014F36")]
    [Address(RVA = "0x1447C90", Offset = "0x1446690", VA = "0x181447C90")]
    private void SetResult(ThrowWeap result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F36 token=0x6014F36 RVA=0x1447C90");
    }

    [Token(Token = "0x6014F37")]
    [Address(RVA = "0x1447D90", Offset = "0x1446790", VA = "0x181447D90", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F37 token=0x6014F37 RVA=0x1447D90");
    }

    [Token(Token = "0x6014F38")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F38 token=0x6014F38 RVA=0x6C2000");
    }

    [Token(Token = "0x6014F39")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F39 token=0x6014F39 RVA=0x6C36F0");
    }

    [Token(Token = "0x6014F3A")]
    [Address(RVA = "0x1448090", Offset = "0x1446A90", VA = "0x181448090")]
    private void UpdateSelection(int prevSelectionIndex, int currentSelectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3A token=0x6014F3A RVA=0x1448090");
    }

    [Token(Token = "0x6014F3B")]
    [Address(RVA = "0x14480D0", Offset = "0x1446AD0", VA = "0x1814480D0")]
    private void SetSelectedState(int index, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3B token=0x6014F3B RVA=0x14480D0");
    }

    [Token(Token = "0x6014F3C")]
    [Address(RVA = "0x1448220", Offset = "0x1446C20", VA = "0x181448220")]
    private void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3C token=0x6014F3C RVA=0x1448220");
    }

    [Token(Token = "0x6014F3D")]
    [Address(RVA = "0x14482B0", Offset = "0x1446CB0", VA = "0x1814482B0")]
    private void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3D token=0x6014F3D RVA=0x14482B0");
    }

    [Token(Token = "0x6014F3E")]
    [Address(RVA = "0x1448350", Offset = "0x1446D50", VA = "0x181448350")]
    private void ApplyGrenadeView(FastAccessGrenadeGridItemView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3E token=0x6014F3E RVA=0x1448350");
    }

    [Token(Token = "0x6014F3F")]
    [Address(RVA = "0x14485A0", Offset = "0x1446FA0", VA = "0x1814485A0")]
    private void RemoveGrenadeView(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F3F token=0x6014F3F RVA=0x14485A0");
    }

    [Token(Token = "0x6014F40")]
    [Address(RVA = "0x14487F0", Offset = "0x14471F0", VA = "0x1814487F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F40 token=0x6014F40 RVA=0x14487F0");
    }

    [Token(Token = "0x6014F41")]
    [Address(RVA = "0x1448A00", Offset = "0x1447400", VA = "0x181448A00")]
    public GrenadeSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F41 token=0x6014F41 RVA=0x1448A00");
    }
}
