// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Interactive;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x200303A")]
public class ItemController : IItemOwner, IContainer, IItemContainer, IDatabaseIdGenerator
{
    [Token(Token = "0x200303B")]
    public sealed class InventoryLogger
    {
        [Token(Token = "0x200303C")]
        private sealed class InternalInventoryLogger : AbstractLogger
        {
            [Token(Token = "0x400FD71")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private readonly string _controllerDescription;

            [Token(Token = "0x6012741")]
            [Address(RVA = "0x113AE30", Offset = "0x1139830", VA = "0x18113AE30")]
            public InternalInventoryLogger(string controllerDescription)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012741 token=0x6012741 RVA=0x113AE30");
            }

            [Token(Token = "0x6012742")]
            [Address(RVA = "0x113AF00", Offset = "0x1139900", VA = "0x18113AF00", Slot = "5")]
            public override void Log(LogLevel logLevel, string format, params object[] args)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012742 token=0x6012742 RVA=0x113AF00");
            }

            [Token(Token = "0x6012743")]
            [Address(RVA = "0x113B0F0", Offset = "0x1139AF0", VA = "0x18113B0F0", Slot = "7")]
            protected override void LogFormat(LogType logType, string format, params object[] args)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012743 token=0x6012743 RVA=0x113B0F0");
            }
        }

        [Token(Token = "0x400FD70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly InternalInventoryLogger _logger;

        [Token(Token = "0x601273B")]
        [Address(RVA = "0x113AAB0", Offset = "0x11394B0", VA = "0x18113AAB0")]
        public InventoryLogger(ItemController itemController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273B token=0x601273B RVA=0x113AAB0");
        }

        [Token(Token = "0x601273C")]
        [Address(RVA = "0x113ACF0", Offset = "0x11396F0", VA = "0x18113ACF0")]
        public void LogError(string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273C token=0x601273C RVA=0x113ACF0");
        }

        [Token(Token = "0x601273D")]
        [Address(RVA = "0x113AD30", Offset = "0x1139730", VA = "0x18113AD30")]
        public void LogWarn(string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273D token=0x601273D RVA=0x113AD30");
        }

        [Token(Token = "0x601273E")]
        [Address(RVA = "0x113AD70", Offset = "0x1139770", VA = "0x18113AD70")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        public void LogInfo(string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273E token=0x601273E RVA=0x113AD70");
        }

        [Token(Token = "0x601273F")]
        [Address(RVA = "0x113ADB0", Offset = "0x11397B0", VA = "0x18113ADB0")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        public void LogDebug(string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273F token=0x601273F RVA=0x113ADB0");
        }

        [Token(Token = "0x6012740")]
        [Address(RVA = "0x113ADF0", Offset = "0x11397F0", VA = "0x18113ADF0")]
        [Conditional("DEBUG")]
        [Conditional("CONSOLE")]
        [Conditional("SERVER")]
        public void LogTrace(string format, params object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012740 token=0x6012740 RVA=0x113ADF0");
        }
    }

    [Token(Token = "0x200303D")]
    private sealed class ProtectedOwnerItself : OwnerItself
    {
        [Token(Token = "0x6012744")]
        [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
        public ProtectedOwnerItself(IItemOwner owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012744 token=0x6012744 RVA=0xC70F40");
        }
    }

    [Serializable]
    [Token(Token = "0x200303E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FD72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FD73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ItemEventArgs, bool> _003C_003E9__115_0;

        [Token(Token = "0x6012745")]
        [Address(RVA = "0x113B330", Offset = "0x1139D30", VA = "0x18113B330")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012745 token=0x6012745 RVA=0x113B330");
        }

        [Token(Token = "0x6012746")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012746 token=0x6012746 RVA=0x6C2000");
        }

        [Token(Token = "0x6012747")]
        [Address(RVA = "0x113B3D0", Offset = "0x1139DD0", VA = "0x18113B3D0")]
        internal bool _003Cget_IsChangingWeapon_003Eb__115_0(ItemEventArgs x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012747 token=0x6012747 RVA=0x113B3D0");
        }
    }

    [Token(Token = "0x200303F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass126_0<T>
        where T : ItemEventArgs
    {
        [Token(Token = "0x400FD74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x6012748")]
        public _003C_003Ec__DisplayClass126_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012748 token=0x6012748 RVA=unavailable");
        }

        [Token(Token = "0x6012749")]
        internal bool _003CSelectEvents_003Eb__0(T activeEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012749 token=0x6012749 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003040")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass127_0
    {
        [Token(Token = "0x400FD75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x601274A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass127_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274A token=0x601274A RVA=0x6C2000");
        }

        [Token(Token = "0x601274B")]
        [Address(RVA = "0x113B470", Offset = "0x1139E70", VA = "0x18113B470")]
        internal bool _003CSelectEvents_003Eb__0(ItemEventArgs activeEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274B token=0x601274B RVA=0x113B470");
        }
    }

    [Token(Token = "0x2003041")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass130_0
    {
        [Token(Token = "0x400FD76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InOutHandsProcessEventArgs inOutHandsProcess;

        [Token(Token = "0x601274C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass130_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274C token=0x601274C RVA=0x6C2000");
        }

        [Token(Token = "0x601274D")]
        [Address(RVA = "0x113B490", Offset = "0x1139E90", VA = "0x18113B490")]
        internal bool _003CCheckItemAction_003Eb__0(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274D token=0x601274D RVA=0x113B490");
        }

        [Token(Token = "0x601274E")]
        [Address(RVA = "0x113B490", Offset = "0x1139E90", VA = "0x18113B490")]
        internal bool _003CCheckItemAction_003Eb__1(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274E token=0x601274E RVA=0x113B490");
        }
    }

    [Token(Token = "0x2003042")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass151_0
    {
        [Token(Token = "0x400FD77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> callbackTask;

        [Token(Token = "0x400FD78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback callback;

        [Token(Token = "0x601274F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass151_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601274F token=0x601274F RVA=0x6C2000");
        }

        [Token(Token = "0x6012750")]
        [Address(RVA = "0x113B4B0", Offset = "0x1139EB0", VA = "0x18113B4B0")]
        internal void _003CTryRunNetworkTransaction_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012750 token=0x6012750 RVA=0x113B4B0");
        }
    }

    [Token(Token = "0x2003043")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass182_0
    {
        [Token(Token = "0x400FD79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EFT.InventoryLogic.Operations.AbstractOperation operation;

        [Token(Token = "0x400FD7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback callback;

        [Token(Token = "0x6012751")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass182_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012751 token=0x6012751 RVA=0x6C2000");
        }

        [Token(Token = "0x6012752")]
        [Address(RVA = "0x113B520", Offset = "0x1139F20", VA = "0x18113B520")]
        internal void _003CExecute_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012752 token=0x6012752 RVA=0x113B520");
        }
    }

    [Token(Token = "0x2003044")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass184_0
    {
        [Token(Token = "0x400FD7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Magazine parentMagazine;

        [Token(Token = "0x6012753")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass184_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012753 token=0x6012753 RVA=0x6C2000");
        }

        [Token(Token = "0x6012754")]
        [Address(RVA = "0x113B870", Offset = "0x113A270", VA = "0x18113B870")]
        internal void _003CRaiseAddEvent_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012754 token=0x6012754 RVA=0x113B870");
        }
    }

    [Token(Token = "0x2003045")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass190_0
    {
        [Token(Token = "0x400FD7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Magazine magazine;

        [Token(Token = "0x6012755")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass190_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012755 token=0x6012755 RVA=0x6C2000");
        }

        [Token(Token = "0x6012756")]
        [Address(RVA = "0x113B870", Offset = "0x113A270", VA = "0x18113B870")]
        internal void _003CRaiseRemoveEvent_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012756 token=0x6012756 RVA=0x113B870");
        }
    }

    [Token(Token = "0x2003046")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass191_0
    {
        [Token(Token = "0x400FD80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Magazine magazine;

        [Token(Token = "0x6012757")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass191_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012757 token=0x6012757 RVA=0x6C2000");
        }

        [Token(Token = "0x6012758")]
        [Address(RVA = "0x113B870", Offset = "0x113A270", VA = "0x18113B870")]
        internal void _003CRaiseEvent_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012758 token=0x6012758 RVA=0x113B870");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003047")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass209_0
    {
        [Token(Token = "0x400FD82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x400FD83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Item targetItem;

        [Token(Token = "0x400FD84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool simulate;
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003048")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass210_0
    {
        [Token(Token = "0x400FD86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x400FD87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public ItemAddress to;

        [Token(Token = "0x400FD88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool simulate;
    }

    [Token(Token = "0x2003049")]
    [CompilerGenerated]
    private sealed class _003CCacheHandlers_003Ed__204<THandler>
        : IEnumerable<THandler>,
            IEnumerable,
            IEnumerator<THandler>,
            IEnumerator,
            IDisposable
        where THandler : class, IItemRelatedView
    {
        [Token(Token = "0x400FD8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FD8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private THandler _003C_003E2__current;

        [Token(Token = "0x400FD8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FD8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003CviewIndex_003E5__2;

        [Token(Token = "0x400FD8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x17002F6D")]
        private THandler System_002ECollections_002EGeneric_002EIEnumerator_003CTHandler_003E_002ECurrent
        {
            [Token(Token = "0x601275C")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275C token=0x601275C RVA=unavailable"); }
        }

        [Token(Token = "0x17002F6E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601275E")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275E token=0x601275E RVA=unavailable"); }
        }

        [Token(Token = "0x6012759")]
        [DebuggerHidden]
        public _003CCacheHandlers_003Ed__204(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012759 token=0x6012759 RVA=unavailable");
        }

        [Token(Token = "0x601275A")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275A token=0x601275A RVA=unavailable");
        }

        [Token(Token = "0x601275B")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275B token=0x601275B RVA=unavailable");
        }

        [Token(Token = "0x601275D")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275D token=0x601275D RVA=unavailable");
        }

        [Token(Token = "0x601275F")]
        [DebuggerHidden]
        private IEnumerator<THandler> System_002ECollections_002EGeneric_002EIEnumerable_003CTHandler_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601275F token=0x601275F RVA=unavailable");
        }

        [Token(Token = "0x6012760")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012760 token=0x6012760 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200304A")]
    [CompilerGenerated]
    private struct _003CLoadCylinderMagazine_003Ed__139 : IAsyncStateMachine
    {
        [Token(Token = "0x400FD90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FD91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400FD92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool ignoreRestrictions;

        [Token(Token = "0x400FD93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Magazine magazine;

        [Token(Token = "0x400FD94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Ammo ammo;

        [Token(Token = "0x400FD96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public int loadCount;

        [Token(Token = "0x400FD97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012761")]
        [Address(RVA = "0x113B8A0", Offset = "0x113A2A0", VA = "0x18113B8A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012761 token=0x6012761 RVA=0x113B8A0");
        }

        [Token(Token = "0x6012762")]
        [Address(RVA = "0x113BDD0", Offset = "0x113A7D0", VA = "0x18113BDD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012762 token=0x6012762 RVA=0x113BDD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200304B")]
    [CompilerGenerated]
    private struct _003CLoadMultiBarrelWeapon_003Ed__140 : IAsyncStateMachine
    {
        [Token(Token = "0x400FD98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FD99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400FD9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int ammoCount;

        [Token(Token = "0x400FD9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Weapon weapon;

        [Token(Token = "0x400FD9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FD9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Ammo ammo;

        [Token(Token = "0x400FD9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool playSound;

        [Token(Token = "0x400FD9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012763")]
        [Address(RVA = "0x113BE40", Offset = "0x113A840", VA = "0x18113BE40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012763 token=0x6012763 RVA=0x113BE40");
        }

        [Token(Token = "0x6012764")]
        [Address(RVA = "0x113C3E0", Offset = "0x113ADE0", VA = "0x18113C3E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012764 token=0x6012764 RVA=0x113C3E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200304C")]
    [CompilerGenerated]
    private struct _003CLoadWeaponWithAmmo_003Ed__141 : IAsyncStateMachine
    {
        [Token(Token = "0x400FDA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FDA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400FDA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Weapon weapon;

        [Token(Token = "0x400FDA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x400FDA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Ammo ammo;

        [Token(Token = "0x400FDA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int ammoCount;

        [Token(Token = "0x400FDA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IResult _003CchamberLoadResult_003E5__2;

        [Token(Token = "0x400FDA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012765")]
        [Address(RVA = "0x113C450", Offset = "0x113AE50", VA = "0x18113C450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012765 token=0x6012765 RVA=0x113C450");
        }

        [Token(Token = "0x6012766")]
        [Address(RVA = "0x113CB90", Offset = "0x113B590", VA = "0x18113CB90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012766 token=0x6012766 RVA=0x113CB90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200304D")]
    [CompilerGenerated]
    private struct _003CRunOperation_003Ed__202 : IAsyncStateMachine
    {
        [Token(Token = "0x400FDA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400FDA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400FDAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExamineOperation examineOperation;

        [Token(Token = "0x400FDAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback callback;

        [Token(Token = "0x400FDAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012767")]
        [Address(RVA = "0x113CC00", Offset = "0x113B600", VA = "0x18113CC00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012767 token=0x6012767 RVA=0x113CC00");
        }

        [Token(Token = "0x6012768")]
        [Address(RVA = "0x113CF70", Offset = "0x113B970", VA = "0x18113CF70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012768 token=0x6012768 RVA=0x113CF70");
        }
    }

    [Token(Token = "0x200304E")]
    [CompilerGenerated]
    private sealed class _003Cget_Items_003Ed__117 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400FDAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400FDAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x400FDAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400FDB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemController _003C_003E4__this;

        [Token(Token = "0x17002F6F")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x601276C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276C token=0x601276C RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002F70")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601276E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276E token=0x601276E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012769")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_Items_003Ed__117(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012769 token=0x6012769 RVA=0x76B320");
        }

        [Token(Token = "0x601276A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276A token=0x601276A RVA=0x6C2000");
        }

        [Token(Token = "0x601276B")]
        [Address(RVA = "0x113CFD0", Offset = "0x113B9D0", VA = "0x18113CFD0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276B token=0x601276B RVA=0x113CFD0");
        }

        [Token(Token = "0x601276D")]
        [Address(RVA = "0x113D070", Offset = "0x113BA70", VA = "0x18113D070", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276D token=0x601276D RVA=0x113D070");
        }

        [Token(Token = "0x601276F")]
        [Address(RVA = "0x113D0B0", Offset = "0x113BAB0", VA = "0x18113D0B0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601276F token=0x601276F RVA=0x113D0B0");
        }

        [Token(Token = "0x6012770")]
        [Address(RVA = "0x113D0B0", Offset = "0x113BAB0", VA = "0x18113D0B0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012770 token=0x6012770 RVA=0x113D0B0");
        }
    }

    [Token(Token = "0x400FD52")]
    public const int CANT_EXECUTE_ERROR_CODE = 1;

    [Token(Token = "0x400FD53")]
    public const string LOAD_AMMO_IN_ITEM_ERROR = "InventoryError/You can't load ammo into this item";

    [Token(Token = "0x400FD54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly InventoryLogger Logger;

    [Token(Token = "0x400FD55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<AddItemEventArgs> m_AddItemEvent;

    [Token(Token = "0x400FD56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ISearchController SearchController__BackingField;

    [Token(Token = "0x400FD57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<RemoveItemEventArgs> m_RemoveItemEvent;

    [Token(Token = "0x400FD58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<ExamineItemEventArgs> m_ExamineEvent;

    [Token(Token = "0x400FD59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<ExamineItemEventArgs> m_PlayerExamineEvent;

    [Token(Token = "0x400FD5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<Weapon> m_OnChamberCheck;

    [Token(Token = "0x400FD5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<CreateMapMarkerEventArgs> m_CreateMapMarkerEvent;

    [Token(Token = "0x400FD5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<EditMapMarkerEventArgs> m_EditMapMarkerEvent;

    [Token(Token = "0x400FD5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<DeleteMapMarkerEventArgs> m_DeleteMapMarkerEvent;

    [Token(Token = "0x400FD5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<RefreshItemEventArgs> m_RefreshItemEvent;

    [Token(Token = "0x400FD5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<ItemEventArgs> m_ActiveEventAdded;

    [Token(Token = "0x400FD60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<ItemEventArgs> m_ActiveEventsChanged;

    [Token(Token = "0x400FD61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<bool> m_OnLockedStatusChange;

    [Token(Token = "0x400FD62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<ETraderServiceType, string> m_OnTraderServicePurchased;

    [Token(Token = "0x400FD63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    protected readonly HashSet<IItemRelatedView> Views;

    [Token(Token = "0x400FD64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<IItemRelatedView> _cachedViews;

    [Token(Token = "0x400FD65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    protected ushort _nextOperationId;

    [Token(Token = "0x400FD66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    protected MongoID IdSource;

    [Token(Token = "0x400FD67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private bool _locked;

    [Token(Token = "0x400FD68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private readonly string ID__BackingField;

    [Token(Token = "0x400FD69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private readonly ItemFilter[] Filters__BackingField;

    [Token(Token = "0x400FD6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private readonly Item RootItem__BackingField;

    [Token(Token = "0x400FD6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x400FD6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private readonly bool CanBeLocalized__BackingField;

    [Token(Token = "0x400FD6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    [CompilerGenerated]
    private readonly EOwnerType OwnerType__BackingField;

    [Token(Token = "0x400FD6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private readonly List<ItemEventArgs> ActiveEvents__BackingField;

    [Token(Token = "0x400FD6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private readonly List<Item> _allocatedItemsList;

    [Token(Token = "0x17002F57")]
    public virtual bool InboundTransfer
    {
        [Token(Token = "0x601269B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "62")]
        get
        {
            // Reimplemented token=0x0601269B nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002F58")]
    [CanBeNull]
    public Grid[] MainStorage
    {
        [Token(Token = "0x601269C")]
        [Address(RVA = "0x112E3D0", Offset = "0x112CDD0", VA = "0x18112E3D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601269C token=0x601269C RVA=0x112E3D0"); }
    }

    [Token(Token = "0x17002F59")]
    [CanBeNull]
    public virtual CompoundItem Root
    {
        [Token(Token = "0x601269D")]
        [Address(RVA = "0x112E400", Offset = "0x112CE00", VA = "0x18112E400", Slot = "63")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601269D token=0x601269D RVA=0x112E400"); }
    }

    [Token(Token = "0x17002F5A")]
    public virtual ISearchController SearchController
    {
        [Token(Token = "0x601269E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "64")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601269E nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchController__BackingField;
        }
    }

    [Token(Token = "0x17002F5B")]
    public MongoID CurrentId
    {
        [Token(Token = "0x60126C3")]
        [Address(RVA = "0x11301E0", Offset = "0x112EBE0", VA = "0x1811301E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C3 token=0x60126C3 RVA=0x11301E0"); }
    }

    [Token(Token = "0x17002F5C")]
    public ushort NextOperationId
    {
        [Token(Token = "0x60126C4")]
        [Address(RVA = "0x1130200", Offset = "0x112EC00", VA = "0x181130200")]
        get
        {
            // Reimplemented token=0x060126C4 nativeRVA=0x1130200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nextOperationId;
        }
    }

    [Token(Token = "0x17002F5D")]
    private MongoID EFT_002EInventoryLogic_002EIDatabaseIdGenerator_002ENextId
    {
        [Token(Token = "0x60126C5")]
        [Address(RVA = "0x1130210", Offset = "0x112EC10", VA = "0x181130210", Slot = "60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C5 token=0x60126C5 RVA=0x1130210"); }
    }

    [Token(Token = "0x17002F5E")]
    protected virtual MongoID NextId
    {
        [Token(Token = "0x60126C6")]
        [Address(RVA = "0x1130250", Offset = "0x112EC50", VA = "0x181130250", Slot = "65")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C6 token=0x60126C6 RVA=0x1130250"); }
    }

    [Token(Token = "0x17002F5F")]
    public string ID
    {
        [Token(Token = "0x60126CB")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0", Slot = "50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126CB nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ID__BackingField;
        }
    }

    [Token(Token = "0x17002F60")]
    public ItemFilter[] Filters
    {
        [Token(Token = "0x60126CC")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "51")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126CC nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Filters__BackingField;
        }
    }

    [Token(Token = "0x17002F61")]
    public Item ParentItem
    {
        [Token(Token = "0x60126CD")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "52")]
        get
        {
            // Reimplemented token=0x060126CD nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RootItem__BackingField;
        }
    }

    [Token(Token = "0x17002F62")]
    public Item RootItem
    {
        [Token(Token = "0x60126CE")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126CE nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RootItem__BackingField;
        }
    }

    [Token(Token = "0x17002F63")]
    public EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x60126CF")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "53")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126CF token=0x60126CF RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17002F64")]
    public string Name
    {
        [Token(Token = "0x60126D0")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126D0 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
    }

    [Token(Token = "0x17002F65")]
    public string ContainerName
    {
        [Token(Token = "0x60126D1")]
        [Address(RVA = "0x1130500", Offset = "0x112EF00", VA = "0x181130500", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126D1 token=0x60126D1 RVA=0x1130500"); }
    }

    [Token(Token = "0x17002F66")]
    private bool CanBeLocalized
    {
        [Token(Token = "0x60126D2")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126D2 nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanBeLocalized__BackingField;
        }
    }

    [Token(Token = "0x17002F67")]
    public EOwnerType OwnerType
    {
        [Token(Token = "0x60126D3")]
        [Address(RVA = "0x729AD0", Offset = "0x7284D0", VA = "0x180729AD0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126D3 nativeRVA=0x729AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OwnerType__BackingField;
        }
    }

    [Token(Token = "0x17002F68")]
    public virtual bool Locked
    {
        [Token(Token = "0x60126D4")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300", Slot = "67")]
        get
        {
            // Reimplemented token=0x060126D4 nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._locked;
        }
        [Token(Token = "0x60126D5")]
        [Address(RVA = "0x11305A0", Offset = "0x112EFA0", VA = "0x1811305A0", Slot = "68")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126D5 token=0x60126D5 RVA=0x11305A0"); }
    }

    [Token(Token = "0x17002F69")]
    private List<ItemEventArgs> ActiveEvents
    {
        [Token(Token = "0x60126D6")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060126D6 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActiveEvents__BackingField;
        }
    }

    [Token(Token = "0x17002F6A")]
    public bool HasActiveEvents
    {
        [Token(Token = "0x60126D7")]
        [Address(RVA = "0x11305B0", Offset = "0x112EFB0", VA = "0x1811305B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126D7 token=0x60126D7 RVA=0x11305B0"); }
    }

    [Token(Token = "0x17002F6B")]
    public bool IsChangingWeapon
    {
        [Token(Token = "0x60126D8")]
        [Address(RVA = "0x1130740", Offset = "0x112F140", VA = "0x181130740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126D8 token=0x60126D8 RVA=0x1130740"); }
    }

    [Token(Token = "0x17002F6C")]
    public IEnumerable<Item> Items
    {
        [Token(Token = "0x60126D9")]
        [Address(RVA = "0x11308B0", Offset = "0x112F2B0", VA = "0x1811308B0", Slot = "54")]
        [IteratorStateMachine(typeof(_003Cget_Items_003Ed__117))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126D9 token=0x60126D9 RVA=0x11308B0"); }
    }

    [Token(Token = "0x140003B5")]
    public event Action<AddItemEventArgs> AddItemEvent
    {
        [Token(Token = "0x6012699")]
        [Address(RVA = "0x112E1B0", Offset = "0x112CBB0", VA = "0x18112E1B0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012699 token=0x6012699 RVA=0x112E1B0"); }
        [Token(Token = "0x601269A")]
        [Address(RVA = "0x112E2C0", Offset = "0x112CCC0", VA = "0x18112E2C0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601269A token=0x601269A RVA=0x112E2C0"); }
    }

    [Token(Token = "0x140003B6")]
    public event Action<RemoveItemEventArgs> RemoveItemEvent
    {
        [Token(Token = "0x60126A0")]
        [Address(RVA = "0x112E4D0", Offset = "0x112CED0", VA = "0x18112E4D0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A0 token=0x60126A0 RVA=0x112E4D0"); }
        [Token(Token = "0x60126A1")]
        [Address(RVA = "0x112E5E0", Offset = "0x112CFE0", VA = "0x18112E5E0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A1 token=0x60126A1 RVA=0x112E5E0"); }
    }

    [Token(Token = "0x140003B7")]
    public event Action<ExamineItemEventArgs> ExamineEvent
    {
        [Token(Token = "0x60126A3")]
        [Address(RVA = "0x112E740", Offset = "0x112D140", VA = "0x18112E740")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A3 token=0x60126A3 RVA=0x112E740"); }
        [Token(Token = "0x60126A4")]
        [Address(RVA = "0x112E850", Offset = "0x112D250", VA = "0x18112E850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A4 token=0x60126A4 RVA=0x112E850"); }
    }

    [Token(Token = "0x140003B8")]
    public event Action<ExamineItemEventArgs> PlayerExamineEvent
    {
        [Token(Token = "0x60126A6")]
        [Address(RVA = "0x112E9B0", Offset = "0x112D3B0", VA = "0x18112E9B0", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A6 token=0x60126A6 RVA=0x112E9B0"); }
        [Token(Token = "0x60126A7")]
        [Address(RVA = "0x112EAC0", Offset = "0x112D4C0", VA = "0x18112EAC0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A7 token=0x60126A7 RVA=0x112EAC0"); }
    }

    [Token(Token = "0x140003B9")]
    public event Action<Weapon> OnChamberCheck
    {
        [Token(Token = "0x60126A9")]
        [Address(RVA = "0x112EC20", Offset = "0x112D620", VA = "0x18112EC20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A9 token=0x60126A9 RVA=0x112EC20"); }
        [Token(Token = "0x60126AA")]
        [Address(RVA = "0x112ED30", Offset = "0x112D730", VA = "0x18112ED30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AA token=0x60126AA RVA=0x112ED30"); }
    }

    [Token(Token = "0x140003BA")]
    public event Action<CreateMapMarkerEventArgs> CreateMapMarkerEvent
    {
        [Token(Token = "0x60126AC")]
        [Address(RVA = "0x112EE90", Offset = "0x112D890", VA = "0x18112EE90", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AC token=0x60126AC RVA=0x112EE90"); }
        [Token(Token = "0x60126AD")]
        [Address(RVA = "0x112EFA0", Offset = "0x112D9A0", VA = "0x18112EFA0", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AD token=0x60126AD RVA=0x112EFA0"); }
    }

    [Token(Token = "0x140003BB")]
    public event Action<EditMapMarkerEventArgs> EditMapMarkerEvent
    {
        [Token(Token = "0x60126AF")]
        [Address(RVA = "0x112F100", Offset = "0x112DB00", VA = "0x18112F100", Slot = "12")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AF token=0x60126AF RVA=0x112F100"); }
        [Token(Token = "0x60126B0")]
        [Address(RVA = "0x112F210", Offset = "0x112DC10", VA = "0x18112F210", Slot = "13")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B0 token=0x60126B0 RVA=0x112F210"); }
    }

    [Token(Token = "0x140003BC")]
    public event Action<DeleteMapMarkerEventArgs> DeleteMapMarkerEvent
    {
        [Token(Token = "0x60126B2")]
        [Address(RVA = "0x112F370", Offset = "0x112DD70", VA = "0x18112F370", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B2 token=0x60126B2 RVA=0x112F370"); }
        [Token(Token = "0x60126B3")]
        [Address(RVA = "0x112F480", Offset = "0x112DE80", VA = "0x18112F480", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B3 token=0x60126B3 RVA=0x112F480"); }
    }

    [Token(Token = "0x140003BD")]
    public event Action<RefreshItemEventArgs> RefreshItemEvent
    {
        [Token(Token = "0x60126B5")]
        [Address(RVA = "0x112F5E0", Offset = "0x112DFE0", VA = "0x18112F5E0", Slot = "16")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B5 token=0x60126B5 RVA=0x112F5E0"); }
        [Token(Token = "0x60126B6")]
        [Address(RVA = "0x112F6F0", Offset = "0x112E0F0", VA = "0x18112F6F0", Slot = "17")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B6 token=0x60126B6 RVA=0x112F6F0"); }
    }

    [Token(Token = "0x140003BE")]
    public event Action<ItemEventArgs> ActiveEventAdded
    {
        [Token(Token = "0x60126B8")]
        [Address(RVA = "0x112F850", Offset = "0x112E250", VA = "0x18112F850")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B8 token=0x60126B8 RVA=0x112F850"); }
        [Token(Token = "0x60126B9")]
        [Address(RVA = "0x112F960", Offset = "0x112E360", VA = "0x18112F960")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B9 token=0x60126B9 RVA=0x112F960"); }
    }

    [Token(Token = "0x140003BF")]
    public event Action<ItemEventArgs> ActiveEventsChanged
    {
        [Token(Token = "0x60126BB")]
        [Address(RVA = "0x112FAC0", Offset = "0x112E4C0", VA = "0x18112FAC0", Slot = "18")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BB token=0x60126BB RVA=0x112FAC0"); }
        [Token(Token = "0x60126BC")]
        [Address(RVA = "0x112FBD0", Offset = "0x112E5D0", VA = "0x18112FBD0", Slot = "19")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BC token=0x60126BC RVA=0x112FBD0"); }
    }

    [Token(Token = "0x140003C0")]
    public event Action<bool> OnLockedStatusChange
    {
        [Token(Token = "0x60126BE")]
        [Address(RVA = "0x112FD30", Offset = "0x112E730", VA = "0x18112FD30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BE token=0x60126BE RVA=0x112FD30"); }
        [Token(Token = "0x60126BF")]
        [Address(RVA = "0x112FE40", Offset = "0x112E840", VA = "0x18112FE40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BF token=0x60126BF RVA=0x112FE40"); }
    }

    [Token(Token = "0x140003C1")]
    public event Action<ETraderServiceType, string> OnTraderServicePurchased
    {
        [Token(Token = "0x60126C1")]
        [Address(RVA = "0x112FFA0", Offset = "0x112E9A0", VA = "0x18112FFA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C1 token=0x60126C1 RVA=0x112FFA0"); }
        [Token(Token = "0x60126C2")]
        [Address(RVA = "0x11300C0", Offset = "0x112EAC0", VA = "0x1811300C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C2 token=0x60126C2 RVA=0x11300C0"); }
    }

    [Token(Token = "0x601269F")]
    [Address(RVA = "0x112E480", Offset = "0x112CE80", VA = "0x18112E480")]
    private void SafeAddItemEventInvoke(AddItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601269F token=0x601269F RVA=0x112E480");
    }

    [Token(Token = "0x60126A2")]
    [Address(RVA = "0x112E6F0", Offset = "0x112D0F0", VA = "0x18112E6F0")]
    private void SafeRemoveItemEvent(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A2 token=0x60126A2 RVA=0x112E6F0");
    }

    [Token(Token = "0x60126A5")]
    [Address(RVA = "0x112E960", Offset = "0x112D360", VA = "0x18112E960")]
    private void SafeExamineEvent(ExamineItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A5 token=0x60126A5 RVA=0x112E960");
    }

    [Token(Token = "0x60126A8")]
    [Address(RVA = "0x112EBD0", Offset = "0x112D5D0", VA = "0x18112EBD0")]
    private void SafePlayerExamineEvent(ExamineItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126A8 token=0x60126A8 RVA=0x112EBD0");
    }

    [Token(Token = "0x60126AB")]
    [Address(RVA = "0x112EE40", Offset = "0x112D840", VA = "0x18112EE40")]
    private void SafeOnChamberCheck(Weapon obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AB token=0x60126AB RVA=0x112EE40");
    }

    [Token(Token = "0x60126AE")]
    [Address(RVA = "0x112F0B0", Offset = "0x112DAB0", VA = "0x18112F0B0")]
    private void SafeCreateMapMarkerEvent(CreateMapMarkerEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126AE token=0x60126AE RVA=0x112F0B0");
    }

    [Token(Token = "0x60126B1")]
    [Address(RVA = "0x112F320", Offset = "0x112DD20", VA = "0x18112F320")]
    private void SafeEditMapMarkerEvent(EditMapMarkerEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B1 token=0x60126B1 RVA=0x112F320");
    }

    [Token(Token = "0x60126B4")]
    [Address(RVA = "0x112F590", Offset = "0x112DF90", VA = "0x18112F590")]
    private void SafeDeleteMapMarkerEvent(DeleteMapMarkerEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B4 token=0x60126B4 RVA=0x112F590");
    }

    [Token(Token = "0x60126B7")]
    [Address(RVA = "0x112F800", Offset = "0x112E200", VA = "0x18112F800")]
    private void SafeRefreshItemEvent(RefreshItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126B7 token=0x60126B7 RVA=0x112F800");
    }

    [Token(Token = "0x60126BA")]
    [Address(RVA = "0x112FA70", Offset = "0x112E470", VA = "0x18112FA70")]
    private void SafeActiveEventAdded(ItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BA token=0x60126BA RVA=0x112FA70");
    }

    [Token(Token = "0x60126BD")]
    [Address(RVA = "0x112FCE0", Offset = "0x112E6E0", VA = "0x18112FCE0")]
    private void SafeActiveEventsChanged(ItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126BD token=0x60126BD RVA=0x112FCE0");
    }

    [Token(Token = "0x60126C0")]
    [Address(RVA = "0x112FF50", Offset = "0x112E950", VA = "0x18112FF50")]
    private void SafeOnLockedStatusChange(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C0 token=0x60126C0 RVA=0x112FF50");
    }

    [Token(Token = "0x60126C7")]
    [Address(RVA = "0x1130380", Offset = "0x112ED80", VA = "0x181130380")]
    protected ushort GetAndIncrementNextOperationId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C7 token=0x60126C7 RVA=0x1130380");
    }

    [Token(Token = "0x60126C8")]
    [Address(RVA = "0x1130390", Offset = "0x112ED90", VA = "0x181130390")]
    protected void UpdateOperationId(InventoryOperationDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C8 token=0x60126C8 RVA=0x1130390");
    }

    [Token(Token = "0x60126C9")]
    [Address(RVA = "0x11303D0", Offset = "0x112EDD0", VA = "0x1811303D0", Slot = "61")]
    private void EFT_002EInventoryLogic_002EIDatabaseIdGenerator_002ERollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126C9 token=0x60126C9 RVA=0x11303D0");
    }

    [Token(Token = "0x60126CA")]
    [Address(RVA = "0x11303F0", Offset = "0x112EDF0", VA = "0x1811303F0", Slot = "66")]
    protected virtual void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126CA token=0x60126CA RVA=0x11303F0");
    }

    [Token(Token = "0x60126DA")]
    [Address(RVA = "0x1130960", Offset = "0x112F360", VA = "0x181130960")]
    public ItemController(
        Item rootItem,
        string profileId,
        string name,
        [Optional] [DefaultParameterValue(true)] bool canBeLocalized,
        [Optional] [MetadataOffset(Offset = "0x10FBA8")] EOwnerType type
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DA token=0x60126DA RVA=0x1130960");
    }

    [Token(Token = "0x60126DB")]
    [Address(RVA = "0x1130FC0", Offset = "0x112F9C0", VA = "0x181130FC0")]
    private string GetDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DB token=0x60126DB RVA=0x1130FC0");
    }

    [Token(Token = "0x60126DC")]
    [Address(RVA = "0x11310A0", Offset = "0x112FAA0", VA = "0x1811310A0", Slot = "57")]
    private int EFT_002EInventoryLogic_002EIContainer_002EGetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DC token=0x60126DC RVA=0x11310A0");
    }

    [Token(Token = "0x60126DD")]
    [Address(RVA = "0x1131110", Offset = "0x112FB10", VA = "0x181131110")]
    public void UpdateLockedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DD token=0x60126DD RVA=0x1131110");
    }

    [Token(Token = "0x60126DE")]
    [Address(RVA = "0x1131140", Offset = "0x112FB40", VA = "0x181131140", Slot = "42")]
    public void RaiseTraderServicePurchaseEvent(ETraderServiceType serviceType, string subServiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DE token=0x60126DE RVA=0x1131140");
    }

    [Token(Token = "0x60126DF")]
    [Address(RVA = "0x1131160", Offset = "0x112FB60", VA = "0x181131160", Slot = "43")]
    public void RegisterView(IItemRelatedView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126DF token=0x60126DF RVA=0x1131160");
    }

    [Token(Token = "0x60126E0")]
    [Address(RVA = "0x11311D0", Offset = "0x112FBD0", VA = "0x1811311D0", Slot = "44")]
    public void UnregisterView(IItemRelatedView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E0 token=0x60126E0 RVA=0x11311D0");
    }

    [Token(Token = "0x60126E1")]
    public IEnumerable<T> SelectEvents<T>([Optional] Item item)
        where T : ItemEventArgs
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E1 token=0x60126E1 RVA=unavailable");
    }

    [Token(Token = "0x60126E2")]
    [Address(RVA = "0x1131230", Offset = "0x112FC30", VA = "0x181131230", Slot = "46")]
    public IEnumerable<ItemEventArgs> SelectEvents(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E2 token=0x60126E2 RVA=0x1131230");
    }

    [Token(Token = "0x60126E3")]
    [Address(RVA = "0x11313F0", Offset = "0x112FDF0", VA = "0x1811313F0")]
    public void RemoveActiveEvent(ItemEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E3 token=0x60126E3 RVA=0x11313F0");
    }

    [Token(Token = "0x60126E4")]
    [Address(RVA = "0x11314D0", Offset = "0x112FED0", VA = "0x1811314D0")]
    private void AddActiveEvent(ItemEventArgs activeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E4 token=0x60126E4 RVA=0x11314D0");
    }

    [Token(Token = "0x60126E5")]
    [Address(RVA = "0x1131630", Offset = "0x1130030", VA = "0x181131630", Slot = "69")]
    public virtual Option CheckItemAction(Item item, ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E5 token=0x60126E5 RVA=0x1131630");
    }

    [Token(Token = "0x60126E6")]
    [Address(RVA = "0x11324B0", Offset = "0x1130EB0", VA = "0x1811324B0", Slot = "48")]
    public bool HasForeignEvents(Item item, ItemController anotherOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E6 token=0x60126E6 RVA=0x11324B0");
    }

    [Token(Token = "0x60126E7")]
    [Address(RVA = "0x1132920", Offset = "0x1131320", VA = "0x181132920")]
    private bool CheckRestrictions(Item item, ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E7 token=0x60126E7 RVA=0x1132920");
    }

    [Token(Token = "0x60126E8")]
    [Address(RVA = "0x1132A70", Offset = "0x1131470", VA = "0x181132A70")]
    private bool CheckForOnlySpecialSlotsItem(CompoundItem compoundItem, ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E8 token=0x60126E8 RVA=0x1132A70");
    }

    [Token(Token = "0x60126E9")]
    [Address(RVA = "0x1132E90", Offset = "0x1131890", VA = "0x181132E90")]
    private bool CheckSlotRestrictions(Item item, ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126E9 token=0x60126E9 RVA=0x1132E90");
    }

    [Token(Token = "0x60126EA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "70")]
    protected virtual bool IsRootAddressIsStash(ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126EA token=0x60126EA RVA=0x6C3680");
    }

    [Token(Token = "0x60126EB")]
    [Address(RVA = "0x1132F40", Offset = "0x1131940", VA = "0x181132F40")]
    public int GetStackMaxSizeFor(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126EB token=0x60126EB RVA=0x1132F40");
    }

    [Token(Token = "0x60126EC")]
    [Address(RVA = "0x1133080", Offset = "0x1131A80", VA = "0x181133080")]
    public Task<IResult> LoadMagazine(Ammo ammo, Magazine magazine, int loadCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126EC token=0x60126EC RVA=0x1133080");
    }

    [Token(Token = "0x60126ED")]
    [Address(RVA = "0x11330B0", Offset = "0x1131AB0", VA = "0x1811330B0", Slot = "71")]
    protected virtual Task<IResult> LoadMagazine(Ammo ammo, Magazine magazine, int loadCount, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126ED token=0x60126ED RVA=0x11330B0");
    }

    [Token(Token = "0x60126EE")]
    [Address(RVA = "0x1133280", Offset = "0x1131C80", VA = "0x181133280")]
    [AsyncStateMachine(typeof(_003CLoadCylinderMagazine_003Ed__139))]
    private Task<IResult> LoadCylinderMagazine(Ammo ammo, Magazine magazine, int loadCount, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126EE token=0x60126EE RVA=0x1133280");
    }

    [Token(Token = "0x60126EF")]
    [Address(RVA = "0x11334F0", Offset = "0x1131EF0", VA = "0x1811334F0", Slot = "72")]
    [AsyncStateMachine(typeof(_003CLoadMultiBarrelWeapon_003Ed__140))]
    public virtual Task<IResult> LoadMultiBarrelWeapon(Weapon weapon, Ammo ammo, int ammoCount, bool playSound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126EF token=0x60126EF RVA=0x11334F0");
    }

    [Token(Token = "0x60126F0")]
    [Address(RVA = "0x1133760", Offset = "0x1132160", VA = "0x181133760", Slot = "73")]
    [AsyncStateMachine(typeof(_003CLoadWeaponWithAmmo_003Ed__141))]
    public virtual Task<IResult> LoadWeaponWithAmmo(Weapon weapon, Ammo ammo, int ammoCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F0 token=0x60126F0 RVA=0x1133760");
    }

    [Token(Token = "0x60126F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "74")]
    public virtual void StopProcesses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F1 token=0x60126F1 RVA=0x6C2000");
    }

    [Token(Token = "0x60126F2")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "75")]
    public virtual bool CheckedChamber(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F2 token=0x60126F2 RVA=0x746A10");
    }

    [Token(Token = "0x60126F3")]
    [Address(RVA = "0x11339C0", Offset = "0x11323C0", VA = "0x1811339C0", Slot = "76")]
    public virtual void CheckChamber(Weapon weapon, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F3 token=0x60126F3 RVA=0x11339C0");
    }

    [Token(Token = "0x60126F4")]
    [Address(RVA = "0x11339D0", Offset = "0x11323D0", VA = "0x1811339D0")]
    public bool HasAnyHandsAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F4 token=0x60126F4 RVA=0x11339D0");
    }

    [Token(Token = "0x60126F5")]
    [Address(RVA = "0x1133B60", Offset = "0x1132560", VA = "0x181133B60")]
    public bool HasUninterruptibleAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F5 token=0x60126F5 RVA=0x1133B60");
    }

    [Token(Token = "0x60126F6")]
    [Address(RVA = "0x1133CF0", Offset = "0x11326F0", VA = "0x181133CF0")]
    public bool HasItemBlockInteractionsAction(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F6 token=0x60126F6 RVA=0x1133CF0");
    }

    [Token(Token = "0x60126F7")]
    [Address(RVA = "0x1133EA0", Offset = "0x11328A0", VA = "0x181133EA0")]
    private static bool CheckLocation(Item item, ItemAddress location, Item eventItem, ItemAddress eventLocation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F7 token=0x60126F7 RVA=0x1133EA0");
    }

    [Token(Token = "0x60126F8")]
    [Address(RVA = "0x1134090", Offset = "0x1132A90", VA = "0x181134090", Slot = "77")]
    public virtual EFT.InventoryLogic.Operations.AbstractOperation ConvertOperationResultToOperation(IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F8 token=0x60126F8 RVA=0x1134090");
    }

    [Token(Token = "0x60126F9")]
    [Address(RVA = "0x1134FC0", Offset = "0x11339C0", VA = "0x181134FC0")]
    public void RunNetworkTransaction(IOperationResult operationResult, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126F9 token=0x60126F9 RVA=0x1134FC0");
    }

    [Token(Token = "0x60126FA")]
    [Address(RVA = "0x1135090", Offset = "0x1133A90", VA = "0x181135090", Slot = "78")]
    public virtual Task<IResult> TryRunNetworkTransaction(OperationResult operationResult, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FA token=0x60126FA RVA=0x1135090");
    }

    [Token(Token = "0x60126FB")]
    [Address(RVA = "0x1135360", Offset = "0x1133D60", VA = "0x181135360")]
    public bool CanExecute(IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FB token=0x60126FB RVA=0x1135360");
    }

    [Token(Token = "0x60126FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "79")]
    public virtual void Examine(Item item, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FC token=0x60126FC RVA=0x6C2000");
    }

    [Token(Token = "0x60126FD")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "80")]
    public virtual bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FD token=0x60126FD RVA=0x746A10");
    }

    [Token(Token = "0x60126FE")]
    [Address(RVA = "0x11353C0", Offset = "0x1133DC0", VA = "0x1811353C0")]
    public bool CanThrow(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FE token=0x60126FE RVA=0x11353C0");
    }

    [Token(Token = "0x60126FF")]
    [Address(RVA = "0x11354B0", Offset = "0x1133EB0", VA = "0x1811354B0", Slot = "81")]
    protected virtual bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060126FF token=0x60126FF RVA=0x11354B0");
    }

    [Token(Token = "0x6012700")]
    [Address(RVA = "0x11354C0", Offset = "0x1133EC0", VA = "0x1811354C0", Slot = "82")]
    public virtual bool IsLimitedAtAddress(Item item, ItemAddress address, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012700 token=0x6012700 RVA=0x11354C0");
    }

    [Token(Token = "0x6012701")]
    [Address(RVA = "0x11355E0", Offset = "0x1133FE0", VA = "0x1811355E0", Slot = "83")]
    public virtual bool CheckOverLimit(
        IEnumerable<Item> items,
        ItemAddress to,
        bool useItemCountInEquipment,
        out ItemManipulator.CountLimitError error
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012701 token=0x6012701 RVA=0x11355E0");
    }

    [Token(Token = "0x6012702")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool CanMoveDogtag(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012702 token=0x6012702 RVA=0x746A10");
    }

    [Token(Token = "0x6012703")]
    [Address(RVA = "0x1135640", Offset = "0x1134040", VA = "0x181135640")]
    public bool CanMoveCompoundItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012703 token=0x6012703 RVA=0x1135640");
    }

    [Token(Token = "0x6012704")]
    public TItem FindItem<TItem>(string itemId)
        where TItem : Item
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012704 token=0x6012704 RVA=unavailable");
    }

    [Token(Token = "0x6012705")]
    [Address(RVA = "0x1135740", Offset = "0x1134140", VA = "0x181135740", Slot = "84")]
    public virtual bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012705 token=0x6012705 RVA=0x1135740");
    }

    [Token(Token = "0x6012706")]
    [Address(RVA = "0x90B010", Offset = "0x909A10", VA = "0x18090B010", Slot = "58")]
    public bool TryFindLocationForItem(Item item, out ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012706 token=0x6012706 RVA=0x90B010");
    }

    [Token(Token = "0x6012707")]
    [Address(RVA = "0x1135900", Offset = "0x1134300", VA = "0x181135900", Slot = "85")]
    public virtual bool TryFindItem(Func<Item, bool> predicate, out Item result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012707 token=0x6012707 RVA=0x1135900");
    }

    [Token(Token = "0x6012708")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "56")]
    public bool CheckCompatibility(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012708 token=0x6012708 RVA=0x746A10");
    }

    [Token(Token = "0x6012709")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "86")]
    public virtual void OnAmmoLoadedCall(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012709 token=0x6012709 RVA=0x6C2000");
    }

    [Token(Token = "0x601270A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "87")]
    public virtual void OnAmmoUnloadedCall(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270A token=0x601270A RVA=0x6C2000");
    }

    [Token(Token = "0x601270B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "88")]
    public virtual void OnMagazineCheckCall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270B token=0x601270B RVA=0x6C2000");
    }

    [Token(Token = "0x601270C")]
    [Address(RVA = "0x1135A90", Offset = "0x1134490", VA = "0x181135A90", Slot = "89")]
    protected virtual void OutProcess(
        ItemController executor,
        Item item,
        ItemAddress from,
        ItemAddress to,
        IInventoryOperation operation,
        Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270C token=0x601270C RVA=0x1135A90");
    }

    [Token(Token = "0x601270D")]
    [Address(RVA = "0x1135A90", Offset = "0x1134490", VA = "0x181135A90", Slot = "90")]
    protected virtual void InProcess(
        ItemController executor,
        Item item,
        ItemAddress to,
        bool succeed,
        IInventoryOperation operation,
        Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270D token=0x601270D RVA=0x1135A90");
    }

    [Token(Token = "0x601270E")]
    [Address(RVA = "0x1135B10", Offset = "0x1134510", VA = "0x181135B10", Slot = "91")]
    public virtual void OutProcess(Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270E token=0x601270E RVA=0x1135B10");
    }

    [Token(Token = "0x601270F")]
    [Address(RVA = "0x1135CB0", Offset = "0x11346B0", VA = "0x181135CB0", Slot = "92")]
    public virtual void InProcess(Item item, ItemAddress to, bool succeed, IInventoryOperation operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601270F token=0x601270F RVA=0x1135CB0");
    }

    [Token(Token = "0x6012710")]
    [Address(RVA = "0x1135E50", Offset = "0x1134850", VA = "0x181135E50", Slot = "93")]
    public virtual bool CheckTransferOwners(Item item, ItemAddress targetAddress, out Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012710 token=0x6012710 RVA=0x1135E50");
    }

    [Token(Token = "0x6012711")]
    [Address(RVA = "0x1135EB0", Offset = "0x11348B0", VA = "0x181135EB0")]
    public void AddAndRaiseEvents(Item item, ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012711 token=0x6012711 RVA=0x1135EB0");
    }

    [Token(Token = "0x6012712")]
    [Address(RVA = "0x1136190", Offset = "0x1134B90", VA = "0x181136190", Slot = "94")]
    public virtual Option<bool> TryThrowItem(Item item, [Optional] Callback callback, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012712 token=0x6012712 RVA=0x1136190");
    }

    [Token(Token = "0x6012713")]
    [Address(RVA = "0x1136290", Offset = "0x1134C90", VA = "0x181136290", Slot = "95")]
    public virtual void ThrowItem(Item item, [Optional] [DefaultParameterValue(false)] bool downDirection, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012713 token=0x6012713 RVA=0x1136290");
    }

    [Token(Token = "0x6012714")]
    [Address(RVA = "0x1136450", Offset = "0x1134E50", VA = "0x181136450", Slot = "96")]
    protected virtual ToggleOperation ToggleItem(ToggleResult toggleResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012714 token=0x6012714 RVA=0x1136450");
    }

    [Token(Token = "0x6012715")]
    [Address(RVA = "0x11364E0", Offset = "0x1134EE0", VA = "0x1811364E0", Slot = "97")]
    public virtual void ExecuteFaceshieldMarkOperation(FaceShieldComponent armor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012715 token=0x6012715 RVA=0x11364E0");
    }

    [Token(Token = "0x6012716")]
    [Address(RVA = "0x1136590", Offset = "0x1134F90", VA = "0x181136590", Slot = "98")]
    public virtual void ExecuteStationaryOperation(StationaryWeapon stationaryWeapon, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012716 token=0x6012716 RVA=0x1136590");
    }

    [Token(Token = "0x6012717")]
    [Address(RVA = "0x1136650", Offset = "0x1135050", VA = "0x181136650")]
    public static void RaiseCallback(IResult result, [CanBeNull] Callback callback, [Optional] string operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012717 token=0x6012717 RVA=0x1136650");
    }

    [Token(Token = "0x6012718")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "99")]
    internal virtual bool CanExecute(EFT.InventoryLogic.Operations.AbstractOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012718 token=0x6012718 RVA=0x746A10");
    }

    [Token(Token = "0x6012719")]
    [Address(RVA = "0x1136810", Offset = "0x1135210", VA = "0x181136810", Slot = "100")]
    internal virtual void Execute(EFT.InventoryLogic.Operations.AbstractOperation operation, [CanBeNull] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012719 token=0x6012719 RVA=0x1136810");
    }

    [Token(Token = "0x601271A")]
    [Address(RVA = "0x1136AA0", Offset = "0x11354A0", VA = "0x181136AA0")]
    protected void ProcessActivity(ItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271A token=0x601271A RVA=0x1136AA0");
    }

    [Token(Token = "0x601271B")]
    [Address(RVA = "0x1137060", Offset = "0x1135A60", VA = "0x181137060", Slot = "29")]
    public void RaiseAddEvent(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271B token=0x601271B RVA=0x1137060");
    }

    [Token(Token = "0x601271C")]
    [Address(RVA = "0x1137820", Offset = "0x1136220", VA = "0x181137820", Slot = "31")]
    public void RaiseExamineEvent(ExamineItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271C token=0x601271C RVA=0x1137820");
    }

    [Token(Token = "0x601271D")]
    [Address(RVA = "0x1112D40", Offset = "0x1111740", VA = "0x181112D40")]
    public void RaiseInOutProcessEvents(InOutHandsProcessEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271D token=0x601271D RVA=0x1112D40");
    }

    [Token(Token = "0x601271E")]
    [Address(RVA = "0x1137960", Offset = "0x1136360", VA = "0x181137960", Slot = "32")]
    public void RaiseLoadMagazineEvent(LoadMagazineEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271E token=0x601271E RVA=0x1137960");
    }

    [Token(Token = "0x601271F")]
    [Address(RVA = "0x1137B80", Offset = "0x1136580", VA = "0x181137B80", Slot = "33")]
    public void RaiseUnloadMagazineEvent(UnloadMagazineEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601271F token=0x601271F RVA=0x1137B80");
    }

    [Token(Token = "0x6012720")]
    [Address(RVA = "0x1137DA0", Offset = "0x11367A0", VA = "0x181137DA0", Slot = "34")]
    public void RaiseInventoryCheckMagazine(Magazine item, float time, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012720 token=0x6012720 RVA=0x1137DA0");
    }

    [Token(Token = "0x6012721")]
    [Address(RVA = "0x1137FD0", Offset = "0x11369D0", VA = "0x181137FD0", Slot = "30")]
    public void RaiseRemoveEvent(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012721 token=0x6012721 RVA=0x1137FD0");
    }

    [Token(Token = "0x6012722")]
    [Address(RVA = "0x11384A0", Offset = "0x1136EA0", VA = "0x1811384A0", Slot = "35")]
    public void RaiseEvent(RefreshItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012722 token=0x6012722 RVA=0x11384A0");
    }

    [Token(Token = "0x6012723")]
    [Address(RVA = "0x1112D40", Offset = "0x1111740", VA = "0x181112D40")]
    public void RaiseUnpackAmmoBoxEvent(UnpackAmmoBoxEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012723 token=0x6012723 RVA=0x1112D40");
    }

    [Token(Token = "0x6012724")]
    [Address(RVA = "0x11388B0", Offset = "0x11372B0", VA = "0x1811388B0")]
    private void CallMagazineChanged(Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012724 token=0x6012724 RVA=0x11388B0");
    }

    [Token(Token = "0x6012725")]
    [Address(RVA = "0x1138AC0", Offset = "0x11374C0", VA = "0x181138AC0", Slot = "36")]
    public void RaiseEvent(DrainItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012725 token=0x6012725 RVA=0x1138AC0");
    }

    [Token(Token = "0x6012726")]
    [Address(RVA = "0x1138CE0", Offset = "0x11376E0", VA = "0x181138CE0", Slot = "101")]
    public virtual void RaiseBindItemEvent(BindItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012726 token=0x6012726 RVA=0x1138CE0");
    }

    [Token(Token = "0x6012727")]
    [Address(RVA = "0x1138EE0", Offset = "0x11378E0", VA = "0x181138EE0", Slot = "102")]
    public virtual void RaiseUnbindItemEvent(UnbindItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012727 token=0x6012727 RVA=0x1138EE0");
    }

    [Token(Token = "0x6012728")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "103")]
    public virtual void CheckMagazineAmmoDepend(Magazine magazine, Action callback, bool useOperation, bool allowUncheck = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012728 token=0x6012728 RVA=0x6C2000");
    }

    [Token(Token = "0x6012729")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "104")]
    public virtual void StrictCheckMagazine(Magazine magazine, bool status, int skill = 0, bool notify = false, bool useOperation = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012729 token=0x6012729 RVA=0x6C2000");
    }

    [Token(Token = "0x601272A")]
    [Address(RVA = "0x11390E0", Offset = "0x1137AE0", VA = "0x1811390E0", Slot = "39")]
    public void RaiseCreateMapMarkerEvent(CreateMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272A token=0x601272A RVA=0x11390E0");
    }

    [Token(Token = "0x601272B")]
    [Address(RVA = "0x1139110", Offset = "0x1137B10", VA = "0x181139110", Slot = "40")]
    public void RaiseEditMapMarkerEvent(EditMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272B token=0x601272B RVA=0x1139110");
    }

    [Token(Token = "0x601272C")]
    [Address(RVA = "0x1139140", Offset = "0x1137B40", VA = "0x181139140", Slot = "41")]
    public void RaiseDeleteMapMarkerEvent(DeleteMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272C token=0x601272C RVA=0x1139140");
    }

    [Token(Token = "0x601272D")]
    [Address(RVA = "0x1139170", Offset = "0x1137B70", VA = "0x181139170")]
    [AsyncStateMachine(typeof(_003CRunOperation_003Ed__202))]
    public Task RunOperation(ExamineOperation examineOperation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272D token=0x601272D RVA=0x1139170");
    }

    [Token(Token = "0x601272E")]
    [Address(RVA = "0x1139370", Offset = "0x1137D70", VA = "0x181139370")]
    public void CallPlayerExamineEvent(ExamineItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272E token=0x601272E RVA=0x1139370");
    }

    [Token(Token = "0x601272F")]
    [IteratorStateMachine(typeof(_003CCacheHandlers_003Ed__204<>))]
    private IEnumerable<THandler> CacheHandlers<THandler>()
        where THandler : class, IItemRelatedView
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601272F token=0x601272F RVA=unavailable");
    }

    [Token(Token = "0x6012730")]
    [Address(RVA = "0x1139380", Offset = "0x1137D80", VA = "0x181139380")]
    public ItemAddress CreateItemAddress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012730 token=0x6012730 RVA=0x1139380");
    }

    [Token(Token = "0x6012731")]
    [Address(RVA = "0x1139480", Offset = "0x1137E80", VA = "0x181139480", Slot = "55")]
    private ItemAddress EFT_002EInventoryLogic_002EIContainer_002ECreateItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012731 token=0x6012731 RVA=0x1139480");
    }

    [Token(Token = "0x6012732")]
    [Address(RVA = "0x1139490", Offset = "0x1137E90", VA = "0x181139490", Slot = "49")]
    public ItemAddress ToItemAddress(ItemAddressDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012732 token=0x6012732 RVA=0x1139490");
    }

    [Token(Token = "0x6012733")]
    [Address(RVA = "0x1139510", Offset = "0x1137F10", VA = "0x181139510", Slot = "105")]
    protected virtual IContainer FindContainer(ContainerDescriptor container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012733 token=0x6012733 RVA=0x1139510");
    }

    [Token(Token = "0x6012734")]
    [Address(RVA = "0x1139860", Offset = "0x1138260", VA = "0x181139860")]
    public OperationResult ExecutePossibleAction(ItemContext itemContext, Item targetItem, bool partialTransferOnly, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012734 token=0x6012734 RVA=0x1139860");
    }

    [Token(Token = "0x6012735")]
    [Address(RVA = "0x1139CB0", Offset = "0x11386B0", VA = "0x181139CB0")]
    public OperationResult ExecutePossibleAction(ItemContext itemContext, ItemAddress to, bool partialTransferOnly, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012735 token=0x6012735 RVA=0x1139CB0");
    }

    [Token(Token = "0x6012736")]
    [Address(RVA = "0x113A050", Offset = "0x1138A50", VA = "0x18113A050")]
    [CompilerGenerated]
    private OperationResult _003CExecutePossibleAction_003Eg__Merge_007C209_0(ref Error error, ref _003C_003Ec__DisplayClass209_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012736 token=0x6012736 RVA=0x113A050");
    }

    [Token(Token = "0x6012737")]
    [Address(RVA = "0x113A270", Offset = "0x1138C70", VA = "0x18113A270")]
    [CompilerGenerated]
    private OperationResult _003CExecutePossibleAction_003Eg__Apply_007C209_1(
        IApplicable applicable,
        ref Error error,
        ref _003C_003Ec__DisplayClass209_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012737 token=0x6012737 RVA=0x113A270");
    }

    [Token(Token = "0x6012738")]
    [Address(RVA = "0x113A430", Offset = "0x1138E30", VA = "0x18113A430")]
    [CompilerGenerated]
    private OperationResult _003CExecutePossibleAction_003Eg__Transfer_007C209_2(ref Error error, ref _003C_003Ec__DisplayClass209_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012738 token=0x6012738 RVA=0x113A430");
    }

    [Token(Token = "0x6012739")]
    [Address(RVA = "0x113A660", Offset = "0x1139060", VA = "0x18113A660")]
    [CompilerGenerated]
    private OperationResult _003CExecutePossibleAction_003Eg__Split_007C210_0(ref Error error, ref _003C_003Ec__DisplayClass210_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012739 token=0x6012739 RVA=0x113A660");
    }

    [Token(Token = "0x601273A")]
    [Address(RVA = "0x113A890", Offset = "0x1139290", VA = "0x18113A890")]
    [CompilerGenerated]
    private OperationResult _003CExecutePossibleAction_003Eg__Move_007C210_1(ref Error error, ref _003C_003Ec__DisplayClass210_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601273A token=0x601273A RVA=0x113A890");
    }
}
