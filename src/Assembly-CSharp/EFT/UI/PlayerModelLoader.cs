// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200375B")]
public sealed class PlayerModelLoader
{
    [Serializable]
    [Token(Token = "0x200375C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011C29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011C2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Slot, Item> _003C_003E9__22_0;

        [Token(Token = "0x4011C2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__22_1;

        [Token(Token = "0x4011C2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ResourceKey, bool> _003C_003E9__25_0;

        [Token(Token = "0x4011C2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<ResourceKey, string> _003C_003E9__25_1;

        [Token(Token = "0x4011C2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<string, bool> _003C_003E9__25_3;

        [Token(Token = "0x4011C2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Item, string> _003C_003E9__25_4;

        [Token(Token = "0x4011C30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<string, bool> _003C_003E9__25_5;

        [Token(Token = "0x6015382")]
        [Address(RVA = "0x1493790", Offset = "0x1492190", VA = "0x181493790")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015382 token=0x6015382 RVA=0x1493790");
        }

        [Token(Token = "0x6015383")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015383 token=0x6015383 RVA=0x6C2000");
        }

        [Token(Token = "0x6015384")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CGetItemInHands_003Eb__22_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015384 token=0x6015384 RVA=0x7BF060");
        }

        [Token(Token = "0x6015385")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CGetItemInHands_003Eb__22_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015385 token=0x6015385 RVA=0x76A2A0");
        }

        [Token(Token = "0x6015386")]
        [Address(RVA = "0x1493830", Offset = "0x1492230", VA = "0x181493830")]
        internal bool _003CLoadBundles_003Eb__25_0(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015386 token=0x6015386 RVA=0x1493830");
        }

        [Token(Token = "0x6015387")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CLoadBundles_003Eb__25_1(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015387 token=0x6015387 RVA=0x9381A0");
        }

        [Token(Token = "0x6015388")]
        [Address(RVA = "0xD8F200", Offset = "0xD8DC00", VA = "0x180D8F200")]
        internal bool _003CLoadBundles_003Eb__25_3(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015388 token=0x6015388 RVA=0xD8F200");
        }

        [Token(Token = "0x6015389")]
        [Address(RVA = "0x11259D0", Offset = "0x11243D0", VA = "0x1811259D0")]
        internal string _003CLoadBundles_003Eb__25_4(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015389 token=0x6015389 RVA=0x11259D0");
        }

        [Token(Token = "0x601538A")]
        [Address(RVA = "0xD8F200", Offset = "0xD8DC00", VA = "0x180D8F200")]
        internal bool _003CLoadBundles_003Eb__25_5(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538A token=0x601538A RVA=0xD8F200");
        }
    }

    [Token(Token = "0x200375D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x4011C31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CustomizationSolver solver;

        [Token(Token = "0x4011C32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ProgressSpinner progressSpinner;

        [Token(Token = "0x601538B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538B token=0x601538B RVA=0x6C2000");
        }

        [Token(Token = "0x601538C")]
        [Address(RVA = "0x1493880", Offset = "0x1492280", VA = "0x181493880")]
        internal string _003CLoadBundles_003Eb__2(KeyValuePair<EBodyModelPart, MongoID> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538C token=0x601538C RVA=0x1493880");
        }

        [Token(Token = "0x601538D")]
        [Address(RVA = "0x1493910", Offset = "0x1492310", VA = "0x181493910")]
        internal void _003CLoadBundles_003Eb__6(float p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538D token=0x601538D RVA=0x1493910");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200375E")]
    [CompilerGenerated]
    private struct _003CCreatePlayerBody_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerModelLoader _003C_003E4__this;

        [Token(Token = "0x4011C36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool enableBottomShadow;

        [Token(Token = "0x4011C37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BodyCustomization filteredCustomization;

        [Token(Token = "0x4011C38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x4011C39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Item weapon;

        [Token(Token = "0x4011C3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public int layer;

        [Token(Token = "0x4011C3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Dictionary<EquipmentSlot, Transform> alternativeBones;

        [Token(Token = "0x4011C3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Transform parent;

        [Token(Token = "0x4011C3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Vector3 position;

        [Token(Token = "0x4011C3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601538E")]
        [Address(RVA = "0x1493A10", Offset = "0x1492410", VA = "0x181493A10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538E token=0x601538E RVA=0x1493A10");
        }

        [Token(Token = "0x601538F")]
        [Address(RVA = "0x1494390", Offset = "0x1492D90", VA = "0x181494390", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601538F token=0x601538F RVA=0x1494390");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200375F")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011C41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken ct;

        [Token(Token = "0x4011C42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool setWeaponInHands;

        [Token(Token = "0x4011C43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x4011C44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public InventoryController inventoryController;

        [Token(Token = "0x4011C45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ICustomizationFilter customizationFilter;

        [Token(Token = "0x4011C46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ProgressSpinner progressSpinner;

        [Token(Token = "0x4011C47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public PlayerModelLoader _003C_003E4__this;

        [Token(Token = "0x4011C48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Transform parent;

        [Token(Token = "0x4011C49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Vector3 position;

        [Token(Token = "0x4011C4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public int layer;

        [Token(Token = "0x4011C4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public Dictionary<EquipmentSlot, Transform> alternativeBones;

        [Token(Token = "0x4011C4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public bool enableBottomShadow;

        [Token(Token = "0x4011C4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        public float animatorDeltatime;

        [Token(Token = "0x4011C4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public bool animateWeapon;

        [Token(Token = "0x4011C4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private Item _003Cweapon_003E5__2;

        [Token(Token = "0x4011C50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private BodyCustomization _003CfilteredCustomization_003E5__3;

        [Token(Token = "0x4011C51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Vector3 _003CcachedPosition_003E5__4;

        [Token(Token = "0x4011C52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x4011C53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x4011C54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

        [Token(Token = "0x6015390")]
        [Address(RVA = "0x14943F0", Offset = "0x1492DF0", VA = "0x1814943F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015390 token=0x6015390 RVA=0x14943F0");
        }

        [Token(Token = "0x6015391")]
        [Address(RVA = "0x1494FB0", Offset = "0x14939B0", VA = "0x181494FB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015391 token=0x6015391 RVA=0x1494FB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003760")]
    [CompilerGenerated]
    private struct _003CLoadBundles_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x4011C55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011C56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Et__builder;

        [Token(Token = "0x4011C57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CustomizationSolver solver;

        [Token(Token = "0x4011C58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProgressSpinner progressSpinner;

        [Token(Token = "0x4011C59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BodyCustomization filteredCustomization;

        [Token(Token = "0x4011C5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x4011C5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private DependencyGraph<Diz.Resources.IEasyBundle>.Token _003Cbundles_003E5__2;

        [Token(Token = "0x4011C5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015392")]
        [Address(RVA = "0x1495010", Offset = "0x1493A10", VA = "0x181495010", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015392 token=0x6015392 RVA=0x1495010");
        }

        [Token(Token = "0x6015393")]
        [Address(RVA = "0x1495DC0", Offset = "0x14947C0", VA = "0x181495DC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015393 token=0x6015393 RVA=0x1495DC0");
        }
    }

    [Token(Token = "0x4011C1C")]
    private const int EMPTY_HANDS = -1;

    [Token(Token = "0x4011C1D")]
    private const int TWO_HANDED_FIREARM = 0;

    [Token(Token = "0x4011C1E")]
    private const int ONE_HANDED_FIREARM = 1;

    [Token(Token = "0x4011C1F")]
    private const int THROWABLE_WEAPON = 2;

    [Token(Token = "0x4011C20")]
    private const int MELEE_WEAPON = 3;

    [Token(Token = "0x4011C21")]
    private const int TWO_HANDED_RPG = 5;

    [Token(Token = "0x4011C22")]
    private const int TWO_HANDED_MG = 6;

    [Token(Token = "0x4011C23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MenuPlayerPoser ModelPlayerPoser__BackingField;

    [Token(Token = "0x4011C24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private PlayerBody PlayerBody__BackingField;

    [Token(Token = "0x4011C25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _bundles;

    [Token(Token = "0x4011C26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private WeaponPrefab _weaponPrefab;

    [Token(Token = "0x4011C27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private IAnimator _weaponAnimator;

    [Token(Token = "0x4011C28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_LoadingCompletedEvent;

    [Token(Token = "0x17003774")]
    public MenuPlayerPoser ModelPlayerPoser
    {
        [Token(Token = "0x6015374")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015374 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ModelPlayerPoser__BackingField;
        }
        [Token(Token = "0x6015375")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015375 token=0x6015375 RVA=0x700780"); }
    }

    [Token(Token = "0x17003775")]
    public PlayerBody PlayerBody
    {
        [Token(Token = "0x6015376")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015376 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerBody__BackingField;
        }
        [Token(Token = "0x6015377")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015377 token=0x6015377 RVA=0x759C30"); }
    }

    [Token(Token = "0x1400042E")]
    public event Action LoadingCompletedEvent
    {
        [Token(Token = "0x6015378")]
        [Address(RVA = "0x1490F60", Offset = "0x148F960", VA = "0x181490F60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015378 token=0x6015378 RVA=0x1490F60"); }
        [Token(Token = "0x6015379")]
        [Address(RVA = "0x1491050", Offset = "0x148FA50", VA = "0x181491050")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015379 token=0x6015379 RVA=0x1491050"); }
    }

    [Token(Token = "0x601537A")]
    [Address(RVA = "0x1491140", Offset = "0x148FB40", VA = "0x181491140")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__21))]
    public Task Load(
        PlayerVisualRepresentation playerVisual,
        [CanBeNull] InventoryController inventoryController,
        float animatorDeltatime,
        ICustomizationFilter customizationFilter,
        ProgressSpinner progressSpinner,
        CancellationToken ct,
        Vector3 position,
        Transform parent,
        int layer,
        bool animateWeapon,
        [Optional] [CanBeNull] Dictionary<EquipmentSlot, Transform> alternativeBones,
        bool enableBottomShadow = true,
        bool setWeaponInHands = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537A token=0x601537A RVA=0x1491140");
    }

    [Token(Token = "0x601537B")]
    [Address(RVA = "0x14915D0", Offset = "0x148FFD0", VA = "0x1814915D0")]
    private static Item GetItemInHands(PlayerVisualRepresentation playerVisual, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537B token=0x601537B RVA=0x14915D0");
    }

    [Token(Token = "0x601537C")]
    [Address(RVA = "0x1491B00", Offset = "0x1490500", VA = "0x181491B00")]
    private void CreateWeapon(float animatorDeltatime, bool animateWeapon, Item weapon, int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537C token=0x601537C RVA=0x1491B00");
    }

    [Token(Token = "0x601537D")]
    [Address(RVA = "0x1492B30", Offset = "0x1491530", VA = "0x181492B30")]
    [AsyncStateMachine(typeof(_003CCreatePlayerBody_003Ed__24))]
    private Task CreatePlayerBody(
        PlayerVisualRepresentation playerVisual,
        BodyCustomization filteredCustomization,
        Item weapon,
        Transform parent,
        Vector3 position,
        int layer,
        [CanBeNull] Dictionary<EquipmentSlot, Transform> alternativeBones,
        bool enableBottomShadow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537D token=0x601537D RVA=0x1492B30");
    }

    [Token(Token = "0x601537E")]
    [Address(RVA = "0x1492EC0", Offset = "0x14918C0", VA = "0x181492EC0")]
    [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__25))]
    private static Task<DependencyGraph<Diz.Resources.IEasyBundle>.Token> LoadBundles(
        PlayerVisualRepresentation playerVisual,
        ProgressSpinner progressSpinner,
        BodyCustomization filteredCustomization,
        CustomizationSolver solver
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537E token=0x601537E RVA=0x1492EC0");
    }

    [Token(Token = "0x601537F")]
    [Address(RVA = "0x1493170", Offset = "0x1491B70", VA = "0x181493170")]
    public void Fold(IAnimator animator, bool folded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601537F token=0x601537F RVA=0x1493170");
    }

    [Token(Token = "0x6015380")]
    [Address(RVA = "0x14932F0", Offset = "0x1491CF0", VA = "0x1814932F0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015380 token=0x6015380 RVA=0x14932F0");
    }

    [Token(Token = "0x6015381")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerModelLoader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015381 token=0x6015381 RVA=0x6C2000");
    }
}
