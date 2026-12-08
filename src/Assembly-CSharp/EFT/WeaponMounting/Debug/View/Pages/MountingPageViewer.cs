// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.WeaponMounting.Debug.View.Pages;

[Token(Token = "0x200283C")]
public sealed class MountingPageViewer
{
    [Token(Token = "0x400E102")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _player;

    [Token(Token = "0x400E103")]
    [FieldOffset(Offset = "0x18")]
    private readonly IWeaponMountingComponent _debugMountingComponent;

    [Token(Token = "0x400E104")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private IMountingPage StartPage__BackingField;

    [Token(Token = "0x400E105")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private IMountingPage GridOptionsPage__BackingField;

    [Token(Token = "0x400E106")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IMountingPage RecoilAndStaminaPage__BackingField;

    [Token(Token = "0x400E107")]
    [FieldOffset(Offset = "0x38")]
    private IMountingPage _currentPage;

    [Token(Token = "0x17002524")]
    public IMountingPage StartPage
    {
        [Token(Token = "0x600FBB6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBB6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartPage__BackingField;
        }
        [Token(Token = "0x600FBB7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBB7 token=0x600FBB7 RVA=0x710A20"); }
    }

    [Token(Token = "0x17002525")]
    public IMountingPage GridOptionsPage
    {
        [Token(Token = "0x600FBB8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBB8 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridOptionsPage__BackingField;
        }
        [Token(Token = "0x600FBB9")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBB9 token=0x600FBB9 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17002526")]
    public IMountingPage RecoilAndStaminaPage
    {
        [Token(Token = "0x600FBBA")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBBA nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RecoilAndStaminaPage__BackingField;
        }
        [Token(Token = "0x600FBBB")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBBB token=0x600FBBB RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x600FBB5")]
    [Address(RVA = "0xE8C170", Offset = "0xE8AB70", VA = "0x180E8C170")]
    public MountingPageViewer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBB5 token=0x600FBB5 RVA=0xE8C170");
    }

    [Token(Token = "0x600FBBC")]
    [Address(RVA = "0xE8C2B0", Offset = "0xE8ACB0", VA = "0x180E8C2B0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBBC token=0x600FBBC RVA=0xE8C2B0");
    }

    [Token(Token = "0x600FBBD")]
    [Address(RVA = "0xE8C300", Offset = "0xE8AD00", VA = "0x180E8C300")]
    private void InitializePages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBBD token=0x600FBBD RVA=0xE8C300");
    }

    [Token(Token = "0x600FBBE")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void SetAsCurrent(IMountingPage page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FBBE token=0x600FBBE RVA=0x72C160");
    }
}
