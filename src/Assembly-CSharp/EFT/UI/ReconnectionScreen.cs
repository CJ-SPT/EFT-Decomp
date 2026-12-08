// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A1D")]
public sealed class ReconnectionScreen : EftScreen<ReconnectionScreen.ReconnectionScreenController, ReconnectionScreen>
{
    [Token(Token = "0x2003A1E")]
    public sealed class ReconnectionScreenController
        : EftScreenManager.EftScreenController<ReconnectionScreenController, ReconnectionScreen>
    {
        [Token(Token = "0x4012C14")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action m_OnReconnectAction;

        [Token(Token = "0x4012C15")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action m_OnLeave;

        [Token(Token = "0x4012C16")]
        [FieldOffset(Offset = "0x68")]
        public readonly Profile ActiveProfile;

        [Token(Token = "0x4012C17")]
        [FieldOffset(Offset = "0x70")]
        public readonly LocationSettings.Location Location;

        [Token(Token = "0x4012C18")]
        [FieldOffset(Offset = "0x78")]
        public readonly ESideType Side;

        [Token(Token = "0x4012C19")]
        [FieldOffset(Offset = "0x7C")]
        public readonly bool ReturnAllowed;

        [Token(Token = "0x4012C1A")]
        [FieldOffset(Offset = "0x7D")]
        public readonly bool NextScreenAllowed;

        [Token(Token = "0x4012C1B")]
        [FieldOffset(Offset = "0x80")]
        public readonly IEftSession Session;

        [Token(Token = "0x1700395E")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60163A6")]
            [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A6 token=0x60163A6 RVA=0xDBF4E0"); }
        }

        [Token(Token = "0x1700395F")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60163AB")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060163AB nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003960")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60163AC")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163AC token=0x60163AC RVA=0x90B070"); }
        }

        [Token(Token = "0x14000476")]
        public event Action OnReconnectAction
        {
            [Token(Token = "0x60163A7")]
            [Address(RVA = "0x16096D0", Offset = "0x16080D0", VA = "0x1816096D0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A7 token=0x60163A7 RVA=0x16096D0"); }
            [Token(Token = "0x60163A8")]
            [Address(RVA = "0x16097C0", Offset = "0x16081C0", VA = "0x1816097C0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A8 token=0x60163A8 RVA=0x16097C0"); }
        }

        [Token(Token = "0x14000477")]
        public event Action OnLeave
        {
            [Token(Token = "0x60163A9")]
            [Address(RVA = "0x16098B0", Offset = "0x16082B0", VA = "0x1816098B0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A9 token=0x60163A9 RVA=0x16098B0"); }
            [Token(Token = "0x60163AA")]
            [Address(RVA = "0x16099A0", Offset = "0x16083A0", VA = "0x1816099A0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163AA token=0x60163AA RVA=0x16099A0"); }
        }

        [Token(Token = "0x60163AD")]
        [Address(RVA = "0x1609A90", Offset = "0x1608490", VA = "0x181609A90")]
        public ReconnectionScreenController(
            Profile activeProfile,
            LocationSettings.Location location,
            ESideType side,
            bool returnAllowed,
            bool nextScreenAllowed,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163AD token=0x60163AD RVA=0x1609A90");
        }

        [Token(Token = "0x60163AE")]
        [Address(RVA = "0x1609C00", Offset = "0x1608600", VA = "0x181609C00")]
        public void Reconnect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163AE token=0x60163AE RVA=0x1609C00");
        }

        [Token(Token = "0x60163AF")]
        [Address(RVA = "0x1609C20", Offset = "0x1608620", VA = "0x181609C20")]
        public void Leave()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163AF token=0x60163AF RVA=0x1609C20");
        }
    }

    [Token(Token = "0x4012C0D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _reconnectButton;

    [Token(Token = "0x4012C0E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012C0F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _exitButton;

    [Token(Token = "0x4012C10")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _locationName;

    [Token(Token = "0x4012C11")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private PlayerLevelPanel _levelPanel;

    [Token(Token = "0x4012C12")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4012C13")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private MatchmakerBannersPanel _bannersPanel;

    [Token(Token = "0x601639A")]
    [Address(RVA = "0x1608E40", Offset = "0x1607840", VA = "0x181608E40", Slot = "25")]
    public override void Show(ReconnectionScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639A token=0x601639A RVA=0x1608E40");
    }

    [Token(Token = "0x601639B")]
    [Address(RVA = "0x1608E90", Offset = "0x1607890", VA = "0x181608E90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639B token=0x601639B RVA=0x1608E90");
    }

    [Token(Token = "0x601639C")]
    [Address(RVA = "0x1609000", Offset = "0x1607A00", VA = "0x181609000")]
    private void Show(
        Profile activeProfile,
        [CanBeNull] LocationSettings.Location location,
        ESideType side,
        bool returnAllowed,
        bool nextScreenAllowed,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639C token=0x601639C RVA=0x1609000");
    }

    [Token(Token = "0x601639D")]
    [Address(RVA = "0x16093D0", Offset = "0x1607DD0", VA = "0x1816093D0")]
    private void SetButtonsAvailability(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639D token=0x601639D RVA=0x16093D0");
    }

    [Token(Token = "0x601639E")]
    [Address(RVA = "0x1609460", Offset = "0x1607E60", VA = "0x181609460", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639E token=0x601639E RVA=0x1609460");
    }

    [Token(Token = "0x601639F")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601639F token=0x601639F RVA=0x142C8A0");
    }

    [Token(Token = "0x60163A0")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A0 token=0x60163A0 RVA=0x90B070");
    }

    [Token(Token = "0x60163A1")]
    [Address(RVA = "0x16094B0", Offset = "0x1607EB0", VA = "0x1816094B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A1 token=0x60163A1 RVA=0x16094B0");
    }

    [Token(Token = "0x60163A2")]
    [Address(RVA = "0x1609520", Offset = "0x1607F20", VA = "0x181609520")]
    public ReconnectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A2 token=0x60163A2 RVA=0x1609520");
    }

    [Token(Token = "0x60163A3")]
    [Address(RVA = "0x1609560", Offset = "0x1607F60", VA = "0x181609560")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A3 token=0x60163A3 RVA=0x1609560");
    }

    [Token(Token = "0x60163A4")]
    [Address(RVA = "0x16095A0", Offset = "0x1607FA0", VA = "0x1816095A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A4 token=0x60163A4 RVA=0x16095A0");
    }

    [Token(Token = "0x60163A5")]
    [Address(RVA = "0x16095F0", Offset = "0x1607FF0", VA = "0x1816095F0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__9_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163A5 token=0x60163A5 RVA=0x16095F0");
    }
}
