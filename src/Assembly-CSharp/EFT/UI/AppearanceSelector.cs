// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Arena.UI;
using EFT.Customization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using PlayerIcons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037CD")]
public sealed class AppearanceSelector : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037CE")]
    [CompilerGenerated]
    private struct _003CPlayVoice_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AppearanceSelector _003C_003E4__this;

        [Token(Token = "0x4011F58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int selectedIndex;

        [Token(Token = "0x4011F59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<TagBank> _003C_003Eu__1;

        [Token(Token = "0x601566C")]
        [Address(RVA = "0x14CC1D0", Offset = "0x14CABD0", VA = "0x1814CC1D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566C token=0x601566C RVA=0x14CC1D0");
        }

        [Token(Token = "0x601566D")]
        [Address(RVA = "0x14CC780", Offset = "0x14CB180", VA = "0x1814CC780", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566D token=0x601566D RVA=0x14CC780");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037CF")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AppearanceSelector _003C_003E4__this;

        [Token(Token = "0x4011F5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile previewProfile;

        [Token(Token = "0x4011F5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public PlayerIconCreatorMaterialChanger materialChanger;

        [Token(Token = "0x4011F5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601566E")]
        [Address(RVA = "0x14CC7E0", Offset = "0x14CB1E0", VA = "0x1814CC7E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566E token=0x601566E RVA=0x14CC7E0");
        }

        [Token(Token = "0x601566F")]
        [Address(RVA = "0x14CD290", Offset = "0x14CBC90", VA = "0x1814CD290", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566F token=0x601566F RVA=0x14CD290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037D0")]
    [CompilerGenerated]
    private struct _003CUpdatePreview_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AppearanceSelector _003C_003E4__this;

        [Token(Token = "0x4011F63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015670")]
        [Address(RVA = "0x14CD2F0", Offset = "0x14CBCF0", VA = "0x1814CD2F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015670 token=0x6015670 RVA=0x14CD2F0");
        }

        [Token(Token = "0x6015671")]
        [Address(RVA = "0x14CD640", Offset = "0x14CC040", VA = "0x1814CD640", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015671 token=0x6015671 RVA=0x14CD640");
        }
    }

    [Token(Token = "0x4011F41")]
    private const string VOICE_PREVIEW_TOOLTIP = "Appearance/VoicePreview";

    [Token(Token = "0x4011F42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly EquipmentSlot[] HIDDEN_SLOTS;

    [Token(Token = "0x4011F43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DropDownBox _voiceSelector;

    [Token(Token = "0x4011F44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private FaceCardView _faceCardPrefab;

    [Token(Token = "0x4011F45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _faceCardsViewport;

    [Token(Token = "0x4011F46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ToggleGroup _faceCardToggleGroup;

    [Token(Token = "0x4011F47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private PlayerProfilePreview _preview;

    [Token(Token = "0x4011F48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _bearIcon;

    [Token(Token = "0x4011F49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _usecIcon;

    [Token(Token = "0x4011F4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUiButtonNewStyle _voicePreviewButton;

    [Token(Token = "0x4011F4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly List<FaceCardView> _faceCards;

    [Token(Token = "0x4011F4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly List<CustomizationHead> _heads;

    [Token(Token = "0x4011F4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly List<CustomizationPlayerVoice> _voices;

    [Token(Token = "0x4011F4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly Dictionary<int, TagBank> _voiceTagBanks;

    [Token(Token = "0x4011F4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Profile _previewProfile;

    [Token(Token = "0x4011F50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private PlayerIconCreatorMaterialChanger _materialChanger;

    [Token(Token = "0x4011F51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private int _selectedHeadIndex;

    [Token(Token = "0x4011F52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private int _selectedVoiceIndex;

    [Token(Token = "0x4011F53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action<MongoID> m_OnHeadSelected;

    [Token(Token = "0x4011F54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action<MongoID> m_OnVoiceSelected;

    [Token(Token = "0x14000445")]
    public event Action<MongoID> OnHeadSelected
    {
        [Token(Token = "0x6015652")]
        [Address(RVA = "0x14C8BB0", Offset = "0x14C75B0", VA = "0x1814C8BB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015652 token=0x6015652 RVA=0x14C8BB0"); }
        [Token(Token = "0x6015653")]
        [Address(RVA = "0x14C8CD0", Offset = "0x14C76D0", VA = "0x1814C8CD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015653 token=0x6015653 RVA=0x14C8CD0"); }
    }

    [Token(Token = "0x14000446")]
    public event Action<MongoID> OnVoiceSelected
    {
        [Token(Token = "0x6015654")]
        [Address(RVA = "0x14C8DF0", Offset = "0x14C77F0", VA = "0x1814C8DF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015654 token=0x6015654 RVA=0x14C8DF0"); }
        [Token(Token = "0x6015655")]
        [Address(RVA = "0x14C8F10", Offset = "0x14C7910", VA = "0x1814C8F10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015655 token=0x6015655 RVA=0x14C8F10"); }
    }

    [Token(Token = "0x6015656")]
    [Address(RVA = "0x14C9030", Offset = "0x14C7A30", VA = "0x1814C9030")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__24))]
    public Task Show(Profile previewProfile, [Optional] PlayerIconCreatorMaterialChanger materialChanger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015656 token=0x6015656 RVA=0x14C9030");
    }

    [Token(Token = "0x6015657")]
    [Address(RVA = "0x14C92A0", Offset = "0x14C7CA0", VA = "0x1814C92A0")]
    public void SetHead(MongoID headId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015657 token=0x6015657 RVA=0x14C92A0");
    }

    [Token(Token = "0x6015658")]
    [Address(RVA = "0x14C9400", Offset = "0x14C7E00", VA = "0x1814C9400")]
    public void SetVoice(MongoID voiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015658 token=0x6015658 RVA=0x14C9400");
    }

    [Token(Token = "0x6015659")]
    [Address(RVA = "0x14C9500", Offset = "0x14C7F00", VA = "0x1814C9500")]
    private void CollectAvailableCustomization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015659 token=0x6015659 RVA=0x14C9500");
    }

    [Token(Token = "0x601565A")]
    [Address(RVA = "0x14C9C80", Offset = "0x14C8680", VA = "0x1814C9C80")]
    private void PrepareFaceSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565A token=0x601565A RVA=0x14C9C80");
    }

    [Token(Token = "0x601565B")]
    [Address(RVA = "0x14CA370", Offset = "0x14C8D70", VA = "0x1814CA370")]
    private void PrepareVoiceSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565B token=0x601565B RVA=0x14CA370");
    }

    [Token(Token = "0x601565C")]
    [Address(RVA = "0x14CA730", Offset = "0x14C9130", VA = "0x1814CA730")]
    private string[] GetVoiceNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565C token=0x601565C RVA=0x14CA730");
    }

    [Token(Token = "0x601565D")]
    [Address(RVA = "0x14CA8F0", Offset = "0x14C92F0", VA = "0x1814CA8F0")]
    [AsyncStateMachine(typeof(_003CUpdatePreview_003Ed__31))]
    private Task UpdatePreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565D token=0x601565D RVA=0x14CA8F0");
    }

    [Token(Token = "0x601565E")]
    [Address(RVA = "0x14CAAA0", Offset = "0x14C94A0", VA = "0x1814CAAA0")]
    private void HideSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565E token=0x601565E RVA=0x14CAAA0");
    }

    [Token(Token = "0x601565F")]
    [Address(RVA = "0x14CAD30", Offset = "0x14C9730", VA = "0x1814CAD30")]
    private void HeadValueChangedHandler(int selectedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601565F token=0x601565F RVA=0x14CAD30");
    }

    [Token(Token = "0x6015660")]
    [Address(RVA = "0x14CAF20", Offset = "0x14C9920", VA = "0x1814CAF20")]
    private void VoiceValueChangedHandler(int selectedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015660 token=0x6015660 RVA=0x14CAF20");
    }

    [Token(Token = "0x6015661")]
    [Address(RVA = "0x14CB070", Offset = "0x14C9A70", VA = "0x1814CB070")]
    private void PreviewVoice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015661 token=0x6015661 RVA=0x14CB070");
    }

    [Token(Token = "0x6015662")]
    [Address(RVA = "0x14CB300", Offset = "0x14C9D00", VA = "0x1814CB300")]
    [AsyncStateMachine(typeof(_003CPlayVoice_003Ed__36))]
    private Task PlayVoice(int selectedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015662 token=0x6015662 RVA=0x14CB300");
    }

    [Token(Token = "0x6015663")]
    [Address(RVA = "0x14CB4C0", Offset = "0x14C9EC0", VA = "0x1814CB4C0")]
    private int FindHeadIndex(MongoID headId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015663 token=0x6015663 RVA=0x14CB4C0");
    }

    [Token(Token = "0x6015664")]
    [Address(RVA = "0x14CB640", Offset = "0x14CA040", VA = "0x1814CB640")]
    private int FindVoiceIndex(MongoID voiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015664 token=0x6015664 RVA=0x14CB640");
    }

    [Token(Token = "0x6015665")]
    [Address(RVA = "0x14CB7C0", Offset = "0x14CA1C0", VA = "0x1814CB7C0")]
    private void DragHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015665 token=0x6015665 RVA=0x14CB7C0");
    }

    [Token(Token = "0x6015666")]
    [Address(RVA = "0x14CB810", Offset = "0x14CA210", VA = "0x1814CB810")]
    private void SetSideIconActive(bool active, [Optional] EPlayerSide? side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015666 token=0x6015666 RVA=0x14CB810");
    }

    [Token(Token = "0x6015667")]
    [Address(RVA = "0x14CBA30", Offset = "0x14CA430", VA = "0x1814CBA30", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015667 token=0x6015667 RVA=0x14CBA30");
    }

    [Token(Token = "0x6015668")]
    [Address(RVA = "0x14CBC20", Offset = "0x14CA620", VA = "0x1814CBC20")]
    public AppearanceSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015668 token=0x6015668 RVA=0x14CBC20");
    }

    [Token(Token = "0x6015669")]
    [Address(RVA = "0x14CBEC0", Offset = "0x14CA8C0", VA = "0x1814CBEC0")]
    static AppearanceSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015669 token=0x6015669 RVA=0x14CBEC0");
    }

    [Token(Token = "0x601566A")]
    [Address(RVA = "0x14CBFA0", Offset = "0x14CA9A0", VA = "0x1814CBFA0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566A token=0x601566A RVA=0x14CBFA0");
    }

    [Token(Token = "0x601566B")]
    [Address(RVA = "0x14CC120", Offset = "0x14CAB20", VA = "0x1814CC120")]
    [CompilerGenerated]
    private void _003CShow_003Eb__24_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601566B token=0x601566B RVA=0x14CC120");
    }
}
