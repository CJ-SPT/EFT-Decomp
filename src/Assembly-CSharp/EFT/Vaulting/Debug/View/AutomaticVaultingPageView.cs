// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002868")]
public class AutomaticVaultingPageView : IAutomaticVaultingPageView, IVaultingDebugPageView
{
    [Token(Token = "0x400E186")]
    [FieldOffset(Offset = "0x10")]
    private readonly PageViewer _pageViewer;

    [Token(Token = "0x400E187")]
    [FieldOffset(Offset = "0x18")]
    private string _minHeightToVault;

    [Token(Token = "0x400E188")]
    [FieldOffset(Offset = "0x20")]
    private string _maxHeightToVault;

    [Token(Token = "0x400E189")]
    [FieldOffset(Offset = "0x28")]
    private string _minLengthToVault;

    [Token(Token = "0x400E18A")]
    [FieldOffset(Offset = "0x30")]
    private string _maxLengthToVault;

    [Token(Token = "0x400E18B")]
    [FieldOffset(Offset = "0x38")]
    private string _minHeightToClimb;

    [Token(Token = "0x400E18C")]
    [FieldOffset(Offset = "0x40")]
    private string _maxHeightToClimb;

    [Token(Token = "0x400E18D")]
    [FieldOffset(Offset = "0x48")]
    private string _minLengthToClimb;

    [Token(Token = "0x400E18E")]
    [FieldOffset(Offset = "0x50")]
    private string _maxLengthToClimb;

    [Token(Token = "0x400E18F")]
    [FieldOffset(Offset = "0x58")]
    private bool _isAutomaticVault;

    [Token(Token = "0x400E190")]
    [FieldOffset(Offset = "0x59")]
    private bool _isAutomaticClimb;

    [Token(Token = "0x400E191")]
    [FieldOffset(Offset = "0x5A")]
    private bool _cachedIsAutomaticVault;

    [Token(Token = "0x400E192")]
    [FieldOffset(Offset = "0x5B")]
    private bool _cachedIsAutomaticClimb;

    [Token(Token = "0x400E193")]
    [FieldOffset(Offset = "0x5C")]
    private bool _isInputBadData;

    [Token(Token = "0x400E194")]
    [FieldOffset(Offset = "0x5D")]
    private bool _isSuccsessUpdateData;

    [Token(Token = "0x400E195")]
    [FieldOffset(Offset = "0x5E")]
    private bool _isSubmitButtonClick;

    [Token(Token = "0x400E196")]
    [FieldOffset(Offset = "0x5F")]
    private bool _isBackButtonClicked;

    [Token(Token = "0x400E197")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<bool> m_OnClickAutomaticVaultToggle;

    [Token(Token = "0x400E198")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<bool> m_OnClickAutomaticClimbToggle;

    [Token(Token = "0x400E199")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m_OnClickBackButton;

    [Token(Token = "0x400E19A")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnClickSublitButton;

    [Token(Token = "0x140002F8")]
    public event Action<bool> OnClickAutomaticVaultToggle
    {
        [Token(Token = "0x600FCD8")]
        [Address(RVA = "0xE9CED0", Offset = "0xE9B8D0", VA = "0x180E9CED0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCD8 token=0x600FCD8 RVA=0xE9CED0"); }
        [Token(Token = "0x600FCD9")]
        [Address(RVA = "0xE9CFE0", Offset = "0xE9B9E0", VA = "0x180E9CFE0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCD9 token=0x600FCD9 RVA=0xE9CFE0"); }
    }

    [Token(Token = "0x140002F9")]
    public event Action<bool> OnClickAutomaticClimbToggle
    {
        [Token(Token = "0x600FCDA")]
        [Address(RVA = "0xE9D0F0", Offset = "0xE9BAF0", VA = "0x180E9D0F0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDA token=0x600FCDA RVA=0xE9D0F0"); }
        [Token(Token = "0x600FCDB")]
        [Address(RVA = "0xE9D200", Offset = "0xE9BC00", VA = "0x180E9D200", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDB token=0x600FCDB RVA=0xE9D200"); }
    }

    [Token(Token = "0x140002FA")]
    public event Action OnClickBackButton
    {
        [Token(Token = "0x600FCDC")]
        [Address(RVA = "0xE9D310", Offset = "0xE9BD10", VA = "0x180E9D310", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDC token=0x600FCDC RVA=0xE9D310"); }
        [Token(Token = "0x600FCDD")]
        [Address(RVA = "0xE9D400", Offset = "0xE9BE00", VA = "0x180E9D400", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDD token=0x600FCDD RVA=0xE9D400"); }
    }

    [Token(Token = "0x140002FB")]
    public event Action OnClickSublitButton
    {
        [Token(Token = "0x600FCDE")]
        [Address(RVA = "0xE9D4F0", Offset = "0xE9BEF0", VA = "0x180E9D4F0", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDE token=0x600FCDE RVA=0xE9D4F0"); }
        [Token(Token = "0x600FCDF")]
        [Address(RVA = "0xE9D5E0", Offset = "0xE9BFE0", VA = "0x180E9D5E0", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCDF token=0x600FCDF RVA=0xE9D5E0"); }
    }

    [Token(Token = "0x600FCE0")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public AutomaticVaultingPageView(PageViewer pageViewer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE0 token=0x600FCE0 RVA=0x700780");
    }

    [Token(Token = "0x600FCE1")]
    [Address(RVA = "0xE9B5F0", Offset = "0xE99FF0", VA = "0x180E9B5F0", Slot = "15")]
    public void SetAsCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE1 token=0x600FCE1 RVA=0xE9B5F0");
    }

    [Token(Token = "0x600FCE2")]
    [Address(RVA = "0xE9D6D0", Offset = "0xE9C0D0", VA = "0x180E9D6D0", Slot = "14")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE2 token=0x600FCE2 RVA=0xE9D6D0");
    }

    [Token(Token = "0x600FCE3")]
    [Address(RVA = "0xE9DA70", Offset = "0xE9C470", VA = "0x180E9DA70", Slot = "12")]
    public void SetParameters(AutomaticVaultingDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE3 token=0x600FCE3 RVA=0xE9DA70");
    }

    [Token(Token = "0x600FCE4")]
    [Address(RVA = "0xE9DFB0", Offset = "0xE9C9B0", VA = "0x180E9DFB0")]
    private GUIStyle GetHeaderStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE4 token=0x600FCE4 RVA=0xE9DFB0");
    }

    [Token(Token = "0x600FCE5")]
    [Address(RVA = "0xE9E310", Offset = "0xE9CD10", VA = "0x180E9E310")]
    private GUIStyle GetParameterStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE5 token=0x600FCE5 RVA=0xE9E310");
    }

    [Token(Token = "0x600FCE6")]
    [Address(RVA = "0xE9E560", Offset = "0xE9CF60", VA = "0x180E9E560")]
    private GUIStyle GetToggleStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE6 token=0x600FCE6 RVA=0xE9E560");
    }

    [Token(Token = "0x600FCE7")]
    [Address(RVA = "0xE9E640", Offset = "0xE9D040", VA = "0x180E9E640")]
    private GUIStyle GetInputFieldStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE7 token=0x600FCE7 RVA=0xE9E640");
    }

    [Token(Token = "0x600FCE8")]
    [Address(RVA = "0xE9E760", Offset = "0xE9D160", VA = "0x180E9E760")]
    private GUIStyle GetBadDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE8 token=0x600FCE8 RVA=0xE9E760");
    }

    [Token(Token = "0x600FCE9")]
    [Address(RVA = "0xE9E9E0", Offset = "0xE9D3E0", VA = "0x180E9E9E0")]
    private GUIStyle GetSuccsessDataStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCE9 token=0x600FCE9 RVA=0xE9E9E0");
    }

    [Token(Token = "0x600FCEA")]
    [Address(RVA = "0xE9EC60", Offset = "0xE9D660", VA = "0x180E9EC60")]
    private void DrawSettingsTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCEA token=0x600FCEA RVA=0xE9EC60");
    }

    [Token(Token = "0x600FCEB")]
    [Address(RVA = "0xE9F2F0", Offset = "0xE9DCF0", VA = "0x180E9F2F0")]
    private void DrawVaultRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCEB token=0x600FCEB RVA=0xE9F2F0");
    }

    [Token(Token = "0x600FCEC")]
    [Address(RVA = "0xE9FD00", Offset = "0xE9E700", VA = "0x180E9FD00")]
    private void DrawClimbRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCEC token=0x600FCEC RVA=0xE9FD00");
    }

    [Token(Token = "0x600FCED")]
    [Address(RVA = "0xEA0710", Offset = "0xE9F110", VA = "0x180EA0710")]
    private void DrawToggleSection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCED token=0x600FCED RVA=0xEA0710");
    }

    [Token(Token = "0x600FCEE")]
    [Address(RVA = "0xEA0CC0", Offset = "0xE9F6C0", VA = "0x180EA0CC0", Slot = "13")]
    public bool TryUpdateGridOptions(out AutomaticVaultingDataModel model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCEE token=0x600FCEE RVA=0xEA0CC0");
    }

    [Token(Token = "0x600FCEF")]
    [Address(RVA = "0xEA0E60", Offset = "0xE9F860", VA = "0x180EA0E60")]
    private void CheckActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCEF token=0x600FCEF RVA=0xEA0E60");
    }
}
