// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ChatShared;
using EFT.Expansions;
using EFT.HandBook;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Matchmaker;
using EFT.UI.Quests;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003995")]
public sealed class MenuTaskBar : UIInputNode, ISerializationCallbackReceiver, ISupportsPrefabSerialization
{
    [Token(Token = "0x2003996")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4012919")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__CloseTooltip;
    }

    [Serializable]
    [Token(Token = "0x2003997")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401291A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401291B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, bool>, bool> _003C_003E9__93_3;

        [Token(Token = "0x401291C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ItemsProducerBase, int> _003C_003E9__100_0;

        [Token(Token = "0x401291D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ItemsProducerBase, bool> _003C_003E9__113_0;

        [Token(Token = "0x401291E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action<PointerEventData> _003C_003E9__116_0;

        [Token(Token = "0x401291F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action<PointerEventData> _003C_003E9__116_1;

        [Token(Token = "0x4012920")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<UpdatableChatDialogue, bool> _003C_003E9__123_0;

        [Token(Token = "0x4012921")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<UpdatableChatDialogue, int> _003C_003E9__123_1;

        [Token(Token = "0x4012922")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<UpdatableChatDialogue, int> _003C_003E9__123_2;

        [Token(Token = "0x601608F")]
        [Address(RVA = "0x15CE750", Offset = "0x15CD150", VA = "0x1815CE750")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608F token=0x601608F RVA=0x15CE750");
        }

        [Token(Token = "0x6016090")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016090 token=0x6016090 RVA=0x6C2000");
        }

        [Token(Token = "0x6016091")]
        [Address(RVA = "0x15CE7F0", Offset = "0x15CD1F0", VA = "0x1815CE7F0")]
        internal bool _003CAwake_003Eb__93_3(KeyValuePair<MongoID, bool> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016091 token=0x6016091 RVA=0x15CE7F0");
        }

        [Token(Token = "0x6016092")]
        [Address(RVA = "0x15CE830", Offset = "0x15CD230", VA = "0x1815CE830")]
        internal int _003CInitHideout_003Eb__100_0(ItemsProducerBase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016092 token=0x6016092 RVA=0x15CE830");
        }

        [Token(Token = "0x6016093")]
        [Address(RVA = "0x15CE8A0", Offset = "0x15CD2A0", VA = "0x1815CE8A0")]
        internal bool _003CGetProducedItemsHandler_003Eb__113_0(ItemsProducerBase p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016093 token=0x6016093 RVA=0x15CE8A0");
        }

        [Token(Token = "0x6016094")]
        [Address(RVA = "0x15CE8E0", Offset = "0x15CD2E0", VA = "0x1815CE8E0")]
        internal void _003CUpdateExpansionsAvailability_003Eb__116_0(PointerEventData _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016094 token=0x6016094 RVA=0x15CE8E0");
        }

        [Token(Token = "0x6016095")]
        [Address(RVA = "0x15CE980", Offset = "0x15CD380", VA = "0x1815CE980")]
        internal void _003CUpdateExpansionsAvailability_003Eb__116_1(PointerEventData _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016095 token=0x6016095 RVA=0x15CE980");
        }

        [Token(Token = "0x6016096")]
        [Address(RVA = "0x15CE9D0", Offset = "0x15CD3D0", VA = "0x1815CE9D0")]
        internal bool _003CSetNewMessagesCount_003Eb__123_0(UpdatableChatDialogue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016096 token=0x6016096 RVA=0x15CE9D0");
        }

        [Token(Token = "0x6016097")]
        [Address(RVA = "0x15CE9F0", Offset = "0x15CD3F0", VA = "0x1815CE9F0")]
        internal int _003CSetNewMessagesCount_003Eb__123_1(UpdatableChatDialogue item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016097 token=0x6016097 RVA=0x15CE9F0");
        }

        [Token(Token = "0x6016098")]
        [Address(RVA = "0x15CEA10", Offset = "0x15CD410", VA = "0x1815CEA10")]
        internal int _003CSetNewMessagesCount_003Eb__123_2(UpdatableChatDialogue item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016098 token=0x6016098 RVA=0x15CEA10");
        }
    }

    [Token(Token = "0x2003998")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass101_0
    {
        [Token(Token = "0x4012923")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerPlayersController matchmakerPlayersController;

        [Token(Token = "0x4012924")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x6016099")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass101_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016099 token=0x6016099 RVA=0x6C2000");
        }

        [Token(Token = "0x601609A")]
        [Address(RVA = "0x15CEA30", Offset = "0x15CD430", VA = "0x1815CEA30")]
        internal void _003CInitGroupPanel_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609A token=0x601609A RVA=0x15CEA30");
        }
    }

    [Token(Token = "0x2003999")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass110_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200399A")]
        private struct _003C_003COnScreenChanged_003Eg__SelectToggle_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4012927")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4012928")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4012929")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass110_0 _003C_003E4__this;

            [Token(Token = "0x401292A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

            [Token(Token = "0x601609D")]
            [Address(RVA = "0x15CED50", Offset = "0x15CD750", VA = "0x1815CED50", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609D token=0x601609D RVA=0x15CED50");
            }

            [Token(Token = "0x601609E")]
            [Address(RVA = "0x15CF030", Offset = "0x15CDA30", VA = "0x1815CF030", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609E token=0x601609E RVA=0x15CF030");
            }
        }

        [Token(Token = "0x4012925")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x4012926")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AnimatedToggle toggleToSelect;

        [Token(Token = "0x601609B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass110_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609B token=0x601609B RVA=0x6C2000");
        }

        [Token(Token = "0x601609C")]
        [Address(RVA = "0x15CEBA0", Offset = "0x15CD5A0", VA = "0x1815CEBA0")]
        [AsyncStateMachine(typeof(_003C_003COnScreenChanged_003Eg__SelectToggle_007C0_003Ed))]
        internal Task _003COnScreenChanged_003Eg__SelectToggle_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609C token=0x601609C RVA=0x15CEBA0");
        }
    }

    [Token(Token = "0x200399B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass112_0
    {
        [Token(Token = "0x401292B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemsProducerBase producer;

        [Token(Token = "0x401292C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x601609F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass112_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601609F token=0x601609F RVA=0x6C2000");
        }

        [Token(Token = "0x60160A0")]
        [Address(RVA = "0x15CF090", Offset = "0x15CDA90", VA = "0x1815CF090")]
        internal void _003CRegisterProducer_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A0 token=0x60160A0 RVA=0x15CF090");
        }

        [Token(Token = "0x60160A1")]
        [Address(RVA = "0x15CF130", Offset = "0x15CDB30", VA = "0x1815CF130")]
        internal void _003CRegisterProducer_003Eg__GetProducedItems_007C1(IEnumerable<Item> items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A1 token=0x60160A1 RVA=0x15CF130");
        }
    }

    [Token(Token = "0x200399C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass93_0
    {
        [Token(Token = "0x401292D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x401292E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EftScreenManager screenManager;

        [Token(Token = "0x60160A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass93_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A2 token=0x60160A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60160A3")]
        [Address(RVA = "0x15CF160", Offset = "0x15CDB60", VA = "0x1815CF160")]
        internal void _003CAwake_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A3 token=0x60160A3 RVA=0x15CF160");
        }

        [Token(Token = "0x60160A4")]
        [Address(RVA = "0x15CF190", Offset = "0x15CDB90", VA = "0x1815CF190")]
        internal void _003CAwake_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A4 token=0x60160A4 RVA=0x15CF190");
        }
    }

    [Token(Token = "0x200399D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass93_1
    {
        [Token(Token = "0x401292F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EMenuType menuType;

        [Token(Token = "0x4012930")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass93_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60160A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass93_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A5 token=0x60160A5 RVA=0x6C2000");
        }

        [Token(Token = "0x60160A6")]
        [Address(RVA = "0x15CF4E0", Offset = "0x15CDEE0", VA = "0x1815CF4E0")]
        internal void _003CAwake_003Eb__2(bool arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A6 token=0x60160A6 RVA=0x15CF4E0");
        }
    }

    [Token(Token = "0x200399E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass97_0
    {
        [Token(Token = "0x4012931")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x4012932")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Handbook handbook;

        [Token(Token = "0x60160A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass97_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A7 token=0x60160A7 RVA=0x6C2000");
        }

        [Token(Token = "0x60160A8")]
        [Address(RVA = "0x15CF610", Offset = "0x15CE010", VA = "0x1815CF610")]
        internal void _003CInitHandbook_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A8 token=0x60160A8 RVA=0x15CF610");
        }

        [Token(Token = "0x60160A9")]
        [Address(RVA = "0x15CF680", Offset = "0x15CE080", VA = "0x1815CF680")]
        internal void _003CInitHandbook_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160A9 token=0x60160A9 RVA=0x15CF680");
        }

        [Token(Token = "0x60160AA")]
        [Address(RVA = "0x15CF7E0", Offset = "0x15CE1E0", VA = "0x1815CF7E0")]
        internal void _003CInitHandbook_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160AA token=0x60160AA RVA=0x15CF7E0");
        }
    }

    [Token(Token = "0x200399F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass99_0
    {
        [Token(Token = "0x4012933")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BonusController bonusController;

        [Token(Token = "0x4012934")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MenuTaskBar _003C_003E4__this;

        [Token(Token = "0x60160AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass99_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160AB token=0x60160AB RVA=0x6C2000");
        }

        [Token(Token = "0x60160AC")]
        [Address(RVA = "0x15CF950", Offset = "0x15CE350", VA = "0x1815CF950")]
        internal void _003CInitBonusController_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060160AC token=0x60160AC RVA=0x15CF950");
        }
    }

    [Token(Token = "0x40128D6")]
    private const string NOT_AVAILABLE_IN_RAID = "Not available in raid";

    [Token(Token = "0x40128D7")]
    private const string UNAVAILABLE = "Taskbar/Unavailable";

    [Token(Token = "0x40128D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject[] _newInformation;

    [Token(Token = "0x40128D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Dictionary<EMenuType, HoverTooltipArea> _hoverTooltipAreas;

    [Token(Token = "0x40128DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Dictionary<EMenuType, AnimatedToggle> _toggleButtons;

    [Token(Token = "0x40128DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _failedItemsObject;

    [Token(Token = "0x40128DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _failedItemsLabel;

    [Token(Token = "0x40128DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _producedItemsObject;

    [Token(Token = "0x40128DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Button _producedItemsButton;

    [Token(Token = "0x40128DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _producedItemsLabel;

    [Token(Token = "0x40128E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _newMessagesObject;

    [Token(Token = "0x40128E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CustomTextMeshProUGUI _newMessagesLabel;

    [Token(Token = "0x40128E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _newAttachmentsMessagesObject;

    [Token(Token = "0x40128E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CustomTextMeshProUGUI _newAttachmentsMessagesLabel;

    [Token(Token = "0x40128E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _newDialoguesMessagesObject;

    [Token(Token = "0x40128E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _newFriendRequestsObject;

    [Token(Token = "0x40128E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CustomTextMeshProUGUI _newFriendsRequestsLabel;

    [Token(Token = "0x40128E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _newCompletableObject;

    [Token(Token = "0x40128E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private CustomTextMeshProUGUI _newCompletableLabel;

    [Token(Token = "0x40128E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _newNodesObject;

    [Token(Token = "0x40128EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CustomTextMeshProUGUI _newNodesLabel;

    [Token(Token = "0x40128EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject _newNewsObject;

    [Token(Token = "0x40128EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private CustomTextMeshProUGUI _newNewsLabel;

    [Token(Token = "0x40128ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private GameObject _newShopOffersObject;

    [Token(Token = "0x40128EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private CustomTextMeshProUGUI _newShopOffersLabel;

    [Token(Token = "0x40128EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private GameObject _freeShopOffersObject;

    [Token(Token = "0x40128F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private CustomTextMeshProUGUI _freeShopOffersLabel;

    [Token(Token = "0x40128F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private GameObject _saleShopOffersObject;

    [Token(Token = "0x40128F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private CustomTextMeshProUGUI _saleShopOffersLabel;

    [Token(Token = "0x40128F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private LocalizedText[] _labels;

    [Token(Token = "0x40128F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private Button _readAllButton;

    [Token(Token = "0x40128F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Button _showCompletableButton;

    [Token(Token = "0x40128F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private GroupPanel _groupPanel;

    [Token(Token = "0x40128F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private MainQuestUnreadWarning _unreadQuestWarning;

    [Token(Token = "0x40128F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Button _openMainQuests;

    [Token(Token = "0x40128F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private readonly Dictionary<EEftScreenType, EMenuType> _screenToMenuTypesIndex;

    [Token(Token = "0x40128FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private Action<EAreaType> m_OnHideoutCraftsButtonClick;

    [Token(Token = "0x40128FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private Action<EMenuType, bool> m_OnTaskBarButtonPressed;

    [Token(Token = "0x40128FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private SocialNetwork _social;

    [Token(Token = "0x40128FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Handbook _handbook;

    [Token(Token = "0x40128FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private RagFair _ragfair;

    [Token(Token = "0x40128FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x4012900")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private ProductionController _productionController;

    [Token(Token = "0x4012901")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private NewsHub _newsHub;

    [Token(Token = "0x4012902")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private ExpansionsPlayerInfo _expansionsInfo;

    [Token(Token = "0x4012903")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private readonly Dictionary<EAreaType, List<ItemsProducerBase>> _producers;

    [Token(Token = "0x4012904")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private int _newMessagesCount;

    [Token(Token = "0x4012905")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E4")]
    private int _newAttachmentsMessagesCount;

    [Token(Token = "0x4012906")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private int _newFriendsRequestsCount;

    [Token(Token = "0x4012907")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1EC")]
    private int _producedItemsCount;

    [Token(Token = "0x4012908")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private int _failedItemsCount;

    [Token(Token = "0x4012909")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F4")]
    private int _newNewsCount;

    [Token(Token = "0x401290A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private bool _isEditBuildActive;

    [Token(Token = "0x401290B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F9")]
    private bool _isExpansionsEnabled;

    [Token(Token = "0x401290C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1FA")]
    private bool _isExpansionsAvailable;

    [Token(Token = "0x401290D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1FB")]
    private bool _inventoryMenuButtonAvailable;

    [Token(Token = "0x401290E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1FC")]
    private bool _taskBarInteractable;

    [Token(Token = "0x401290F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private string _taskBarTooltipText;

    [Token(Token = "0x4012910")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private HoverTrigger _expansionsHoverTrigger;

    [Token(Token = "0x4012911")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private readonly CompositeDisposable _socialDisposables;

    [Token(Token = "0x4012912")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private readonly CompositeDisposable _handbookDisposables;

    [Token(Token = "0x4012913")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private readonly CompositeDisposable _bonusDisposables;

    [Token(Token = "0x4012914")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private readonly CompositeDisposable _questDisposables;

    [Token(Token = "0x4012915")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private HashSet<EAreaType> _areasWithCompletedProductsOrder;

    [Token(Token = "0x4012916")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012917")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [CompilerGenerated]
    private bool Visible__BackingField;

    [Token(Token = "0x4012918")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [SerializeField]
    [HideInInspector]
    private SerializationData _serializationData;

    [Token(Token = "0x17003910")]
    public AnimatedToggle ChatToggle
    {
        [Token(Token = "0x6016045")]
        [Address(RVA = "0x15C5F80", Offset = "0x15C4980", VA = "0x1815C5F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016045 token=0x6016045 RVA=0x15C5F80"); }
    }

    [Token(Token = "0x17003911")]
    private int NewMessagesCount
    {
        [Token(Token = "0x6016046")]
        [Address(RVA = "0x15C5FE0", Offset = "0x15C49E0", VA = "0x1815C5FE0")]
        get
        {
            // Reimplemented token=0x06016046 nativeRVA=0x15C5FE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newMessagesCount;
        }
        [Token(Token = "0x6016047")]
        [Address(RVA = "0x15C5FF0", Offset = "0x15C49F0", VA = "0x1815C5FF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016047 token=0x6016047 RVA=0x15C5FF0"); }
    }

    [Token(Token = "0x17003912")]
    private int NewAttachmentsMessagesCount
    {
        [Token(Token = "0x6016048")]
        [Address(RVA = "0x15C60E0", Offset = "0x15C4AE0", VA = "0x1815C60E0")]
        get
        {
            // Reimplemented token=0x06016048 nativeRVA=0x15C60E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newAttachmentsMessagesCount;
        }
        [Token(Token = "0x6016049")]
        [Address(RVA = "0x15C60F0", Offset = "0x15C4AF0", VA = "0x1815C60F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016049 token=0x6016049 RVA=0x15C60F0"); }
    }

    [Token(Token = "0x17003913")]
    public int FailedItemsCount
    {
        [Token(Token = "0x601604A")]
        [Address(RVA = "0x15C61E0", Offset = "0x15C4BE0", VA = "0x1815C61E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601604A token=0x601604A RVA=0x15C61E0"); }
    }

    [Token(Token = "0x17003914")]
    public int ProducedItemsCount
    {
        [Token(Token = "0x601604B")]
        [Address(RVA = "0x10961B0", Offset = "0x1094BB0", VA = "0x1810961B0")]
        get
        {
            // Reimplemented token=0x0601604B nativeRVA=0x10961B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._producedItemsCount;
        }
        [Token(Token = "0x601604C")]
        [Address(RVA = "0x15C62D0", Offset = "0x15C4CD0", VA = "0x1815C62D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601604C token=0x601604C RVA=0x15C62D0"); }
    }

    [Token(Token = "0x17003915")]
    public int NewNewsCount
    {
        [Token(Token = "0x601604D")]
        [Address(RVA = "0x10EBD60", Offset = "0x10EA760", VA = "0x1810EBD60")]
        get
        {
            // Reimplemented token=0x0601604D nativeRVA=0x10EBD60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._newNewsCount;
        }
        [Token(Token = "0x601604E")]
        [Address(RVA = "0x15C63C0", Offset = "0x15C4DC0", VA = "0x1815C63C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601604E token=0x601604E RVA=0x15C63C0"); }
    }

    [Token(Token = "0x17003916")]
    private bool IsExpansionsManagedByAvailability
    {
        [Token(Token = "0x601604F")]
        [Address(RVA = "0x15C64B0", Offset = "0x15C4EB0", VA = "0x1815C64B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601604F token=0x601604F RVA=0x15C64B0"); }
    }

    [Token(Token = "0x17003917")]
    private CanvasGroup CanvasGroup
    {
        [Token(Token = "0x6016050")]
        [Address(RVA = "0x15C64D0", Offset = "0x15C4ED0", VA = "0x1815C64D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016050 token=0x6016050 RVA=0x15C64D0"); }
    }

    [Token(Token = "0x17003918")]
    public bool Visible
    {
        [Token(Token = "0x6016051")]
        [Address(RVA = "0x15C6630", Offset = "0x15C5030", VA = "0x1815C6630")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016051 nativeRVA=0x15C6630.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Visible__BackingField;
        }
        [Token(Token = "0x6016052")]
        [Address(RVA = "0x15C6640", Offset = "0x15C5040", VA = "0x1815C6640")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016052 nativeRVA=0x15C6640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Visible__BackingField = value;
        }
    }

    [Token(Token = "0x17003919")]
    private SerializationData Sirenix_002ESerialization_002EISupportsPrefabSerialization_002ESerializationData
    {
        [Token(Token = "0x6016081")]
        [Address(RVA = "0x15CD620", Offset = "0x15CC020", VA = "0x1815CD620", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016081 token=0x6016081 RVA=0x15CD620"); }
        [Token(Token = "0x6016082")]
        [Address(RVA = "0x15CD650", Offset = "0x15CC050", VA = "0x1815CD650", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016082 token=0x6016082 RVA=0x15CD650"); }
    }

    [Token(Token = "0x1400046B")]
    public event Action<EAreaType> OnHideoutCraftsButtonClick
    {
        [Token(Token = "0x6016041")]
        [Address(RVA = "0x15C5B00", Offset = "0x15C4500", VA = "0x1815C5B00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016041 token=0x6016041 RVA=0x15C5B00"); }
        [Token(Token = "0x6016042")]
        [Address(RVA = "0x15C5C20", Offset = "0x15C4620", VA = "0x1815C5C20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016042 token=0x6016042 RVA=0x15C5C20"); }
    }

    [Token(Token = "0x1400046C")]
    internal event Action<EMenuType, bool> OnTaskBarButtonPressed
    {
        [Token(Token = "0x6016043")]
        [Address(RVA = "0x15C5D40", Offset = "0x15C4740", VA = "0x1815C5D40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016043 token=0x6016043 RVA=0x15C5D40"); }
        [Token(Token = "0x6016044")]
        [Address(RVA = "0x15C5E60", Offset = "0x15C4860", VA = "0x1815C5E60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016044 token=0x6016044 RVA=0x15C5E60"); }
    }

    [Token(Token = "0x6016053")]
    [Address(RVA = "0x15C6650", Offset = "0x15C5050", VA = "0x1815C6650")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016053 token=0x6016053 RVA=0x15C6650");
    }

    [Token(Token = "0x6016054")]
    [Address(RVA = "0x15C6FB0", Offset = "0x15C59B0", VA = "0x1815C6FB0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016054 token=0x6016054 RVA=0x15C6FB0");
    }

    [Token(Token = "0x6016055")]
    [Address(RVA = "0x15C70B0", Offset = "0x15C5AB0", VA = "0x1815C70B0")]
    public void PreparingRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016055 token=0x6016055 RVA=0x15C70B0");
    }

    [Token(Token = "0x6016056")]
    [Address(RVA = "0x15C70F0", Offset = "0x15C5AF0", VA = "0x1815C70F0")]
    public void InitSocial(SocialNetwork social)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016056 token=0x6016056 RVA=0x15C70F0");
    }

    [Token(Token = "0x6016057")]
    [Address(RVA = "0x15C7690", Offset = "0x15C6090", VA = "0x1815C7690")]
    public void InitHandbook(Handbook handbook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016057 token=0x6016057 RVA=0x15C7690");
    }

    [Token(Token = "0x6016058")]
    [Address(RVA = "0x15C7CF0", Offset = "0x15C66F0", VA = "0x1815C7CF0")]
    public void InitRagfair(RagFair ragfair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016058 token=0x6016058 RVA=0x15C7CF0");
    }

    [Token(Token = "0x6016059")]
    [Address(RVA = "0x15C7E30", Offset = "0x15C6830", VA = "0x1815C7E30")]
    public void InitBonusController(BonusController bonusController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016059 token=0x6016059 RVA=0x15C7E30");
    }

    [Token(Token = "0x601605A")]
    [Address(RVA = "0x15C80E0", Offset = "0x15C6AE0", VA = "0x1815C80E0")]
    public void InitHideout(HideoutRepresentation hideout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605A token=0x601605A RVA=0x15C80E0");
    }

    [Token(Token = "0x601605B")]
    [Address(RVA = "0x15C8BD0", Offset = "0x15C75D0", VA = "0x1815C8BD0")]
    public void InitGroupPanel(MatchmakerPlayersController matchmakerPlayersController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605B token=0x601605B RVA=0x15C8BD0");
    }

    [Token(Token = "0x601605C")]
    [Address(RVA = "0x15C8FB0", Offset = "0x15C79B0", VA = "0x1815C8FB0")]
    public void InitQuests(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605C token=0x601605C RVA=0x15C8FB0");
    }

    [Token(Token = "0x601605D")]
    [Address(RVA = "0x15C90C0", Offset = "0x15C7AC0", VA = "0x1815C90C0")]
    private void HandleProcessingReadyButtonPress(bool isProcessingReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605D token=0x601605D RVA=0x15C90C0");
    }

    [Token(Token = "0x601605E")]
    [Address(RVA = "0x15C9240", Offset = "0x15C7C40", VA = "0x1815C9240")]
    public void InitNewsHub(NewsHub newsHub)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605E token=0x601605E RVA=0x15C9240");
    }

    [Token(Token = "0x601605F")]
    [Address(RVA = "0x15C9540", Offset = "0x15C7F40", VA = "0x1815C9540")]
    public void InitExpansionsPlayerInfo(ExpansionsPlayerInfo expansionsInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601605F token=0x601605F RVA=0x15C9540");
    }

    [Token(Token = "0x6016060")]
    [Address(RVA = "0x15C96A0", Offset = "0x15C80A0", VA = "0x1815C96A0")]
    public void SyncExpansionsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016060 token=0x6016060 RVA=0x15C96A0");
    }

    [Token(Token = "0x6016061")]
    [Address(RVA = "0x15C97D0", Offset = "0x15C81D0", VA = "0x1815C97D0")]
    private void GroupStatusChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016061 token=0x6016061 RVA=0x15C97D0");
    }

    [Token(Token = "0x6016062")]
    [Address(RVA = "0x15C9A00", Offset = "0x15C8400", VA = "0x1815C9A00")]
    private void RaidReadyButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016062 token=0x6016062 RVA=0x15C9A00");
    }

    [Token(Token = "0x6016063")]
    [Address(RVA = "0x15C9A30", Offset = "0x15C8430", VA = "0x1815C9A30")]
    private void SetProducedItemsCount(ProductionController productionController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016063 token=0x6016063 RVA=0x15C9A30");
    }

    [Token(Token = "0x6016064")]
    [Address(RVA = "0x15C9C20", Offset = "0x15C8620", VA = "0x1815C9C20")]
    private void OnScreenChanged(EEftScreenType eftScreenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016064 token=0x6016064 RVA=0x15C9C20");
    }

    [Token(Token = "0x6016065")]
    [Address(RVA = "0x15CA180", Offset = "0x15C8B80", VA = "0x1815CA180")]
    private void ProductionCompleteHandler(ItemsProducerBase producer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016065 token=0x6016065 RVA=0x15CA180");
    }

    [Token(Token = "0x6016066")]
    [Address(RVA = "0x15CA210", Offset = "0x15C8C10", VA = "0x1815CA210")]
    private void RegisterProducer(ItemsProducerBase producer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016066 token=0x6016066 RVA=0x15CA210");
    }

    [Token(Token = "0x6016067")]
    [Address(RVA = "0x15CA570", Offset = "0x15C8F70", VA = "0x1815CA570")]
    private void GetProducedItemsHandler(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016067 token=0x6016067 RVA=0x15CA570");
    }

    [Token(Token = "0x6016068")]
    [Address(RVA = "0x15CA760", Offset = "0x15C9160", VA = "0x1815CA760")]
    private void AtCraftsCountButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016068 token=0x6016068 RVA=0x15CA760");
    }

    [Token(Token = "0x6016069")]
    [Address(RVA = "0x15CA7F0", Offset = "0x15C91F0", VA = "0x1815CA7F0")]
    private static bool IsScavInventoryScreenActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016069 token=0x6016069 RVA=0x15CA7F0");
    }

    [Token(Token = "0x601606A")]
    [Address(RVA = "0x15CA850", Offset = "0x15C9250", VA = "0x1815CA850")]
    private void UpdateExpansionsAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606A token=0x601606A RVA=0x15CA850");
    }

    [Token(Token = "0x601606B")]
    [Address(RVA = "0x15CB350", Offset = "0x15C9D50", VA = "0x1815CB350")]
    private void DisableExpansionsExtensionsTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606B token=0x601606B RVA=0x15CB350");
    }

    [Token(Token = "0x601606C")]
    [Address(RVA = "0x15CB470", Offset = "0x15C9E70", VA = "0x1815CB470")]
    private void UpdateRagfairAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606C token=0x601606C RVA=0x15CB470");
    }

    [Token(Token = "0x601606D")]
    [Address(RVA = "0x15CB5A0", Offset = "0x15C9FA0", VA = "0x1815CB5A0")]
    private void BonusChangedHandler(bool isActive, EBonusType bonusType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606D token=0x601606D RVA=0x15CB5A0");
    }

    [Token(Token = "0x601606E")]
    [Address(RVA = "0x15CB680", Offset = "0x15CA080", VA = "0x1815CB680")]
    private void OnLocaleUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606E token=0x601606E RVA=0x15CB680");
    }

    [Token(Token = "0x601606F")]
    [Address(RVA = "0x15CB7D0", Offset = "0x15CA1D0", VA = "0x1815CB7D0")]
    private void LastMessageUpdatedHandler(KeyValuePair<UpdatableChatDialogue, DialogueChatMessage> pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601606F token=0x601606F RVA=0x15CB7D0");
    }

    [Token(Token = "0x6016070")]
    [Address(RVA = "0x15CB890", Offset = "0x15CA290", VA = "0x1815CB890")]
    private void DialogueSelectedHandler([CanBeNull] UpdatableChatDialogue dialogue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016070 token=0x6016070 RVA=0x15CB890");
    }

    [Token(Token = "0x6016071")]
    [Address(RVA = "0x15CB8B0", Offset = "0x15CA2B0", VA = "0x1815CB8B0")]
    private void SetNewMessagesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016071 token=0x6016071 RVA=0x15CB8B0");
    }

    [Token(Token = "0x6016072")]
    [Address(RVA = "0x15CBDA0", Offset = "0x15CA7A0", VA = "0x1815CBDA0")]
    internal void SetMenuChatBarVisibility(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016072 token=0x6016072 RVA=0x15CBDA0");
    }

    [Token(Token = "0x6016073")]
    [Address(RVA = "0x15CBE70", Offset = "0x15CA870", VA = "0x1815CBE70")]
    public void SetNewDialoguesVisibility(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016073 token=0x6016073 RVA=0x15CBE70");
    }

    [Token(Token = "0x6016074")]
    [Address(RVA = "0x15CBEA0", Offset = "0x15CA8A0", VA = "0x1815CBEA0")]
    private void DeselectAllToggles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016074 token=0x6016074 RVA=0x15CBEA0");
    }

    [Token(Token = "0x6016075")]
    [Address(RVA = "0x15CC180", Offset = "0x15CAB80", VA = "0x1815CC180")]
    public void SetCustomButtonsAvailability(Dictionary<EMenuType, EStateSwitcher> states, [Optional] string customTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016075 token=0x6016075 RVA=0x15CC180");
    }

    [Token(Token = "0x6016076")]
    [Address(RVA = "0x15CC470", Offset = "0x15CAE70", VA = "0x1815CC470")]
    public void SetButtonsInteractable(bool interactable, [Optional] string customTooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016076 token=0x6016076 RVA=0x15CC470");
    }

    [Token(Token = "0x6016077")]
    [Address(RVA = "0x15CCCB0", Offset = "0x15CB6B0", VA = "0x1815CCCB0")]
    private void SetNewFriendsRequestsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016077 token=0x6016077 RVA=0x15CCCB0");
    }

    [Token(Token = "0x6016078")]
    [Address(RVA = "0x15CCDF0", Offset = "0x15CB7F0", VA = "0x1815CCDF0")]
    private void OnNodesCountChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016078 token=0x6016078 RVA=0x15CCDF0");
    }

    [Token(Token = "0x6016079")]
    [Address(RVA = "0x15CCEE0", Offset = "0x15CB8E0", VA = "0x1815CCEE0")]
    private void OnNewCompletableChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016079 token=0x6016079 RVA=0x15CCEE0");
    }

    [Token(Token = "0x601607A")]
    [Address(RVA = "0x15CCFD0", Offset = "0x15CB9D0", VA = "0x1815CCFD0")]
    private void SetNewNewsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607A token=0x601607A RVA=0x15CCFD0");
    }

    [Token(Token = "0x601607B")]
    [Address(RVA = "0x15CD0E0", Offset = "0x15CBAE0", VA = "0x1815CD0E0")]
    private void SetExpansionsLabelsInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607B token=0x601607B RVA=0x15CD0E0");
    }

    [Token(Token = "0x601607C")]
    [Address(RVA = "0x15CD330", Offset = "0x15CBD30", VA = "0x1815CD330")]
    private void SetTaskBarInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607C token=0x601607C RVA=0x15CD330");
    }

    [Token(Token = "0x601607D")]
    [Address(RVA = "0x15CD4B0", Offset = "0x15CBEB0", VA = "0x1815CD4B0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607D token=0x601607D RVA=0x15CD4B0");
    }

    [Token(Token = "0x601607E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607E token=0x601607E RVA=0x6C2000");
    }

    [Token(Token = "0x601607F")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601607F token=0x601607F RVA=0x6C36F0");
    }

    [Token(Token = "0x6016080")]
    [Address(RVA = "0x15CD570", Offset = "0x15CBF70", VA = "0x1815CD570", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016080 token=0x6016080 RVA=0x15CD570");
    }

    [Token(Token = "0x6016083")]
    [Address(RVA = "0x15CD6D0", Offset = "0x15CC0D0", VA = "0x1815CD6D0", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016083 token=0x6016083 RVA=0x15CD6D0");
    }

    [Token(Token = "0x6016084")]
    [Address(RVA = "0x15CD730", Offset = "0x15CC130", VA = "0x1815CD730", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016084 token=0x6016084 RVA=0x15CD730");
    }

    [Token(Token = "0x6016085")]
    [Address(RVA = "0x15CD7A0", Offset = "0x15CC1A0", VA = "0x1815CD7A0")]
    public MenuTaskBar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016085 token=0x6016085 RVA=0x15CD7A0");
    }

    [Token(Token = "0x6016086")]
    [Address(RVA = "0x15CDED0", Offset = "0x15CC8D0", VA = "0x1815CDED0")]
    [CompilerGenerated]
    private void _003CInitSocial_003Eb__96_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016086 token=0x6016086 RVA=0x15CDED0");
    }

    [Token(Token = "0x6016087")]
    [Address(RVA = "0x15CDF30", Offset = "0x15CC930", VA = "0x1815CDF30")]
    [CompilerGenerated]
    private void _003CInitRagfair_003Eb__98_0(RagFair.ERagFairStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016087 token=0x6016087 RVA=0x15CDF30");
    }

    [Token(Token = "0x6016088")]
    [Address(RVA = "0x15CDF40", Offset = "0x15CC940", VA = "0x1815CDF40")]
    [CompilerGenerated]
    private void _003CInitHideout_003Eb__100_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016088 token=0x6016088 RVA=0x15CDF40");
    }

    [Token(Token = "0x6016089")]
    [Address(RVA = "0x15CE0C0", Offset = "0x15CCAC0", VA = "0x1815CE0C0")]
    [CompilerGenerated]
    private void _003CInitHideout_003Eb__100_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016089 token=0x6016089 RVA=0x15CE0C0");
    }

    [Token(Token = "0x601608A")]
    [Address(RVA = "0x15CE240", Offset = "0x15CCC40", VA = "0x1815CE240")]
    [CompilerGenerated]
    private void _003CInitHideout_003Eb__100_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608A token=0x601608A RVA=0x15CE240");
    }

    [Token(Token = "0x601608B")]
    [Address(RVA = "0x15CE3C0", Offset = "0x15CCDC0", VA = "0x1815CE3C0")]
    [CompilerGenerated]
    private void _003CInitQuests_003Eg__ShowMainQuestHandler_007C102_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608B token=0x601608B RVA=0x15CE3C0");
    }

    [Token(Token = "0x601608C")]
    [Address(RVA = "0x15CE3F0", Offset = "0x15CCDF0", VA = "0x1815CE3F0")]
    [CompilerGenerated]
    private void _003CInitNewsHub_003Eb__104_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608C token=0x601608C RVA=0x15CE3F0");
    }

    [Token(Token = "0x601608D")]
    [Address(RVA = "0x15CE550", Offset = "0x15CCF50", VA = "0x1815CE550")]
    [CompilerGenerated]
    private void _003CInitExpansionsPlayerInfo_003Eb__105_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608D token=0x601608D RVA=0x15CE550");
    }

    [Token(Token = "0x601608E")]
    [Address(RVA = "0x15CE5F0", Offset = "0x15CCFF0", VA = "0x1815CE5F0")]
    [CompilerGenerated]
    private void _003CGroupStatusChangedHandler_003Eb__107_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601608E token=0x601608E RVA=0x15CE5F0");
    }
}
