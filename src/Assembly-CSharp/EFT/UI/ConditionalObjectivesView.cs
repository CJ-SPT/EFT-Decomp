// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B71")]
public abstract class ConditionalObjectivesView<TObjectiveView> : UIElement, IConditionalObjectivesView
    where TObjectiveView : ObjectiveView<TObjectiveView>
{
    [Serializable]
    [Token(Token = "0x2003B72")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40132D3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40132D4")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Condition, UpdatableBindableList<Condition>> _003C_003E9__11_0;

        [Token(Token = "0x60169CB")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CB token=0x60169CB RVA=unavailable");
        }

        [Token(Token = "0x60169CC")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CC token=0x60169CC RVA=unavailable");
        }

        [Token(Token = "0x60169CD")]
        internal UpdatableBindableList<Condition> _003CGetChildConditions_003Eb__11_0(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CD token=0x60169CD RVA=unavailable");
        }
    }

    [Token(Token = "0x2003B73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40132D5")]
        [FieldOffset(Offset = "0x0")]
        public ConditionProgressChecker condition;

        [Token(Token = "0x40132D6")]
        [FieldOffset(Offset = "0x0")]
        public ConditionalObjectivesView<TObjectiveView> _003C_003E4__this;

        [Token(Token = "0x60169CE")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CE token=0x60169CE RVA=unavailable");
        }

        [Token(Token = "0x60169CF")]
        internal void _003CSubscribeConditions_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CF token=0x60169CF RVA=unavailable");
        }
    }

    [Token(Token = "0x40132CD")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected RectTransform _container;

    [Token(Token = "0x40132CE")]
    [FieldOffset(Offset = "0x0")]
    private IConditional _conditional;

    [Token(Token = "0x40132CF")]
    [FieldOffset(Offset = "0x0")]
    private ConditionCollection _conditions;

    [Token(Token = "0x40132D0")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<Action> _unsubscribeActions;

    [Token(Token = "0x40132D1")]
    [FieldOffset(Offset = "0x0")]
    protected ItemController ItemController;

    [Token(Token = "0x40132D2")]
    [FieldOffset(Offset = "0x0")]
    protected ViewList<Condition, TObjectiveView> ViewList;

    [Token(Token = "0x60169C2")]
    protected abstract void CreateViewList(ConditionCollection conditions);

    [Token(Token = "0x60169C3")]
    public virtual void Show<TConditional>(
        ConditionalController<TConditional> controller,
        ItemController itemController,
        ConditionCollection conditions,
        IConditional conditional
    )
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C3 token=0x60169C3 RVA=unavailable");
    }

    [Token(Token = "0x60169C4")]
    private void SubscribeConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C4 token=0x60169C4 RVA=unavailable");
    }

    [Token(Token = "0x60169C5")]
    private void OnConditionChangedHandler(ConditionProgressChecker obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C5 token=0x60169C5 RVA=unavailable");
    }

    [Token(Token = "0x60169C6")]
    private void UpdateConditions(ConditionCollection conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C6 token=0x60169C6 RVA=unavailable");
    }

    [Token(Token = "0x60169C7")]
    protected static UpdatableBindableList<Condition> GetChildConditions(ConditionCollection questConditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C7 token=0x60169C7 RVA=unavailable");
    }

    [Token(Token = "0x60169C8")]
    public void CloseView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C8 token=0x60169C8 RVA=unavailable");
    }

    [Token(Token = "0x60169C9")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169C9 token=0x60169C9 RVA=unavailable");
    }

    [Token(Token = "0x60169CA")]
    protected ConditionalObjectivesView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169CA token=0x60169CA RVA=unavailable");
    }
}
