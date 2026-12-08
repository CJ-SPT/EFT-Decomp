// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003810")]
public sealed class EftValidateDeviceIdScreen
    : ValidateDeviceIdScreen<EftValidateDeviceIdScreen.EftValidateDeviceIdScreenControllerController, EEftScreenType>
{
    [Token(Token = "0x2003811")]
    public sealed class EftValidateDeviceIdScreenControllerController
        : EftScreenManager.EftScreenController<
            EftValidateDeviceIdScreenControllerController,
            ValidateDeviceIdScreen<EftValidateDeviceIdScreenControllerController, EEftScreenType>
        >,
            IValidateDeviceIdScreenController
    {
        [Token(Token = "0x401205E")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action<string> m_OnValidateDeviceId;

        [Token(Token = "0x170037EF")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601576B")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576B token=0x601576B RVA=0x90B070"); }
        }

        [Token(Token = "0x170037F0")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601576E")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576E token=0x601576E RVA=0x90B070"); }
        }

        [Token(Token = "0x1400044D")]
        public event Action<string> OnValidateDeviceId
        {
            [Token(Token = "0x601576C")]
            [Address(RVA = "0x14E0660", Offset = "0x14DF060", VA = "0x1814E0660", Slot = "53")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576C token=0x601576C RVA=0x14E0660"); }
            [Token(Token = "0x601576D")]
            [Address(RVA = "0x14E0770", Offset = "0x14DF170", VA = "0x1814E0770", Slot = "54")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576D token=0x601576D RVA=0x14E0770"); }
        }

        [Token(Token = "0x601576F")]
        [Address(RVA = "0x14E0880", Offset = "0x14DF280", VA = "0x1814E0880", Slot = "51")]
        public void ValidateDeviceId(string deviceId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576F token=0x601576F RVA=0x14E0880");
        }

        [Token(Token = "0x6015770")]
        [Address(RVA = "0x14E08A0", Offset = "0x14DF2A0", VA = "0x1814E08A0", Slot = "56")]
        public void ErrorShow(string err)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015770 token=0x6015770 RVA=0x14E08A0");
        }

        [Token(Token = "0x6015771")]
        [Address(RVA = "0x14E0920", Offset = "0x14DF320", VA = "0x1814E0920")]
        public EftValidateDeviceIdScreenControllerController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015771 token=0x6015771 RVA=0x14E0920");
        }
    }

    [Token(Token = "0x601576A")]
    [Address(RVA = "0x14E0620", Offset = "0x14DF020", VA = "0x1814E0620")]
    public EftValidateDeviceIdScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601576A token=0x601576A RVA=0x14E0620");
    }
}
