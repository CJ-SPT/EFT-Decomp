// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002115")]
public abstract class GamePlayerOwner : PlayerOwner
{
    [Serializable]
    [Token(Token = "0x2002116")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BF84")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BF85")]
        [FieldOffset(Offset = "0x8")]
        public static Func<UIInputNode, bool> _003C_003E9__59_0;

        [Token(Token = "0x400BF86")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GridItemAddress, bool> _003C_003E9__86_2;

        [Token(Token = "0x400BF87")]
        [FieldOffset(Offset = "0x18")]
        public static Func<GridItemAddress, int> _003C_003E9__86_3;

        [Token(Token = "0x400BF88")]
        [FieldOffset(Offset = "0x20")]
        public static Func<TacticalComboVisualController, Transform> _003C_003E9__93_0;

        [Token(Token = "0x400BF89")]
        [FieldOffset(Offset = "0x28")]
        public static Func<Slot, Item> _003C_003E9__105_0;

        [Token(Token = "0x400BF8A")]
        [FieldOffset(Offset = "0x30")]
        public static Func<LightComponent, LightsState> _003C_003E9__105_1;

        [Token(Token = "0x400BF8B")]
        [FieldOffset(Offset = "0x38")]
        public static Func<LightsState, bool> _003C_003E9__105_2;

        [Token(Token = "0x600D62B")]
        [Address(RVA = "0xB77A50", Offset = "0xB76450", VA = "0x180B77A50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62B token=0x600D62B RVA=0xB77A50");
        }

        [Token(Token = "0x600D62C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62C token=0x600D62C RVA=0x6C2000");
        }

        [Token(Token = "0x600D62D")]
        [Address(RVA = "0xB77AF0", Offset = "0xB764F0", VA = "0x180B77AF0")]
        internal bool _003CStop_003Eb__59_0(UIInputNode child)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62D token=0x600D62D RVA=0xB77AF0");
        }

        [Token(Token = "0x600D62E")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CSwitchMagazine_003Eb__86_2(GridItemAddress g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62E token=0x600D62E RVA=0x76A2A0");
        }

        [Token(Token = "0x600D62F")]
        [Address(RVA = "0x76A2B0", Offset = "0x768CB0", VA = "0x18076A2B0")]
        internal int _003CSwitchMagazine_003Eb__86_3(GridItemAddress g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62F token=0x600D62F RVA=0x76A2B0");
        }

        [Token(Token = "0x600D630")]
        [Address(RVA = "0xB77C00", Offset = "0xB76600", VA = "0x180B77C00")]
        internal Transform _003CParentedModelChangeHandler_003Eb__93_0(TacticalComboVisualController x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D630 token=0x600D630 RVA=0xB77C00");
        }

        [Token(Token = "0x600D631")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CReleaseTactical_003Eb__105_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D631 token=0x600D631 RVA=0x7BF060");
        }

        [Token(Token = "0x600D632")]
        [Address(RVA = "0xB5C0D0", Offset = "0xB5AAD0", VA = "0x180B5C0D0")]
        internal LightsState _003CReleaseTactical_003Eb__105_1(LightComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D632 token=0x600D632 RVA=0xB5C0D0");
        }

        [Token(Token = "0x600D633")]
        [Address(RVA = "0x947E50", Offset = "0x946850", VA = "0x180947E50")]
        internal bool _003CReleaseTactical_003Eb__105_2(LightsState x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D633 token=0x600D633 RVA=0x947E50");
        }
    }

    [Token(Token = "0x2002117")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0<TPlayerOwner>
        where TPlayerOwner : GamePlayerOwner
    {
        [Token(Token = "0x400BF8C")]
        [FieldOffset(Offset = "0x0")]
        public TPlayerOwner owner;

        [Token(Token = "0x400BF8D")]
        [FieldOffset(Offset = "0x0")]
        public Player player;

        [Token(Token = "0x600D634")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D634 token=0x600D634 RVA=unavailable");
        }

        [Token(Token = "0x600D635")]
        internal void _003CCreate_003Eg__RemoveItemHandler_007C0(RemoveItemEventArgs removeItemEventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D635 token=0x600D635 RVA=unavailable");
        }

        [Token(Token = "0x600D636")]
        internal void _003CCreate_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D636 token=0x600D636 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002118")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass104_0
    {
        [Token(Token = "0x400BF8E")]
        [FieldOffset(Offset = "0x10")]
        public GamePlayerOwner _003C_003E4__this;

        [Token(Token = "0x400BF8F")]
        [FieldOffset(Offset = "0x18")]
        public WishlistManager wishlistManager;

        [Token(Token = "0x600D637")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass104_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D637 token=0x600D637 RVA=0x6C2000");
        }

        [Token(Token = "0x600D638")]
        [Address(RVA = "0xB77C20", Offset = "0xB76620", VA = "0x180B77C20")]
        internal void _003CInitWishlist_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D638 token=0x600D638 RVA=0xB77C20");
        }

        [Token(Token = "0x600D639")]
        [Address(RVA = "0xB77CE0", Offset = "0xB766E0", VA = "0x180B77CE0")]
        internal void _003CInitWishlist_003Eg__OnItemAdded_007C1(AddItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D639 token=0x600D639 RVA=0xB77CE0");
        }
    }

    [Token(Token = "0x2002119")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass86_0
    {
        [Token(Token = "0x400BF90")]
        [FieldOffset(Offset = "0x10")]
        public Item searchItem;

        [Token(Token = "0x600D63A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass86_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D63A token=0x600D63A RVA=0x6C2000");
        }

        [Token(Token = "0x600D63B")]
        [Address(RVA = "0x76C310", Offset = "0x76AD10", VA = "0x18076C310")]
        internal GridItemAddress _003CSwitchMagazine_003Eb__1(Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D63B token=0x600D63B RVA=0x76C310");
        }
    }

    [Token(Token = "0x400BF6D")]
    [FieldOffset(Offset = "0x0")]
    private static EIgnoreInputSource _ignoreInputSource;

    [Token(Token = "0x400BF6E")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static bool IgnoreInputInNPCDialog__BackingField;

    [Token(Token = "0x400BF6F")]
    [FieldOffset(Offset = "0x5")]
    [CompilerGenerated]
    private static bool IgnoreInputWithKeepResetLook__BackingField;

    [Token(Token = "0x400BF70")]
    [FieldOffset(Offset = "0xC8")]
    private Coroutine _dropdownCoroutine;

    [Token(Token = "0x400BF71")]
    [FieldOffset(Offset = "0xD0")]
    private bool _quickMumbleAvailable;

    [Token(Token = "0x400BF72")]
    [FieldOffset(Offset = "0xD8")]
    protected LocationSettings.Location _location;

    [Token(Token = "0x400BF73")]
    [FieldOffset(Offset = "0xE0")]
    private BattleUIPanelExtraction _objectivesPanel;

    [Token(Token = "0x400BF74")]
    [FieldOffset(Offset = "0xE8")]
    protected ExtractionTimersPanel _timerPanel;

    [Token(Token = "0x400BF75")]
    [FieldOffset(Offset = "0xF0")]
    private ConsoleScreen _console;

    [Token(Token = "0x400BF76")]
    [FieldOffset(Offset = "0xF8")]
    private IFirearmHandsController _firearmHandsController;

    [Token(Token = "0x400BF77")]
    [FieldOffset(Offset = "0x100")]
    private readonly CompositeDisposable _handsControllerDisposable;

    [Token(Token = "0x400BF78")]
    [FieldOffset(Offset = "0x108")]
    private bool _exitScreenVisible;

    [Token(Token = "0x400BF79")]
    [FieldOffset(Offset = "0x110")]
    protected InsuranceCompany _insurance;

    [Token(Token = "0x400BF7A")]
    [FieldOffset(Offset = "0x118")]
    private bool _isBreachingAngle;

    [Token(Token = "0x400BF7B")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private IEftSession Session__BackingField;

    [Token(Token = "0x400BF7C")]
    [FieldOffset(Offset = "0x128")]
    protected IBattleUIScreenController BattleUIScreenController;

    [Token(Token = "0x400BF7D")]
    [FieldOffset(Offset = "0x130")]
    protected GameDateTime _gameDateTime;

    [Token(Token = "0x400BF7E")]
    [FieldOffset(Offset = "0x8")]
    private static Player _myPlayer;

    [Token(Token = "0x400BF7F")]
    [FieldOffset(Offset = "0x138")]
    private readonly HashSet<MongoID> _wishlistItemsIgnoreNotification;

    [Token(Token = "0x400BF80")]
    [FieldOffset(Offset = "0x140")]
    protected HeadLightsValidator _headLightsValidator;

    [Token(Token = "0x400BF81")]
    [FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private Action m_OnLeave;

    [Token(Token = "0x400BF82")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static IHandsInputTranslator MyHandsInputTranslator__BackingField;

    [Token(Token = "0x400BF83")]
    [FieldOffset(Offset = "0x150")]
    public readonly BindableState<AvailableInteractionState> AvailableInteractionState;

    [Token(Token = "0x17001EAB")]
    private static bool IgnoreInput
    {
        [Token(Token = "0x600D5D9")]
        [Address(RVA = "0xB71900", Offset = "0xB70300", VA = "0x180B71900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5D9 token=0x600D5D9 RVA=0xB71900"); }
    }

    [Token(Token = "0x17001EAC")]
    public LocationSettings.Location Location
    {
        [Token(Token = "0x600D5DA")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        get
        {
            // Reimplemented token=0x0600D5DA nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._location;
        }
    }

    [Token(Token = "0x17001EAD")]
    public static bool IgnoreInputInNPCDialog
    {
        [Token(Token = "0x600D5DB")]
        [Address(RVA = "0xB71940", Offset = "0xB70340", VA = "0x180B71940")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5DB token=0x600D5DB RVA=0xB71940"); }
        [Token(Token = "0x600D5DC")]
        [Address(RVA = "0xB71980", Offset = "0xB70380", VA = "0x180B71980")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5DC token=0x600D5DC RVA=0xB71980"); }
    }

    [Token(Token = "0x17001EAE")]
    public static bool IgnoreInputWithKeepResetLook
    {
        [Token(Token = "0x600D5DD")]
        [Address(RVA = "0xB719D0", Offset = "0xB703D0", VA = "0x180B719D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5DD token=0x600D5DD RVA=0xB719D0"); }
        [Token(Token = "0x600D5DE")]
        [Address(RVA = "0xB71A10", Offset = "0xB70410", VA = "0x180B71A10")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5DE token=0x600D5DE RVA=0xB71A10"); }
    }

    [Token(Token = "0x17001EAF")]
    protected IEftSession Session
    {
        [Token(Token = "0x600D5DF")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D5DF nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Session__BackingField;
        }
        [Token(Token = "0x600D5E0")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E0 token=0x600D5E0 RVA=0x7231C0"); }
    }

    [Token(Token = "0x17001EB0")]
    public static Player MyPlayer
    {
        [Token(Token = "0x600D5E3")]
        [Address(RVA = "0xB71C60", Offset = "0xB70660", VA = "0x180B71C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E3 token=0x600D5E3 RVA=0xB71C60"); }
    }

    [Token(Token = "0x17001EB1")]
    public static IHandsInputTranslator MyHandsInputTranslator
    {
        [Token(Token = "0x600D5E4")]
        [Address(RVA = "0xB71CA0", Offset = "0xB706A0", VA = "0x180B71CA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E4 token=0x600D5E4 RVA=0xB71CA0"); }
        [Token(Token = "0x600D5E5")]
        [Address(RVA = "0xB71CE0", Offset = "0xB706E0", VA = "0x180B71CE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E5 token=0x600D5E5 RVA=0xB71CE0"); }
    }

    [Token(Token = "0x17001EB2")]
    public override IHandsInputTranslator HandsInputTranslator
    {
        [Token(Token = "0x600D5E6")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E6 token=0x600D5E6 RVA=0x702D30"); }
        [Token(Token = "0x600D5E7")]
        [Address(RVA = "0xB71D80", Offset = "0xB70780", VA = "0x180B71D80", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E7 token=0x600D5E7 RVA=0xB71D80"); }
    }

    [Token(Token = "0x1400026F")]
    public event Action OnLeave
    {
        [Token(Token = "0x600D5E1")]
        [Address(RVA = "0xB71A60", Offset = "0xB70460", VA = "0x180B71A60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E1 token=0x600D5E1 RVA=0xB71A60"); }
        [Token(Token = "0x600D5E2")]
        [Address(RVA = "0xB71B60", Offset = "0xB70560", VA = "0x180B71B60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E2 token=0x600D5E2 RVA=0xB71B60"); }
    }

    [Token(Token = "0x600D5D8")]
    internal static TPlayerOwner Create<TPlayerOwner>(
        Player player,
        IInputTree inputTree,
        InsuranceCompany insurance,
        IEftSession session,
        GameUI gameUI,
        GameDateTime gameDateTime,
        [CanBeNull] LocationSettings.Location location
    )
        where TPlayerOwner : GamePlayerOwner
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5D8 token=0x600D5D8 RVA=unavailable");
    }

    [Token(Token = "0x600D5E8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E8 token=0x600D5E8 RVA=0x6C2000");
    }

    [Token(Token = "0x600D5E9")]
    [Address(RVA = "0xB71DE0", Offset = "0xB707E0", VA = "0x180B71DE0")]
    private void ConfigureUIContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5E9 token=0x600D5E9 RVA=0xB71DE0");
    }

    [Token(Token = "0x600D5EA")]
    [Address(RVA = "0xB72000", Offset = "0xB70A00", VA = "0x180B72000")]
    protected void OnLeaveHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5EA token=0x600D5EA RVA=0xB72000");
    }

    [Token(Token = "0x600D5EB")]
    [Address(RVA = "0xB72020", Offset = "0xB70A20", VA = "0x180B72020", Slot = "19")]
    internal override void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5EB token=0x600D5EB RVA=0xB72020");
    }

    [Token(Token = "0x600D5EC")]
    [Address(RVA = "0xB72120", Offset = "0xB70B20", VA = "0x180B72120")]
    public static void SetIgnoreInput(bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5EC token=0x600D5EC RVA=0xB72120");
    }

    [Token(Token = "0x600D5ED")]
    [Address(RVA = "0xB72130", Offset = "0xB70B30", VA = "0x180B72130")]
    public static void SetIgnoreInput(bool ignore, EIgnoreInputSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5ED token=0x600D5ED RVA=0xB72130");
    }

    [Token(Token = "0x600D5EE")]
    [Address(RVA = "0xB721B0", Offset = "0xB70BB0", VA = "0x180B721B0")]
    public static void SetIgnoreInputInNPCDialog(bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5EE token=0x600D5EE RVA=0xB721B0");
    }

    [Token(Token = "0x600D5EF")]
    [Address(RVA = "0xB72200", Offset = "0xB70C00", VA = "0x180B72200")]
    public static void SetIgnoreInputWithKeepResetLook(bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5EF token=0x600D5EF RVA=0xB72200");
    }

    [Token(Token = "0x600D5F0")]
    [Address(RVA = "0xB72250", Offset = "0xB70C50", VA = "0x180B72250")]
    public static void AddIgnoreInputCommands(IEnumerable<ECommand> commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F0 token=0x600D5F0 RVA=0xB72250");
    }

    [Token(Token = "0x600D5F1")]
    [Address(RVA = "0xB724A0", Offset = "0xB70EA0", VA = "0x180B724A0")]
    public static void RemoveIgnoreInputCommands(IEnumerable<ECommand> commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F1 token=0x600D5F1 RVA=0xB724A0");
    }

    [Token(Token = "0x600D5F2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    protected virtual void InitBattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F2 token=0x600D5F2 RVA=0x6C2000");
    }

    [Token(Token = "0x600D5F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    protected virtual void ShowBattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F3 token=0x600D5F3 RVA=0x6C2000");
    }

    [Token(Token = "0x600D5F4")]
    [Address(RVA = "0xB726C0", Offset = "0xB710C0", VA = "0x180B726C0", Slot = "38")]
    protected override void CleanupOnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F4 token=0x600D5F4 RVA=0xB726C0");
    }

    [Token(Token = "0x600D5F5")]
    [Address(RVA = "0xB72790", Offset = "0xB71190", VA = "0x180B72790", Slot = "20")]
    internal override void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F5 token=0x600D5F5 RVA=0xB72790");
    }

    [Token(Token = "0x600D5F6")]
    protected abstract IEnumerator CloseBattleUi();

    [Token(Token = "0x600D5F7")]
    [Address(RVA = "0xB72CC0", Offset = "0xB716C0", VA = "0x180B72CC0")]
    public void CloseObjectivesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F7 token=0x600D5F7 RVA=0xB72CC0");
    }

    [Token(Token = "0x600D5F8")]
    [Address(RVA = "0xB72CF0", Offset = "0xB716F0", VA = "0x180B72CF0")]
    public void ShowObjectivesPanel(string textKey, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F8 token=0x600D5F8 RVA=0xB72CF0");
    }

    [Token(Token = "0x600D5F9")]
    [Address(RVA = "0xB72D30", Offset = "0xB71730", VA = "0x180B72D30")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5F9 token=0x600D5F9 RVA=0xB72D30");
    }

    [Token(Token = "0x600D5FA")]
    [Address(RVA = "0xB72EF0", Offset = "0xB718F0", VA = "0x180B72EF0")]
    private void HeadLightsValidator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FA token=0x600D5FA RVA=0xB72EF0");
    }

    [Token(Token = "0x600D5FB")]
    [Address(RVA = "0xB73110", Offset = "0xB71B10", VA = "0x180B73110")]
    private void OnOnShowFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FB token=0x600D5FB RVA=0xB73110");
    }

    [Token(Token = "0x600D5FC")]
    [Address(RVA = "0xB73180", Offset = "0xB71B80", VA = "0x180B73180")]
    private void OnShowAmmoCountZeroingPanel(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FC token=0x600D5FC RVA=0xB73180");
    }

    [Token(Token = "0x600D5FD")]
    [Address(RVA = "0xB731F0", Offset = "0xB71BF0", VA = "0x180B731F0")]
    private void PlayerOnOnShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FD token=0x600D5FD RVA=0xB731F0");
    }

    [Token(Token = "0x600D5FE")]
    [Address(RVA = "0xB73290", Offset = "0xB71C90", VA = "0x180B73290")]
    private void OnPropVisibilityChanged(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FE token=0x600D5FE RVA=0xB73290");
    }

    [Token(Token = "0x600D5FF")]
    [Address(RVA = "0xB73400", Offset = "0xB71E00", VA = "0x180B73400")]
    private void OnOnPhraseToldHandler(EPhraseTrigger trigger, TaggedClip match, TagBank bank, BaseSpeaker baseSpeaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D5FF token=0x600D5FF RVA=0xB73400");
    }

    [Token(Token = "0x600D600")]
    [Address(RVA = "0xB73760", Offset = "0xB72160", VA = "0x180B73760", Slot = "26")]
    protected override void MumbleStatusChangedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D600 token=0x600D600 RVA=0xB73760");
    }

    [Token(Token = "0x600D601")]
    [Address(RVA = "0xB738A0", Offset = "0xB722A0", VA = "0x180B738A0", Slot = "25")]
    protected override void MakeBindActionHandler(int command, bool aggressive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D601 token=0x600D601 RVA=0xB738A0");
    }

    [Token(Token = "0x600D602")]
    [Address(RVA = "0xB73A30", Offset = "0xB72430", VA = "0x180B73A30", Slot = "23")]
    protected override void QuickMumbleHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D602 token=0x600D602 RVA=0xB73A30");
    }

    [Token(Token = "0x600D603")]
    [Address(RVA = "0xB73A40", Offset = "0xB72440", VA = "0x180B73A40", Slot = "24")]
    protected override void MumbleDropdownChangedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D603 token=0x600D603 RVA=0xB73A40");
    }

    [Token(Token = "0x600D604")]
    [Address(RVA = "0xB738A0", Offset = "0xB722A0", VA = "0x180B738A0")]
    public void MakeBindAction(int index, bool aggressive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D604 token=0x600D604 RVA=0xB738A0");
    }

    [Token(Token = "0x600D605")]
    [Address(RVA = "0xB73AC0", Offset = "0xB724C0", VA = "0x180B73AC0")]
    public void PlayPhraseOrGesture(int actionId, bool aggressive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D605 token=0x600D605 RVA=0xB73AC0");
    }

    [Token(Token = "0x600D606")]
    [Address(RVA = "0xB73CB0", Offset = "0xB726B0", VA = "0x180B73CB0")]
    public void QuickMumbleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D606 token=0x600D606 RVA=0xB73CB0");
    }

    [Token(Token = "0x600D607")]
    [Address(RVA = "0xB73E90", Offset = "0xB72890", VA = "0x180B73E90")]
    public void ToggleMumbleDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D607 token=0x600D607 RVA=0xB73E90");
    }

    [Token(Token = "0x600D608")]
    [Address(RVA = "0xB73F00", Offset = "0xB72900", VA = "0x180B73F00")]
    public void CloseMumbleDropdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D608 token=0x600D608 RVA=0xB73F00");
    }

    [Token(Token = "0x600D609")]
    [Address(RVA = "0xB73F10", Offset = "0xB72910", VA = "0x180B73F10")]
    private void MumbleDropdown(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D609 token=0x600D609 RVA=0xB73F10");
    }

    [Token(Token = "0x600D60A")]
    [Address(RVA = "0xB741E0", Offset = "0xB72BE0", VA = "0x180B741E0")]
    private void DoorBreachMenuHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60A token=0x600D60A RVA=0xB741E0");
    }

    [Token(Token = "0x600D60B")]
    [Address(RVA = "0xB74350", Offset = "0xB72D50", VA = "0x180B74350", Slot = "10")]
    protected override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60B token=0x600D60B RVA=0xB74350");
    }

    [Token(Token = "0x600D60C")]
    [Address(RVA = "0xB745A0", Offset = "0xB72FA0", VA = "0x180B745A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60C token=0x600D60C RVA=0xB745A0");
    }

    [Token(Token = "0x600D60D")]
    [Address(RVA = "0xB74700", Offset = "0xB73100", VA = "0x180B74700")]
    private bool CanTranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60D token=0x600D60D RVA=0xB74700");
    }

    [Token(Token = "0x600D60E")]
    [Address(RVA = "0xB74830", Offset = "0xB73230", VA = "0x180B74830")]
    public Weapon GetCurrentWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60E token=0x600D60E RVA=0xB74830");
    }

    [Token(Token = "0x600D60F")]
    [Address(RVA = "0xB74890", Offset = "0xB73290", VA = "0x180B74890")]
    public bool CanSwitchMagazine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D60F token=0x600D60F RVA=0xB74890");
    }

    [Token(Token = "0x600D610")]
    [Address(RVA = "0xB749E0", Offset = "0xB733E0", VA = "0x180B749E0")]
    public void SwitchMagazine(Weapon weapon, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D610 token=0x600D610 RVA=0xB749E0");
    }

    [Token(Token = "0x600D611")]
    [Address(RVA = "0xB750E0", Offset = "0xB73AE0", VA = "0x180B750E0")]
    public bool CanUseMeds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D611 token=0x600D611 RVA=0xB750E0");
    }

    [Token(Token = "0x600D612")]
    [Address(RVA = "0xB751F0", Offset = "0xB73BF0", VA = "0x180B751F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D612 token=0x600D612 RVA=0xB751F0");
    }

    [Token(Token = "0x600D613")]
    [Address(RVA = "0xB75590", Offset = "0xB73F90", VA = "0x180B75590", Slot = "43")]
    protected virtual bool TranslateInventoryScreenInput(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D613 token=0x600D613 RVA=0xB75590");
    }

    [Token(Token = "0x600D614")]
    [Address(RVA = "0xB75620", Offset = "0xB74020", VA = "0x180B75620", Slot = "44")]
    protected virtual bool TranslateExitScreenInput(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D614 token=0x600D614 RVA=0xB75620");
    }

    [Token(Token = "0x600D615")]
    public abstract void CloseInventoryIfOpen();

    [Token(Token = "0x600D616")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    public virtual void ShowInventoryScreenLoot(CompoundItem loot, Action callback, bool isFakeContainer = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D616 token=0x600D616 RVA=0x6C2000");
    }

    [Token(Token = "0x600D617")]
    [Address(RVA = "0xB75670", Offset = "0xB74070", VA = "0x180B75670")]
    private void ParentedModelChangeHandler(GameObject model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D617 token=0x600D617 RVA=0xB75670");
    }

    [Token(Token = "0x600D618")]
    [Address(RVA = "0xB759D0", Offset = "0xB743D0", VA = "0x180B759D0", Slot = "47")]
    protected virtual void InteractionsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D618 token=0x600D618 RVA=0xB759D0");
    }

    [Token(Token = "0x600D619")]
    [Address(RVA = "0xB75AE0", Offset = "0xB744E0", VA = "0x180B75AE0")]
    public void ClearInteractionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D619 token=0x600D619 RVA=0xB75AE0");
    }

    [Token(Token = "0x600D61A")]
    [Address(RVA = "0xB75B10", Offset = "0xB74510", VA = "0x180B75B10")]
    public void DisplayPreloaderUiNotification(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61A token=0x600D61A RVA=0xB75B10");
    }

    [Token(Token = "0x600D61B")]
    [Address(RVA = "0xB75BB0", Offset = "0xB745B0", VA = "0x180B75BB0", Slot = "27")]
    protected override void SetHandsController(IFirearmHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61B token=0x600D61B RVA=0xB75BB0");
    }

    [Token(Token = "0x600D61C")]
    [Address(RVA = "0xB75DC0", Offset = "0xB747C0", VA = "0x180B75DC0")]
    private void CompassStateChanged(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61C token=0x600D61C RVA=0xB75DC0");
    }

    [Token(Token = "0x600D61D")]
    [Address(RVA = "0xB75E50", Offset = "0xB74850", VA = "0x180B75E50", Slot = "28")]
    protected override void SetHandsController(IGrenadeController grenadeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61D token=0x600D61D RVA=0xB75E50");
    }

    [Token(Token = "0x600D61E")]
    [Address(RVA = "0xB75EF0", Offset = "0xB748F0", VA = "0x180B75EF0", Slot = "32")]
    protected override void SetHandsController(IEmptyHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61E token=0x600D61E RVA=0xB75EF0");
    }

    [Token(Token = "0x600D61F")]
    [Address(RVA = "0xB75FE0", Offset = "0xB749E0", VA = "0x180B75FE0", Slot = "31")]
    protected override void SetHandsController(IKnifeController knifeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D61F token=0x600D61F RVA=0xB75FE0");
    }

    [Token(Token = "0x600D620")]
    [Address(RVA = "0xB76080", Offset = "0xB74A80", VA = "0x180B76080", Slot = "37")]
    protected override void ResetHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D620 token=0x600D620 RVA=0xB76080");
    }

    [Token(Token = "0x600D621")]
    [Address(RVA = "0xB760E0", Offset = "0xB74AE0", VA = "0x180B760E0")]
    private void InitWishlist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D621 token=0x600D621 RVA=0xB760E0");
    }

    [Token(Token = "0x600D622")]
    [Address(RVA = "0xB76650", Offset = "0xB75050", VA = "0x180B76650")]
    protected void ReleaseTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D622 token=0x600D622 RVA=0xB76650");
    }

    [Token(Token = "0x600D623")]
    [Address(RVA = "0xB76C50", Offset = "0xB75650", VA = "0x180B76C50")]
    private void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D623 token=0x600D623 RVA=0xB76C50");
    }

    [Token(Token = "0x600D624")]
    [Address(RVA = "0xB713E0", Offset = "0xB6FDE0", VA = "0x180B713E0")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D624 token=0x600D624 RVA=0xB713E0");
    }

    [Token(Token = "0x600D625")]
    [Address(RVA = "0xB76C60", Offset = "0xB75660", VA = "0x180B76C60")]
    protected GamePlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D625 token=0x600D625 RVA=0xB76C60");
    }

    [Token(Token = "0x600D626")]
    [Address(RVA = "0xB76ED0", Offset = "0xB758D0", VA = "0x180B76ED0")]
    [CompilerGenerated]
    private int _003COnPropVisibilityChanged_003Eb__68_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D626 token=0x600D626 RVA=0xB76ED0");
    }

    [Token(Token = "0x600D627")]
    [Address(RVA = "0xB77310", Offset = "0xB75D10", VA = "0x180B77310")]
    [CompilerGenerated]
    private void _003CMumbleDropdown_003Eb__79_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D627 token=0x600D627 RVA=0xB77310");
    }

    [Token(Token = "0x600D628")]
    [Address(RVA = "0xB773A0", Offset = "0xB75DA0", VA = "0x180B773A0")]
    [CompilerGenerated]
    private void _003CMumbleDropdown_003Eb__79_1(EPhraseTrigger x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D628 token=0x600D628 RVA=0xB773A0");
    }

    [Token(Token = "0x600D629")]
    [Address(RVA = "0xB77400", Offset = "0xB75E00", VA = "0x180B77400")]
    [CompilerGenerated]
    private void _003CMumbleDropdown_003Eb__79_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D629 token=0x600D629 RVA=0xB77400");
    }

    [Token(Token = "0x600D62A")]
    [Address(RVA = "0xB77410", Offset = "0xB75E10", VA = "0x180B77410")]
    [CompilerGenerated]
    private GridItemAddress _003CSwitchMagazine_003Eg__GetGridAddress_007C86_0(Item searchItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D62A token=0x600D62A RVA=0xB77410");
    }
}
