// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DB8")]
public sealed class EftScreenManager : ScreenManager<EEftScreenType>
{
    [Token(Token = "0x2003DB9")]
    public abstract class EftScreenController<TController, TScreen> : ScreenController<TController, TScreen>
        where TController : EftScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, EEftScreenType>
    {
        [Token(Token = "0x2003DBA")]
        [CompilerGenerated]
        private static class _003C_003EO
        {
            [Token(Token = "0x4013EE9")]
            [FieldOffset(Offset = "0x0")]
            public static Action<bool> _003C0_003E__SetIgnoreInput;
        }

        [Token(Token = "0x17003B40")]
        protected virtual bool RotateEnvironment
        {
            [Token(Token = "0x6017719")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017719 token=0x6017719 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B41")]
        protected virtual bool MainEnvironment
        {
            [Token(Token = "0x601771A")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771A token=0x601771A RVA=unavailable"); }
        }

        [Token(Token = "0x17003B42")]
        protected virtual EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x601771B")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771B token=0x601771B RVA=unavailable"); }
        }

        [Token(Token = "0x17003B43")]
        protected virtual EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601771C")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771C token=0x601771C RVA=unavailable"); }
        }

        [Token(Token = "0x17003B44")]
        protected virtual EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601771D")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771D token=0x601771D RVA=unavailable"); }
        }

        [Token(Token = "0x17003B45")]
        protected virtual string TaskBarButtonCustomTooltip
        {
            [Token(Token = "0x601771E")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771E token=0x601771E RVA=unavailable"); }
        }

        [Token(Token = "0x17003B46")]
        protected virtual EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x601771F")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601771F token=0x601771F RVA=unavailable"); }
        }

        [Token(Token = "0x17003B47")]
        protected virtual EStateSwitcher CameraBlur
        {
            [Token(Token = "0x6017720")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017720 token=0x6017720 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B48")]
        protected virtual EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6017721")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017721 token=0x6017721 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B49")]
        protected virtual EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6017722")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017722 token=0x6017722 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B4A")]
        protected virtual EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6017723")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017723 token=0x6017723 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B4B")]
        protected virtual EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6017724")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017724 token=0x6017724 RVA=unavailable"); }
        }

        [Token(Token = "0x6017725")]
        protected override void PrepareEnvironment()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017725 token=0x6017725 RVA=unavailable");
        }

        [Token(Token = "0x6017726")]
        private void UpdateScreenFrameRate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017726 token=0x6017726 RVA=unavailable");
        }

        [Token(Token = "0x6017727")]
        protected EftScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017727 token=0x6017727 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013EE7")]
    [FieldOffset(Offset = "0x0")]
    private static EftScreenManager _instance;

    [Token(Token = "0x4013EE8")]
    [FieldOffset(Offset = "0x30")]
    private Action _openChatAction;

    [Token(Token = "0x17003B3E")]
    public static EftScreenManager Instance
    {
        [Token(Token = "0x6017713")]
        [Address(RVA = "0x17C8660", Offset = "0x17C7060", VA = "0x1817C8660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017713 token=0x6017713 RVA=0x17C8660"); }
    }

    [Token(Token = "0x17003B3F")]
    protected override IBaseScreenController<EEftScreenType> CurrentBaseScreenController
    {
        [Token(Token = "0x6017715")]
        [Address(RVA = "0x17C8A90", Offset = "0x17C7490", VA = "0x1817C8A90", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017715 token=0x6017715 RVA=0x17C8A90"); }
    }

    [Token(Token = "0x6017714")]
    [Address(RVA = "0x17C88D0", Offset = "0x17C72D0", VA = "0x1817C88D0")]
    private EftScreenManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017714 token=0x6017714 RVA=0x17C88D0");
    }

    [Token(Token = "0x6017716")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void InitChatScreen(Action openChatAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017716 token=0x6017716 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6017717")]
    [Address(RVA = "0x17C8BF0", Offset = "0x17C75F0", VA = "0x1817C8BF0")]
    public void OpenChatScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017717 token=0x6017717 RVA=0x17C8BF0");
    }

    [Token(Token = "0x6017718")]
    [Address(RVA = "0x17C8CA0", Offset = "0x17C76A0", VA = "0x1817C8CA0")]
    public void ReturnToSpecificScreen(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017718 token=0x6017718 RVA=0x17C8CA0");
    }
}
