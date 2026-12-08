// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.Settings;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D7B")]
public abstract class SettingsTab : UIInputNode
{
    [Token(Token = "0x2003D7C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0<T>
        where T : SettingControl
    {
        [Token(Token = "0x4013D8F")]
        [FieldOffset(Offset = "0x0")]
        public SettingsTab _003C_003E4__this;

        [Token(Token = "0x4013D90")]
        [FieldOffset(Offset = "0x0")]
        public T instance;

        [Token(Token = "0x60175E1")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E1 token=0x60175E1 RVA=unavailable");
        }

        [Token(Token = "0x60175E2")]
        internal void _003CCreateControl_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E2 token=0x60175E2 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013D8C")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<bool> m_OnLoadingInProgress;

    [Token(Token = "0x4013D8D")]
    [FieldOffset(Offset = "0x88")]
    private List<SettingControl> _createdControls;

    [Token(Token = "0x4013D8E")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x17003B0B")]
    public bool IsSelected
    {
        [Token(Token = "0x60175D1")]
        [Address(RVA = "0x17B5760", Offset = "0x17B4160", VA = "0x1817B5760")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D1 token=0x60175D1 RVA=0x17B5760"); }
    }

    [Token(Token = "0x17003B0C")]
    protected bool IsInitialized
    {
        [Token(Token = "0x60175D7")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060175D7 nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x60175D8")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060175D8 nativeRVA=0xDC1FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x140004AB")]
    public event Action<bool> OnLoadingInProgress
    {
        [Token(Token = "0x60175CF")]
        [Address(RVA = "0x17B5520", Offset = "0x17B3F20", VA = "0x1817B5520")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CF token=0x60175CF RVA=0x17B5520"); }
        [Token(Token = "0x60175D0")]
        [Address(RVA = "0x17B5640", Offset = "0x17B4040", VA = "0x1817B5640")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D0 token=0x60175D0 RVA=0x17B5640"); }
    }

    [Token(Token = "0x60175D2")]
    public abstract Task TakeSettingsFrom(SettingsManager settingsManager);

    [Token(Token = "0x60175D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected virtual void OnFirstSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D3 token=0x60175D3 RVA=0x6C2000");
    }

    [Token(Token = "0x60175D4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    protected virtual void OnSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D4 token=0x60175D4 RVA=0x6C2000");
    }

    [Token(Token = "0x60175D5")]
    [Address(RVA = "0x17B57E0", Offset = "0x17B41E0", VA = "0x1817B57E0")]
    private void OnTabSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D5 token=0x60175D5 RVA=0x17B57E0");
    }

    [Token(Token = "0x60175D6")]
    [Address(RVA = "0x1585730", Offset = "0x1584130", VA = "0x181585730")]
    private void ResetInitialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D6 token=0x60175D6 RVA=0x1585730");
    }

    [Token(Token = "0x60175D9")]
    [Address(RVA = "0x17B5830", Offset = "0x17B4230", VA = "0x1817B5830", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175D9 token=0x60175D9 RVA=0x17B5830");
    }

    [Token(Token = "0x60175DA")]
    [Address(RVA = "0x17B5890", Offset = "0x17B4290", VA = "0x1817B5890")]
    private void CleanupCreatedControls()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DA token=0x60175DA RVA=0x17B5890");
    }

    [Token(Token = "0x60175DB")]
    protected T CreateControl<T>(T prefab, Transform parent)
        where T : SettingControl
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DB token=0x60175DB RVA=unavailable");
    }

    [Token(Token = "0x60175DC")]
    [Address(RVA = "0x159DEA0", Offset = "0x159C8A0", VA = "0x18159DEA0")]
    protected void SetLoadingStatus(bool inProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DC token=0x60175DC RVA=0x159DEA0");
    }

    [Token(Token = "0x60175DD")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DD token=0x60175DD RVA=0x6C36F0");
    }

    [Token(Token = "0x60175DE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DE token=0x60175DE RVA=0x6C2000");
    }

    [Token(Token = "0x60175DF")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175DF token=0x60175DF RVA=0x6C36F0");
    }

    [Token(Token = "0x60175E0")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    protected SettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E0 token=0x60175E0 RVA=0xDC8C00");
    }
}
