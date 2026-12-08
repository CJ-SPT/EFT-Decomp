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
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Achievements;
using EFT.Builds;
using EFT.Customization;
using EFT.HandBook;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using EFT.Quests;
using EFT.Repairing;
using EFT.SeasonalPerks;
using EFT.SeasonBP;
using EFT.Settings;
using EFT.Settings.Game;
using EFT.Trading;
using EFT.UI.Browser;
using EFT.UI.Builds;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using EFT.UI.Matchmaker;
using EFT.UI.Ragfair;
using EFT.UI.Seasons;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UI.Subtitles;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200393A")]
[UsedImplicitly]
public sealed class ItemUiContext : UIInputNode
{
    [Token(Token = "0x200393B")]
    private sealed class WindowData
    {
        [Token(Token = "0x4012708")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static int _nextIndex;

        [Token(Token = "0x4012709")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Item Item;

        [Token(Token = "0x401270A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly UIInputNode Window;

        [Token(Token = "0x401270B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly Type WindowType;

        [Token(Token = "0x401270C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public readonly WindowContext WindowContext;

        [Token(Token = "0x401270D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public readonly int Index;

        [Token(Token = "0x401270E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public readonly bool Single;

        [Token(Token = "0x6015F04")]
        [Address(RVA = "0x15AEEC0", Offset = "0x15AD8C0", VA = "0x1815AEEC0")]
        public WindowData(Item item, UIInputNode window, Type windowType, bool single, WindowContext windowContext)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F04 token=0x6015F04 RVA=0x15AEEC0");
        }
    }

    [Token(Token = "0x200393C")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401270F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Comparison<Ammo> _003C0_003E__CompareAmmoForLoad;
    }

    [Serializable]
    [Token(Token = "0x200393D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012710")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012711")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Comparison<Item> _003C_003E9__20_5;

        [Token(Token = "0x4012712")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<GridItemAddress, bool> _003C_003E9__54_1;

        [Token(Token = "0x4012713")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<GridItemAddress, int> _003C_003E9__54_2;

        [Token(Token = "0x4012714")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Weapon, IEnumerable<Slot>> _003C_003E9__56_1;

        [Token(Token = "0x4012715")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, bool> _003C_003E9__271_0;

        [Token(Token = "0x6015F05")]
        [Address(RVA = "0x15AF090", Offset = "0x15ADA90", VA = "0x1815AF090")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F05 token=0x6015F05 RVA=0x15AF090");
        }

        [Token(Token = "0x6015F06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F06 token=0x6015F06 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F07")]
        [Address(RVA = "0x15AF130", Offset = "0x15ADB30", VA = "0x1815AF130")]
        internal int _003CTopUpItem_003Eb__20_5(Item x, Item y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F07 token=0x6015F07 RVA=0x15AF130");
        }

        [Token(Token = "0x6015F08")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CReloadWeapon_003Eb__54_1(GridItemAddress g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F08 token=0x6015F08 RVA=0x76A2A0");
        }

        [Token(Token = "0x6015F09")]
        [Address(RVA = "0x76A2B0", Offset = "0x768CB0", VA = "0x18076A2B0")]
        internal int _003CReloadWeapon_003Eb__54_2(GridItemAddress g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F09 token=0x6015F09 RVA=0x76A2B0");
        }

        [Token(Token = "0x6015F0A")]
        [Address(RVA = "0x15AF170", Offset = "0x15ADB70", VA = "0x1815AF170")]
        internal IEnumerable<Slot> _003CInstallMod_003Eb__56_1(Weapon weapon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0A token=0x6015F0A RVA=0x15AF170");
        }

        [Token(Token = "0x6015F0B")]
        [Address(RVA = "0xC5DE20", Offset = "0xC5C820", VA = "0x180C5DE20")]
        internal bool _003CCanShowUnloadItemsWindow_003Eb__271_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0B token=0x6015F0B RVA=0xC5DE20");
        }
    }

    [Serializable]
    [Token(Token = "0x200393E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__310<TWindow, TContext>
        where TWindow : Window<TContext>, IShowable
        where TContext : WindowContext, new()
    {
        [Token(Token = "0x4012716")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__310<TWindow, TContext> _003C_003E9;

        [Token(Token = "0x4012717")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<WindowData, bool> _003C_003E9__310_2;

        [Token(Token = "0x6015F0C")]
        static _003C_003Ec__310()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0C token=0x6015F0C RVA=unavailable");
        }

        [Token(Token = "0x6015F0D")]
        public _003C_003Ec__310()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0D token=0x6015F0D RVA=unavailable");
        }

        [Token(Token = "0x6015F0E")]
        internal bool _003COpenWindow_003Eb__310_2(WindowData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0E token=0x6015F0E RVA=unavailable");
        }
    }

    [Token(Token = "0x200393F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4012718")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemContext itemContext;

        [Token(Token = "0x4012719")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401271A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ContextInteractions<EItemInfoButton> contextInteractions;

        [Token(Token = "0x6015F0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F0F token=0x6015F0F RVA=0x6C2000");
        }

        [Token(Token = "0x6015F10")]
        [Address(RVA = "0x15AF1A0", Offset = "0x15ADBA0", VA = "0x1815AF1A0")]
        internal WindowContext _003CInspect_003Eb__0(InfoWindow window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F10 token=0x6015F10 RVA=0x15AF1A0");
        }
    }

    [Token(Token = "0x2003940")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x401271B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Magazine magazine;

        [Token(Token = "0x6015F11")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F11 token=0x6015F11 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F12")]
        [Address(RVA = "0x15AF200", Offset = "0x15ADC00", VA = "0x1815AF200")]
        internal bool _003CFindCompatibleAmmo_003Eb__0(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F12 token=0x6015F12 RVA=0x15AF200");
        }
    }

    [Token(Token = "0x2003941")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x401271C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Slot chamber;

        [Token(Token = "0x6015F13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F13 token=0x6015F13 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F14")]
        [Address(RVA = "0x15AF230", Offset = "0x15ADC30", VA = "0x1815AF230")]
        internal bool _003CFindCompatibleAmmo_003Eb__0(Ammo ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F14 token=0x6015F14 RVA=0x15AF230");
        }
    }

    [Token(Token = "0x2003942")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003943")]
        private struct _003C_003CLoadAmmoByType_003Eg__LoadStacks_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401271F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012720")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4012721")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IReadOnlyList<Ammo> ammo;

            [Token(Token = "0x4012722")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass16_0 _003C_003E4__this;

            [Token(Token = "0x4012723")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private IEnumerator<Ammo> _003C_003E7__wrap1;

            [Token(Token = "0x4012724")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private Ammo _003CammoStack_003E5__3;

            [Token(Token = "0x4012725")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private int _003CstackCount_003E5__4;

            [Token(Token = "0x4012726")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6015F17")]
            [Address(RVA = "0x15AF490", Offset = "0x15ADE90", VA = "0x1815AF490", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F17 token=0x6015F17 RVA=0x15AF490");
            }

            [Token(Token = "0x6015F18")]
            [Address(RVA = "0x15AFCF0", Offset = "0x15AE6F0", VA = "0x1815AFCF0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F18 token=0x6015F18 RVA=0x15AFCF0");
            }
        }

        [Token(Token = "0x401271D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Magazine magazine;

        [Token(Token = "0x401271E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F15")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F15 token=0x6015F15 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F16")]
        [Address(RVA = "0x15AF2A0", Offset = "0x15ADCA0", VA = "0x1815AF2A0")]
        [AsyncStateMachine(typeof(_003C_003CLoadAmmoByType_003Eg__LoadStacks_007C0_003Ed))]
        internal Task<bool> _003CLoadAmmoByType_003Eg__LoadStacks_007C0(IReadOnlyList<Ammo> ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F16 token=0x6015F16 RVA=0x15AF2A0");
        }
    }

    [Token(Token = "0x2003944")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003945")]
        private struct _003C_003CLoadBarrelByType_003Eg__LoadStacks_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401272A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401272B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x401272C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IReadOnlyList<Ammo> ammo;

            [Token(Token = "0x401272D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass17_0 _003C_003E4__this;

            [Token(Token = "0x401272E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private IEnumerator<Ammo> _003C_003E7__wrap1;

            [Token(Token = "0x401272F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6015F1B")]
            [Address(RVA = "0x15AFF50", Offset = "0x15AE950", VA = "0x1815AFF50", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1B token=0x6015F1B RVA=0x15AFF50");
            }

            [Token(Token = "0x6015F1C")]
            [Address(RVA = "0x15B0600", Offset = "0x15AF000", VA = "0x1815B0600", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1C token=0x6015F1C RVA=0x15B0600");
            }
        }

        [Token(Token = "0x4012727")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Weapon weapon;

        [Token(Token = "0x4012728")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012729")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool loaded;

        [Token(Token = "0x6015F19")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F19 token=0x6015F19 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F1A")]
        [Address(RVA = "0x15AFD60", Offset = "0x15AE760", VA = "0x1815AFD60")]
        [AsyncStateMachine(typeof(_003C_003CLoadBarrelByType_003Eg__LoadStacks_007C0_003Ed))]
        internal Task<bool> _003CLoadBarrelByType_003Eg__LoadStacks_007C0(IReadOnlyList<Ammo> ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1A token=0x6015F1A RVA=0x15AFD60");
        }
    }

    [Token(Token = "0x2003946")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003947")]
        private struct _003C_003CLoadAmmoFromContainers_003Eg__TryLoad_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4012734")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012735")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4012736")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CompoundItem container;

            [Token(Token = "0x4012737")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

            [Token(Token = "0x4012738")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6015F1F")]
            [Address(RVA = "0x15B0850", Offset = "0x15AF250", VA = "0x1815B0850", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1F token=0x6015F1F RVA=0x15B0850");
            }

            [Token(Token = "0x6015F20")]
            [Address(RVA = "0x15B0FC0", Offset = "0x15AF9C0", VA = "0x1815B0FC0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F20 token=0x6015F20 RVA=0x15B0FC0");
            }
        }

        [Token(Token = "0x4012730")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<Ammo> ammo;

        [Token(Token = "0x4012731")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string ammoTemplateId;

        [Token(Token = "0x4012732")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012733")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<IReadOnlyList<Ammo>, Task<bool>> loadStacks;

        [Token(Token = "0x6015F1D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1D token=0x6015F1D RVA=0x6C2000");
        }

        [Token(Token = "0x6015F1E")]
        [Address(RVA = "0x15B0670", Offset = "0x15AF070", VA = "0x1815B0670")]
        [AsyncStateMachine(typeof(_003C_003CLoadAmmoFromContainers_003Eg__TryLoad_007C0_003Ed))]
        internal Task<bool> _003CLoadAmmoFromContainers_003Eg__TryLoad_007C0(CompoundItem container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F1E token=0x6015F1E RVA=0x15B0670");
        }
    }

    [Token(Token = "0x2003948")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003949")]
        private struct _003C_003CTopUpItem_003Eg__TopUpFrom_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x401273E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x401273F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4012740")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Item container;

            [Token(Token = "0x4012741")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass20_0 _003C_003E4__this;

            [Token(Token = "0x4012742")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private int _003Ci_003E5__2;

            [Token(Token = "0x4012743")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6015F27")]
            [Address(RVA = "0x15B13A0", Offset = "0x15AFDA0", VA = "0x1815B13A0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F27 token=0x6015F27 RVA=0x15B13A0");
            }

            [Token(Token = "0x6015F28")]
            [Address(RVA = "0x15B1A80", Offset = "0x15B0480", VA = "0x1815B1A80", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F28 token=0x6015F28 RVA=0x15B1A80");
            }
        }

        [Token(Token = "0x4012739")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item targetItem;

        [Token(Token = "0x401273A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public List<Item> sourcesBuffer;

        [Token(Token = "0x401273B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401273C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item currentSource;

        [Token(Token = "0x401273D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool inventoryChanged;

        [Token(Token = "0x6015F21")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F21 token=0x6015F21 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F22")]
        [Address(RVA = "0x15B1030", Offset = "0x15AFA30", VA = "0x1815B1030")]
        internal bool _003CTopUpItem_003Eg__ItemIsFull_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F22 token=0x6015F22 RVA=0x15B1030");
        }

        [Token(Token = "0x6015F23")]
        [Address(RVA = "0x15B1070", Offset = "0x15AFA70", VA = "0x1815B1070")]
        [AsyncStateMachine(typeof(_003C_003CTopUpItem_003Eg__TopUpFrom_007C1_003Ed))]
        internal Task _003CTopUpItem_003Eg__TopUpFrom_007C1(Item container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F23 token=0x6015F23 RVA=0x15B1070");
        }

        [Token(Token = "0x6015F24")]
        [Address(RVA = "0x15B1280", Offset = "0x15AFC80", VA = "0x1815B1280")]
        internal bool _003CTopUpItem_003Eb__4(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F24 token=0x6015F24 RVA=0x15B1280");
        }

        [Token(Token = "0x6015F25")]
        [Address(RVA = "0x15B12E0", Offset = "0x15AFCE0", VA = "0x1815B12E0")]
        internal void _003CTopUpItem_003Eg__RefreshItemEventHandler_007C2(RefreshItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F25 token=0x6015F25 RVA=0x15B12E0");
        }

        [Token(Token = "0x6015F26")]
        [Address(RVA = "0x15B1340", Offset = "0x15AFD40", VA = "0x1815B1340")]
        internal void _003CTopUpItem_003Eg__RemoveItemEventHandler_007C3(RemoveItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F26 token=0x6015F26 RVA=0x15B1340");
        }
    }

    [Token(Token = "0x200394A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4012744")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<Item> itemsBuffer;

        [Token(Token = "0x4012745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item targetItem;

        [Token(Token = "0x4012746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F29")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F29 token=0x6015F29 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F2A")]
        [Address(RVA = "0x15B1AE0", Offset = "0x15B04E0", VA = "0x1815B1AE0")]
        internal bool _003CHasSourcesForTopUp_003Eg__HasSources_007C0(Item container)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2A token=0x6015F2A RVA=0x15B1AE0");
        }

        [Token(Token = "0x6015F2B")]
        [Address(RVA = "0x15B1C50", Offset = "0x15B0650", VA = "0x1815B1C50")]
        internal bool _003CHasSourcesForTopUp_003Eb__1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2B token=0x6015F2B RVA=0x15B1C50");
        }
    }

    [Token(Token = "0x200394B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4012747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x4012748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x6015F2C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2C token=0x6015F2C RVA=0x6C2000");
        }

        [Token(Token = "0x6015F2D")]
        [Address(RVA = "0x15B1CB0", Offset = "0x15B06B0", VA = "0x1815B1CB0")]
        internal void _003CExamine_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2D token=0x6015F2D RVA=0x15B1CB0");
        }
    }

    [Token(Token = "0x200394C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass273_0
    {
        [Token(Token = "0x4012749")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x6015F2E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass273_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2E token=0x6015F2E RVA=0x6C2000");
        }

        [Token(Token = "0x6015F2F")]
        [Address(RVA = "0x15B1F10", Offset = "0x15B0910", VA = "0x1815B1F10")]
        internal void _003CShowMessageWindow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F2F token=0x6015F2F RVA=0x15B1F10");
        }

        [Token(Token = "0x6015F30")]
        [Address(RVA = "0x15B1F80", Offset = "0x15B0980", VA = "0x1815B1F80")]
        internal void _003CShowMessageWindow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F30 token=0x6015F30 RVA=0x15B1F80");
        }
    }

    [Token(Token = "0x200394D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass289_0
    {
        [Token(Token = "0x401274A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x6015F31")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass289_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F31 token=0x6015F31 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F32")]
        [Address(RVA = "0x15B1FF0", Offset = "0x15B09F0", VA = "0x1815B1FF0")]
        internal void _003CShowScrolledMessageWindow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F32 token=0x6015F32 RVA=0x15B1FF0");
        }

        [Token(Token = "0x6015F33")]
        [Address(RVA = "0x15B2060", Offset = "0x15B0A60", VA = "0x1815B2060")]
        internal void _003CShowScrolledMessageWindow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F33 token=0x6015F33 RVA=0x15B2060");
        }
    }

    [Token(Token = "0x200394E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass291_0
    {
        [Token(Token = "0x401274B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action acceptAction;

        [Token(Token = "0x401274C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action cancelAction;

        [Token(Token = "0x401274D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogWindowContext registeredContext;

        [Token(Token = "0x6015F34")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass291_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F34 token=0x6015F34 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F35")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CShowMessageWindow_003Eg__AcceptHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F35 token=0x6015F35 RVA=0x8F63A0");
        }

        [Token(Token = "0x6015F36")]
        [Address(RVA = "0xEB6910", Offset = "0xEB5310", VA = "0x180EB6910")]
        internal void _003CShowMessageWindow_003Eg__DeclineHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F36 token=0x6015F36 RVA=0xEB6910");
        }

        [Token(Token = "0x6015F37")]
        [Address(RVA = "0x15B20D0", Offset = "0x15B0AD0", VA = "0x1815B20D0")]
        internal void _003CShowMessageWindow_003Eg__CloseHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F37 token=0x6015F37 RVA=0x15B20D0");
        }
    }

    [Token(Token = "0x200394F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass310_0<TWindow, TContext>
        where TWindow : Window<TContext>, IShowable
        where TContext : WindowContext, new()
    {
        [Token(Token = "0x401274E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401274F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WindowData windowData;

        [Token(Token = "0x4012750")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TContext context;

        [Token(Token = "0x4012751")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TWindow window;

        [Token(Token = "0x6015F38")]
        public _003C_003Ec__DisplayClass310_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F38 token=0x6015F38 RVA=unavailable");
        }

        [Token(Token = "0x6015F39")]
        internal void _003COpenWindow_003Eg__SelectedHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F39 token=0x6015F39 RVA=unavailable");
        }

        [Token(Token = "0x6015F3A")]
        internal void _003COpenWindow_003Eg__CloseHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3A token=0x6015F3A RVA=unavailable");
        }
    }

    [Token(Token = "0x2003950")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass316_0
    {
        [Token(Token = "0x4012752")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<CommoditiesToPurchase> source;

        [Token(Token = "0x4012753")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public DialogWindowContext context;

        [Token(Token = "0x6015F3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass316_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3B token=0x6015F3B RVA=0x6C2000");
        }

        [Token(Token = "0x6015F3C")]
        [Address(RVA = "0x15B2220", Offset = "0x15B0C20", VA = "0x1815B2220")]
        internal void _003CSelectHandoverExchangeableItemsAsync_003Eg__DeclineHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3C token=0x6015F3C RVA=0x15B2220");
        }
    }

    [Token(Token = "0x2003951")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass318_0
    {
        [Token(Token = "0x4012754")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012755")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string title;

        [Token(Token = "0x4012756")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string message;

        [Token(Token = "0x4012757")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string imageUrl;

        [Token(Token = "0x4012758")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float time;

        [Token(Token = "0x6015F3D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass318_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3D token=0x6015F3D RVA=0x6C2000");
        }

        [Token(Token = "0x6015F3E")]
        [Address(RVA = "0x15B2310", Offset = "0x15B0D10", VA = "0x1815B2310")]
        internal DialogWindowContext _003CShowDelayTypeWindow_003Eg__ShowWindow_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3E token=0x6015F3E RVA=0x15B2310");
        }
    }

    [Token(Token = "0x2003952")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass328_0<TContext>
        where TContext : WindowContext, new()
    {
        [Token(Token = "0x4012759")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401275A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public WindowData windowData;

        [Token(Token = "0x401275B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TContext windowContext;

        [Token(Token = "0x401275C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Window<TContext> window;

        [Token(Token = "0x6015F3F")]
        public _003C_003Ec__DisplayClass328_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F3F token=0x6015F3F RVA=unavailable");
        }

        [Token(Token = "0x6015F40")]
        internal void _003CRegisterWindow_003Eg__SelectedHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F40 token=0x6015F40 RVA=unavailable");
        }

        [Token(Token = "0x6015F41")]
        internal void _003CRegisterWindow_003Eg__CloseHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F41 token=0x6015F41 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003953")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x401275D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TagComponent tagComponent;

        [Token(Token = "0x401275E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F42")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F42 token=0x6015F42 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F43")]
        [Address(RVA = "0x15B23C0", Offset = "0x15B0DC0", VA = "0x1815B23C0")]
        internal EditTagWindowContext _003CEditTag_003Eb__0(EditTagWindow window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F43 token=0x6015F43 RVA=0x15B23C0");
        }

        [Token(Token = "0x6015F44")]
        [Address(RVA = "0x15B26B0", Offset = "0x15B10B0", VA = "0x1815B26B0")]
        internal void _003CEditTag_003Eg__SaveHandler_007C1(string tagName, int tagColor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F44 token=0x6015F44 RVA=0x15B26B0");
        }
    }

    [Token(Token = "0x2003954")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_1
    {
        [Token(Token = "0x401275F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EditTagWindowContext context;

        [Token(Token = "0x4012760")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015F45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F45 token=0x6015F45 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F46")]
        [Address(RVA = "0x15B2890", Offset = "0x15B1290", VA = "0x1815B2890")]
        internal void _003CEditTag_003Eg__CloseHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F46 token=0x6015F46 RVA=0x15B2890");
        }
    }

    [Token(Token = "0x2003955")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x4012761")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemContext itemContext;

        [Token(Token = "0x4012762")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F47")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F47 token=0x6015F47 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F48")]
        [Address(RVA = "0x15B2A70", Offset = "0x15B1470", VA = "0x1815B2A70")]
        internal WindowContext _003COpenInsuranceWindow_003Eb__0(InsuranceWindow window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F48 token=0x6015F48 RVA=0x15B2A70");
        }
    }

    [Token(Token = "0x2003956")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x4012763")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RepairController repairController;

        [Token(Token = "0x4012764")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemContext itemContext;

        [Token(Token = "0x4012765")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F49")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F49 token=0x6015F49 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F4A")]
        [Address(RVA = "0x15B2B70", Offset = "0x15B1570", VA = "0x1815B2B70")]
        internal WindowContext _003COpenRepairWindow_003Eb__0(RepairWindow window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4A token=0x6015F4A RVA=0x15B2B70");
        }
    }

    [Token(Token = "0x2003957")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4012766")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012767")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int maxUsableAmount;

        [Token(Token = "0x4012768")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IHealthController healthController;

        [Token(Token = "0x4012769")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FoodDrink foodDrink;

        [Token(Token = "0x401276A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int maxValue;

        [Token(Token = "0x6015F4B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4B token=0x6015F4B RVA=0x6C2000");
        }

        [Token(Token = "0x6015F4C")]
        [Address(RVA = "0x15B2C00", Offset = "0x15B1600", VA = "0x1815B2C00")]
        internal void _003CShowSplitMenuDialog_003Eb__0(int amount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4C token=0x6015F4C RVA=0x15B2C00");
        }

        [Token(Token = "0x6015F4D")]
        [Address(RVA = "0x15B2CF0", Offset = "0x15B16F0", VA = "0x1815B2CF0")]
        internal void _003CShowSplitMenuDialog_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4D token=0x6015F4D RVA=0x15B2CF0");
        }
    }

    [Token(Token = "0x2003958")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0
    {
        [Token(Token = "0x401276B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CompoundItem item;

        [Token(Token = "0x401276C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemContext itemContext;

        [Token(Token = "0x401276D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x6015F4E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4E token=0x6015F4E RVA=0x6C2000");
        }

        [Token(Token = "0x6015F4F")]
        [Address(RVA = "0x15B2D30", Offset = "0x15B1730", VA = "0x1815B2D30")]
        internal GridWindowContext _003COpenItem_003Eb__0(GridWindow window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F4F token=0x6015F4F RVA=0x15B2D30");
        }
    }

    [Token(Token = "0x2003959")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_1
    {
        [Token(Token = "0x401276E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GridWindowContext context;

        [Token(Token = "0x401276F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass51_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015F50")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F50 token=0x6015F50 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F51")]
        [Address(RVA = "0x15B2F80", Offset = "0x15B1980", VA = "0x1815B2F80")]
        internal void _003COpenItem_003Eg__SelectedHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F51 token=0x6015F51 RVA=0x15B2F80");
        }

        [Token(Token = "0x6015F52")]
        [Address(RVA = "0x15B2FE0", Offset = "0x15B19E0", VA = "0x1815B2FE0")]
        internal void _003COpenItem_003Eg__CloseHandler_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F52 token=0x6015F52 RVA=0x15B2FE0");
        }
    }

    [Token(Token = "0x200395A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x4012770")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012771")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Magazine foundMagazine;

        [Token(Token = "0x4012772")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemAddress magSlotAddress;

        [Token(Token = "0x6015F53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F53 token=0x6015F53 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F54")]
        [Address(RVA = "0x15B30C0", Offset = "0x15B1AC0", VA = "0x1815B30C0")]
        internal void _003CReloadWeapon_003Eb__3(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F54 token=0x6015F54 RVA=0x15B30C0");
        }
    }

    [Token(Token = "0x200395B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_1
    {
        [Token(Token = "0x4012773")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Magazine currentMagazine;

        [Token(Token = "0x6015F55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F55 token=0x6015F55 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F56")]
        [Address(RVA = "0x76C310", Offset = "0x76AD10", VA = "0x18076C310")]
        internal GridItemAddress _003CReloadWeapon_003Eb__0(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F56 token=0x6015F56 RVA=0x76C310");
        }
    }

    [Token(Token = "0x200395C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x4012774")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012775")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Mod mod;

        [Token(Token = "0x4012776")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<Slot, bool> _003C_003E9__2;

        [Token(Token = "0x6015F57")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F57 token=0x6015F57 RVA=0x6C2000");
        }

        [Token(Token = "0x6015F58")]
        [Address(RVA = "0x15B3250", Offset = "0x15B1C50", VA = "0x1815B3250")]
        internal bool _003CInstallMod_003Eb__0(Weapon weapon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F58 token=0x6015F58 RVA=0x15B3250");
        }

        [Token(Token = "0x6015F59")]
        [Address(RVA = "0x15B3290", Offset = "0x15B1C90", VA = "0x1815B3290")]
        internal bool _003CInstallMod_003Eb__2(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F59 token=0x6015F59 RVA=0x15B3290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200395D")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass65_0
    {
        [Token(Token = "0x4012777")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012778")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Slot magazineSlot;

        [Token(Token = "0x4012779")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Magazine best;

        [Token(Token = "0x401277A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool bestUnlocked;

        [Token(Token = "0x401277B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int bestCount;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200395E")]
    [CompilerGenerated]
    private struct _003CApplyMagPreset_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x401277C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401277D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Option> _003C_003Et__builder;

        [Token(Token = "0x401277E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MagPreset preset;

        [Token(Token = "0x401277F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IReadOnlyCollection<Magazine> magazines;

        [Token(Token = "0x4012780")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012781")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Option _003CapplyResult_003E5__2;

        [Token(Token = "0x4012782")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Option> _003C_003Eu__1;

        [Token(Token = "0x4012783")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6015F5A")]
        [Address(RVA = "0x15B32F0", Offset = "0x15B1CF0", VA = "0x1815B32F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5A token=0x6015F5A RVA=0x15B32F0");
        }

        [Token(Token = "0x6015F5B")]
        [Address(RVA = "0x15B3830", Offset = "0x15B2230", VA = "0x1815B3830", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5B token=0x6015F5B RVA=0x15B3830");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200395F")]
    [CompilerGenerated]
    private struct _003CDisassemble_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x4012784")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012785")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012786")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012787")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemContext itemContext;

        [Token(Token = "0x4012788")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<OperationResult>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4012789")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F5C")]
        [Address(RVA = "0x15B38A0", Offset = "0x15B22A0", VA = "0x1815B38A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5C token=0x6015F5C RVA=0x15B38A0");
        }

        [Token(Token = "0x6015F5D")]
        [Address(RVA = "0x15B3DA0", Offset = "0x15B27A0", VA = "0x1815B3DA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5D token=0x6015F5D RVA=0x15B3DA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003960")]
    [CompilerGenerated]
    private struct _003CEquipItem_003Ed__48 : IAsyncStateMachine
    {
        [Token(Token = "0x401278A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401278B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401278C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401278D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x401278E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F5E")]
        [Address(RVA = "0x15B3E00", Offset = "0x15B2800", VA = "0x1815B3E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5E token=0x6015F5E RVA=0x15B3E00");
        }

        [Token(Token = "0x6015F5F")]
        [Address(RVA = "0x15B41D0", Offset = "0x15B2BD0", VA = "0x1815B41D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F5F token=0x6015F5F RVA=0x15B41D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003961")]
    [CompilerGenerated]
    private struct _003CInstallMod_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x401278F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012790")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012791")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x4012792")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemContext itemContext;

        [Token(Token = "0x4012793")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CompoundItem[] collections;

        [Token(Token = "0x4012794")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

        [Token(Token = "0x4012795")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<Slot> _003C_003E7__wrap1;

        [Token(Token = "0x4012796")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F60")]
        [Address(RVA = "0x15B4230", Offset = "0x15B2C30", VA = "0x1815B4230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F60 token=0x6015F60 RVA=0x15B4230");
        }

        [Token(Token = "0x6015F61")]
        [Address(RVA = "0x15B5330", Offset = "0x15B3D30", VA = "0x1815B5330", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F61 token=0x6015F61 RVA=0x15B5330");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003962")]
    [CompilerGenerated]
    private struct _003CLoadAmmoByType_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4012797")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012798")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012799")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Magazine magazine;

        [Token(Token = "0x401279A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x401279B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string ammoTemplateId;

        [Token(Token = "0x401279C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action callback;

        [Token(Token = "0x401279D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015F62")]
        [Address(RVA = "0x15B5390", Offset = "0x15B3D90", VA = "0x1815B5390", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F62 token=0x6015F62 RVA=0x15B5390");
        }

        [Token(Token = "0x6015F63")]
        [Address(RVA = "0x15B5860", Offset = "0x15B4260", VA = "0x1815B5860", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F63 token=0x6015F63 RVA=0x15B5860");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003963")]
    [CompilerGenerated]
    private struct _003CLoadAmmoFromContainers_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x401279E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401279F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string ammoTemplateId;

        [Token(Token = "0x40127A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<IReadOnlyList<Ammo>, Task<bool>> loadStacks;

        [Token(Token = "0x40127A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

        [Token(Token = "0x40127A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action callback;

        [Token(Token = "0x40127A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6015F64")]
        [Address(RVA = "0x15B58C0", Offset = "0x15B42C0", VA = "0x1815B58C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F64 token=0x6015F64 RVA=0x15B58C0");
        }

        [Token(Token = "0x6015F65")]
        [Address(RVA = "0x15B5FF0", Offset = "0x15B49F0", VA = "0x1815B5FF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F65 token=0x6015F65 RVA=0x15B5FF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003964")]
    [CompilerGenerated]
    private struct _003CLoadBarrelByType_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x40127A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x40127A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string ammoTemplateId;

        [Token(Token = "0x40127AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action callback;

        [Token(Token = "0x40127AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

        [Token(Token = "0x40127AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015F66")]
        [Address(RVA = "0x15B6050", Offset = "0x15B4A50", VA = "0x1815B6050", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F66 token=0x6015F66 RVA=0x15B6050");
        }

        [Token(Token = "0x6015F67")]
        [Address(RVA = "0x15B6600", Offset = "0x15B5000", VA = "0x1815B6600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F67 token=0x6015F67 RVA=0x15B6600");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003965")]
    [CompilerGenerated]
    private struct _003CLoadWeapon_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x40127AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x40127B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CompoundItem[] collections;

        [Token(Token = "0x40127B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F68")]
        [Address(RVA = "0x15B6660", Offset = "0x15B5060", VA = "0x1815B6660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F68 token=0x6015F68 RVA=0x15B6660");
        }

        [Token(Token = "0x6015F69")]
        [Address(RVA = "0x15B6B40", Offset = "0x15B5540", VA = "0x1815B6B40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F69 token=0x6015F69 RVA=0x15B6B40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003966")]
    [CompilerGenerated]
    private struct _003CQuickMoveFromSortingTable_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x40127B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BackEndInventoryController controller;

        [Token(Token = "0x40127B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Option> _003C_003Eu__1;

        [Token(Token = "0x6015F6A")]
        [Address(RVA = "0x15B6BA0", Offset = "0x15B55A0", VA = "0x1815B6BA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6A token=0x6015F6A RVA=0x15B6BA0");
        }

        [Token(Token = "0x6015F6B")]
        [Address(RVA = "0x15B6F60", Offset = "0x15B5960", VA = "0x1815B6F60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6B token=0x6015F6B RVA=0x15B6F60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003967")]
    [CompilerGenerated]
    private struct _003CRunWithSound_003Ed__60 : IAsyncStateMachine
    {
        [Token(Token = "0x40127B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40127BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemController itemController;

        [Token(Token = "0x40127BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public OperationResult operationResult;

        [Token(Token = "0x40127BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Callback callback;

        [Token(Token = "0x40127BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Item item;

        [Token(Token = "0x40127BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F6C")]
        [Address(RVA = "0x15B6FC0", Offset = "0x15B59C0", VA = "0x1815B6FC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6C token=0x6015F6C RVA=0x15B6FC0");
        }

        [Token(Token = "0x6015F6D")]
        [Address(RVA = "0x15B72D0", Offset = "0x15B5CD0", VA = "0x1815B72D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6D token=0x6015F6D RVA=0x15B72D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003968")]
    [CompilerGenerated]
    private struct _003CSelectItem_003Ed__334 : IAsyncStateMachine
    {
        [Token(Token = "0x40127C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<(Item, bool)> _003C_003Et__builder;

        [Token(Token = "0x40127C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<Item> availableItems;

        [Token(Token = "0x40127C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<Item, string> getDetails;

        [Token(Token = "0x40127C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool showEmptyCell;

        [Token(Token = "0x40127C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public SelectingItemView itemTemplate;

        [Token(Token = "0x40127C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public RectTransform elementPosition;

        [Token(Token = "0x40127C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Vector2 offset;

        [Token(Token = "0x40127C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public EContextPriorDirection direction;

        [Token(Token = "0x40127CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<(Item, bool)> _003C_003Eu__1;

        [Token(Token = "0x6015F6E")]
        [Address(RVA = "0x15B7340", Offset = "0x15B5D40", VA = "0x1815B7340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6E token=0x6015F6E RVA=0x15B7340");
        }

        [Token(Token = "0x6015F6F")]
        [Address(RVA = "0x15B7660", Offset = "0x15B6060", VA = "0x1815B7660", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F6F token=0x6015F6F RVA=0x15B7660");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003969")]
    [CompilerGenerated]
    private struct _003CSetPinLockState_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x40127CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x40127CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EItemPinLockState state;

        [Token(Token = "0x40127D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F70")]
        [Address(RVA = "0x15B76D0", Offset = "0x15B60D0", VA = "0x1815B76D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F70 token=0x6015F70 RVA=0x15B76D0");
        }

        [Token(Token = "0x6015F71")]
        [Address(RVA = "0x15B7BD0", Offset = "0x15B65D0", VA = "0x1815B7BD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F71 token=0x6015F71 RVA=0x15B7BD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396A")]
    [CompilerGenerated]
    private struct _003CShowPlayerProfileScreen_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x40127D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<OtherPlayerProfileScreen.OtherPlayerProfileScreenController> _003C_003Et__builder;

        [Token(Token = "0x40127D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string accId;

        [Token(Token = "0x40127D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken? token;

        [Token(Token = "0x40127D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool isInRaid;

        [Token(Token = "0x40127D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EItemViewType viewType;

        [Token(Token = "0x40127D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<OtherPlayerProfileDescriptor>> _003C_003Eu__1;

        [Token(Token = "0x6015F72")]
        [Address(RVA = "0x15B7C30", Offset = "0x15B6630", VA = "0x1815B7C30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F72 token=0x6015F72 RVA=0x15B7C30");
        }

        [Token(Token = "0x6015F73")]
        [Address(RVA = "0x15B8240", Offset = "0x15B6C40", VA = "0x1815B8240", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F73 token=0x6015F73 RVA=0x15B8240");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396B")]
    [CompilerGenerated]
    private struct _003CThrowItem_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x40127D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x40127DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6015F74")]
        [Address(RVA = "0x15B82B0", Offset = "0x15B6CB0", VA = "0x1815B82B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F74 token=0x6015F74 RVA=0x15B82B0");
        }

        [Token(Token = "0x6015F75")]
        [Address(RVA = "0x15B8940", Offset = "0x15B7340", VA = "0x1815B8940", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F75 token=0x6015F75 RVA=0x15B8940");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396C")]
    [CompilerGenerated]
    private struct _003CTopUpItem_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x40127DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item targetItem;

        [Token(Token = "0x40127E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

        [Token(Token = "0x40127E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015F76")]
        [Address(RVA = "0x15B89A0", Offset = "0x15B73A0", VA = "0x1815B89A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F76 token=0x6015F76 RVA=0x15B89A0");
        }

        [Token(Token = "0x6015F77")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F77 token=0x6015F77 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396D")]
    [CompilerGenerated]
    private struct _003CUninstall_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x40127E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemContext itemContext;

        [Token(Token = "0x40127E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool putInStash;

        [Token(Token = "0x40127E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F78")]
        [Address(RVA = "0x15B9290", Offset = "0x15B7C90", VA = "0x1815B9290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F78 token=0x6015F78 RVA=0x15B9290");
        }

        [Token(Token = "0x6015F79")]
        [Address(RVA = "0x15B95C0", Offset = "0x15B7FC0", VA = "0x1815B95C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F79 token=0x6015F79 RVA=0x15B95C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396E")]
    [CompilerGenerated]
    private struct _003CUnloadAmmo_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x40127EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemContext itemContext;

        [Token(Token = "0x40127ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F7A")]
        [Address(RVA = "0x15B9620", Offset = "0x15B8020", VA = "0x1815B9620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7A token=0x6015F7A RVA=0x15B9620");
        }

        [Token(Token = "0x6015F7B")]
        [Address(RVA = "0x15B9F50", Offset = "0x15B8950", VA = "0x1815B9F50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7B token=0x6015F7B RVA=0x15B9F50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200396F")]
    [CompilerGenerated]
    private struct _003CUnloadWeapon_003Ed__53 : IAsyncStateMachine
    {
        [Token(Token = "0x40127EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40127F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x40127F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Magazine _003CmagModInWeapon_003E5__2;

        [Token(Token = "0x40127F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F7C")]
        [Address(RVA = "0x15B9FB0", Offset = "0x15B89B0", VA = "0x1815B9FB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7C token=0x6015F7C RVA=0x15B9FB0");
        }

        [Token(Token = "0x6015F7D")]
        [Address(RVA = "0x15BA6A0", Offset = "0x15B90A0", VA = "0x1815BA6A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7D token=0x6015F7D RVA=0x15BA6A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003970")]
    [CompilerGenerated]
    private struct _003CUnpackItem_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x40127F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40127F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40127F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ItemUiContext _003C_003E4__this;

        [Token(Token = "0x40127F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item targetItem;

        [Token(Token = "0x40127F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6015F7E")]
        [Address(RVA = "0x15BA700", Offset = "0x15B9100", VA = "0x1815BA700", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7E token=0x6015F7E RVA=0x15BA700");
        }

        [Token(Token = "0x6015F7F")]
        [Address(RVA = "0x15BAA40", Offset = "0x15B9440", VA = "0x1815BAA40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F7F token=0x6015F7F RVA=0x15BAA40");
        }
    }

    [Token(Token = "0x40126A7")]
    private const string MAG_PRESET_LOADING_COMPLETE = "MagPreset/LoadingComplete";

    [Token(Token = "0x40126A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<Weapon> m_OnShowWeaponBuilds;

    [Token(Token = "0x40126A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<EAreaType> m_OnOpenHideoutCrafts;

    [Token(Token = "0x40126AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [Header("Tooltips")]
    [SerializeField]
    private SimpleTooltip _simpleTooltip;

    [Token(Token = "0x40126AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ItemTooltip _itemTooltip;

    [Token(Token = "0x40126AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PriceTooltip _priceTooltip;

    [Token(Token = "0x40126AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SkillTooltip _skillTooltip;

    [Token(Token = "0x40126AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomizationOfferTooltip _customizationOfferTooltip;

    [Token(Token = "0x40126AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private MasteringTooltip _masteringTooltip;

    [Token(Token = "0x40126B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MultiLineTooltip _multiLineTooltip;

    [Token(Token = "0x40126B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CompoundTooltip _compoundTooltip;

    [Token(Token = "0x40126B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TaskRewardsTooltip _taskRewardsTooltip;

    [Token(Token = "0x40126B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TaskConditionsTooltip _taskConditionsTooltip;

    [Token(Token = "0x40126B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private AchievementGlobalProgressTooltip _achievementGlobalProgressTooltip;

    [Token(Token = "0x40126B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private LocationBlockedForPlayersTooltip _locationBlockedForPlayersTooltip;

    [Token(Token = "0x40126B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private ExpansionsTooltip _extensionsTooltip;

    [Token(Token = "0x40126B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TradingOfferTooltip _tradingOfferTooltip;

    [Token(Token = "0x40126B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [Header("Windows")]
    [SerializeField]
    private RepairWindow _repairWindowTemplate;

    [Token(Token = "0x40126B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private InsuranceWindow _insuranceWindowTemplate;

    [Token(Token = "0x40126BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CaptchaHandler _captchaHandler;

    [Token(Token = "0x40126BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private DelayTypeWindow _delayTypeWindow;

    [Token(Token = "0x40126BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TraderDialogConfirmationWindow _dialogChoiceConfirmationWindow;

    [Token(Token = "0x40126BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private SeasonalPersonalPerksConfirmationWindow _seasonalPersonalPerksConfirmationWindow;

    [Token(Token = "0x40126BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private BrowserWindow _browserWindow;

    [Token(Token = "0x40126BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private ItemsListWindow _itemsListWindow;

    [Token(Token = "0x40126C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private SplitDialog _splitDialogTemplate;

    [Token(Token = "0x40126C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private GridWindow _gridWindowTemplate;

    [Token(Token = "0x40126C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private EditTagWindow _editTagWindowTemplate;

    [Token(Token = "0x40126C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private StashSearchWindow _stashSearchWindow;

    [Token(Token = "0x40126C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private SortingTableWindow _sortingTableWindow;

    [Token(Token = "0x40126C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private EquipItemWindow _equipItemWindow;

    [Token(Token = "0x40126C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private PlayerEquipmentWindow _playerEquipmentWindow;

    [Token(Token = "0x40126C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private ClothingConfirmationWindow _clothingConfirmation;

    [Token(Token = "0x40126C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private InspectClothingWindow _clothingInspect;

    [Token(Token = "0x40126C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private AssembleBuildWindow _missingBuildItemsWindow;

    [Token(Token = "0x40126CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [SerializeField]
    private EditBuildNameWindow _editBuildNameWindow;

    [Token(Token = "0x40126CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [SerializeField]
    private MagPresetsWindow _magPresetWindow;

    [Token(Token = "0x40126CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private AcceptQuestChangeWindow _acceptQuestChangeWindow;

    [Token(Token = "0x40126CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    [SerializeField]
    private HandoverQuestItemsWindow _handoverQuestItemsWindow;

    [Token(Token = "0x40126CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    [SerializeField]
    private HandoverExchangeableItemsWindow _handoverItemsWindow;

    [Token(Token = "0x40126CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [SerializeField]
    private QuestItemsUnloadWindow _questItemsUnloadWindow;

    [Token(Token = "0x40126D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [SerializeField]
    private ReadNoteWindow _readNoteWindow;

    [Token(Token = "0x40126D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    [SerializeField]
    private AddOfferWindow _addOfferWindow;

    [Token(Token = "0x40126D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    [SerializeField]
    private RenewOfferWindow _renewOfferWindow;

    [Token(Token = "0x40126D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    [SerializeField]
    private RagfairFilterWindow _ragfairFilterWindow;

    [Token(Token = "0x40126D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    [SerializeField]
    private HandoverRagfairMoneyWindow _handoverRagfairMoneyWindow;

    [Token(Token = "0x40126D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [SerializeField]
    private GroupInviteWindow _groupInviteWindow;

    [Token(Token = "0x40126D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [SerializeField]
    private RaidInviteWindow _raidInviteWindow;

    [Token(Token = "0x40126D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    [SerializeField]
    private PlayersInviteWindow _playersInviteWindow;

    [Token(Token = "0x40126D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    [SerializeField]
    private InfoWindow _infoWindowTemplate;

    [Token(Token = "0x40126D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [SerializeField]
    private MessageWindow _messageWindow;

    [Token(Token = "0x40126DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [SerializeField]
    private MessageWindow _scrolledMessageWindow;

    [Token(Token = "0x40126DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [SerializeField]
    private BattlePassExchangeWindow _battlePassExchangeWindow;

    [Token(Token = "0x40126DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    [SerializeField]
    private BattlePassUniversalDocumentsHandoverWindow _battlePassUniversalDocumentsHandoverWindow;

    [Token(Token = "0x40126DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [Header("Other")]
    [SerializeField]
    private RectTransform _infoWindowsContainer;

    [Token(Token = "0x40126DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    [SerializeField]
    private WeaponPreviewPool _weaponPreviewPool;

    [Token(Token = "0x40126DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [SerializeField]
    private SelectItemContextMenu _selectItemMenu;

    [Token(Token = "0x40126E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x40126E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [SerializeField]
    private RectTransform _contextMenuArea;

    [Token(Token = "0x40126E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [SerializeField]
    public Transform DragLayer;

    [Token(Token = "0x40126E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [SerializeField]
    private SubtitlesAuthorityController _subtitlesAuthorityController;

    [Token(Token = "0x40126E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [SerializeField]
    private UiRecorderController _recorderUi;

    [Token(Token = "0x40126E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private Action<IHealthEffect> m_OnEffectsChange;

    [Token(Token = "0x40126E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [CompilerGenerated]
    private Action<bool> m_OnInventoryLocked;

    [Token(Token = "0x40126E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    private readonly HashSet<ItemContext> _registeredViews;

    [Token(Token = "0x40126E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    private DraggedItemView _draggedItemView;

    [Token(Token = "0x40126E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    private DragItemContext _dragItemContext;

    [Token(Token = "0x40126EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    private readonly Dictionary<EItemInfoButton, string> _contextMenuCustomNames;

    [Token(Token = "0x40126EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    private readonly Dictionary<ECommand, EBoundItem> _boundIndexes;

    [Token(Token = "0x40126EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    private readonly List<WindowData> _windows;

    [Token(Token = "0x40126ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    private ItemController _itemController;

    [Token(Token = "0x40126EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40126EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    private Profile _profile;

    [Token(Token = "0x40126F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private Inventory _inventory;

    [Token(Token = "0x40126F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private IHealthController _healthController;

    [Token(Token = "0x40126F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    private CompoundItem[] _rightPanelItem;

    [Token(Token = "0x40126F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    private CompoundItem _leftPanelItem;

    [Token(Token = "0x40126F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    private InsuranceCompany _insuranceCompany;

    [Token(Token = "0x40126F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    private RepairController _repairController;

    [Token(Token = "0x40126F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    private RagFair _ragfair;

    [Token(Token = "0x40126F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    private Trader _trader;

    [Token(Token = "0x40126F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    private InventoryEquipment _equipment;

    [Token(Token = "0x40126F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    private QuestController _questController;

    [Token(Token = "0x40126FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    private SplitDialog _splitDialog;

    [Token(Token = "0x40126FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    private ECursorResult _contextCursor;

    [Token(Token = "0x40126FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31C")]
    private bool _compatibilityCheck;

    [Token(Token = "0x40126FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    private readonly Queue<Func<WindowContext>> _windowQueue;

    [Token(Token = "0x40126FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    private WindowContext _lastOpenWindowContext;

    [Token(Token = "0x40126FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    private ContextInteractions<EItemInfoButton> _currentContextInteractions;

    [Token(Token = "0x4012700")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static ItemUiContext Instance__BackingField;

    [Token(Token = "0x4012701")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    [CompilerGenerated]
    private ItemContextInteractionsSwitcher ContextInteractionsSwitcher__BackingField;

    [Token(Token = "0x4012702")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    [CompilerGenerated]
    private IEftSession Session__BackingField;

    [Token(Token = "0x4012703")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    [CompilerGenerated]
    private IClientSession ClientSession__BackingField;

    [Token(Token = "0x4012704")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    [CompilerGenerated]
    private EItemUiContextType ContextType__BackingField;

    [Token(Token = "0x4012705")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x358")]
    [CompilerGenerated]
    private ItemContext CurrentItemContext__BackingField;

    [Token(Token = "0x4012706")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    private readonly BindableState<GridWindowContext> _currentPriorityGridWindowContext;

    [Token(Token = "0x4012707")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x368")]
    private CompoundItem _currentPriorityCompoundItem;

    [Token(Token = "0x170038CC")]
    public static ItemUiContext Instance
    {
        [Token(Token = "0x6015E82")]
        [Address(RVA = "0x15A6220", Offset = "0x15A4C20", VA = "0x1815A6220")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E82 token=0x6015E82 RVA=0x15A6220"); }
        [Token(Token = "0x6015E83")]
        [Address(RVA = "0x15A6260", Offset = "0x15A4C60", VA = "0x1815A6260")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E83 token=0x6015E83 RVA=0x15A6260"); }
    }

    [Token(Token = "0x170038CD")]
    public RectTransform ContextMenuArea
    {
        [Token(Token = "0x6015E84")]
        [Address(RVA = "0x80A2A0", Offset = "0x808CA0", VA = "0x18080A2A0")]
        get
        {
            // Reimplemented token=0x06015E84 nativeRVA=0x80A2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._contextMenuArea;
        }
    }

    [Token(Token = "0x170038CE")]
    public ItemContextInteractionsSwitcher ContextInteractionsSwitcher
    {
        [Token(Token = "0x6015E85")]
        [Address(RVA = "0x80AFC0", Offset = "0x8099C0", VA = "0x18080AFC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E85 nativeRVA=0x80AFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ContextInteractionsSwitcher__BackingField;
        }
        [Token(Token = "0x6015E86")]
        [Address(RVA = "0x80AFD0", Offset = "0x8099D0", VA = "0x18080AFD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E86 token=0x6015E86 RVA=0x80AFD0"); }
    }

    [Token(Token = "0x170038CF")]
    public IEftSession Session
    {
        [Token(Token = "0x6015E87")]
        [Address(RVA = "0x80B030", Offset = "0x809A30", VA = "0x18080B030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E87 nativeRVA=0x80B030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Session__BackingField;
        }
        [Token(Token = "0x6015E88")]
        [Address(RVA = "0x80B040", Offset = "0x809A40", VA = "0x18080B040")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E88 token=0x6015E88 RVA=0x80B040"); }
    }

    [Token(Token = "0x170038D0")]
    public IClientSession ClientSession
    {
        [Token(Token = "0x6015E89")]
        [Address(RVA = "0x80B0A0", Offset = "0x809AA0", VA = "0x18080B0A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E89 nativeRVA=0x80B0A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientSession__BackingField;
        }
        [Token(Token = "0x6015E8A")]
        [Address(RVA = "0x80B0B0", Offset = "0x809AB0", VA = "0x18080B0B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E8A token=0x6015E8A RVA=0x80B0B0"); }
    }

    [Token(Token = "0x170038D1")]
    public EItemUiContextType ContextType
    {
        [Token(Token = "0x6015E8B")]
        [Address(RVA = "0x10F35D0", Offset = "0x10F1FD0", VA = "0x1810F35D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E8B nativeRVA=0x10F35D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ContextType__BackingField;
        }
        [Token(Token = "0x6015E8C")]
        [Address(RVA = "0x15A6300", Offset = "0x15A4D00", VA = "0x1815A6300")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015E8C nativeRVA=0x15A6300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ContextType__BackingField = value;
        }
    }

    [Token(Token = "0x170038D2")]
    public QuestController QuestController
    {
        [Token(Token = "0x6015E8D")]
        [Address(RVA = "0x80AD20", Offset = "0x809720", VA = "0x18080AD20")]
        get
        {
            // Reimplemented token=0x06015E8D nativeRVA=0x80AD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._questController;
        }
    }

    [Token(Token = "0x170038D3")]
    public WishlistManager WishlistManager
    {
        [Token(Token = "0x6015E8E")]
        [Address(RVA = "0x15A6310", Offset = "0x15A4D10", VA = "0x1815A6310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E8E token=0x6015E8E RVA=0x15A6310"); }
    }

    [Token(Token = "0x170038D4")]
    public bool SortAvailable
    {
        [Token(Token = "0x6015E8F")]
        [Address(RVA = "0x15A6340", Offset = "0x15A4D40", VA = "0x1815A6340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E8F token=0x6015E8F RVA=0x15A6340"); }
    }

    [Token(Token = "0x170038D5")]
    public SplitDialog SplitDialog
    {
        [Token(Token = "0x6015E90")]
        [Address(RVA = "0x15A6360", Offset = "0x15A4D60", VA = "0x1815A6360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E90 token=0x6015E90 RVA=0x15A6360"); }
    }

    [Token(Token = "0x170038D6")]
    private ItemContext CurrentItemContext
    {
        [Token(Token = "0x6015E91")]
        [Address(RVA = "0x80B180", Offset = "0x809B80", VA = "0x18080B180")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015E91 nativeRVA=0x80B180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentItemContext__BackingField;
        }
        [Token(Token = "0x6015E92")]
        [Address(RVA = "0x80B190", Offset = "0x809B90", VA = "0x18080B190")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E92 token=0x6015E92 RVA=0x80B190"); }
    }

    [Token(Token = "0x170038D7")]
    public SimpleContextMenu ContextMenu
    {
        [Token(Token = "0x6015E93")]
        [Address(RVA = "0x80A230", Offset = "0x808C30", VA = "0x18080A230")]
        get
        {
            // Reimplemented token=0x06015E93 nativeRVA=0x80A230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._contextMenu;
        }
    }

    [Token(Token = "0x170038D8")]
    public WeaponPreviewPool WeaponPreviewPool
    {
        [Token(Token = "0x6015E94")]
        [Address(RVA = "0x80A150", Offset = "0x808B50", VA = "0x18080A150")]
        get
        {
            // Reimplemented token=0x06015E94 nativeRVA=0x80A150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponPreviewPool;
        }
    }

    [Token(Token = "0x170038D9")]
    public SimpleTooltip Tooltip
    {
        [Token(Token = "0x6015E95")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06015E95 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._simpleTooltip;
        }
    }

    [Token(Token = "0x170038DA")]
    public ItemTooltip ItemTooltip
    {
        [Token(Token = "0x6015E96")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x06015E96 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemTooltip;
        }
    }

    [Token(Token = "0x170038DB")]
    public PriceTooltip PriceTooltip
    {
        [Token(Token = "0x6015E97")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x06015E97 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._priceTooltip;
        }
    }

    [Token(Token = "0x170038DC")]
    public ItemsListWindow ItemsListWindow
    {
        [Token(Token = "0x6015E98")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        get
        {
            // Reimplemented token=0x06015E98 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemsListWindow;
        }
    }

    [Token(Token = "0x170038DD")]
    public SkillTooltip SkillTooltip
    {
        [Token(Token = "0x6015E99")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get
        {
            // Reimplemented token=0x06015E99 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._skillTooltip;
        }
    }

    [Token(Token = "0x170038DE")]
    public CustomizationOfferTooltip CustomizationOfferTooltip
    {
        [Token(Token = "0x6015E9A")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x06015E9A nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._customizationOfferTooltip;
        }
    }

    [Token(Token = "0x170038DF")]
    public MasteringTooltip MasteringTooltip
    {
        [Token(Token = "0x6015E9B")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x06015E9B nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._masteringTooltip;
        }
    }

    [Token(Token = "0x170038E0")]
    public MultiLineTooltip MultiLineTooltip
    {
        [Token(Token = "0x6015E9C")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x06015E9C nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._multiLineTooltip;
        }
    }

    [Token(Token = "0x170038E1")]
    public CompoundTooltip CompoundTooltip
    {
        [Token(Token = "0x6015E9D")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get
        {
            // Reimplemented token=0x06015E9D nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._compoundTooltip;
        }
    }

    [Token(Token = "0x170038E2")]
    public TaskRewardsTooltip TaskRewardsTooltip
    {
        [Token(Token = "0x6015E9E")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x06015E9E nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._taskRewardsTooltip;
        }
    }

    [Token(Token = "0x170038E3")]
    public TaskConditionsTooltip TaskConditionsTooltip
    {
        [Token(Token = "0x6015E9F")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        get
        {
            // Reimplemented token=0x06015E9F nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._taskConditionsTooltip;
        }
    }

    [Token(Token = "0x170038E4")]
    public AchievementGlobalProgressTooltip AchievementGlobalProgressTooltip
    {
        [Token(Token = "0x6015EA0")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        get
        {
            // Reimplemented token=0x06015EA0 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._achievementGlobalProgressTooltip;
        }
    }

    [Token(Token = "0x170038E5")]
    public LocationBlockedForPlayersTooltip LocationBlockedForPlayersTooltip
    {
        [Token(Token = "0x6015EA1")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        get
        {
            // Reimplemented token=0x06015EA1 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._locationBlockedForPlayersTooltip;
        }
    }

    [Token(Token = "0x170038E6")]
    public ExpansionsTooltip ExtensionsTooltip
    {
        [Token(Token = "0x6015EA2")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        get
        {
            // Reimplemented token=0x06015EA2 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._extensionsTooltip;
        }
    }

    [Token(Token = "0x170038E7")]
    public TradingOfferTooltip TradingOfferTooltip
    {
        [Token(Token = "0x6015EA3")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x06015EA3 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tradingOfferTooltip;
        }
    }

    [Token(Token = "0x170038E8")]
    public HandoverExchangeableItemsWindow HandoverItemsWindow
    {
        [Token(Token = "0x6015EA4")]
        [Address(RVA = "0x7E2DB0", Offset = "0x7E17B0", VA = "0x1807E2DB0")]
        get
        {
            // Reimplemented token=0x06015EA4 nativeRVA=0x7E2DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handoverItemsWindow;
        }
    }

    [Token(Token = "0x170038E9")]
    public HandoverQuestItemsWindow HandoverQuestItemsWindow
    {
        [Token(Token = "0x6015EA5")]
        [Address(RVA = "0x760E80", Offset = "0x75F880", VA = "0x180760E80")]
        get
        {
            // Reimplemented token=0x06015EA5 nativeRVA=0x760E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handoverQuestItemsWindow;
        }
    }

    [Token(Token = "0x170038EA")]
    public RagfairFilterWindow RagfairFilterWindow
    {
        [Token(Token = "0x6015EA6")]
        [Address(RVA = "0x809C80", Offset = "0x808680", VA = "0x180809C80")]
        get
        {
            // Reimplemented token=0x06015EA6 nativeRVA=0x809C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ragfairFilterWindow;
        }
    }

    [Token(Token = "0x170038EB")]
    public RenewOfferWindow RenewOfferWindow
    {
        [Token(Token = "0x6015EA7")]
        [Address(RVA = "0x72C9E0", Offset = "0x72B3E0", VA = "0x18072C9E0")]
        get
        {
            // Reimplemented token=0x06015EA7 nativeRVA=0x72C9E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renewOfferWindow;
        }
    }

    [Token(Token = "0x170038EC")]
    public HandoverRagfairMoneyWindow HandoverRagfairMoneyWindow
    {
        [Token(Token = "0x6015EA8")]
        [Address(RVA = "0x809CF0", Offset = "0x8086F0", VA = "0x180809CF0")]
        get
        {
            // Reimplemented token=0x06015EA8 nativeRVA=0x809CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handoverRagfairMoneyWindow;
        }
    }

    [Token(Token = "0x170038ED")]
    public PlayerRecorderController RecorderController
    {
        [Token(Token = "0x6015EA9")]
        [Address(RVA = "0x15A64E0", Offset = "0x15A4EE0", VA = "0x1815A64E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EA9 token=0x6015EA9 RVA=0x15A64E0"); }
    }

    [Token(Token = "0x170038EE")]
    public SubtitlesAuthorityController SubtitlesController
    {
        [Token(Token = "0x6015EAA")]
        [Address(RVA = "0x80A380", Offset = "0x808D80", VA = "0x18080A380")]
        get
        {
            // Reimplemented token=0x06015EAA nativeRVA=0x80A380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._subtitlesAuthorityController;
        }
    }

    [Token(Token = "0x170038EF")]
    public BrowserWindow BrowserWindow
    {
        [Token(Token = "0x6015EAB")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        get
        {
            // Reimplemented token=0x06015EAB nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._browserWindow;
        }
    }

    [Token(Token = "0x170038F0")]
    public bool MessageWindowActive
    {
        [Token(Token = "0x6015EAC")]
        [Address(RVA = "0x15A6510", Offset = "0x15A4F10", VA = "0x1815A6510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EAC token=0x6015EAC RVA=0x15A6510"); }
    }

    [Token(Token = "0x170038F1")]
    private bool ScrolledMessageWindowActive
    {
        [Token(Token = "0x6015EAD")]
        [Address(RVA = "0x15A65C0", Offset = "0x15A4FC0", VA = "0x1815A65C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EAD token=0x6015EAD RVA=0x15A65C0"); }
    }

    [Token(Token = "0x170038F2")]
    private Handbook Handbook
    {
        [Token(Token = "0x6015EAE")]
        [Address(RVA = "0x15A6670", Offset = "0x15A5070", VA = "0x1815A6670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EAE token=0x6015EAE RVA=0x15A6670"); }
    }

    [Token(Token = "0x170038F3")]
    private SettingsManager SettingsManager
    {
        [Token(Token = "0x6015EAF")]
        [Address(RVA = "0x15A66D0", Offset = "0x15A50D0", VA = "0x1815A66D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EAF token=0x6015EAF RVA=0x15A66D0"); }
    }

    [Token(Token = "0x170038F4")]
    private CompoundItem[] PlayerCollections
    {
        [Token(Token = "0x6015EB0")]
        [Address(RVA = "0x15A6730", Offset = "0x15A5130", VA = "0x1815A6730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB0 token=0x6015EB0 RVA=0x15A6730"); }
    }

    [Token(Token = "0x170038F5")]
    private GameSettingsGroup.EPriorityWindowMode CurrentPriorityGridWindowMode
    {
        [Token(Token = "0x6015EB1")]
        [Address(RVA = "0x15A68C0", Offset = "0x15A52C0", VA = "0x1815A68C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB1 token=0x6015EB1 RVA=0x15A68C0"); }
    }

    [Token(Token = "0x170038F6")]
    private CompoundItem[] PlayerStash
    {
        [Token(Token = "0x6015EB2")]
        [Address(RVA = "0x15A69D0", Offset = "0x15A53D0", VA = "0x1815A69D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB2 token=0x6015EB2 RVA=0x15A69D0"); }
    }

    [Token(Token = "0x170038F7")]
    public IBindable<GridWindowContext> CurrentPriorityGridWindowContext
    {
        [Token(Token = "0x6015EB3")]
        [Address(RVA = "0x80B1F0", Offset = "0x809BF0", VA = "0x18080B1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB3 token=0x6015EB3 RVA=0x80B1F0"); }
    }

    [Token(Token = "0x170038F8")]
    private GridWindowContext CurrentPriorityGridWindowContextValue
    {
        [Token(Token = "0x6015EB4")]
        [Address(RVA = "0x15A6A50", Offset = "0x15A5450", VA = "0x1815A6A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB4 token=0x6015EB4 RVA=0x15A6A50"); }
    }

    [Token(Token = "0x170038F9")]
    public CaptchaHandler CaptchaHandler
    {
        [Token(Token = "0x6015EC5")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        get
        {
            // Reimplemented token=0x06015EC5 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._captchaHandler;
        }
    }

    [Token(Token = "0x170038FA")]
    public bool UseLobbyLogicForRecorder
    {
        [Token(Token = "0x6015EDB")]
        [Address(RVA = "0x15AB620", Offset = "0x15AA020", VA = "0x1815AB620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDB token=0x6015EDB RVA=0x15AB620"); }
    }

    [Token(Token = "0x14000463")]
    public event Action<Weapon> OnShowWeaponBuilds
    {
        [Token(Token = "0x6015E3B")]
        [Address(RVA = "0x159AF40", Offset = "0x1599940", VA = "0x18159AF40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3B token=0x6015E3B RVA=0x159AF40"); }
        [Token(Token = "0x6015E3C")]
        [Address(RVA = "0x159B060", Offset = "0x1599A60", VA = "0x18159B060")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3C token=0x6015E3C RVA=0x159B060"); }
    }

    [Token(Token = "0x14000464")]
    public event Action<EAreaType> OnOpenHideoutCrafts
    {
        [Token(Token = "0x6015E3D")]
        [Address(RVA = "0x159B180", Offset = "0x1599B80", VA = "0x18159B180")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3D token=0x6015E3D RVA=0x159B180"); }
        [Token(Token = "0x6015E3E")]
        [Address(RVA = "0x159B2A0", Offset = "0x1599CA0", VA = "0x18159B2A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3E token=0x6015E3E RVA=0x159B2A0"); }
    }

    [Token(Token = "0x14000465")]
    public event Action<IHealthEffect> OnEffectsChange
    {
        [Token(Token = "0x6015E7E")]
        [Address(RVA = "0x15A5DA0", Offset = "0x15A47A0", VA = "0x1815A5DA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7E token=0x6015E7E RVA=0x15A5DA0"); }
        [Token(Token = "0x6015E7F")]
        [Address(RVA = "0x15A5EC0", Offset = "0x15A48C0", VA = "0x1815A5EC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7F token=0x6015E7F RVA=0x15A5EC0"); }
    }

    [Token(Token = "0x14000466")]
    public event Action<bool> OnInventoryLocked
    {
        [Token(Token = "0x6015E80")]
        [Address(RVA = "0x15A5FE0", Offset = "0x15A49E0", VA = "0x1815A5FE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E80 token=0x6015E80 RVA=0x15A5FE0"); }
        [Token(Token = "0x6015E81")]
        [Address(RVA = "0x15A6100", Offset = "0x15A4B00", VA = "0x1815A6100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E81 token=0x6015E81 RVA=0x15A6100"); }
    }

    [Token(Token = "0x6015E3F")]
    [Address(RVA = "0x159B3C0", Offset = "0x1599DC0", VA = "0x18159B3C0")]
    public void OpenHideoutArea(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E3F token=0x6015E3F RVA=0x159B3C0");
    }

    [Token(Token = "0x6015E40")]
    [Address(RVA = "0x159B3E0", Offset = "0x1599DE0", VA = "0x18159B3E0")]
    [AsyncStateMachine(typeof(_003CApplyMagPreset_003Ed__8))]
    public Task<Option> ApplyMagPreset(MagPreset preset, IReadOnlyCollection<Magazine> magazines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E40 token=0x6015E40 RVA=0x159B3E0");
    }

    [Token(Token = "0x6015E41")]
    [Address(RVA = "0x159B630", Offset = "0x159A030", VA = "0x18159B630")]
    [AsyncStateMachine(typeof(_003CShowPlayerProfileScreen_003Ed__9))]
    public Task<OtherPlayerProfileScreen.OtherPlayerProfileScreenController> ShowPlayerProfileScreen(
        string accId,
        [Optional] [DefaultParameterValue(25)] EItemViewType viewType,
        [Optional] [DefaultParameterValue(false)] bool isInRaid,
        [Optional] CancellationToken? token
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E41 token=0x6015E41 RVA=0x159B630");
    }

    [Token(Token = "0x6015E42")]
    [Address(RVA = "0x159B8C0", Offset = "0x159A2C0", VA = "0x18159B8C0")]
    public void Inspect(ItemContext itemContext, ContextInteractions<EItemInfoButton> contextInteractions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E42 token=0x6015E42 RVA=0x159B8C0");
    }

    [Token(Token = "0x6015E43")]
    [Address(RVA = "0x159BBA0", Offset = "0x159A5A0", VA = "0x18159BBA0")]
    public Dictionary<string, int> FindCompatibleAmmo(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E43 token=0x6015E43 RVA=0x159BBA0");
    }

    [Token(Token = "0x6015E44")]
    [Address(RVA = "0x159BCB0", Offset = "0x159A6B0", VA = "0x18159BCB0")]
    public Dictionary<string, int> FindCompatibleAmmo(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E44 token=0x6015E44 RVA=0x159BCB0");
    }

    [Token(Token = "0x6015E45")]
    [Address(RVA = "0x159BDF0", Offset = "0x159A7F0", VA = "0x18159BDF0")]
    private Dictionary<string, int> CollectCompatibleAmmo(Func<Ammo, bool> compatible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E45 token=0x6015E45 RVA=0x159BDF0");
    }

    [Token(Token = "0x6015E46")]
    [Address(RVA = "0x159C330", Offset = "0x159AD30", VA = "0x18159C330")]
    private bool IsAvailable(Item ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E46 token=0x6015E46 RVA=0x159C330");
    }

    [Token(Token = "0x6015E47")]
    [Address(RVA = "0x159C3E0", Offset = "0x159ADE0", VA = "0x18159C3E0")]
    private static int CompareAmmoForLoad(Ammo left, Ammo right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E47 token=0x6015E47 RVA=0x159C3E0");
    }

    [Token(Token = "0x6015E48")]
    [Address(RVA = "0x159C4C0", Offset = "0x159AEC0", VA = "0x18159C4C0")]
    [AsyncStateMachine(typeof(_003CLoadAmmoByType_003Ed__16))]
    public Task LoadAmmoByType(Magazine magazine, string ammoTemplateId, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E48 token=0x6015E48 RVA=0x159C4C0");
    }

    [Token(Token = "0x6015E49")]
    [Address(RVA = "0x159C790", Offset = "0x159B190", VA = "0x18159C790")]
    [AsyncStateMachine(typeof(_003CLoadBarrelByType_003Ed__17))]
    public Task LoadBarrelByType(Weapon weapon, string ammoTemplateId, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E49 token=0x6015E49 RVA=0x159C790");
    }

    [Token(Token = "0x6015E4A")]
    [Address(RVA = "0x159CA60", Offset = "0x159B460", VA = "0x18159CA60")]
    [AsyncStateMachine(typeof(_003CLoadAmmoFromContainers_003Ed__18))]
    private Task LoadAmmoFromContainers(string ammoTemplateId, Func<IReadOnlyList<Ammo>, Task<bool>> loadStacks, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4A token=0x6015E4A RVA=0x159CA60");
    }

    [Token(Token = "0x6015E4B")]
    [Address(RVA = "0x159CD40", Offset = "0x159B740", VA = "0x18159CD40")]
    public void CheckMagazine(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4B token=0x6015E4B RVA=0x159CD40");
    }

    [Token(Token = "0x6015E4C")]
    [Address(RVA = "0x159CE80", Offset = "0x159B880", VA = "0x18159CE80")]
    [AsyncStateMachine(typeof(_003CTopUpItem_003Ed__20))]
    public void TopUpItem(Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4C token=0x6015E4C RVA=0x159CE80");
    }

    [Token(Token = "0x6015E4D")]
    [Address(RVA = "0x159D0A0", Offset = "0x159BAA0", VA = "0x18159D0A0")]
    [AsyncStateMachine(typeof(_003CUnpackItem_003Ed__21))]
    public Task<IResult> UnpackItem(Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4D token=0x6015E4D RVA=0x159D0A0");
    }

    [Token(Token = "0x6015E4E")]
    [Address(RVA = "0x159D280", Offset = "0x159BC80", VA = "0x18159D280")]
    public bool HasSourcesForTopUp(Item targetItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4E token=0x6015E4E RVA=0x159D280");
    }

    [Token(Token = "0x6015E4F")]
    [Address(RVA = "0x159D490", Offset = "0x159BE90", VA = "0x18159D490")]
    public void Examine(Item item, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E4F token=0x6015E4F RVA=0x159D490");
    }

    [Token(Token = "0x6015E50")]
    [Address(RVA = "0x159D620", Offset = "0x159C020", VA = "0x18159D620")]
    public void ExternalRagfairSearch(RagfairSearch ragfairSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E50 token=0x6015E50 RVA=0x159D620");
    }

    [Token(Token = "0x6015E51")]
    [Address(RVA = "0x159D6A0", Offset = "0x159C0A0", VA = "0x18159D6A0")]
    public void AddToWishList(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E51 token=0x6015E51 RVA=0x159D6A0");
    }

    [Token(Token = "0x6015E52")]
    [Address(RVA = "0x159D9C0", Offset = "0x159C3C0", VA = "0x18159D9C0")]
    public void RemoveFromWishList(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E52 token=0x6015E52 RVA=0x159D9C0");
    }

    [Token(Token = "0x6015E53")]
    [Address(RVA = "0x159DB30", Offset = "0x159C530", VA = "0x18159DB30")]
    public void AddToFavorites(Item item, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E53 token=0x6015E53 RVA=0x159DB30");
    }

    [Token(Token = "0x6015E54")]
    [Address(RVA = "0x159DD60", Offset = "0x159C760", VA = "0x18159DD60")]
    public void RemoveFromFavorites(Item item, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E54 token=0x6015E54 RVA=0x159DD60");
    }

    [Token(Token = "0x6015E55")]
    [Address(RVA = "0x159DDC0", Offset = "0x159C7C0", VA = "0x18159DDC0")]
    public bool IsInFavoritesList(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E55 token=0x6015E55 RVA=0x159DDC0");
    }

    [Token(Token = "0x6015E56")]
    [Address(RVA = "0x159DEA0", Offset = "0x159C8A0", VA = "0x18159DEA0")]
    public void EditWeaponBuild(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E56 token=0x6015E56 RVA=0x159DEA0");
    }

    [Token(Token = "0x6015E57")]
    [Address(RVA = "0x159DEC0", Offset = "0x159C8C0", VA = "0x18159DEC0")]
    public void Insure(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E57 token=0x6015E57 RVA=0x159DEC0");
    }

    [Token(Token = "0x6015E58")]
    [Address(RVA = "0x159DEF0", Offset = "0x159C8F0", VA = "0x18159DEF0")]
    public void Uncover(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E58 token=0x6015E58 RVA=0x159DEF0");
    }

    [Token(Token = "0x6015E59")]
    [Address(RVA = "0x159DF20", Offset = "0x159C920", VA = "0x18159DF20")]
    public void ModWeapon(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E59 token=0x6015E59 RVA=0x159DF20");
    }

    [Token(Token = "0x6015E5A")]
    [Address(RVA = "0x159E100", Offset = "0x159CB00", VA = "0x18159E100")]
    public void EditTag(ItemContext itemContext, TagComponent tagComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5A token=0x6015E5A RVA=0x159E100");
    }

    [Token(Token = "0x6015E5B")]
    [Address(RVA = "0x159E3A0", Offset = "0x159CDA0", VA = "0x18159E3A0")]
    [AsyncStateMachine(typeof(_003CSetPinLockState_003Ed__35))]
    public Task SetPinLockState(Item item, EItemPinLockState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5B token=0x6015E5B RVA=0x159E3A0");
    }

    [Token(Token = "0x6015E5C")]
    [Address(RVA = "0x159E5C0", Offset = "0x159CFC0", VA = "0x18159E5C0")]
    public void ResetTag(TagComponent tagComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5C token=0x6015E5C RVA=0x159E5C0");
    }

    [Token(Token = "0x6015E5D")]
    [Address(RVA = "0x159E720", Offset = "0x159D120", VA = "0x18159E720")]
    public Task<IResult> ToggleItem(TogglableComponent togglable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5D token=0x6015E5D RVA=0x159E720");
    }

    [Token(Token = "0x6015E5E")]
    [Address(RVA = "0x159E870", Offset = "0x159D270", VA = "0x18159E870")]
    [AsyncStateMachine(typeof(_003CThrowItem_003Ed__38))]
    public Task ThrowItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5E token=0x6015E5E RVA=0x159E870");
    }

    [Token(Token = "0x6015E5F")]
    [Address(RVA = "0x159EA70", Offset = "0x159D470", VA = "0x18159EA70")]
    private void BindItem(Item item, EBoundItem bindIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E5F token=0x6015E5F RVA=0x159EA70");
    }

    [Token(Token = "0x6015E60")]
    [Address(RVA = "0x159EBF0", Offset = "0x159D5F0", VA = "0x18159EBF0")]
    public void OpenInsuranceWindow(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E60 token=0x6015E60 RVA=0x159EBF0");
    }

    [Token(Token = "0x6015E61")]
    [Address(RVA = "0x159EE90", Offset = "0x159D890", VA = "0x18159EE90")]
    public void OpenRepairWindow(RepairController repairController, ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E61 token=0x6015E61 RVA=0x159EE90");
    }

    [Token(Token = "0x6015E62")]
    [Address(RVA = "0x159F0E0", Offset = "0x159DAE0", VA = "0x18159F0E0")]
    public void UseItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E62 token=0x6015E62 RVA=0x159F0E0");
    }

    [Token(Token = "0x6015E63")]
    [Address(RVA = "0x159F330", Offset = "0x159DD30", VA = "0x18159F330")]
    private OneAndList<EBodyPart> HealPriority(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E63 token=0x6015E63 RVA=0x159F330");
    }

    [Token(Token = "0x6015E64")]
    [Address(RVA = "0x159F490", Offset = "0x159DE90", VA = "0x18159F490")]
    public void UseAll(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E64 token=0x6015E64 RVA=0x159F490");
    }

    [Token(Token = "0x6015E65")]
    [Address(RVA = "0x159F540", Offset = "0x159DF40", VA = "0x18159F540")]
    public void HealAll(Meds meds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E65 token=0x6015E65 RVA=0x159F540");
    }

    [Token(Token = "0x6015E66")]
    [Address(RVA = "0x159F680", Offset = "0x159E080", VA = "0x18159F680")]
    [AsyncStateMachine(typeof(_003CUninstall_003Ed__46))]
    public Task Uninstall(ItemContext itemContext, bool putInStash = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E66 token=0x6015E66 RVA=0x159F680");
    }

    [Token(Token = "0x6015E67")]
    [Address(RVA = "0x159F8A0", Offset = "0x159E2A0", VA = "0x18159F8A0")]
    private void ShowSplitMenuDialog(IHealthController healthController, FoodDrink foodDrink)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E67 token=0x6015E67 RVA=0x159F8A0");
    }

    [Token(Token = "0x6015E68")]
    [Address(RVA = "0x159FC90", Offset = "0x159E690", VA = "0x18159FC90")]
    [AsyncStateMachine(typeof(_003CEquipItem_003Ed__48))]
    public Task EquipItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E68 token=0x6015E68 RVA=0x159FC90");
    }

    [Token(Token = "0x6015E69")]
    [Address(RVA = "0x159FE90", Offset = "0x159E890", VA = "0x18159FE90")]
    public void FoldItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E69 token=0x6015E69 RVA=0x159FE90");
    }

    [Token(Token = "0x6015E6A")]
    [Address(RVA = "0x15A0360", Offset = "0x159ED60", VA = "0x1815A0360")]
    public void RecodeItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6A token=0x6015E6A RVA=0x15A0360");
    }

    [Token(Token = "0x6015E6B")]
    [Address(RVA = "0x15A05E0", Offset = "0x159EFE0", VA = "0x1815A05E0")]
    public void OpenItem(CompoundItem item, ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6B token=0x6015E6B RVA=0x15A05E0");
    }

    [Token(Token = "0x6015E6C")]
    [Address(RVA = "0x15A0EB0", Offset = "0x159F8B0", VA = "0x1815A0EB0")]
    private bool TryExamineMalfunction(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6C token=0x6015E6C RVA=0x15A0EB0");
    }

    [Token(Token = "0x6015E6D")]
    [Address(RVA = "0x15A0F60", Offset = "0x159F960", VA = "0x1815A0F60")]
    [AsyncStateMachine(typeof(_003CUnloadWeapon_003Ed__53))]
    public Task UnloadWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6D token=0x6015E6D RVA=0x15A0F60");
    }

    [Token(Token = "0x6015E6E")]
    [Address(RVA = "0x15A1170", Offset = "0x159FB70", VA = "0x1815A1170")]
    public void ReloadWeapon(Weapon weapon, IEnumerable<CompoundItem> collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6E token=0x6015E6E RVA=0x15A1170");
    }

    [Token(Token = "0x6015E6F")]
    [Address(RVA = "0x15A19A0", Offset = "0x15A03A0", VA = "0x1815A19A0")]
    [AsyncStateMachine(typeof(_003CLoadWeapon_003Ed__55))]
    public Task LoadWeapon(Weapon weapon, CompoundItem[] collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E6F token=0x6015E6F RVA=0x15A19A0");
    }

    [Token(Token = "0x6015E70")]
    [Address(RVA = "0x15A1C10", Offset = "0x15A0610", VA = "0x1815A1C10")]
    [AsyncStateMachine(typeof(_003CInstallMod_003Ed__56))]
    public Task InstallMod(ItemContext itemContext, CompoundItem[] collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E70 token=0x6015E70 RVA=0x15A1C10");
    }

    [Token(Token = "0x6015E71")]
    [Address(RVA = "0x15A1E90", Offset = "0x15A0890", VA = "0x1815A1E90")]
    [AsyncStateMachine(typeof(_003CUnloadAmmo_003Ed__57))]
    public Task UnloadAmmo(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E71 token=0x6015E71 RVA=0x15A1E90");
    }

    [Token(Token = "0x6015E72")]
    [Address(RVA = "0x15A2090", Offset = "0x15A0A90", VA = "0x1815A2090")]
    [AsyncStateMachine(typeof(_003CDisassemble_003Ed__58))]
    public Task Disassemble(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E72 token=0x6015E72 RVA=0x15A2090");
    }

    [Token(Token = "0x6015E73")]
    [Address(RVA = "0x15A22B0", Offset = "0x15A0CB0", VA = "0x1815A22B0")]
    private List<OperationResult> DisassembleOperationsList(ItemContext itemContext, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E73 token=0x6015E73 RVA=0x15A22B0");
    }

    [Token(Token = "0x6015E74")]
    [Address(RVA = "0x15A2740", Offset = "0x15A1140", VA = "0x1815A2740")]
    [AsyncStateMachine(typeof(_003CRunWithSound_003Ed__60))]
    private static Task<IResult> RunWithSound(
        ItemController itemController,
        Item item,
        OperationResult operationResult,
        [Optional] [CanBeNull] Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E74 token=0x6015E74 RVA=0x15A2740");
    }

    [Token(Token = "0x6015E75")]
    [Address(RVA = "0x15A2A00", Offset = "0x15A1400", VA = "0x1815A2A00")]
    public static void PlayOperationSound(Item item, IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E75 token=0x6015E75 RVA=0x15A2A00");
    }

    [Token(Token = "0x6015E76")]
    [Address(RVA = "0x15A2E20", Offset = "0x15A1820", VA = "0x1815A2E20")]
    public OperationResult QuickFindAppropriatePlace(
        ItemContext itemContext,
        ItemController controller,
        bool forcePutInStash = false,
        bool displayWarnings = true,
        bool simulate = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E76 token=0x6015E76 RVA=0x15A2E20");
    }

    [Token(Token = "0x6015E77")]
    [Address(RVA = "0x15A3640", Offset = "0x15A2040", VA = "0x1815A3640")]
    [AsyncStateMachine(typeof(_003CQuickMoveFromSortingTable_003Ed__63))]
    public Task QuickMoveFromSortingTable(BackEndInventoryController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E77 token=0x6015E77 RVA=0x15A3640");
    }

    [Token(Token = "0x6015E78")]
    [Address(RVA = "0x15A3840", Offset = "0x15A2240", VA = "0x1815A3840")]
    public OperationResult QuickMoveToSortingTable(ItemContext itemContext, ItemController controller, bool simulate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E78 token=0x6015E78 RVA=0x15A3840");
    }

    [Token(Token = "0x6015E79")]
    [Address(RVA = "0x15A3B30", Offset = "0x15A2530", VA = "0x1815A3B30")]
    private Magazine FindSuitableMagazine(Slot magazineSlot, IEnumerable<CompoundItem> collections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E79 token=0x6015E79 RVA=0x15A3B30");
    }

    [Token(Token = "0x6015E7A")]
    [Address(RVA = "0x15A40B0", Offset = "0x15A2AB0", VA = "0x1815A40B0")]
    public void ReadNote(NoteItem note, ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7A token=0x6015E7A RVA=0x15A40B0");
    }

    [Token(Token = "0x6015E7B")]
    [Address(RVA = "0x15A4170", Offset = "0x15A2B70", VA = "0x1815A4170")]
    public ContextInteractions<EItemInfoButton> GetItemContextInteractions(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7B token=0x6015E7B RVA=0x15A4170");
    }

    [Token(Token = "0x6015E7C")]
    [Address(RVA = "0x15A4940", Offset = "0x15A3340", VA = "0x1815A4940")]
    public ItemView CreateSlotItemView(
        Item item,
        ItemContext sourceContext,
        ItemController itemController,
        IItemOwner itemOwner,
        SkillManager skills
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7C token=0x6015E7C RVA=0x15A4940");
    }

    [Token(Token = "0x6015E7D")]
    [Address(RVA = "0x15A4C70", Offset = "0x15A3670", VA = "0x1815A4C70")]
    public ItemView CreateItemView(
        Item item,
        ItemContext sourceContext,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        FilterPanel filterPanel,
        IContainerView container,
        bool slotView,
        bool canSelect
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015E7D token=0x6015E7D RVA=0x15A4C70");
    }

    [Token(Token = "0x6015EB5")]
    [Address(RVA = "0x15A6AA0", Offset = "0x15A54A0", VA = "0x1815A6AA0")]
    public static void Init(ItemUiContext instance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB5 token=0x6015EB5 RVA=0x15A6AA0");
    }

    [Token(Token = "0x6015EB6")]
    [Address(RVA = "0x15A6D30", Offset = "0x15A5730", VA = "0x1815A6D30")]
    private void CloseTooltips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB6 token=0x6015EB6 RVA=0x15A6D30");
    }

    [Token(Token = "0x6015EB7")]
    [Address(RVA = "0x15A7010", Offset = "0x15A5A10", VA = "0x1815A7010")]
    public void Configure(
        ItemController itemController,
        Profile profile,
        [CanBeNull] IEftSession backEndSession,
        InsuranceCompany insurance,
        [CanBeNull] Trader trader,
        IHealthController healthController,
        [CanBeNull] CompoundItem[] rightPanelItems,
        EItemUiContextType contextType,
        [Optional] [DefaultParameterValue(2)] ECursorResult contextCursor,
        [Optional] [CanBeNull] CompoundItem leftPanelItem,
        [Optional] [CanBeNull] InventoryEquipment equipment,
        [Optional] [CanBeNull] QuestController questController,
        [Optional] [CanBeNull] RepairController repairController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB7 token=0x6015EB7 RVA=0x15A7010");
    }

    [Token(Token = "0x6015EB8")]
    [Address(RVA = "0x15A7ED0", Offset = "0x15A68D0", VA = "0x1815A7ED0")]
    public void Configure(
        InventoryController inventoryController,
        Profile profile,
        IClientSession backEndSession,
        EItemUiContextType contextType,
        ECursorResult contextCursor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB8 token=0x6015EB8 RVA=0x15A7ED0");
    }

    [Token(Token = "0x6015EB9")]
    [Address(RVA = "0x15A86A0", Offset = "0x15A70A0", VA = "0x1815A86A0")]
    public void ShowContextMenu(ItemContext itemContext, Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EB9 token=0x6015EB9 RVA=0x15A86A0");
    }

    [Token(Token = "0x6015EBA")]
    [Address(RVA = "0x15A8A60", Offset = "0x15A7460", VA = "0x1815A8A60")]
    public void InitSpecificationPanel(
        ItemSpecificationPanel panel,
        ItemContext itemContext,
        ContextInteractions<EItemInfoButton> contextInteractions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBA token=0x6015EBA RVA=0x15A8A60");
    }

    [Token(Token = "0x6015EBB")]
    [Address(RVA = "0x15A8B40", Offset = "0x15A7540", VA = "0x1815A8B40")]
    public bool CanShowUnloadItemsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBB token=0x6015EBB RVA=0x15A8B40");
    }

    [Token(Token = "0x6015EBC")]
    [Address(RVA = "0x15A8E80", Offset = "0x15A7880", VA = "0x1815A8E80")]
    public bool TryShowUnloadItemsWindow(out DialogWindowContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBC token=0x6015EBC RVA=0x15A8E80");
    }

    [Token(Token = "0x6015EBD")]
    [Address(RVA = "0x15A9060", Offset = "0x15A7A60", VA = "0x1815A9060")]
    public Task<bool> ShowMessageWindow(
        out DialogWindowContext windowContext,
        string description,
        [Optional] string caption,
        bool forceShow = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBD token=0x6015EBD RVA=0x15A9060");
    }

    [Token(Token = "0x6015EBE")]
    [Address(RVA = "0x15A92E0", Offset = "0x15A7CE0", VA = "0x1815A92E0")]
    public DialogWindowContext ShowMessageWindow(
        string description,
        [CanBeNull] Action acceptAction,
        [Optional] Action cancelAction,
        [Optional] string caption,
        [Optional] [DefaultParameterValue(0f)] float time,
        [Optional] [DefaultParameterValue(false)] bool forceShow,
        [Optional] [MetadataOffset(Offset = "0x1111CB")] TextAlignmentOptions alignment,
        bool showCursor = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBE token=0x6015EBE RVA=0x15A92E0");
    }

    [Token(Token = "0x6015EBF")]
    [Address(RVA = "0x15A9400", Offset = "0x15A7E00", VA = "0x1815A9400")]
    public DialogWindowContext ShowInviteInGroupWindow(GroupInvite groupInvite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EBF token=0x6015EBF RVA=0x15A9400");
    }

    [Token(Token = "0x6015EC0")]
    [Address(RVA = "0x15A9530", Offset = "0x15A7F30", VA = "0x1815A9530")]
    public DialogWindowContext ShowInviteInRaidWindow(
        IMatchmakerSession<RaidSettings> session,
        RaidSettings raidSettings,
        OfflineInventoryController inventoryController,
        GroupPlayer player
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC0 token=0x6015EC0 RVA=0x15A9530");
    }

    [Token(Token = "0x6015EC1")]
    [Address(RVA = "0x15A9620", Offset = "0x15A8020", VA = "0x1815A9620")]
    public DialogWindowContext ShowTraderDialogConfirmationWindow(string selectionKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC1 token=0x6015EC1 RVA=0x15A9620");
    }

    [Token(Token = "0x6015EC2")]
    [Address(RVA = "0x15A96A0", Offset = "0x15A80A0", VA = "0x1815A96A0")]
    public DialogWindowContext ShowSeasonalPersonalPerksConfirmationWindow(
        string title,
        string description,
        IReadOnlyCollection<PersonalPerk> selectedPerks,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC2 token=0x6015EC2 RVA=0x15A96A0");
    }

    [Token(Token = "0x6015EC3")]
    [Address(RVA = "0x15A9750", Offset = "0x15A8150", VA = "0x1815A9750")]
    public BattlePassExchangeWindowContext ShowBattlePassExchangeWindow(
        BattlePass battlePass,
        BattlePassController controller,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC3 token=0x6015EC3 RVA=0x15A9750");
    }

    [Token(Token = "0x6015EC4")]
    [Address(RVA = "0x15A9800", Offset = "0x15A8200", VA = "0x1815A9800")]
    public BattlePassUniversalDocumentsHandoverWindowContext ShowBattlePassUniversalDocumentsHandoverWindow(
        BattlePassController.BattlePassRewardHandover handover,
        BattlePassController controller,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC4 token=0x6015EC4 RVA=0x15A9800");
    }

    [Token(Token = "0x6015EC6")]
    [Address(RVA = "0x15A98C0", Offset = "0x15A82C0", VA = "0x1815A98C0")]
    public void RegisterCaptchaWindow(CaptchaWindow captchaWindow, DialogWindowContext captchaWindowContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC6 token=0x6015EC6 RVA=0x15A98C0");
    }

    [Token(Token = "0x6015EC7")]
    [Address(RVA = "0x15A9920", Offset = "0x15A8320", VA = "0x1815A9920")]
    public WindowContext ShowMissingItemsWindow(
        IReadOnlyCollection<Item> outOfCollectionItems,
        IReadOnlyCollection<Item> itemsInBuild,
        bool canUseAllItems,
        Action onIgnoreClicked,
        Action<bool> onBuyClicked
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC7 token=0x6015EC7 RVA=0x15A9920");
    }

    [Token(Token = "0x6015EC8")]
    [Address(RVA = "0x15A9A80", Offset = "0x15A8480", VA = "0x1815A9A80")]
    public WindowContext ShowMagPresetsWindow(InventorySelectableItemContext itemContext, [Optional] MongoID? presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC8 token=0x6015EC8 RVA=0x15A9A80");
    }

    [Token(Token = "0x6015EC9")]
    [Address(RVA = "0x15A9B70", Offset = "0x15A8570", VA = "0x1815A9B70")]
    public DialogWindowContext ShowAddOfferWindow([Optional] Item itemToSelect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EC9 token=0x6015EC9 RVA=0x15A9B70");
    }

    [Token(Token = "0x6015ECA")]
    [Address(RVA = "0x15A9D50", Offset = "0x15A8750", VA = "0x1815A9D50")]
    public PlayerEquipmentWindowContext ShowPlayerEquipmentWindow(GroupPlayer groupPlayer, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECA token=0x6015ECA RVA=0x15A9D50");
    }

    [Token(Token = "0x6015ECB")]
    [Address(RVA = "0x15A9DF0", Offset = "0x15A87F0", VA = "0x1815A9DF0")]
    public EditBuildNameWindowContext ShowEditBuildNameWindow(string savedName, string caption, string placeholderText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECB token=0x6015ECB RVA=0x15A9DF0");
    }

    [Token(Token = "0x6015ECC")]
    [Address(RVA = "0x15A9EA0", Offset = "0x15A88A0", VA = "0x1815A9EA0")]
    public Task<bool> ShowScrolledMessageWindow(
        out DialogWindowContext windowContext,
        string description,
        [Optional] string caption,
        bool forceShow = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECC token=0x6015ECC RVA=0x15A9EA0");
    }

    [Token(Token = "0x6015ECD")]
    [Address(RVA = "0x15AA120", Offset = "0x15A8B20", VA = "0x1815AA120")]
    public DialogWindowContext ShowScrolledMessageWindow(
        string description,
        [CanBeNull] Action acceptAction,
        [Optional] Action cancelAction,
        [Optional] string caption,
        float time = 0f,
        bool forceShow = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECD token=0x6015ECD RVA=0x15AA120");
    }

    [Token(Token = "0x6015ECE")]
    [Address(RVA = "0x15AA190", Offset = "0x15A8B90", VA = "0x1815AA190")]
    private DialogWindowContext ShowMessageWindow(
        MessageWindow windowTemplate,
        string description,
        [CanBeNull] Action acceptAction,
        [Optional] Action cancelAction,
        [Optional] string caption,
        float time = 0f,
        bool forceShow = false,
        bool showCursor = false,
        bool exitActsAsAccept = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECE token=0x6015ECE RVA=0x15AA190");
    }

    [Token(Token = "0x6015ECF")]
    [Address(RVA = "0x15AA710", Offset = "0x15A9110", VA = "0x1815AA710")]
    public DraggedItemView GetOrCreateDraggedItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ECF token=0x6015ECF RVA=0x15AA710");
    }

    [Token(Token = "0x6015ED0")]
    [Address(RVA = "0x15AA950", Offset = "0x15A9350", VA = "0x1815AA950")]
    public void RegisterView(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED0 token=0x6015ED0 RVA=0x15AA950");
    }

    [Token(Token = "0x6015ED1")]
    [Address(RVA = "0x15AAB10", Offset = "0x15A9510", VA = "0x1815AAB10")]
    [UsedImplicitly]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED1 token=0x6015ED1 RVA=0x15AAB10");
    }

    [Token(Token = "0x6015ED2")]
    [Address(RVA = "0x15AAD60", Offset = "0x15A9760", VA = "0x1815AAD60")]
    public void UnregisterView(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED2 token=0x6015ED2 RVA=0x15AAD60");
    }

    [Token(Token = "0x6015ED3")]
    [Address(RVA = "0x15AAE80", Offset = "0x15A9880", VA = "0x1815AAE80")]
    private void CheckCompatibleItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED3 token=0x6015ED3 RVA=0x15AAE80");
    }

    [Token(Token = "0x6015ED4")]
    [Address(RVA = "0x15AB080", Offset = "0x15A9A80", VA = "0x1815AB080")]
    private void ActiveEventsChangeHandler(ItemEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED4 token=0x6015ED4 RVA=0x15AB080");
    }

    [Token(Token = "0x6015ED5")]
    [Address(RVA = "0x15AB180", Offset = "0x15A9B80", VA = "0x1815AB180")]
    private void HealthEffectsChangeHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED5 token=0x6015ED5 RVA=0x15AB180");
    }

    [Token(Token = "0x6015ED6")]
    [Address(RVA = "0x15AB1A0", Offset = "0x15A9BA0", VA = "0x1815AB1A0")]
    private void InventoryLockedHandler(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED6 token=0x6015ED6 RVA=0x15AB1A0");
    }

    [Token(Token = "0x6015ED7")]
    [Address(RVA = "0x15AB1C0", Offset = "0x15A9BC0", VA = "0x1815AB1C0")]
    public void ShowBrowserScreen(
        string url,
        [Optional] [DefaultParameterValue(false)] bool navigationEnabled,
        [Optional] IEftSession session,
        [Optional] [MetadataOffset(Offset = "0x1111DF")] EBrowserType browserType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED7 token=0x6015ED7 RVA=0x15AB1C0");
    }

    [Token(Token = "0x6015ED8")]
    [Address(RVA = "0x15AB290", Offset = "0x15A9C90", VA = "0x1815AB290")]
    internal void UnregisterBrowserInputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED8 token=0x6015ED8 RVA=0x15AB290");
    }

    [Token(Token = "0x6015ED9")]
    [Address(RVA = "0x15AB2F0", Offset = "0x15A9CF0", VA = "0x1815AB2F0")]
    private void RegisterBrowserInputNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015ED9 token=0x6015ED9 RVA=0x15AB2F0");
    }

    [Token(Token = "0x6015EDA")]
    [Address(RVA = "0x15AB370", Offset = "0x15A9D70", VA = "0x1815AB370")]
    public void ShowHandbookScreen([Optional] string showAtCategory, [Optional] string showAtItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDA token=0x6015EDA RVA=0x15AB370");
    }

    [Token(Token = "0x6015EDC")]
    [Address(RVA = "0x15AB6A0", Offset = "0x15AA0A0", VA = "0x1815AB6A0")]
    public void PlayTape(TapeItem tape, [Optional] RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDC token=0x6015EDC RVA=0x15AB6A0");
    }

    [Token(Token = "0x6015EDD")]
    [Address(RVA = "0x15AB6D0", Offset = "0x15AA0D0", VA = "0x1815AB6D0")]
    public void StopRecorder(bool immediate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDD token=0x6015EDD RVA=0x15AB6D0");
    }

    [Token(Token = "0x6015EDE")]
    [Address(RVA = "0x15AB710", Offset = "0x15AA110", VA = "0x1815AB710")]
    private void RecorderPlayButtonPressHandler(TapeItem tape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDE token=0x6015EDE RVA=0x15AB710");
    }

    [Token(Token = "0x6015EDF")]
    [Address(RVA = "0x15AB7C0", Offset = "0x15AA1C0", VA = "0x1815AB7C0")]
    private void RecorderStopButtonPressHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EDF token=0x6015EDF RVA=0x15AB7C0");
    }

    [Token(Token = "0x6015EE0")]
    private void OpenWindow<TWindow, TContext>(ItemContext itemContext, TWindow template, Func<TWindow, TContext> show)
        where TWindow : Window<TContext>, IShowable
        where TContext : WindowContext, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE0 token=0x6015EE0 RVA=unavailable");
    }

    [Token(Token = "0x6015EE1")]
    [Address(RVA = "0x15AB7F0", Offset = "0x15AA1F0", VA = "0x1815AB7F0")]
    private void SetAsTopWindow([NotNull] WindowData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE1 token=0x6015EE1 RVA=0x15AB7F0");
    }

    [Token(Token = "0x6015EE2")]
    [Address(RVA = "0x15AB9A0", Offset = "0x15AA3A0", VA = "0x1815AB9A0")]
    public void SetGridWindowSelectedAsTarget(GridWindowContext context, ItemContext itemContext, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE2 token=0x6015EE2 RVA=0x15AB9A0");
    }

    [Token(Token = "0x6015EE3")]
    [Address(RVA = "0x15ABC70", Offset = "0x15AA670", VA = "0x1815ABC70")]
    public void ResetCurrentPriorityWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE3 token=0x6015EE3 RVA=0x15ABC70");
    }

    [Token(Token = "0x6015EE4")]
    [Address(RVA = "0x15ABC90", Offset = "0x15AA690", VA = "0x1815ABC90")]
    public DialogWindowContext ShowChangeQuestConfirm(AcceptQuestChangeArgs arguments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE4 token=0x6015EE4 RVA=0x15ABC90");
    }

    [Token(Token = "0x6015EE5")]
    [Address(RVA = "0x15ABD20", Offset = "0x15AA720", VA = "0x1815ABD20")]
    public DialogWindowContext ShowHandoverQuestItemsWindow(
        Condition condition,
        double currentValue,
        Item[] items,
        Profile profile,
        ItemController controller,
        Action<Item[]> acceptAction,
        bool canShowCloseButton = true,
        bool allowPartialHandover = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE5 token=0x6015EE5 RVA=0x15ABD20");
    }

    [Token(Token = "0x6015EE6")]
    [Address(RVA = "0x15ABE10", Offset = "0x15AA810", VA = "0x1815ABE10")]
    public Task<CommoditiesToPurchase> SelectHandoverExchangeableItemsAsync(
        EExchangeableWindowType windowType,
        Dictionary<IExchangeable, int> goods,
        bool displayInputField,
        Profile profile,
        InventoryController controller,
        [Optional] Predicate<Item> allowedItemPredicate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE6 token=0x6015EE6 RVA=0x15ABE10");
    }

    [Token(Token = "0x6015EE7")]
    [Address(RVA = "0x15AC0C0", Offset = "0x15AAAC0", VA = "0x1815AC0C0")]
    public DialogWindowContext ShowHandoverExchangeableItemsWindow(
        EExchangeableWindowType windowType,
        Dictionary<IExchangeable, int> goods,
        bool displayInputField,
        Profile profile,
        InventoryController controller,
        Action<CommoditiesToPurchase> acceptAction,
        bool canShowCloseButton,
        [Optional] Predicate<Item> allowedItemPredicate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE7 token=0x6015EE7 RVA=0x15AC0C0");
    }

    [Token(Token = "0x6015EE8")]
    [Address(RVA = "0x15AC1B0", Offset = "0x15AABB0", VA = "0x1815AC1B0")]
    public void ShowDelayTypeWindow(string title, string message, [Optional] string imageUrl, float time = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE8 token=0x6015EE8 RVA=0x15AC1B0");
    }

    [Token(Token = "0x6015EE9")]
    [Address(RVA = "0x15AC410", Offset = "0x15AAE10", VA = "0x1815AC410")]
    public WindowContext ShowStashSearchWindow(ItemContext itemContext, InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EE9 token=0x6015EE9 RVA=0x15AC410");
    }

    [Token(Token = "0x6015EEA")]
    [Address(RVA = "0x15AC4C0", Offset = "0x15AAEC0", VA = "0x1815AC4C0")]
    public SortingTableWindow.SortingTableWindowContext ShowSortingTable(ItemContext itemContext, SortingTable sortingTable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EEA token=0x6015EEA RVA=0x15AC4C0");
    }

    [Token(Token = "0x6015EEB")]
    [Address(RVA = "0x15AC5C0", Offset = "0x15AAFC0", VA = "0x1815AC5C0")]
    private void ShowNextWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EEB token=0x6015EEB RVA=0x15AC5C0");
    }

    [Token(Token = "0x6015EEC")]
    [Address(RVA = "0x15AC720", Offset = "0x15AB120", VA = "0x1815AC720")]
    private void CloseNextWindowHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EEC token=0x6015EEC RVA=0x15AC720");
    }

    [Token(Token = "0x6015EED")]
    [Address(RVA = "0x15AC820", Offset = "0x15AB220", VA = "0x1815AC820")]
    public WindowContext ShowPlayersInviteWindow(
        string profileId,
        BindableList<UpdatableChatMember> friendsList,
        IMatchmakerController matchmakerPlayersController,
        float offsetX,
        float offsetY
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EED token=0x6015EED RVA=0x15AC820");
    }

    [Token(Token = "0x6015EEE")]
    [Address(RVA = "0x15AC8E0", Offset = "0x15AB2E0", VA = "0x1815AC8E0")]
    public WindowContext ShowEquipItemWindow(Slot slot, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EEE token=0x6015EEE RVA=0x15AC8E0");
    }

    [Token(Token = "0x6015EEF")]
    [Address(RVA = "0x15AC9B0", Offset = "0x15AB3B0", VA = "0x1815AC9B0")]
    private WindowContext ShowReadNoteWindow(NoteItem note, ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EEF token=0x6015EEF RVA=0x15AC9B0");
    }

    [Token(Token = "0x6015EF0")]
    [Address(RVA = "0x15ACA50", Offset = "0x15AB450", VA = "0x1815ACA50")]
    public DialogWindowContext ShowClothingConfirmation(
        ClothingItem.FullOffer offer,
        Profile profile,
        Profile.TraderInfo trader,
        QuestBook quests,
        AchievementsBook achievements,
        OfferRequirements requirements,
        Stash stashGrid,
        Sprite clothingSprite
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF0 token=0x6015EF0 RVA=0x15ACA50");
    }

    [Token(Token = "0x6015EF1")]
    [Address(RVA = "0x15ACB40", Offset = "0x15AB540", VA = "0x1815ACB40")]
    public WindowContext ShowClothingInspectWindow(CustomizationSuite suite, EClothingViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF1 token=0x6015EF1 RVA=0x15ACB40");
    }

    [Token(Token = "0x6015EF2")]
    private TContext RegisterWindow<TContext>(Window<TContext> window, TContext windowContext)
        where TContext : WindowContext, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF2 token=0x6015EF2 RVA=unavailable");
    }

    [Token(Token = "0x6015EF3")]
    [Address(RVA = "0x15ACBE0", Offset = "0x15AB5E0", VA = "0x1815ACBE0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF3 token=0x6015EF3 RVA=0x15ACBE0");
    }

    [Token(Token = "0x6015EF4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF4 token=0x6015EF4 RVA=0x6C2000");
    }

    [Token(Token = "0x6015EF5")]
    [Address(RVA = "0x15AD480", Offset = "0x15ABE80", VA = "0x1815AD480", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        // Reimplemented token=0x06015EF5 nativeRVA=0x15AD480.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._contextCursor;
    }

    [Token(Token = "0x6015EF6")]
    [Address(RVA = "0x80B190", Offset = "0x809B90", VA = "0x18080B190")]
    public void RegisterCurrentItemContext(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF6 token=0x6015EF6 RVA=0x80B190");
    }

    [Token(Token = "0x6015EF7")]
    [Address(RVA = "0x15AD490", Offset = "0x15ABE90", VA = "0x1815AD490")]
    public void UnregisterCurrentItemContext(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF7 token=0x6015EF7 RVA=0x15AD490");
    }

    [Token(Token = "0x6015EF8")]
    [Address(RVA = "0x15AD500", Offset = "0x15ABF00", VA = "0x1815AD500")]
    [AsyncStateMachine(typeof(_003CSelectItem_003Ed__334))]
    public Task<(Item, bool)> SelectItem(
        IEnumerable<Item> availableItems,
        Func<Item, string> getDetails,
        bool showEmptyCell,
        SelectingItemView itemTemplate,
        RectTransform elementPosition,
        Vector2 offset,
        EContextPriorDirection direction = EContextPriorDirection.BottomRightToLeft
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF8 token=0x6015EF8 RVA=0x15AD500");
    }

    [Token(Token = "0x6015EF9")]
    [Address(RVA = "0x15AD830", Offset = "0x15AC230", VA = "0x1815AD830")]
    public void ShowTradingOfferTooltip(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EF9 token=0x6015EF9 RVA=0x15AD830");
    }

    [Token(Token = "0x6015EFA")]
    [Address(RVA = "0x15AD9A0", Offset = "0x15AC3A0", VA = "0x1815AD9A0")]
    public bool HasRequiredTradingOfferLoyalty(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFA token=0x6015EFA RVA=0x15AD9A0");
    }

    [Token(Token = "0x6015EFB")]
    [Address(RVA = "0x15ADAD0", Offset = "0x15AC4D0", VA = "0x1815ADAD0")]
    public void CloseSelectItemMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFB token=0x6015EFB RVA=0x15ADAD0");
    }

    [Token(Token = "0x6015EFC")]
    [Address(RVA = "0x15ADB00", Offset = "0x15AC500", VA = "0x1815ADB00")]
    public void CloseAllWindows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFC token=0x6015EFC RVA=0x15ADB00");
    }

    [Token(Token = "0x6015EFD")]
    [Address(RVA = "0x15AE330", Offset = "0x15ACD30", VA = "0x1815AE330")]
    private void CloseWindows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFD token=0x6015EFD RVA=0x15AE330");
    }

    [Token(Token = "0x6015EFE")]
    [Address(RVA = "0x15AE5E0", Offset = "0x15ACFE0", VA = "0x1815AE5E0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFE token=0x6015EFE RVA=0x15AE5E0");
    }

    [Token(Token = "0x6015EFF")]
    [Address(RVA = "0x15AE5F0", Offset = "0x15ACFF0", VA = "0x1815AE5F0")]
    public ItemUiContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015EFF token=0x6015EFF RVA=0x15AE5F0");
    }

    [Token(Token = "0x6015F00")]
    [Address(RVA = "0x15AEC20", Offset = "0x15AD620", VA = "0x1815AEC20")]
    [CompilerGenerated]
    private bool _003CDisassembleOperationsList_003Eb__59_0(Mod x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F00 token=0x6015F00 RVA=0x15AEC20");
    }

    [Token(Token = "0x6015F01")]
    [Address(RVA = "0x15AEC50", Offset = "0x15AD650", VA = "0x1815AEC50")]
    [CompilerGenerated]
    private void _003CFindSuitableMagazine_003Eg__Consider_007C65_0(Magazine mag, ref _003C_003Ec__DisplayClass65_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F01 token=0x6015F01 RVA=0x15AEC50");
    }

    [Token(Token = "0x6015F02")]
    [Address(RVA = "0x15AEE20", Offset = "0x15AD820", VA = "0x1815AEE20")]
    [CompilerGenerated]
    private void _003CShowHandbookScreen_003Eb__303_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F02 token=0x6015F02 RVA=0x15AEE20");
    }

    [Token(Token = "0x6015F03")]
    [Address(RVA = "0x15AEE80", Offset = "0x15AD880", VA = "0x1815AEE80")]
    [CompilerGenerated]
    private void _003CRecorderPlayButtonPressHandler_003Eb__308_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F03 token=0x6015F03 RVA=0x15AEE80");
    }
}
