// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EDC")]
public class ItemViewFactory : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EDD")]
    [CompilerGenerated]
    private struct _003CGetItemSpriteAsync_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4014581")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014582")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Sprite> _003C_003Et__builder;

        [Token(Token = "0x4014583")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item item;

        [Token(Token = "0x4014584")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int scaleFactor;

        [Token(Token = "0x4014585")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6017F0C")]
        [Address(RVA = "0x18582B0", Offset = "0x1856CB0", VA = "0x1818582B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F0C token=0x6017F0C RVA=0x18582B0");
        }

        [Token(Token = "0x6017F0D")]
        [Address(RVA = "0x1858680", Offset = "0x1857080", VA = "0x181858680", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F0D token=0x6017F0D RVA=0x1858680");
        }
    }

    [Token(Token = "0x401457C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Quaternion VerticalRotation;

    [Token(Token = "0x401457D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly Quaternion HorizontalRotation;

    [Token(Token = "0x401457E")]
    public const int CellSize = 62;

    [Token(Token = "0x401457F")]
    public const int BorderSize = 1;

    [Token(Token = "0x4014580")]
    public const string PrefabLayoutsPath = "Prefabs/UGUI/Layouts/";

    [Token(Token = "0x6017EF5")]
    public static T CreateFromPool<T>(string prefabName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF5 token=0x6017EF5 RVA=unavailable");
    }

    [Token(Token = "0x6017EF6")]
    public static T CreateFromPrefab<T>(string prefabName)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF6 token=0x6017EF6 RVA=unavailable");
    }

    [Token(Token = "0x6017EF7")]
    [Address(RVA = "0x1855710", Offset = "0x1854110", VA = "0x181855710")]
    public static IntVec2 GetCellPixelSize(IntVec2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF7 token=0x6017EF7 RVA=0x1855710");
    }

    [Token(Token = "0x6017EF8")]
    [Address(RVA = "0x1855730", Offset = "0x1854130", VA = "0x181855730")]
    public static ItemIcon LoadItemIcon(Item item, int scaleFactor = 1, bool forcedGeneration = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF8 token=0x6017EF8 RVA=0x1855730");
    }

    [Token(Token = "0x6017EF9")]
    [Address(RVA = "0x18559E0", Offset = "0x18543E0", VA = "0x1818559E0")]
    [AsyncStateMachine(typeof(_003CGetItemSpriteAsync_003Ed__9))]
    public static Task<Sprite> GetItemSpriteAsync(Item item, int scaleFactor = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EF9 token=0x6017EF9 RVA=0x18559E0");
    }

    [Token(Token = "0x6017EFA")]
    [Address(RVA = "0x1855B70", Offset = "0x1854570", VA = "0x181855B70")]
    [CanBeNull]
    public static Sprite LoadModIconSprite(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFA token=0x6017EFA RVA=0x1855B70");
    }

    [Token(Token = "0x6017EFB")]
    [Address(RVA = "0x1855CA0", Offset = "0x18546A0", VA = "0x181855CA0")]
    [CanBeNull]
    public static Sprite LoadModIconSprite(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFB token=0x6017EFB RVA=0x1855CA0");
    }

    [Token(Token = "0x6017EFC")]
    [Address(RVA = "0x1855D70", Offset = "0x1854770", VA = "0x181855D70")]
    public static string GetModIconName(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFC token=0x6017EFC RVA=0x1855D70");
    }

    [Token(Token = "0x6017EFD")]
    [Address(RVA = "0x1855DE0", Offset = "0x18547E0", VA = "0x181855DE0")]
    public static string GetModIconName(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFD token=0x6017EFD RVA=0x1855DE0");
    }

    [Token(Token = "0x6017EFE")]
    [Address(RVA = "0x1856150", Offset = "0x1854B50", VA = "0x181856150")]
    public static EModSubclass GetModSubclass(Type modType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFE token=0x6017EFE RVA=0x1856150");
    }

    [Token(Token = "0x6017EFF")]
    [Address(RVA = "0x1856B20", Offset = "0x1855520", VA = "0x181856B20")]
    [CanBeNull]
    public static Sprite LoadModClassIconSprite(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EFF token=0x6017EFF RVA=0x1856B20");
    }

    [Token(Token = "0x6017F00")]
    [Address(RVA = "0x1856C50", Offset = "0x1855650", VA = "0x181856C50")]
    [CanBeNull]
    public static Sprite LoadModClassIconSprite(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F00 token=0x6017F00 RVA=0x1856C50");
    }

    [Token(Token = "0x6017F01")]
    [Address(RVA = "0x1856D20", Offset = "0x1855720", VA = "0x181856D20")]
    public static string GetModClassIconName(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F01 token=0x6017F01 RVA=0x1856D20");
    }

    [Token(Token = "0x6017F02")]
    [Address(RVA = "0x1856D90", Offset = "0x1855790", VA = "0x181856D90")]
    public static string GetModClassIconName(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F02 token=0x6017F02 RVA=0x1856D90");
    }

    [Token(Token = "0x6017F03")]
    [Address(RVA = "0x1856E90", Offset = "0x1855890", VA = "0x181856E90")]
    public static EModClass GetModClass(Type modType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F03 token=0x6017F03 RVA=0x1856E90");
    }

    [Token(Token = "0x6017F04")]
    [Address(RVA = "0x1857160", Offset = "0x1855B60", VA = "0x181857160")]
    public static EModClass GetSlotModClass(EWeaponModType modType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F04 token=0x6017F04 RVA=0x1857160");
    }

    [Token(Token = "0x6017F05")]
    [Address(RVA = "0x18571D0", Offset = "0x1855BD0", VA = "0x1818571D0")]
    public static string GetModSlotName(EWeaponModType modType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F05 token=0x6017F05 RVA=0x18571D0");
    }

    [Token(Token = "0x6017F06")]
    [Address(RVA = "0x1857370", Offset = "0x1855D70", VA = "0x181857370")]
    public static bool IsSecureContainer(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F06 token=0x6017F06 RVA=0x1857370");
    }

    [Token(Token = "0x6017F07")]
    [Address(RVA = "0x1857450", Offset = "0x1855E50", VA = "0x181857450")]
    public static string GetSpecialIcon(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F07 token=0x6017F07 RVA=0x1857450");
    }

    [Token(Token = "0x6017F08")]
    [Address(RVA = "0x1857580", Offset = "0x1855F80", VA = "0x181857580")]
    [CanBeNull]
    public static Sprite LoadItemTypeSprite(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F08 token=0x6017F08 RVA=0x1857580");
    }

    [Token(Token = "0x6017F09")]
    [Address(RVA = "0x1857740", Offset = "0x1856140", VA = "0x181857740")]
    public static EItemType GetItemType(Type itemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F09 token=0x6017F09 RVA=0x1857740");
    }

    [Token(Token = "0x6017F0A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ItemViewFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F0A token=0x6017F0A RVA=0x6C3700");
    }

    [Token(Token = "0x6017F0B")]
    [Address(RVA = "0x18581C0", Offset = "0x1856BC0", VA = "0x1818581C0")]
    static ItemViewFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F0B token=0x6017F0B RVA=0x18581C0");
    }
}
