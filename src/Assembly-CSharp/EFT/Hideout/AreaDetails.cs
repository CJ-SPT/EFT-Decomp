// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200263E")]
public class AreaDetails : UIElement
{
    [Serializable]
    [Token(Token = "0x200263F")]
    public class DetailsDisplaySettings
    {
        [Token(Token = "0x400D6B0")]
        [FieldOffset(Offset = "0x10")]
        public Sprite Icon;

        [Token(Token = "0x400D6B1")]
        [FieldOffset(Offset = "0x18")]
        public Color BackgroundColor;

        [Token(Token = "0x600EFEF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DetailsDisplaySettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFEF token=0x600EFEF RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400D6A5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DetailsPanel _importantDetailsPanel;

    [Token(Token = "0x400D6A6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DetailsPanel _regularDetailsPanelTemplate;

    [Token(Token = "0x400D6A7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _detailsContainer;

    [Token(Token = "0x400D6A8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Dictionary<EDetailsType, DetailsDisplaySettings> _detailsSettings;

    [Token(Token = "0x400D6A9")]
    [FieldOffset(Offset = "0x90")]
    private AreaDetailsData _importantDetails;

    [Token(Token = "0x400D6AA")]
    [FieldOffset(Offset = "0x98")]
    private AreaDetailsGroup _regularDetails;

    [Token(Token = "0x400D6AB")]
    [FieldOffset(Offset = "0xA0")]
    private bool _showFuelDetails;

    [Token(Token = "0x400D6AC")]
    [FieldOffset(Offset = "0xA1")]
    private bool _showOutOfFuel;

    [Token(Token = "0x400D6AD")]
    [FieldOffset(Offset = "0xA8")]
    private AreaData _data;

    [Token(Token = "0x400D6AE")]
    [FieldOffset(Offset = "0xB0")]
    private Action _levelUpdatedDisposable;

    [Token(Token = "0x400D6AF")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<AreaDetailsData, DetailsPanel> _views;

    [Token(Token = "0x170022A6")]
    private bool ImportantActiveness
    {
        [Token(Token = "0x600EFE0")]
        [Address(RVA = "0xD93210", Offset = "0xD91C10", VA = "0x180D93210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE0 token=0x600EFE0 RVA=0xD93210"); }
    }

    [Token(Token = "0x600EFE1")]
    [Address(RVA = "0xD93260", Offset = "0xD91C60", VA = "0x180D93260")]
    public void Show(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE1 token=0x600EFE1 RVA=0xD93260");
    }

    [Token(Token = "0x600EFE2")]
    [Address(RVA = "0xD93420", Offset = "0xD91E20", VA = "0x180D93420")]
    private void SetImportantDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE2 token=0x600EFE2 RVA=0xD93420");
    }

    [Token(Token = "0x600EFE3")]
    [Address(RVA = "0xD93650", Offset = "0xD92050", VA = "0x180D93650")]
    private void SetRegularDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE3 token=0x600EFE3 RVA=0xD93650");
    }

    [Token(Token = "0x600EFE4")]
    [Address(RVA = "0xD93A10", Offset = "0xD92410", VA = "0x180D93A10")]
    private void ImportantDetailsChangedHandler(AreaDetailsData datails, AreaDetailsCache oldData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE4 token=0x600EFE4 RVA=0xD93A10");
    }

    [Token(Token = "0x600EFE5")]
    [Address(RVA = "0xD93BA0", Offset = "0xD925A0", VA = "0x180D93BA0")]
    private void AreaLevelUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE5 token=0x600EFE5 RVA=0xD93BA0");
    }

    [Token(Token = "0x600EFE6")]
    [Address(RVA = "0xD93D70", Offset = "0xD92770", VA = "0x180D93D70")]
    private void CheckShowImportantDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE6 token=0x600EFE6 RVA=0xD93D70");
    }

    [Token(Token = "0x600EFE7")]
    [Address(RVA = "0xD93DF0", Offset = "0xD927F0", VA = "0x180D93DF0")]
    private void AddSingleDetailsPanel(AreaDetailsData detailsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE7 token=0x600EFE7 RVA=0xD93DF0");
    }

    [Token(Token = "0x600EFE8")]
    [Address(RVA = "0xD93FF0", Offset = "0xD929F0", VA = "0x180D93FF0")]
    private void SetRegularDetailsData(DetailsPanel view, AreaDetailsData datails, AreaDetailsCache oldData, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE8 token=0x600EFE8 RVA=0xD93FF0");
    }

    [Token(Token = "0x600EFE9")]
    [Address(RVA = "0xD94170", Offset = "0xD92B70", VA = "0x180D94170")]
    private void RegularDetailsChangedHandler(
        AreaDetailsGroup group,
        AreaDetailsData detailsData,
        AreaDetailsCache oldData,
        EDetailsChangeType changeType
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFE9 token=0x600EFE9 RVA=0xD94170");
    }

    [Token(Token = "0x600EFEA")]
    [Address(RVA = "0xD94660", Offset = "0xD93060", VA = "0x180D94660")]
    private void SetActiveness(DetailsPanel view, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFEA token=0x600EFEA RVA=0xD94660");
    }

    [Token(Token = "0x600EFEB")]
    [Address(RVA = "0xD946A0", Offset = "0xD930A0", VA = "0x180D946A0")]
    private void SetData(DetailsPanel detailsPanel, AreaDetailsData detailsData, AreaDetailsCache oldData, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFEB token=0x600EFEB RVA=0xD946A0");
    }

    [Token(Token = "0x600EFEC")]
    [Address(RVA = "0xD94840", Offset = "0xD93240", VA = "0x180D94840", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFEC token=0x600EFEC RVA=0xD94840");
    }

    [Token(Token = "0x600EFED")]
    [Address(RVA = "0xD94EB0", Offset = "0xD938B0", VA = "0x180D94EB0")]
    public AreaDetails()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFED token=0x600EFED RVA=0xD94EB0");
    }

    [Token(Token = "0x600EFEE")]
    [Address(RVA = "0xD94F80", Offset = "0xD93980", VA = "0x180D94F80")]
    [CompilerGenerated]
    private void _003CSetImportantDetails_003Eb__15_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFEE token=0x600EFEE RVA=0xD94F80");
    }
}
