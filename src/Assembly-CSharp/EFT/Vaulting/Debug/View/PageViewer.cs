// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vaulting.Debug.View.Pages;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002865")]
public class PageViewer : MonoBehaviour
{
    [Token(Token = "0x400E175")]
    private const string DEBUG_TOOL_NAME = "VAULTING DEBUG TOOL";

    [Token(Token = "0x400E176")]
    [FieldOffset(Offset = "0x20")]
    private StartPageView _startPageView;

    [Token(Token = "0x400E177")]
    [FieldOffset(Offset = "0x28")]
    private GridOptionsPageView _gridOptionsPageView;

    [Token(Token = "0x400E178")]
    [FieldOffset(Offset = "0x30")]
    private RestrictionsPageView _heightRestrictionsPageView;

    [Token(Token = "0x400E179")]
    [FieldOffset(Offset = "0x38")]
    private MainInfoPageView _mainInfoPageView;

    [Token(Token = "0x400E17A")]
    [FieldOffset(Offset = "0x40")]
    private DiscreteSurfacePageView _discreteSurfacePageView;

    [Token(Token = "0x400E17B")]
    [FieldOffset(Offset = "0x48")]
    private AutomaticVaultingPageView _automaticVaultingPageView;

    [Token(Token = "0x400E17C")]
    [FieldOffset(Offset = "0x50")]
    private ApproximationPageView _approximationPageView;

    [Token(Token = "0x400E17D")]
    [FieldOffset(Offset = "0x58")]
    private IVaultingDebugPageView _currentPage;

    [Token(Token = "0x1700256E")]
    public StartPageView StartPageView
    {
        [Token(Token = "0x600FCB2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600FCB2 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startPageView;
        }
    }

    [Token(Token = "0x1700256F")]
    public GridOptionsPageView GridOptionsPageView
    {
        [Token(Token = "0x600FCB3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600FCB3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gridOptionsPageView;
        }
    }

    [Token(Token = "0x17002570")]
    public RestrictionsPageView HeightRestrictionsPageView
    {
        [Token(Token = "0x600FCB4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600FCB4 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._heightRestrictionsPageView;
        }
    }

    [Token(Token = "0x17002571")]
    public MainInfoPageView MainInfoPageView
    {
        [Token(Token = "0x600FCB5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600FCB5 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mainInfoPageView;
        }
    }

    [Token(Token = "0x17002572")]
    public IDiscreteSurfacePageView DiscreteSurfacePageView
    {
        [Token(Token = "0x600FCB6")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB6 token=0x600FCB6 RVA=0x7397A0"); }
    }

    [Token(Token = "0x17002573")]
    public IAutomaticVaultingPageView AutomaticVaultingPageView
    {
        [Token(Token = "0x600FCB7")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB7 token=0x600FCB7 RVA=0x718780"); }
    }

    [Token(Token = "0x17002574")]
    public IApproximationVaultingPageView ApproximationVaultingPageView
    {
        [Token(Token = "0x600FCB8")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB8 token=0x600FCB8 RVA=0x7226E0"); }
    }

    [Token(Token = "0x600FCB9")]
    [Address(RVA = "0xE9A530", Offset = "0xE98F30", VA = "0x180E9A530")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCB9 token=0x600FCB9 RVA=0xE9A530");
    }

    [Token(Token = "0x600FCBA")]
    [Address(RVA = "0xE9A540", Offset = "0xE98F40", VA = "0x180E9A540")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBA token=0x600FCBA RVA=0xE9A540");
    }

    [Token(Token = "0x600FCBB")]
    [Address(RVA = "0xE9A690", Offset = "0xE99090", VA = "0x180E9A690")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBB token=0x600FCBB RVA=0xE9A690");
    }

    [Token(Token = "0x600FCBC")]
    [Address(RVA = "0xE9A6F0", Offset = "0xE990F0", VA = "0x180E9A6F0")]
    private void InitializePages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBC token=0x600FCBC RVA=0xE9A6F0");
    }

    [Token(Token = "0x600FCBD")]
    [Address(RVA = "0xE9AC70", Offset = "0xE99670", VA = "0x180E9AC70")]
    private GUIStyle GetVaultingHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBD token=0x600FCBD RVA=0xE9AC70");
    }

    [Token(Token = "0x600FCBE")]
    [Address(RVA = "0xE9AEC0", Offset = "0xE998C0", VA = "0x180E9AEC0")]
    private void ShowTitle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBE token=0x600FCBE RVA=0xE9AEC0");
    }

    [Token(Token = "0x600FCBF")]
    [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
    public void SetCurrentPage(IVaultingDebugPageView page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCBF token=0x600FCBF RVA=0x722760");
    }

    [Token(Token = "0x600FCC0")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PageViewer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCC0 token=0x600FCC0 RVA=0x6C3700");
    }
}
