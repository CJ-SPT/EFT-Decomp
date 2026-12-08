// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E4A")]
public class MatchMakerGroupPreview : UIElement
{
    [Serializable]
    [Token(Token = "0x2003E4B")]
    private class ComradePlacedView
    {
        [Token(Token = "0x40141CE")]
        [FieldOffset(Offset = "0x10")]
        public ComradeView PlaceHolder;

        [Token(Token = "0x40141CF")]
        [FieldOffset(Offset = "0x18")]
        public MatchMakerPlayerPreview View;

        [Token(Token = "0x6017AF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ComradePlacedView()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF9 token=0x6017AF9 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003E4C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40141D0")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40141D1")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ComradePlacedView, bool> _003C_003E9__10_0;

        [Token(Token = "0x6017AFA")]
        [Address(RVA = "0x17F75D0", Offset = "0x17F5FD0", VA = "0x1817F75D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AFA token=0x6017AFA RVA=0x17F75D0");
        }

        [Token(Token = "0x6017AFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AFB token=0x6017AFB RVA=0x6C2000");
        }

        [Token(Token = "0x6017AFC")]
        [Address(RVA = "0x17F7670", Offset = "0x17F6070", VA = "0x1817F7670")]
        internal bool _003CGetAndPlaceView_003Eb__10_0(ComradePlacedView p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AFC token=0x6017AFC RVA=0x17F7670");
        }
    }

    [Token(Token = "0x2003E4D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40141D2")]
        [FieldOffset(Offset = "0x10")]
        public MatchMakerPlayerPreview view;

        [Token(Token = "0x6017AFD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AFD token=0x6017AFD RVA=0x6C2000");
        }

        [Token(Token = "0x6017AFE")]
        [Address(RVA = "0x17F7750", Offset = "0x17F6150", VA = "0x1817F7750")]
        internal bool _003CCloseView_003Eb__0(ComradePlacedView comradeView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AFE token=0x6017AFE RVA=0x17F7750");
        }
    }

    [Token(Token = "0x40141C7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<ComradePlacedView> _comradeViewHolderPositions;

    [Token(Token = "0x40141C8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MatchMakerPlayerPreview _playerPreviewTemplate;

    [Token(Token = "0x40141C9")]
    [FieldOffset(Offset = "0x80")]
    private string _profileAid;

    [Token(Token = "0x40141CA")]
    [FieldOffset(Offset = "0x88")]
    private MatchmakerPlayersController _matchmakerPlayersController;

    [Token(Token = "0x40141CB")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<string, MatchMakerPlayerPreview> _viewsCache;

    [Token(Token = "0x40141CC")]
    [FieldOffset(Offset = "0x98")]
    private Func<RaidPlayer, bool, bool, RaidGroupContextInteractions> _interactionsFactory;

    [Token(Token = "0x40141CD")]
    [FieldOffset(Offset = "0xA0")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x6017AF2")]
    [Address(RVA = "0x17F5EF0", Offset = "0x17F48F0", VA = "0x1817F5EF0")]
    public void Show(
        string mainProfileAid,
        MatchmakerPlayersController matchmakerPlayersController,
        RaidSettings raidSettings,
        Func<RaidPlayer, bool, bool, RaidGroupContextInteractions> interactionsFactory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF2 token=0x6017AF2 RVA=0x17F5EF0");
    }

    [Token(Token = "0x6017AF3")]
    [Address(RVA = "0x17F61B0", Offset = "0x17F4BB0", VA = "0x1817F61B0")]
    private void UpdateGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF3 token=0x6017AF3 RVA=0x17F61B0");
    }

    [Token(Token = "0x6017AF4")]
    [Address(RVA = "0x17F67B0", Offset = "0x17F51B0", VA = "0x1817F67B0")]
    private MatchMakerPlayerPreview GetAndPlaceView(string playerAId, out ComradePlacedView placePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF4 token=0x6017AF4 RVA=0x17F67B0");
    }

    [Token(Token = "0x6017AF5")]
    [Address(RVA = "0x17F6C50", Offset = "0x17F5650", VA = "0x1817F6C50")]
    private void CloseView(MatchMakerPlayerPreview view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF5 token=0x6017AF5 RVA=0x17F6C50");
    }

    [Token(Token = "0x6017AF6")]
    [Address(RVA = "0x17F6E60", Offset = "0x17F5860", VA = "0x1817F6E60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF6 token=0x6017AF6 RVA=0x17F6E60");
    }

    [Token(Token = "0x6017AF7")]
    [Address(RVA = "0x17F7490", Offset = "0x17F5E90", VA = "0x1817F7490")]
    public MatchMakerGroupPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF7 token=0x6017AF7 RVA=0x17F7490");
    }

    [Token(Token = "0x6017AF8")]
    [Address(RVA = "0x17F7560", Offset = "0x17F5F60", VA = "0x1817F7560")]
    [CompilerGenerated]
    private bool _003CUpdateGroup_003Eb__9_0(RaidPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017AF8 token=0x6017AF8 RVA=0x17F7560");
    }
}
