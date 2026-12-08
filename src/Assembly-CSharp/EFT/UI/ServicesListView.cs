// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BA3")]
public class ServicesListView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003BA4")]
    public class ServiceInfo
    {
        [Token(Token = "0x4013412")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4013413")]
        [FieldOffset(Offset = "0x18")]
        public Sprite IconBackground;

        [Token(Token = "0x4013414")]
        [FieldOffset(Offset = "0x20")]
        public Sprite Icon;

        [Token(Token = "0x4013415")]
        [FieldOffset(Offset = "0x28")]
        public ServiceView ServiceView;

        [Token(Token = "0x6016B37")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ServiceInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B37 token=0x6016B37 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003BA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4013416")]
        [FieldOffset(Offset = "0x10")]
        public Trader trader;

        [Token(Token = "0x4013417")]
        [FieldOffset(Offset = "0x18")]
        public ServicesListView _003C_003E4__this;

        [Token(Token = "0x6016B38")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B38 token=0x6016B38 RVA=0x6C2000");
        }

        [Token(Token = "0x6016B39")]
        [Address(RVA = "0x16B5390", Offset = "0x16B3D90", VA = "0x1816B5390")]
        internal bool _003CShow_003Eb__0(ServiceInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B39 token=0x6016B39 RVA=0x16B5390");
        }

        [Token(Token = "0x6016B3A")]
        [Address(RVA = "0x16B53D0", Offset = "0x16B3DD0", VA = "0x1816B53D0")]
        internal void _003CShow_003Eb__1(ServiceInfo service, ServiceListItem serviceView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B3A token=0x6016B3A RVA=0x16B53D0");
        }
    }

    [Token(Token = "0x2003BA6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4013418")]
        [FieldOffset(Offset = "0x10")]
        public Trader trader;

        [Token(Token = "0x6016B3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B3B token=0x6016B3B RVA=0x6C2000");
        }

        [Token(Token = "0x6016B3C")]
        [Address(RVA = "0x16B5390", Offset = "0x16B3D90", VA = "0x1816B5390")]
        internal bool _003CCheckAvailableServices_003Eb__0(ServiceInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B3C token=0x6016B3C RVA=0x16B5390");
        }
    }

    [Token(Token = "0x401340E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _serviceListContainer;

    [Token(Token = "0x401340F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ServiceListItem _serviceItemTemplate;

    [Token(Token = "0x4013410")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ServiceInfo[] _possibleServices;

    [Token(Token = "0x4013411")]
    [FieldOffset(Offset = "0x88")]
    private ServiceListItem _selectedItem;

    [Token(Token = "0x6016B33")]
    [Address(RVA = "0x16B4C60", Offset = "0x16B3660", VA = "0x1816B4C60")]
    public void Show(
        Trader trader,
        Profile profile,
        InventoryController inventoryController,
        IHealthController healthController,
        QuestBook quests,
        ItemUiContext context,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B33 token=0x6016B33 RVA=0x16B4C60");
    }

    [Token(Token = "0x6016B34")]
    [Address(RVA = "0x16B4F90", Offset = "0x16B3990", VA = "0x1816B4F90")]
    public bool CheckAvailableServices(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B34 token=0x6016B34 RVA=0x16B4F90");
    }

    [Token(Token = "0x6016B35")]
    [Address(RVA = "0x16B50C0", Offset = "0x16B3AC0", VA = "0x1816B50C0")]
    private void OnServiceSelected(ServiceListItem serviceItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B35 token=0x6016B35 RVA=0x16B50C0");
    }

    [Token(Token = "0x6016B36")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ServicesListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016B36 token=0x6016B36 RVA=0xBD6320");
    }
}
