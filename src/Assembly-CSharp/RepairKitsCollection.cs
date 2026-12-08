// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Repairing;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000B2F")]
public class RepairKitsCollection : IRepairer
{
    [Serializable]
    [Token(Token = "0x2000B30")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004351")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RepairKit, float> _003C_003E9__27_0;

        [Token(Token = "0x4004353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<RepairKit, float> _003C_003E9__29_0;

        [Token(Token = "0x6004F5A")]
        [Address(RVA = "0x1E58230", Offset = "0x1E56C30", VA = "0x181E58230")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5A token=0x6004F5A RVA=0x1E58230");
        }

        [Token(Token = "0x6004F5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5B token=0x6004F5B RVA=0x6C2000");
        }

        [Token(Token = "0x6004F5C")]
        [Address(RVA = "0x1E582D0", Offset = "0x1E56CD0", VA = "0x181E582D0")]
        internal float _003CGetRepairPoints_003Eb__27_0(RepairKit repairKit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5C token=0x6004F5C RVA=0x1E582D0");
        }

        [Token(Token = "0x6004F5D")]
        [Address(RVA = "0x1E582D0", Offset = "0x1E56CD0", VA = "0x181E582D0")]
        internal float _003CRepairItems_003Eb__29_0(RepairKit repairKit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5D token=0x6004F5D RVA=0x1E582D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000B31")]
    [CompilerGenerated]
    private struct _003CGetAndAssignAvatar_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x4004354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4004356")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RepairKitsCollection _003C_003E4__this;

        [Token(Token = "0x4004357")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Image image;

        [Token(Token = "0x4004358")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6004F5E")]
        [Address(RVA = "0x1E58300", Offset = "0x1E56D00", VA = "0x181E58300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5E token=0x6004F5E RVA=0x1E58300");
        }

        [Token(Token = "0x6004F5F")]
        [Address(RVA = "0x1E58AA0", Offset = "0x1E574A0", VA = "0x181E58AA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F5F token=0x6004F5F RVA=0x1E58AA0");
        }
    }

    [Token(Token = "0x400434C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private RepairController _repairController;

    [Token(Token = "0x400434D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private RepairKitTemplate _repairKitTemplate;

    [Token(Token = "0x400434E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private HashSet<RepairKit> _repairKits;

    [Token(Token = "0x400434F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Sprite _icon;

    [Token(Token = "0x4004350")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly MongoID _fakeId;

    [Token(Token = "0x17000C43")]
    public string RepairerId
    {
        [Token(Token = "0x6004F45")]
        [Address(RVA = "0x1E56990", Offset = "0x1E55390", VA = "0x181E56990", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F45 token=0x6004F45 RVA=0x1E56990"); }
    }

    [Token(Token = "0x17000C44")]
    public MongoID[] Targets
    {
        [Token(Token = "0x6004F46")]
        [Address(RVA = "0x1E56A50", Offset = "0x1E55450", VA = "0x181E56A50", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F46 token=0x6004F46 RVA=0x1E56A50"); }
    }

    [Token(Token = "0x17000C45")]
    public string LocalizedName
    {
        [Token(Token = "0x6004F47")]
        [Address(RVA = "0x1E56A70", Offset = "0x1E55470", VA = "0x181E56A70", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F47 token=0x6004F47 RVA=0x1E56A70"); }
    }

    [Token(Token = "0x17000C46")]
    public double Standing
    {
        [Token(Token = "0x6004F48")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F48 token=0x6004F48 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000C47")]
    public int LoyaltyLevel
    {
        [Token(Token = "0x6004F49")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06004F49 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x17000C48")]
    public int MaxLoyaltyLevel
    {
        [Token(Token = "0x6004F4A")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
        get
        {
            // Reimplemented token=0x06004F4A nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }
    }

    [Token(Token = "0x17000C49")]
    public float CurrencyCoefficient
    {
        [Token(Token = "0x6004F4B")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F4B token=0x6004F4B RVA=0x6C37D0"); }
    }

    [Token(Token = "0x6004F4C")]
    [Address(RVA = "0x1E56B00", Offset = "0x1E55500", VA = "0x181E56B00")]
    public RepairKitsCollection(RepairKitTemplate template, RepairController repairController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F4C token=0x6004F4C RVA=0x1E56B00");
    }

    [Token(Token = "0x6004F4D")]
    [Address(RVA = "0x1E56C90", Offset = "0x1E55690", VA = "0x181E56C90")]
    public bool AddRepairKit(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F4D token=0x6004F4D RVA=0x1E56C90");
    }

    [Token(Token = "0x6004F4E")]
    [Address(RVA = "0x1E56E00", Offset = "0x1E55800", VA = "0x181E56E00")]
    public bool RemoveRepairKit(RepairKit repairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F4E token=0x6004F4E RVA=0x1E56E00");
    }

    [Token(Token = "0x6004F4F")]
    [Address(RVA = "0x1E56F60", Offset = "0x1E55960", VA = "0x181E56F60")]
    public RepairKit SelectMinRepairKit(RepairKit draggedRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F4F token=0x6004F4F RVA=0x1E56F60");
    }

    [Token(Token = "0x6004F50")]
    [Address(RVA = "0x1E57230", Offset = "0x1E55C30", VA = "0x181E57230", Slot = "13")]
    [AsyncStateMachine(typeof(_003CGetAndAssignAvatar_003Ed__23))]
    public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F50 token=0x6004F50 RVA=0x1E57230");
    }

    [Token(Token = "0x6004F51")]
    [Address(RVA = "0x1E57410", Offset = "0x1E55E10", VA = "0x181E57410", Slot = "14")]
    public float GetRepairQuality(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F51 token=0x6004F51 RVA=0x1E57410");
    }

    [Token(Token = "0x6004F52")]
    [Address(RVA = "0x1E57550", Offset = "0x1E55F50", VA = "0x181E57550")]
    public float GetRepairQualityForDisplay(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F52 token=0x6004F52 RVA=0x1E57550");
    }

    [Token(Token = "0x6004F53")]
    [Address(RVA = "0x1E57580", Offset = "0x1E55F80", VA = "0x181E57580", Slot = "7")]
    public double GetRepairPriceCoefficient(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F53 token=0x6004F53 RVA=0x1E57580");
    }

    [Token(Token = "0x6004F54")]
    [Address(RVA = "0x1E575B0", Offset = "0x1E55FB0", VA = "0x181E575B0")]
    public float GetRepairPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F54 token=0x6004F54 RVA=0x1E575B0");
    }

    [Token(Token = "0x6004F55")]
    [Address(RVA = "0x1E577A0", Offset = "0x1E561A0", VA = "0x181E577A0", Slot = "8")]
    public bool TryGetEnhancementChance(Item item, float receiveDurabilityPercent, out double enhancementChance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F55 token=0x6004F55 RVA=0x1E577A0");
    }

    [Token(Token = "0x6004F56")]
    [Address(RVA = "0x1E577D0", Offset = "0x1E561D0", VA = "0x181E577D0", Slot = "15")]
    public Task<IResult> RepairItems(RepairItem repairItem, RepairKit draggedRepairKit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F56 token=0x6004F56 RVA=0x1E577D0");
    }

    [Token(Token = "0x6004F57")]
    [Address(RVA = "0x1E57D50", Offset = "0x1E56750", VA = "0x181E57D50", Slot = "16")]
    public Vector2 GetDegradationValues(RepairableComponent repairable, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F57 token=0x6004F57 RVA=0x1E57D50");
    }

    [Token(Token = "0x6004F58")]
    [Address(RVA = "0x1E58100", Offset = "0x1E56B00", VA = "0x181E58100")]
    public double GetRepairPrice(double repairValue, Item itemToRepair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F58 token=0x6004F58 RVA=0x1E58100");
    }

    [Token(Token = "0x6004F59")]
    [Address(RVA = "0x1E58140", Offset = "0x1E56B40", VA = "0x181E58140")]
    static RepairKitsCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F59 token=0x6004F59 RVA=0x1E58140");
    }
}
