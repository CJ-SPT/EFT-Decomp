// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace EFT.Hideout;

[Token(Token = "0x20024ED")]
public sealed class HideoutController : SerializedMonoBehaviour, IHideoutMonoBehaviour, IEventSystemHandler
{
    [Token(Token = "0x20024EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400D07A")]
        [FieldOffset(Offset = "0x10")]
        public HideoutController _003C_003E4__this;

        [Token(Token = "0x400D07B")]
        [FieldOffset(Offset = "0x18")]
        public HideoutRepresentation hideout;

        [Token(Token = "0x600E85F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85F token=0x600E85F RVA=0x6C2000");
        }

        [Token(Token = "0x600E860")]
        [Address(RVA = "0xCF7620", Offset = "0xCF6020", VA = "0x180CF7620")]
        internal void _003CHideoutAwake_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E860 token=0x600E860 RVA=0xCF7620");
        }
    }

    [Token(Token = "0x20024EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400D07C")]
        [FieldOffset(Offset = "0x10")]
        public HideoutController _003C_003E4__this;

        [Token(Token = "0x400D07D")]
        [FieldOffset(Offset = "0x18")]
        public HideoutRepresentation hideout;

        [Token(Token = "0x600E861")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E861 token=0x600E861 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20024F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_1
    {
        [Token(Token = "0x400D07E")]
        [FieldOffset(Offset = "0x10")]
        public AreaData data;

        [Token(Token = "0x400D07F")]
        [FieldOffset(Offset = "0x18")]
        public AreaBehaviour behaviour;

        [Token(Token = "0x400D080")]
        [FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600E862")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E862 token=0x600E862 RVA=0x6C2000");
        }

        [Token(Token = "0x600E863")]
        [Address(RVA = "0xCF79D0", Offset = "0xCF63D0", VA = "0x180CF79D0")]
        internal void _003CInitHideoutAreas_003Eb__0(bool silent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E863 token=0x600E863 RVA=0xCF79D0");
        }

        [Token(Token = "0x600E864")]
        [Address(RVA = "0xCF7A10", Offset = "0xCF6410", VA = "0x180CF7A10")]
        internal void _003CInitHideoutAreas_003Eb__1(bool silent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E864 token=0x600E864 RVA=0xCF7A10");
        }

        [Token(Token = "0x600E865")]
        [Address(RVA = "0xCF7A60", Offset = "0xCF6460", VA = "0x180CF7A60")]
        internal void _003CInitHideoutAreas_003Eb__2(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E865 token=0x600E865 RVA=0xCF7A60");
        }

        [Token(Token = "0x600E866")]
        [Address(RVA = "0xCF7BC0", Offset = "0xCF65C0", VA = "0x180CF7BC0")]
        internal void _003CInitHideoutAreas_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E866 token=0x600E866 RVA=0xCF7BC0");
        }
    }

    [Token(Token = "0x400D06C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyCollection<ELightingLevel> _lightingPriority;

    [Token(Token = "0x400D06D")]
    [FieldOffset(Offset = "0x60")]
    [FormerlySerializedAs("CustomizationSpawnPointsStorage")]
    [SerializeField]
    private HideoutCustomizationItemsInstaller CustomizationItemsInstaller;

    [Token(Token = "0x400D06E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private HideoutCameraController _hideoutCameraController;

    [Token(Token = "0x400D06F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AmbianceController _ambianceController;

    [Token(Token = "0x400D070")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Dictionary<ELightingLevel, GameObject> _globalLighting;

    [Token(Token = "0x400D071")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Dictionary<EAreaType, HideoutArea> _areas;

    [Token(Token = "0x400D072")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private EFT.Interactive.HideoutDialogEntryPoint[] _dialogEntryPoints;

    [Token(Token = "0x400D073")]
    [FieldOffset(Offset = "0x90")]
    private HideoutScreenOverlay _hideoutScreenOverlay;

    [Token(Token = "0x400D074")]
    [FieldOffset(Offset = "0x98")]
    private EnergyController _energyController;

    [Token(Token = "0x400D075")]
    [FieldOffset(Offset = "0xA0")]
    private HideoutCustomizationController _customizationController;

    [Token(Token = "0x400D076")]
    [FieldOffset(Offset = "0xA8")]
    private CompositeDisposable _unsubs;

    [Token(Token = "0x400D077")]
    [FieldOffset(Offset = "0xB0")]
    private readonly HashSet<ELightingLevel> _availableLightingLevels;

    [Token(Token = "0x400D078")]
    [FieldOffset(Offset = "0xB8")]
    private ELightingLevel _currentLightingLevel;

    [Token(Token = "0x400D079")]
    [FieldOffset(Offset = "0xBC")]
    private bool _lightInitialized;

    [Token(Token = "0x17002196")]
    private IEnumerable<ELightingLevel> AvailableLightingLevels
    {
        [Token(Token = "0x600E84E")]
        [Address(RVA = "0xCF3F40", Offset = "0xCF2940", VA = "0x180CF3F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E84E token=0x600E84E RVA=0xCF3F40"); }
    }

    [Token(Token = "0x17002197")]
    public Dictionary<EAreaType, HideoutArea> Areas
    {
        [Token(Token = "0x600E84F")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x0600E84F nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areas;
        }
    }

    [Token(Token = "0x600E850")]
    [Address(RVA = "0xCF4020", Offset = "0xCF2A20", VA = "0x180CF4020")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E850 token=0x600E850 RVA=0xCF4020");
    }

    [Token(Token = "0x600E851")]
    [Address(RVA = "0xCF4470", Offset = "0xCF2E70", VA = "0x180CF4470", Slot = "10")]
    public void HideoutAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E851 token=0x600E851 RVA=0xCF4470");
    }

    [Token(Token = "0x600E852")]
    [Address(RVA = "0xCF52C0", Offset = "0xCF3CC0", VA = "0x180CF52C0")]
    private void InitHideoutAreas(HideoutRepresentation hideout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E852 token=0x600E852 RVA=0xCF52C0");
    }

    [Token(Token = "0x600E853")]
    [Address(RVA = "0xCF5C70", Offset = "0xCF4670", VA = "0x180CF5C70")]
    private void RefreshLightLevels(HideoutRepresentation hideout, AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E853 token=0x600E853 RVA=0xCF5C70");
    }

    [Token(Token = "0x600E854")]
    [Address(RVA = "0xCF5EE0", Offset = "0xCF48E0", VA = "0x180CF5EE0")]
    private void SetLightLevel(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E854 token=0x600E854 RVA=0xCF5EE0");
    }

    [Token(Token = "0x600E855")]
    [Address(RVA = "0xCF6740", Offset = "0xCF5140", VA = "0x180CF6740")]
    private void AddNewLightingLevel(ELightingLevel level, bool switchToNewLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E855 token=0x600E855 RVA=0xCF6740");
    }

    [Token(Token = "0x600E856")]
    [Address(RVA = "0xCF6E30", Offset = "0xCF5830", VA = "0x180CF6E30")]
    private void HideoutInitedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E856 token=0x600E856 RVA=0xCF6E30");
    }

    [Token(Token = "0x600E857")]
    [Address(RVA = "0xCF6EB0", Offset = "0xCF58B0", VA = "0x180CF6EB0")]
    public void Select(AreaData data, bool wait)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E857 token=0x600E857 RVA=0xCF6EB0");
    }

    [Token(Token = "0x600E858")]
    [Address(RVA = "0xCF7050", Offset = "0xCF5A50", VA = "0x180CF7050")]
    private void EnergySupplyChanged(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E858 token=0x600E858 RVA=0xCF7050");
    }

    [Token(Token = "0x600E859")]
    [Address(RVA = "0xCF70C0", Offset = "0xCF5AC0", VA = "0x180CF70C0")]
    private void UpdateCameraFlashlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E859 token=0x600E859 RVA=0xCF70C0");
    }

    [Token(Token = "0x600E85A")]
    [Address(RVA = "0xCF7110", Offset = "0xCF5B10", VA = "0x180CF7110")]
    private void SetHighlight(AreaData data, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85A token=0x600E85A RVA=0xCF7110");
    }

    [Token(Token = "0x600E85B")]
    [Address(RVA = "0xCF7260", Offset = "0xCF5C60", VA = "0x180CF7260")]
    [UsedImplicitly]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85B token=0x600E85B RVA=0xCF7260");
    }

    [Token(Token = "0x600E85C")]
    [Address(RVA = "0xCF7290", Offset = "0xCF5C90", VA = "0x180CF7290")]
    public HideoutController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85C token=0x600E85C RVA=0xCF7290");
    }

    [Token(Token = "0x600E85D")]
    [Address(RVA = "0xCF74E0", Offset = "0xCF5EE0", VA = "0x180CF74E0")]
    static HideoutController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85D token=0x600E85D RVA=0xCF74E0");
    }

    [Token(Token = "0x600E85E")]
    [Address(RVA = "0xCF75C0", Offset = "0xCF5FC0", VA = "0x180CF75C0")]
    [CompilerGenerated]
    private bool _003Cget_AvailableLightingLevels_003Eb__15_0(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E85E token=0x600E85E RVA=0xCF75C0");
    }
}
