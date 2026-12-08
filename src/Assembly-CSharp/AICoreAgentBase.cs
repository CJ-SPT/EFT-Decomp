// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000106")]
public abstract class AICoreAgentBase
{
    [Token(Token = "0x4000674")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<AILayerDebugStruct> _allLayersName;

    [Token(Token = "0x4000675")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<string> _activeLayers;

    [Token(Token = "0x4000676")]
    [FieldOffset(Offset = "0x20")]
    private bool _logSameNode;

    [Token(Token = "0x4000677")]
    [FieldOffset(Offset = "0x21")]
    private bool _logSameReason;

    [Token(Token = "0x4000678")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x4000679")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int NodeSame__BackingField;

    [Token(Token = "0x400067A")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int ReasonSame__BackingField;

    [Token(Token = "0x400067B")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float LastPeriod__BackingField;

    [Token(Token = "0x400067C")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string LastNode__BackingField;

    [Token(Token = "0x400067D")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private string PrevNode__BackingField;

    [Token(Token = "0x400067E")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private string EndReason__BackingField;

    [Token(Token = "0x400067F")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private string LastReason__BackingField;

    [Token(Token = "0x4000680")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private string UsingLayer__BackingField;

    [Token(Token = "0x170001DF")]
    public string Name
    {
        [Token(Token = "0x6000683")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000683 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
    }

    [Token(Token = "0x170001E0")]
    public int NodeSame
    {
        [Token(Token = "0x6000684")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000684 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NodeSame__BackingField;
        }
        [Token(Token = "0x6000685")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000685 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NodeSame__BackingField = value;
        }
    }

    [Token(Token = "0x170001E1")]
    public int ReasonSame
    {
        [Token(Token = "0x6000686")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000686 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReasonSame__BackingField;
        }
        [Token(Token = "0x6000687")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000687 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReasonSame__BackingField = value;
        }
    }

    [Token(Token = "0x170001E2")]
    public float LastPeriod
    {
        [Token(Token = "0x6000688")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000688 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPeriod__BackingField;
        }
        [Token(Token = "0x6000689")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000689 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastPeriod__BackingField = value;
        }
    }

    [Token(Token = "0x170001E3")]
    public string LastNode
    {
        [Token(Token = "0x600068A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600068A nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastNode__BackingField;
        }
        [Token(Token = "0x600068B")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068B token=0x600068B RVA=0x7397B0"); }
    }

    [Token(Token = "0x170001E4")]
    public string PrevNode
    {
        [Token(Token = "0x600068C")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600068C nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrevNode__BackingField;
        }
        [Token(Token = "0x600068D")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068D token=0x600068D RVA=0x718790"); }
    }

    [Token(Token = "0x170001E5")]
    public string EndReason
    {
        [Token(Token = "0x600068E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600068E nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndReason__BackingField;
        }
        [Token(Token = "0x600068F")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068F token=0x600068F RVA=0x7226F0"); }
    }

    [Token(Token = "0x170001E6")]
    public string LastReason
    {
        [Token(Token = "0x6000690")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000690 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastReason__BackingField;
        }
        [Token(Token = "0x6000691")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000691 token=0x6000691 RVA=0x722760"); }
    }

    [Token(Token = "0x170001E7")]
    public string UsingLayer
    {
        [Token(Token = "0x6000692")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000692 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsingLayer__BackingField;
        }
        [Token(Token = "0x6000693")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000693 token=0x6000693 RVA=0x7227D0"); }
    }

    [Token(Token = "0x6000694")]
    [Address(RVA = "0x1709140", Offset = "0x1707B40", VA = "0x181709140")]
    protected AICoreAgentBase(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000694 token=0x6000694 RVA=0x1709140");
    }

    [Token(Token = "0x6000695")]
    public abstract string GetCustomData();

    [Token(Token = "0x6000696")]
    [Address(RVA = "0x1709310", Offset = "0x1707D10", VA = "0x181709310")]
    public bool IsProblem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000696 token=0x6000696 RVA=0x1709310");
    }

    [Token(Token = "0x6000697")]
    [Address(RVA = "0x1709330", Offset = "0x1707D30", VA = "0x181709330")]
    public int NodeRepeats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000697 token=0x6000697 RVA=0x1709330");
    }

    [Token(Token = "0x6000698")]
    public abstract void Update();

    [Token(Token = "0x6000699")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
    public List<AILayerDebugStruct> GetAllLAyersName()
    {
        // Reimplemented token=0x06000699 nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._allLayersName;
    }

    [Token(Token = "0x600069A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069A token=0x600069A RVA=0x6C2000");
    }

    [Token(Token = "0x600069B")]
    [Address(RVA = "0x1709350", Offset = "0x1707D50", VA = "0x181709350")]
    public void AddLayer(int id, string name, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069B token=0x600069B RVA=0x1709350");
    }

    [Token(Token = "0x600069C")]
    [Address(RVA = "0x1709550", Offset = "0x1707F50", VA = "0x181709550")]
    public void ActivateLayer(string layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069C token=0x600069C RVA=0x1709550");
    }

    [Token(Token = "0x600069D")]
    [Address(RVA = "0x17095C0", Offset = "0x1707FC0", VA = "0x1817095C0")]
    public bool IsLayerActive(string layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069D token=0x600069D RVA=0x17095C0");
    }

    [Token(Token = "0x600069E")]
    [Address(RVA = "0x1709620", Offset = "0x1708020", VA = "0x181709620")]
    public void Deactivate(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069E token=0x600069E RVA=0x1709620");
    }

    [Token(Token = "0x600069F")]
    [Address(RVA = "0x1709620", Offset = "0x1708020", VA = "0x181709620")]
    protected void DeActivateLayer(string layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069F token=0x600069F RVA=0x1709620");
    }

    [Token(Token = "0x60006A0")]
    [Address(RVA = "0x1709680", Offset = "0x1708080", VA = "0x181709680")]
    protected void SetEndReason(string endReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A0 token=0x60006A0 RVA=0x1709680");
    }

    [Token(Token = "0x60006A1")]
    [Address(RVA = "0x1709740", Offset = "0x1708140", VA = "0x181709740")]
    protected void SetDebugData(string lastNode, string lastReason, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A1 token=0x60006A1 RVA=0x1709740");
    }

    [Token(Token = "0x60006A2")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    protected void SetLayer(string activeLayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A2 token=0x60006A2 RVA=0x7227D0");
    }

    [Token(Token = "0x60006A3")]
    [Address(RVA = "0x17098C0", Offset = "0x17082C0", VA = "0x1817098C0")]
    private void InsertLayerToActive(AILayerDebugStruct layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A3 token=0x60006A3 RVA=0x17098C0");
    }
}
