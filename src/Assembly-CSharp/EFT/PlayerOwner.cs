// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20021A4")]
public class PlayerOwner : InputNode, IPlayerOwner
{
    [Token(Token = "0x20021A5")]
    public enum EState
    {
        [Token(Token = "0x400C1DE")]
        None,

        [Token(Token = "0x400C1DF")]
        Started,

        [Token(Token = "0x400C1E0")]
        Stopped,
    }

    [Serializable]
    [Token(Token = "0x20021A6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C1E1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C1E2")]
        [FieldOffset(Offset = "0x8")]
        public static Callback<IHandsController> _003C_003E9__34_0;

        [Token(Token = "0x400C1E3")]
        [FieldOffset(Offset = "0x10")]
        public static Callback<IHandsController> _003C_003E9__57_0;

        [Token(Token = "0x400C1E4")]
        [FieldOffset(Offset = "0x18")]
        public static Callback<IEmptyHandsController> _003C_003E9__57_1;

        [Token(Token = "0x600D99F")]
        [Address(RVA = "0xBC2E70", Offset = "0xBC1870", VA = "0x180BC2E70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99F token=0x600D99F RVA=0xBC2E70");
        }

        [Token(Token = "0x600D9A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A0 token=0x600D9A0 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRun_003Eb__34_0(Result<IHandsController> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A1 token=0x600D9A1 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CValidateOnUsedCallback_003Eb__57_0(Result<IHandsController> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A2 token=0x600D9A2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CValidateOnUsedCallback_003Eb__57_1(Result<IEmptyHandsController> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A3 token=0x600D9A3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20021A7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x400C1E5")]
        [FieldOffset(Offset = "0x10")]
        public IPlayerInputTranslator playerInputTranslator;

        [Token(Token = "0x400C1E6")]
        [FieldOffset(Offset = "0x18")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x600D9A4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A4 token=0x600D9A4 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A5")]
        [Address(RVA = "0xBC2F10", Offset = "0xBC1910", VA = "0x180BC2F10")]
        internal void _003CCreateInputTranslators_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A5 token=0x600D9A5 RVA=0xBC2F10");
        }
    }

    [Token(Token = "0x20021A8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x400C1E7")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1E8")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1E9")]
        [FieldOffset(Offset = "0x20")]
        public IQuickUseItem quickUseController;

        [Token(Token = "0x600D9A6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A6 token=0x600D9A6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A7")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IQuickUseItem> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A7 token=0x600D9A7 RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021A9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x400C1EA")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1EB")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1EC")]
        [FieldOffset(Offset = "0x20")]
        public IGrenadeController grenadeController;

        [Token(Token = "0x600D9A8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A8 token=0x600D9A8 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9A9")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IGrenadeController> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9A9 token=0x600D9A9 RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021AA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x400C1ED")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1EE")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1EF")]
        [FieldOffset(Offset = "0x20")]
        public IMedsController medsController;

        [Token(Token = "0x600D9AA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AA token=0x600D9AA RVA=0x6C2000");
        }

        [Token(Token = "0x600D9AB")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IQuickUseItem> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AB token=0x600D9AB RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021AB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x400C1F0")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1F1")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1F2")]
        [FieldOffset(Offset = "0x20")]
        public IRecorderController recorderController;

        [Token(Token = "0x600D9AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AC token=0x600D9AC RVA=0x6C2000");
        }

        [Token(Token = "0x600D9AD")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IQuickUseItem> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AD token=0x600D9AD RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021AC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x400C1F3")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1F4")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1F5")]
        [FieldOffset(Offset = "0x20")]
        public IQuickGrenadeThrowController grenadeQuickUseController;

        [Token(Token = "0x600D9AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AE token=0x600D9AE RVA=0x6C2000");
        }

        [Token(Token = "0x600D9AF")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IQuickUseHandsController<ThrowWeap>> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9AF token=0x600D9AF RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021AD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x400C1F6")]
        [FieldOffset(Offset = "0x10")]
        public PlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C1F7")]
        [FieldOffset(Offset = "0x18")]
        public Item previousItem;

        [Token(Token = "0x400C1F8")]
        [FieldOffset(Offset = "0x20")]
        public IQuickKnifeKickController quickKnifeKickController;

        [Token(Token = "0x600D9B0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9B0 token=0x600D9B0 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9B1")]
        [Address(RVA = "0xBC3100", Offset = "0xBC1B00", VA = "0x180BC3100")]
        internal void _003CSetHandsController_003Eb__0(Result<IQuickUseHandsController<Knife>> resultController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9B1 token=0x600D9B1 RVA=0xBC3100");
        }
    }

    [Token(Token = "0x20021AE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x400C1F9")]
        [FieldOffset(Offset = "0x10")]
        public WorldInteractiveObject worldInteractiveObject;

        [Token(Token = "0x600D9B2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9B2 token=0x600D9B2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D9B3")]
        [Address(RVA = "0xBC3130", Offset = "0xBC1B30", VA = "0x180BC3130")]
        internal bool _003CGetKey_003Eb__0(KeyComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9B3 token=0x600D9B3 RVA=0xBC3130");
        }
    }

    [Token(Token = "0x400C1D0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly WaitForSeconds _waitForThreeSeconds;

    [Token(Token = "0x400C1D1")]
    [FieldOffset(Offset = "0x8")]
    protected static readonly HashSet<ECommand> ignoredCommands;

    [Token(Token = "0x400C1D2")]
    [FieldOffset(Offset = "0x70")]
    protected readonly CompositeDisposable OnDestroyCompositeDisposable;

    [Token(Token = "0x400C1D3")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private EState State__BackingField;

    [Token(Token = "0x400C1D4")]
    [FieldOffset(Offset = "0x80")]
    private MoveInputTranslator _moveInputTranslator;

    [Token(Token = "0x400C1D5")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private IPlayerInputTranslator PlayerInputTranslator__BackingField;

    [Token(Token = "0x400C1D6")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private IHandsInputTranslator HandsInputTranslator__BackingField;

    [Token(Token = "0x400C1D7")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Player Player__BackingField;

    [Token(Token = "0x400C1D8")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private IInputTree InputTree__BackingField;

    [Token(Token = "0x400C1D9")]
    [FieldOffset(Offset = "0xA8")]
    [CanBeNull]
    public Item PreviousItem;

    [Token(Token = "0x400C1DA")]
    [FieldOffset(Offset = "0xB0")]
    private Coroutine _moveCoroutine;

    [Token(Token = "0x400C1DB")]
    [FieldOffset(Offset = "0xB8")]
    private Action _invertXBinding;

    [Token(Token = "0x400C1DC")]
    [FieldOffset(Offset = "0xC0")]
    private Action _invertYBinding;

    [Token(Token = "0x17001EEC")]
    public EState State
    {
        [Token(Token = "0x600D971")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D971 nativeRVA=0x927290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x600D972")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D972 nativeRVA=0xBBFAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x17001EED")]
    public virtual IPlayerInputTranslator PlayerInputTranslator
    {
        [Token(Token = "0x600D973")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D973 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerInputTranslator__BackingField;
        }
        [Token(Token = "0x600D974")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0", Slot = "15")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D974 token=0x600D974 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17001EEE")]
    public virtual IHandsInputTranslator HandsInputTranslator
    {
        [Token(Token = "0x600D975")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D975 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HandsInputTranslator__BackingField;
        }
        [Token(Token = "0x600D976")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40", Slot = "17")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D976 token=0x600D976 RVA=0x722A40"); }
    }

    [Token(Token = "0x17001EEF")]
    public Player Player
    {
        [Token(Token = "0x600D977")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D977 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Player__BackingField;
        }
        [Token(Token = "0x600D978")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D978 token=0x600D978 RVA=0x722AA0"); }
    }

    [Token(Token = "0x17001EF0")]
    public IInputTree InputTree
    {
        [Token(Token = "0x600D979")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D979 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InputTree__BackingField;
        }
        [Token(Token = "0x600D97A")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D97A token=0x600D97A RVA=0x722B00"); }
    }

    [Token(Token = "0x17001EF1")]
    protected virtual bool SetItemInHandsImmediately
    {
        [Token(Token = "0x600D97B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
        get
        {
            // Reimplemented token=0x0600D97B nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600D970")]
    internal static T Create<T>(Player player, IInputTree inputTree)
        where T : PlayerOwner
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D970 token=0x600D970 RVA=unavailable");
    }

    [Token(Token = "0x600D97C")]
    [Address(RVA = "0x7C5C60", Offset = "0x7C4660", VA = "0x1807C5C60")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D97C token=0x600D97C RVA=0x7C5C60");
    }

    [Token(Token = "0x600D97D")]
    [Address(RVA = "0xBBFB00", Offset = "0xBBE500", VA = "0x180BBFB00")]
    public void Mute(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D97D token=0x600D97D RVA=0xBBFB00");
    }

    [Token(Token = "0x600D97E")]
    [Address(RVA = "0xBBFBA0", Offset = "0xBBE5A0", VA = "0x180BBFBA0", Slot = "19")]
    internal virtual void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D97E token=0x600D97E RVA=0xBBFBA0");
    }

    [Token(Token = "0x600D97F")]
    [Address(RVA = "0xBC0030", Offset = "0xBBEA30", VA = "0x180BC0030", Slot = "20")]
    internal virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D97F token=0x600D97F RVA=0xBC0030");
    }

    [Token(Token = "0x600D980")]
    [Address(RVA = "0xBC01F0", Offset = "0xBBEBF0", VA = "0x180BC01F0", Slot = "21")]
    protected virtual IPlayerInputTranslator PlayerInputTranslatorFactory(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D980 token=0x600D980 RVA=0xBC01F0");
    }

    [Token(Token = "0x600D981")]
    [Address(RVA = "0xBC0250", Offset = "0xBBEC50", VA = "0x180BC0250", Slot = "22")]
    protected virtual void CreateInputTranslators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D981 token=0x600D981 RVA=0xBC0250");
    }

    [Token(Token = "0x600D982")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    protected virtual void QuickMumbleHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D982 token=0x600D982 RVA=0x6C2000");
    }

    [Token(Token = "0x600D983")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    protected virtual void MumbleDropdownChangedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D983 token=0x600D983 RVA=0x6C2000");
    }

    [Token(Token = "0x600D984")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected virtual void MakeBindActionHandler(int command, bool aggressive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D984 token=0x600D984 RVA=0x6C2000");
    }

    [Token(Token = "0x600D985")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    protected virtual void MumbleStatusChangedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D985 token=0x600D985 RVA=0x6C2000");
    }

    [Token(Token = "0x600D986")]
    [Address(RVA = "0xBC0660", Offset = "0xBBF060", VA = "0x180BC0660", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D986 token=0x600D986 RVA=0xBC0660");
    }

    [Token(Token = "0x600D987")]
    [Address(RVA = "0xBC07F0", Offset = "0xBBF1F0", VA = "0x180BC07F0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D987 token=0x600D987 RVA=0xBC07F0");
    }

    [Token(Token = "0x600D988")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D988 token=0x600D988 RVA=0xB5B000");
    }

    [Token(Token = "0x600D989")]
    [Address(RVA = "0xBC08F0", Offset = "0xBBF2F0", VA = "0x180BC08F0")]
    private void RefreshHandsController(IHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D989 token=0x600D989 RVA=0xBC08F0");
    }

    [Token(Token = "0x600D98A")]
    [Address(RVA = "0xBC0C40", Offset = "0xBBF640", VA = "0x180BC0C40")]
    private void SetHandsController(IQuickUseItem quickUseController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98A token=0x600D98A RVA=0xBC0C40");
    }

    [Token(Token = "0x600D98B")]
    [Address(RVA = "0xBC0E50", Offset = "0xBBF850", VA = "0x180BC0E50", Slot = "27")]
    protected virtual void SetHandsController(IFirearmHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98B token=0x600D98B RVA=0xBC0E50");
    }

    [Token(Token = "0x600D98C")]
    [Address(RVA = "0xBC11D0", Offset = "0xBBFBD0", VA = "0x180BC11D0", Slot = "28")]
    protected virtual void SetHandsController(IGrenadeController grenadeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98C token=0x600D98C RVA=0xBC11D0");
    }

    [Token(Token = "0x600D98D")]
    [Address(RVA = "0xBC1500", Offset = "0xBBFF00", VA = "0x180BC1500", Slot = "29")]
    protected virtual void SetHandsController(IUsableItemController usableItemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98D token=0x600D98D RVA=0xBC1500");
    }

    [Token(Token = "0x600D98E")]
    [Address(RVA = "0xBC1640", Offset = "0xBC0040", VA = "0x180BC1640", Slot = "30")]
    protected virtual IHandsInputTranslator GrenadeInputTranslatorFactory(IGrenadeController grenadeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98E token=0x600D98E RVA=0xBC1640");
    }

    [Token(Token = "0x600D98F")]
    [Address(RVA = "0xBC16D0", Offset = "0xBC00D0", VA = "0x180BC16D0", Slot = "31")]
    protected virtual void SetHandsController(IKnifeController knifeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D98F token=0x600D98F RVA=0xBC16D0");
    }

    [Token(Token = "0x600D990")]
    [Address(RVA = "0xBC18A0", Offset = "0xBC02A0", VA = "0x180BC18A0", Slot = "32")]
    protected virtual void SetHandsController(IEmptyHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D990 token=0x600D990 RVA=0xBC18A0");
    }

    [Token(Token = "0x600D991")]
    [Address(RVA = "0xBC1A50", Offset = "0xBC0450", VA = "0x180BC1A50", Slot = "33")]
    protected virtual void SetHandsController(IMedsController medsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D991 token=0x600D991 RVA=0xBC1A50");
    }

    [Token(Token = "0x600D992")]
    [Address(RVA = "0xBC1D10", Offset = "0xBC0710", VA = "0x180BC1D10", Slot = "34")]
    protected virtual void SetHandsController(IRecorderController recorderController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D992 token=0x600D992 RVA=0xBC1D10");
    }

    [Token(Token = "0x600D993")]
    [Address(RVA = "0xBC1FD0", Offset = "0xBC09D0", VA = "0x180BC1FD0", Slot = "35")]
    protected virtual void SetHandsController(IQuickGrenadeThrowController grenadeQuickUseController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D993 token=0x600D993 RVA=0xBC1FD0");
    }

    [Token(Token = "0x600D994")]
    [Address(RVA = "0xBC2250", Offset = "0xBC0C50", VA = "0x180BC2250", Slot = "36")]
    protected virtual void SetHandsController(IQuickKnifeKickController quickKnifeKickController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D994 token=0x600D994 RVA=0xBC2250");
    }

    [Token(Token = "0x600D995")]
    [Address(RVA = "0xBC24F0", Offset = "0xBC0EF0", VA = "0x180BC24F0")]
    private void ValidateOnUsedCallback([CanBeNull] Item previousItem, object controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D995 token=0x600D995 RVA=0xBC24F0");
    }

    [Token(Token = "0x600D996")]
    [Address(RVA = "0xBC2860", Offset = "0xBC1260", VA = "0x180BC2860", Slot = "37")]
    protected virtual void ResetHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D996 token=0x600D996 RVA=0xBC2860");
    }

    [Token(Token = "0x600D997")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private static bool TranslatePlayerInput(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D997 token=0x600D997 RVA=0x6C3680");
    }

    [Token(Token = "0x600D998")]
    [Address(RVA = "0xBC2880", Offset = "0xBC1280", VA = "0x180BC2880")]
    [CanBeNull]
    public KeyComponent GetKey(WorldInteractiveObject worldInteractiveObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D998 token=0x600D998 RVA=0xBC2880");
    }

    [Token(Token = "0x600D999")]
    [Address(RVA = "0xBC2A60", Offset = "0xBC1460", VA = "0x180BC2A60")]
    public IEnumerable<KeycardComponent> GetAllKeyCards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D999 token=0x600D999 RVA=0xBC2A60");
    }

    [Token(Token = "0x600D99A")]
    [Address(RVA = "0xBC2B50", Offset = "0xBC1550", VA = "0x180BC2B50", Slot = "38")]
    protected virtual void CleanupOnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99A token=0x600D99A RVA=0xBC2B50");
    }

    [Token(Token = "0x600D99B")]
    [Address(RVA = "0xBC2B70", Offset = "0xBC1570", VA = "0x180BC2B70")]
    public PlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99B token=0x600D99B RVA=0xBC2B70");
    }

    [Token(Token = "0x600D99C")]
    [Address(RVA = "0xBC2C90", Offset = "0xBC1690", VA = "0x180BC2C90")]
    static PlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99C token=0x600D99C RVA=0xBC2C90");
    }

    [Token(Token = "0x600D99D")]
    [Address(RVA = "0xBC2E10", Offset = "0xBC1810", VA = "0x180BC2E10")]
    [CompilerGenerated]
    private void _003CRun_003Eb__34_1(bool x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99D token=0x600D99D RVA=0xBC2E10");
    }

    [Token(Token = "0x600D99E")]
    [Address(RVA = "0xBC2E40", Offset = "0xBC1840", VA = "0x180BC2E40")]
    [CompilerGenerated]
    private void _003CRun_003Eb__34_2(bool y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D99E token=0x600D99E RVA=0xBC2E40");
    }
}
