// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using Diz.Resources;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace PlayerIcons;

[Token(Token = "0x2001007")]
public class PlayerIconCreatorModelView
{
    [Serializable]
    [Token(Token = "0x2001008")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40063D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40063D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ResourceKey, string> _003C_003E9__20_2;

        [Token(Token = "0x40063D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, string> _003C_003E9__20_5;

        [Token(Token = "0x40063D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Slot, Item> _003C_003E9__22_0;

        [Token(Token = "0x40063D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Item, bool> _003C_003E9__22_1;

        [Token(Token = "0x6006BA1")]
        [Address(RVA = "0x2173580", Offset = "0x2171F80", VA = "0x182173580")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA1 token=0x6006BA1 RVA=0x2173580");
        }

        [Token(Token = "0x6006BA2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA2 token=0x6006BA2 RVA=0x6C2000");
        }

        [Token(Token = "0x6006BA3")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CLoadBundles_003Eb__20_2(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA3 token=0x6006BA3 RVA=0x9381A0");
        }

        [Token(Token = "0x6006BA4")]
        [Address(RVA = "0x11259D0", Offset = "0x11243D0", VA = "0x1811259D0")]
        internal string _003CLoadBundles_003Eb__20_5(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA4 token=0x6006BA4 RVA=0x11259D0");
        }

        [Token(Token = "0x6006BA5")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CGetWeaponFirst_003Eb__22_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA5 token=0x6006BA5 RVA=0x7BF060");
        }

        [Token(Token = "0x6006BA6")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CGetWeaponFirst_003Eb__22_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA6 token=0x6006BA6 RVA=0x76A2A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001009")]
    [CompilerGenerated]
    private struct _003CLoadBundles_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x40063D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40063D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40063D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconCreatorModelView _003C_003E4__this;

        [Token(Token = "0x40063D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryEquipment equipment;

        [Token(Token = "0x40063DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string[] _003CbundleKeys_003E5__2;

        [Token(Token = "0x40063DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private DependencyGraph<IEasyBundle>.Token _003CbundleToken_003E5__3;

        [Token(Token = "0x40063DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006BA7")]
        [Address(RVA = "0x2173620", Offset = "0x2172020", VA = "0x182173620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA7 token=0x6006BA7 RVA=0x2173620");
        }

        [Token(Token = "0x6006BA8")]
        [Address(RVA = "0x21741D0", Offset = "0x2172BD0", VA = "0x1821741D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA8 token=0x6006BA8 RVA=0x21741D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200100A")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x40063DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40063DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<PlayerBody> _003C_003Et__builder;

        [Token(Token = "0x40063DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconCreatorModelView _003C_003E4__this;

        [Token(Token = "0x40063E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerIconRequest playerIconRequest;

        [Token(Token = "0x40063E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private InventoryEquipment _003Cequipment_003E5__2;

        [Token(Token = "0x40063E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Item _003Cweapon_003E5__3;

        [Token(Token = "0x40063E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006BA9")]
        [Address(RVA = "0x2174230", Offset = "0x2172C30", VA = "0x182174230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA9 token=0x6006BA9 RVA=0x2174230");
        }

        [Token(Token = "0x6006BAA")]
        [Address(RVA = "0x21750E0", Offset = "0x2173AE0", VA = "0x1821750E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BAA token=0x6006BAA RVA=0x21750E0");
        }
    }

    [Token(Token = "0x40063BF")]
    private const int EMPTY_HANDS = -1;

    [Token(Token = "0x40063C0")]
    private const int TWO_HANDED_FIREARM = 0;

    [Token(Token = "0x40063C1")]
    private const int ONE_HANDED_FIREARM = 1;

    [Token(Token = "0x40063C2")]
    private const int THROWABLE_WEAPON = 2;

    [Token(Token = "0x40063C3")]
    private const int MELEE_WEAPON = 3;

    [Token(Token = "0x40063C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private WeaponPrefab _weaponPrefab;

    [Token(Token = "0x40063C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private IAnimator _weaponAnimator;

    [Token(Token = "0x40063C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ICustomizationFilter _filter;

    [Token(Token = "0x40063C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private MenuPlayerPoser _modelPlayerPoser;

    [Token(Token = "0x40063C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PlayerBody _playerBody;

    [Token(Token = "0x40063C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private GameObject _playerObject;

    [Token(Token = "0x40063CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CustomizationSolver _solver;

    [Token(Token = "0x40063CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private IEasyAssets _easyAssets;

    [Token(Token = "0x40063CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private BodyCustomization _filteredCustomization;

    [Token(Token = "0x40063CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private ObjectsFactory _objectFactory;

    [Token(Token = "0x40063CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Animator _animator;

    [Token(Token = "0x40063CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly HashSet<string> _bundlekeys;

    [Token(Token = "0x40063D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly List<DependencyGraph<IEasyBundle>.Token> _bundleTokens;

    [Token(Token = "0x6006B96")]
    [Address(RVA = "0x2172180", Offset = "0x2170B80", VA = "0x182172180")]
    public void DisposeBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B96 token=0x6006B96 RVA=0x2172180");
    }

    [Token(Token = "0x6006B97")]
    [Address(RVA = "0x2172720", Offset = "0x2171120", VA = "0x182172720")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__19))]
    public Task<PlayerBody> Show(PlayerIconRequest playerIconRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B97 token=0x6006B97 RVA=0x2172720");
    }

    [Token(Token = "0x6006B98")]
    [Address(RVA = "0x2172910", Offset = "0x2171310", VA = "0x182172910")]
    [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__20))]
    private Task LoadBundles(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B98 token=0x6006B98 RVA=0x2172910");
    }

    [Token(Token = "0x6006B99")]
    [Address(RVA = "0x2172B20", Offset = "0x2171520", VA = "0x182172B20")]
    private void CreateBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B99 token=0x6006B99 RVA=0x2172B20");
    }

    [Token(Token = "0x6006B9A")]
    [Address(RVA = "0x2172DE0", Offset = "0x21717E0", VA = "0x182172DE0")]
    private Item GetWeaponFirst(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9A token=0x6006B9A RVA=0x2172DE0");
    }

    [Token(Token = "0x6006B9B")]
    [Address(RVA = "0x21731A0", Offset = "0x2171BA0", VA = "0x1821731A0")]
    public PlayerIconCreatorModelView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9B token=0x6006B9B RVA=0x21731A0");
    }

    [Token(Token = "0x6006B9C")]
    [Address(RVA = "0x2173300", Offset = "0x2171D00", VA = "0x182173300")]
    [CompilerGenerated]
    private ResourceKey _003CLoadBundles_003Eb__20_0(MongoID x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9C token=0x6006B9C RVA=0x2173300");
    }

    [Token(Token = "0x6006B9D")]
    [Address(RVA = "0x2173350", Offset = "0x2171D50", VA = "0x182173350")]
    [CompilerGenerated]
    private bool _003CLoadBundles_003Eb__20_1(ResourceKey x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9D token=0x6006B9D RVA=0x2173350");
    }

    [Token(Token = "0x6006B9E")]
    [Address(RVA = "0x21733F0", Offset = "0x2171DF0", VA = "0x1821733F0")]
    [CompilerGenerated]
    private string _003CLoadBundles_003Eb__20_3(KeyValuePair<EBodyModelPart, MongoID> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9E token=0x6006B9E RVA=0x21733F0");
    }

    [Token(Token = "0x6006B9F")]
    [Address(RVA = "0x2173480", Offset = "0x2171E80", VA = "0x182173480")]
    [CompilerGenerated]
    private bool _003CLoadBundles_003Eb__20_4(string x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B9F token=0x6006B9F RVA=0x2173480");
    }

    [Token(Token = "0x6006BA0")]
    [Address(RVA = "0x2173500", Offset = "0x2171F00", VA = "0x182173500")]
    [CompilerGenerated]
    private bool _003CLoadBundles_003Eb__20_6(string x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BA0 token=0x6006BA0 RVA=0x2173500");
    }
}
