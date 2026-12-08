// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;
using UnityEngine;

namespace FastAnimatorSystem;

[Token(Token = "0x20013F4")]
public class FastAnimatorProcessor : IAnimator, IAnimatorNotificator
{
    [Token(Token = "0x20013F5")]
    public class FastAnimatorCache : IParametersCache
    {
        [Token(Token = "0x4007969")]
        [FieldOffset(Offset = "0x10")]
        private readonly FastAnimatorController _animatorController;

        [Token(Token = "0x400796A")]
        [FieldOffset(Offset = "0x18")]
        private readonly Dictionary<int, AbstractState> _flattenHash2StateDict;

        [Token(Token = "0x400796B")]
        [FieldOffset(Offset = "0x20")]
        private readonly Dictionary<int, string> _flattenLayer2NameDict;

        [Token(Token = "0x400796C")]
        [FieldOffset(Offset = "0x28")]
        private readonly Dictionary<string, AbstractState> _flattenName2StateDict;

        [Token(Token = "0x400796D")]
        [FieldOffset(Offset = "0x30")]
        private readonly Dictionary<int, AnimatorParameter> _hash2paramCache;

        [Token(Token = "0x400796E")]
        [FieldOffset(Offset = "0x38")]
        private readonly AnimatorSystemLogger _logger;

        [Token(Token = "0x400796F")]
        [FieldOffset(Offset = "0x40")]
        private readonly Dictionary<string, AnimatorParameter> _name2paramCache;

        [Token(Token = "0x4007970")]
        [FieldOffset(Offset = "0x48")]
        private readonly List<AbstractState> _allAbstractStates;

        [Token(Token = "0x60081C4")]
        [Address(RVA = "0x233E080", Offset = "0x233CA80", VA = "0x18233E080")]
        public FastAnimatorCache(FastAnimatorController animatorController, AnimatorSystemLogger logger)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C4 token=0x60081C4 RVA=0x233E080");
        }

        [Token(Token = "0x60081C5")]
        [Address(RVA = "0x233E990", Offset = "0x233D390", VA = "0x18233E990")]
        public bool GetState(int stateInfoFullPathHash, out AbstractState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C5 token=0x60081C5 RVA=0x233E990");
        }

        [Token(Token = "0x60081C6")]
        [Address(RVA = "0x233EA00", Offset = "0x233D400", VA = "0x18233EA00")]
        public bool GetState(string stateName, int layer, out AbstractState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C6 token=0x60081C6 RVA=0x233EA00");
        }

        [Token(Token = "0x60081C7")]
        [Address(RVA = "0x233EB30", Offset = "0x233D530", VA = "0x18233EB30")]
        public string GetLayerName(int layer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C7 token=0x60081C7 RVA=0x233EB30");
        }

        [Token(Token = "0x60081C8")]
        [Address(RVA = "0x233EBC0", Offset = "0x233D5C0", VA = "0x18233EBC0")]
        public void SetParameter(string paramaterName, bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C8 token=0x60081C8 RVA=0x233EBC0");
        }

        [Token(Token = "0x60081C9")]
        [Address(RVA = "0x233EC10", Offset = "0x233D610", VA = "0x18233EC10")]
        public void SetParameter(int paramaterHash, bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C9 token=0x60081C9 RVA=0x233EC10");
        }

        [Token(Token = "0x60081CA")]
        [Address(RVA = "0x233EC60", Offset = "0x233D660", VA = "0x18233EC60")]
        public void SetParameter(string paramaterName, int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CA token=0x60081CA RVA=0x233EC60");
        }

        [Token(Token = "0x60081CB")]
        [Address(RVA = "0x233ECB0", Offset = "0x233D6B0", VA = "0x18233ECB0")]
        public void SetParameter(int valueNameHash, int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CB token=0x60081CB RVA=0x233ECB0");
        }

        [Token(Token = "0x60081CC")]
        [Address(RVA = "0x233ED00", Offset = "0x233D700", VA = "0x18233ED00")]
        public void SetParameter(int valueNameHash, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CC token=0x60081CC RVA=0x233ED00");
        }

        [Token(Token = "0x60081CD")]
        [Address(RVA = "0x233ED40", Offset = "0x233D740", VA = "0x18233ED40")]
        public void SetParameter(string valueNameHash, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CD token=0x60081CD RVA=0x233ED40");
        }

        [Token(Token = "0x60081CE")]
        [Address(RVA = "0x233ED80", Offset = "0x233D780", VA = "0x18233ED80")]
        public void AddDependencyToParameter(int parameterHash, AbstractAnimatorControllerState animatorState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CE token=0x60081CE RVA=0x233ED80");
        }

        [Token(Token = "0x60081CF")]
        [Address(RVA = "0x233EDB0", Offset = "0x233D7B0", VA = "0x18233EDB0")]
        public void RemoveDependencyFromParameter(int parameterHash, AbstractAnimatorControllerState animatorState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081CF token=0x60081CF RVA=0x233EDB0");
        }

        [Token(Token = "0x60081D0")]
        [Address(RVA = "0x233EE20", Offset = "0x233D820", VA = "0x18233EE20")]
        private AnimatorParameter GetParameterCache(string paramaterName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D0 token=0x60081D0 RVA=0x233EE20");
        }

        [Token(Token = "0x60081D1")]
        [Address(RVA = "0x233EFC0", Offset = "0x233D9C0", VA = "0x18233EFC0")]
        private AnimatorParameter GetParameterCache(int parameterHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D1 token=0x60081D1 RVA=0x233EFC0");
        }

        [Token(Token = "0x60081D2")]
        [Address(RVA = "0x233F130", Offset = "0x233DB30", VA = "0x18233F130", Slot = "4")]
        public float GetParameter(int nameHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D2 token=0x60081D2 RVA=0x233F130");
        }

        [Token(Token = "0x60081D3")]
        [Address(RVA = "0x233F250", Offset = "0x233DC50", VA = "0x18233F250")]
        public bool HasParameter(int parameterHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D3 token=0x60081D3 RVA=0x233F250");
        }

        [Token(Token = "0x60081D4")]
        [Address(RVA = "0x233F2F0", Offset = "0x233DCF0", VA = "0x18233F2F0")]
        public string GetParameterName(int nameHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081D4 token=0x60081D4 RVA=0x233F2F0");
        }
    }

    [Token(Token = "0x4007950")]
    [FieldOffset(Offset = "0x0")]
    private static AnimatorSystemLogger Logger;

    [Token(Token = "0x4007951")]
    [FieldOffset(Offset = "0x10")]
    public readonly FastAnimatorController FastAnimatorController;

    [Token(Token = "0x4007952")]
    [FieldOffset(Offset = "0x18")]
    public FastControllerInfo FastControllerInfo;

    [Token(Token = "0x4007953")]
    [FieldOffset(Offset = "0x20")]
    private bool _hadBeenUpdated;

    [Token(Token = "0x4007954")]
    [FieldOffset(Offset = "0x28")]
    private FastAnimatorCache _animatorCache;

    [Token(Token = "0x4007955")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, ComputedNode> _cachedNodes;

    [Token(Token = "0x4007956")]
    [FieldOffset(Offset = "0x38")]
    private Transform _rootBone;

    [Token(Token = "0x4007957")]
    [FieldOffset(Offset = "0x40")]
    private float _lastUpdateDeltaTime;

    [Token(Token = "0x4007958")]
    [FieldOffset(Offset = "0x48")]
    private IPlayableAnimator _playableAnimator;

    [Token(Token = "0x4007959")]
    [FieldOffset(Offset = "0x50")]
    private int _tagillaIndex;

    [Token(Token = "0x400795A")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private int TagilaRegularOperationsLayer__BackingField;

    [Token(Token = "0x400795B")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int TagilaOverriderLayer__BackingField;

    [Token(Token = "0x400795C")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private int IntroLayer__BackingField;

    [Token(Token = "0x400795D")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private int BtrLayer__BackingField;

    [Token(Token = "0x400795E")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private int BoarLayer__BackingField;

    [Token(Token = "0x400795F")]
    [FieldOffset(Offset = "0x68")]
    private bool _enable;

    [Token(Token = "0x4007960")]
    [FieldOffset(Offset = "0x6C")]
    private AnimatorUpdateMode _animatorUpdateMode;

    [Token(Token = "0x4007961")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private AnimatorCullingMode cullingMode__BackingField;

    [Token(Token = "0x4007962")]
    [FieldOffset(Offset = "0x74")]
    private float _speed;

    [Token(Token = "0x4007963")]
    [FieldOffset(Offset = "0x78")]
    private Avatar _avatar;

    [Token(Token = "0x4007964")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<int, bool> m_OnBoolValueChanged;

    [Token(Token = "0x4007965")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<int, int> m_OnIntegerValueChanged;

    [Token(Token = "0x4007966")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<int, float> m_OnFloatValueChanged;

    [Token(Token = "0x4007967")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<int, bool> m_OnTriggerChanged;

    [Token(Token = "0x4007968")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private bool keepAnimatorControllerStateOnDisable__BackingField;

    [Token(Token = "0x1700130A")]
    private int TagillaLayerIndex
    {
        [Token(Token = "0x6008164")]
        [Address(RVA = "0x2338360", Offset = "0x2336D60", VA = "0x182338360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008164 token=0x6008164 RVA=0x2338360"); }
    }

    [Token(Token = "0x1700130B")]
    public int TagilaRegularOperationsLayer
    {
        [Token(Token = "0x6008169")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008169 nativeRVA=0xDBE320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TagilaRegularOperationsLayer__BackingField;
        }
        [Token(Token = "0x600816A")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600816A nativeRVA=0xDBE330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TagilaRegularOperationsLayer__BackingField = value;
        }
    }

    [Token(Token = "0x1700130C")]
    public int TagilaOverriderLayer
    {
        [Token(Token = "0x600816B")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600816B nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TagilaOverriderLayer__BackingField;
        }
        [Token(Token = "0x600816C")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600816C nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TagilaOverriderLayer__BackingField = value;
        }
    }

    [Token(Token = "0x1700130D")]
    public int IntroLayer
    {
        [Token(Token = "0x600816D")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600816D nativeRVA=0x702D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IntroLayer__BackingField;
        }
        [Token(Token = "0x600816E")]
        [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600816E nativeRVA=0x702D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IntroLayer__BackingField = value;
        }
    }

    [Token(Token = "0x1700130E")]
    public int BtrLayer
    {
        [Token(Token = "0x600816F")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600816F nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrLayer__BackingField;
        }
        [Token(Token = "0x6008170")]
        [Address(RVA = "0x1648390", Offset = "0x1646D90", VA = "0x181648390")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008170 nativeRVA=0x1648390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrLayer__BackingField = value;
        }
    }

    [Token(Token = "0x1700130F")]
    public int BoarLayer
    {
        [Token(Token = "0x6008171")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008171 nativeRVA=0x120DAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BoarLayer__BackingField;
        }
        [Token(Token = "0x6008172")]
        [Address(RVA = "0x120DAF0", Offset = "0x120C4F0", VA = "0x18120DAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008172 nativeRVA=0x120DAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BoarLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001310")]
    public string name
    {
        [Token(Token = "0x6008173")]
        [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008173 token=0x6008173 RVA=0xC93BA0"); }
    }

    [Token(Token = "0x17001311")]
    public bool enabled
    {
        [Token(Token = "0x6008174")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06008174 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enable;
        }
        [Token(Token = "0x6008175")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0", Slot = "6")]
        set
        {
            // Reimplemented token=0x06008175 nativeRVA=0x10C6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._enable = value;
        }
    }

    [Token(Token = "0x17001312")]
    public RuntimeAnimatorController runtimeAnimatorController
    {
        [Token(Token = "0x6008176")]
        [Address(RVA = "0x2338CB0", Offset = "0x23376B0", VA = "0x182338CB0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008176 token=0x6008176 RVA=0x2338CB0"); }
        [Token(Token = "0x6008177")]
        [Address(RVA = "0x2338D30", Offset = "0x2337730", VA = "0x182338D30", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008177 token=0x6008177 RVA=0x2338D30"); }
    }

    [Token(Token = "0x17001313")]
    public AnimatorUpdateMode updateMode
    {
        [Token(Token = "0x6008178")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400", Slot = "9")]
        get
        {
            // Reimplemented token=0x06008178 nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animatorUpdateMode;
        }
        [Token(Token = "0x6008179")]
        [Address(RVA = "0x2338DA0", Offset = "0x23377A0", VA = "0x182338DA0", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008179 token=0x6008179 RVA=0x2338DA0"); }
    }

    [Token(Token = "0x17001314")]
    public AnimatorCullingMode cullingMode
    {
        [Token(Token = "0x600817A")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600817A nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.cullingMode__BackingField;
        }
        [Token(Token = "0x600817B")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50", Slot = "12")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600817B nativeRVA=0xFCDD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.cullingMode__BackingField = value;
        }
    }

    [Token(Token = "0x17001315")]
    public int layerCount
    {
        [Token(Token = "0x600817C")]
        [Address(RVA = "0x2338E20", Offset = "0x2337820", VA = "0x182338E20", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600817C token=0x600817C RVA=0x2338E20"); }
    }

    [Token(Token = "0x17001316")]
    public float speed
    {
        [Token(Token = "0x600817D")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0", Slot = "14")]
        get
        {
            // Reimplemented token=0x0600817D nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speed;
        }
        [Token(Token = "0x600817E")]
        [Address(RVA = "0x2338E70", Offset = "0x2337870", VA = "0x182338E70", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600817E token=0x600817E RVA=0x2338E70"); }
    }

    [Token(Token = "0x17001317")]
    public int parameterCount
    {
        [Token(Token = "0x6008184")]
        [Address(RVA = "0x2339070", Offset = "0x2337A70", VA = "0x182339070", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008184 token=0x6008184 RVA=0x2339070"); }
    }

    [Token(Token = "0x17001318")]
    public Vector3 deltaPosition
    {
        [Token(Token = "0x6008185")]
        [Address(RVA = "0x23390C0", Offset = "0x2337AC0", VA = "0x1823390C0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008185 token=0x6008185 RVA=0x23390C0"); }
    }

    [Token(Token = "0x17001319")]
    public Quaternion deltaRotation
    {
        [Token(Token = "0x6008186")]
        [Address(RVA = "0x23398F0", Offset = "0x23382F0", VA = "0x1823398F0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008186 token=0x6008186 RVA=0x23398F0"); }
    }

    [Token(Token = "0x1700131A")]
    public Avatar avatar
    {
        [Token(Token = "0x600818F")]
        [Address(RVA = "0x233A5C0", Offset = "0x2338FC0", VA = "0x18233A5C0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818F token=0x600818F RVA=0x233A5C0"); }
        [Token(Token = "0x6008190")]
        [Address(RVA = "0x233A640", Offset = "0x2339040", VA = "0x18233A640", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008190 token=0x6008190 RVA=0x233A640"); }
    }

    [Token(Token = "0x1700131B")]
    public bool keepAnimatorControllerStateOnDisable
    {
        [Token(Token = "0x60081C1")]
        [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060081C1 nativeRVA=0xD2D350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.keepAnimatorControllerStateOnDisable__BackingField;
        }
        [Token(Token = "0x60081C2")]
        [Address(RVA = "0x7A1C00", Offset = "0x7A0600", VA = "0x1807A1C00", Slot = "25")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060081C2 nativeRVA=0x7A1C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.keepAnimatorControllerStateOnDisable__BackingField = value;
        }
    }

    [Token(Token = "0x14000155")]
    public event Action<int, bool> OnBoolValueChanged
    {
        [Token(Token = "0x6008187")]
        [Address(RVA = "0x2339CC0", Offset = "0x23386C0", VA = "0x182339CC0", Slot = "63")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008187 token=0x6008187 RVA=0x2339CC0"); }
        [Token(Token = "0x6008188")]
        [Address(RVA = "0x2339DE0", Offset = "0x23387E0", VA = "0x182339DE0", Slot = "64")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008188 token=0x6008188 RVA=0x2339DE0"); }
    }

    [Token(Token = "0x14000156")]
    public event Action<int, int> OnIntegerValueChanged
    {
        [Token(Token = "0x6008189")]
        [Address(RVA = "0x2339F00", Offset = "0x2338900", VA = "0x182339F00", Slot = "65")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008189 token=0x6008189 RVA=0x2339F00"); }
        [Token(Token = "0x600818A")]
        [Address(RVA = "0x233A020", Offset = "0x2338A20", VA = "0x18233A020", Slot = "66")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818A token=0x600818A RVA=0x233A020"); }
    }

    [Token(Token = "0x14000157")]
    public event Action<int, float> OnFloatValueChanged
    {
        [Token(Token = "0x600818B")]
        [Address(RVA = "0x233A140", Offset = "0x2338B40", VA = "0x18233A140", Slot = "67")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818B token=0x600818B RVA=0x233A140"); }
        [Token(Token = "0x600818C")]
        [Address(RVA = "0x233A260", Offset = "0x2338C60", VA = "0x18233A260", Slot = "68")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818C token=0x600818C RVA=0x233A260"); }
    }

    [Token(Token = "0x14000158")]
    public event Action<int, bool> OnTriggerChanged
    {
        [Token(Token = "0x600818D")]
        [Address(RVA = "0x233A380", Offset = "0x2338D80", VA = "0x18233A380", Slot = "69")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818D token=0x600818D RVA=0x233A380"); }
        [Token(Token = "0x600818E")]
        [Address(RVA = "0x233A4A0", Offset = "0x2338EA0", VA = "0x18233A4A0", Slot = "70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600818E token=0x600818E RVA=0x233A4A0"); }
    }

    [Token(Token = "0x6008165")]
    [Address(RVA = "0x23383C0", Offset = "0x2336DC0", VA = "0x1823383C0")]
    public FastAnimatorProcessor(
        FastAnimatorController fastAnimatorController,
        Dictionary<int, ComputedNode> computedNodes,
        Transform rootBone,
        IPlayableAnimator playableAnimator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008165 token=0x6008165 RVA=0x23383C0");
    }

    [Token(Token = "0x6008166")]
    [Address(RVA = "0x23388B0", Offset = "0x23372B0", VA = "0x1823388B0", Slot = "61")]
    public bool Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008166 token=0x6008166 RVA=0x23388B0");
    }

    [Token(Token = "0x6008167")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    public IParametersCache GetParametersCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008167 token=0x6008167 RVA=0x7246A0");
    }

    [Token(Token = "0x6008168")]
    [Address(RVA = "0x2338A60", Offset = "0x2337460", VA = "0x182338A60")]
    private void ResetParameterToDefaultValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008168 token=0x6008168 RVA=0x2338A60");
    }

    [Token(Token = "0x600817F")]
    [Address(RVA = "0x2338F00", Offset = "0x2337900", VA = "0x182338F00", Slot = "21")]
    public AnimatorParameterInfo GetParameter(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600817F token=0x600817F RVA=0x2338F00");
    }

    [Token(Token = "0x6008180")]
    [Address(RVA = "0x2338F40", Offset = "0x2337940", VA = "0x182338F40", Slot = "22")]
    public int GetParameterNameHash(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008180 token=0x6008180 RVA=0x2338F40");
    }

    [Token(Token = "0x6008181")]
    [Address(RVA = "0x2338F70", Offset = "0x2337970", VA = "0x182338F70", Slot = "23")]
    public AnimatorControllerParameterType GetParameterType(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008181 token=0x6008181 RVA=0x2338F70");
    }

    [Token(Token = "0x6008182")]
    [Address(RVA = "0x2338FA0", Offset = "0x23379A0", VA = "0x182338FA0")]
    private AnimatorParameterInfo CreateParameterInfo(AnimatorParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008182 token=0x6008182 RVA=0x2338FA0");
    }

    [Token(Token = "0x6008183")]
    [Address(RVA = "0x2338FE0", Offset = "0x23379E0", VA = "0x182338FE0")]
    private static AnimatorControllerParameterType ConvertParameterType(AnimatorValue.EAnimatorValueType parameterType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008183 token=0x6008183 RVA=0x2338FE0");
    }

    [Token(Token = "0x6008191")]
    [Address(RVA = "0x233A710", Offset = "0x2339110", VA = "0x18233A710", Slot = "26")]
    public int StringToHash(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008191 token=0x6008191 RVA=0x233A710");
    }

    [Token(Token = "0x6008192")]
    [Address(RVA = "0x233A720", Offset = "0x2339120", VA = "0x18233A720", Slot = "27")]
    public bool IsParameterControlledByCurve(int parameterNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008192 token=0x6008192 RVA=0x233A720");
    }

    [Token(Token = "0x6008193")]
    [Address(RVA = "0x233A840", Offset = "0x2339240", VA = "0x18233A840", Slot = "28")]
    public string GetParameterName(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008193 token=0x6008193 RVA=0x233A840");
    }

    [Token(Token = "0x6008194")]
    [Address(RVA = "0x233A870", Offset = "0x2339270", VA = "0x18233A870")]
    public string GetStateName(in AnimatorStateInfoWrapper stateInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008194 token=0x6008194 RVA=0x233A870");
    }

    [Token(Token = "0x6008195")]
    [Address(RVA = "0x233AA20", Offset = "0x2339420", VA = "0x18233AA20")]
    public float GetStateAbsTime(in AnimatorStateInfoWrapper stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008195 token=0x6008195 RVA=0x233AA20");
    }

    [Token(Token = "0x6008196")]
    [Address(RVA = "0x233AAD0", Offset = "0x23394D0", VA = "0x18233AAD0", Slot = "30")]
    public bool IsInTransition(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008196 token=0x6008196 RVA=0x233AAD0");
    }

    [Token(Token = "0x6008197")]
    [Address(RVA = "0x233AB20", Offset = "0x2339520", VA = "0x18233AB20")]
    public void GetTransitionInfo(int layerIndex, out string tranName, out float tranDuration, out float tranTimeNormalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008197 token=0x6008197 RVA=0x233AB20");
    }

    [Token(Token = "0x6008198")]
    [Address(RVA = "0x233AD00", Offset = "0x2339700", VA = "0x18233AD00", Slot = "40")]
    public float GetTransitionNormalizedTime(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008198 token=0x6008198 RVA=0x233AD00");
    }

    [Token(Token = "0x6008199")]
    [Address(RVA = "0x233ADD0", Offset = "0x23397D0", VA = "0x18233ADD0", Slot = "31")]
    public AnimatorStateInfoWrapper GetNextAnimatorStateInfo(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008199 token=0x6008199 RVA=0x233ADD0");
    }

    [Token(Token = "0x600819A")]
    [Address(RVA = "0x233AF60", Offset = "0x2339960", VA = "0x18233AF60", Slot = "32")]
    public AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819A token=0x600819A RVA=0x233AF60");
    }

    [Token(Token = "0x600819B")]
    [Address(RVA = "0x233B0D0", Offset = "0x2339AD0", VA = "0x18233B0D0")]
    private Vector3 ComputeStateDeltaPos(AbstractAnimatorControllerState animState, float stateNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819B token=0x600819B RVA=0x233B0D0");
    }

    [Token(Token = "0x600819C")]
    [Address(RVA = "0x233B2E0", Offset = "0x2339CE0", VA = "0x18233B2E0")]
    private Quaternion ComputeStateDeltaRotation(AbstractAnimatorControllerState animState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819C token=0x600819C RVA=0x233B2E0");
    }

    [Token(Token = "0x600819D")]
    [Address(RVA = "0x233B3D0", Offset = "0x2339DD0", VA = "0x18233B3D0")]
    private AnimatorStateInfoWrapper CreateAnimatorStateInfoWrapper(AbstractAnimatorControllerState state, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819D token=0x600819D RVA=0x233B3D0");
    }

    [Token(Token = "0x600819E")]
    public T[] GetBehaviours<T>()
        where T : IStateBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819E token=0x600819E RVA=unavailable");
    }

    [Token(Token = "0x600819F")]
    public void GetBehavioursNonAlloc<T>(List<T> resultsList)
        where T : IStateBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600819F token=0x600819F RVA=unavailable");
    }

    [Token(Token = "0x60081A0")]
    [Address(RVA = "0x233B4E0", Offset = "0x2339EE0", VA = "0x18233B4E0", Slot = "35")]
    public void SetLayerWeight(int layerIndex, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A0 token=0x60081A0 RVA=0x233B4E0");
    }

    [Token(Token = "0x60081A1")]
    [Address(RVA = "0x233B650", Offset = "0x233A050", VA = "0x18233B650", Slot = "36")]
    public float GetLayerWeight(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A1 token=0x60081A1 RVA=0x233B650");
    }

    [Token(Token = "0x60081A2")]
    [Address(RVA = "0x233B780", Offset = "0x233A180", VA = "0x18233B780", Slot = "37")]
    public int GetLayerIndex(string layerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A2 token=0x60081A2 RVA=0x233B780");
    }

    [Token(Token = "0x60081A3")]
    [Address(RVA = "0x233B920", Offset = "0x233A320", VA = "0x18233B920", Slot = "38")]
    public string GetLayerName(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A3 token=0x60081A3 RVA=0x233B920");
    }

    [Token(Token = "0x60081A4")]
    [Address(RVA = "0x233BA20", Offset = "0x233A420", VA = "0x18233BA20", Slot = "39")]
    public float GetCurrentTransitionStartOffset(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A4 token=0x60081A4 RVA=0x233BA20");
    }

    [Token(Token = "0x60081A5")]
    [Address(RVA = "0x233BA90", Offset = "0x233A490", VA = "0x18233BA90", Slot = "41")]
    public float GetFloat(int parameterNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A5 token=0x60081A5 RVA=0x233BA90");
    }

    [Token(Token = "0x60081A6")]
    [Address(RVA = "0x233BAD0", Offset = "0x233A4D0", VA = "0x18233BAD0", Slot = "42")]
    public float GetFloat(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A6 token=0x60081A6 RVA=0x233BAD0");
    }

    [Token(Token = "0x60081A7")]
    [Address(RVA = "0x233BB10", Offset = "0x233A510", VA = "0x18233BB10", Slot = "43")]
    public int GetInteger(int parameterNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A7 token=0x60081A7 RVA=0x233BB10");
    }

    [Token(Token = "0x60081A8")]
    [Address(RVA = "0x233BB50", Offset = "0x233A550", VA = "0x18233BB50", Slot = "44")]
    public int GetInteger(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A8 token=0x60081A8 RVA=0x233BB50");
    }

    [Token(Token = "0x60081A9")]
    [Address(RVA = "0x233BB90", Offset = "0x233A590", VA = "0x18233BB90", Slot = "45")]
    public bool GetBool(int parameterNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081A9 token=0x60081A9 RVA=0x233BB90");
    }

    [Token(Token = "0x60081AA")]
    [Address(RVA = "0x233BBD0", Offset = "0x233A5D0", VA = "0x18233BBD0", Slot = "46")]
    public bool GetBool(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AA token=0x60081AA RVA=0x233BBD0");
    }

    [Token(Token = "0x60081AB")]
    [Address(RVA = "0x233BC10", Offset = "0x233A610", VA = "0x18233BC10", Slot = "47")]
    public void SetBool(string valueName, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AB token=0x60081AB RVA=0x233BC10");
    }

    [Token(Token = "0x60081AC")]
    [Address(RVA = "0x233BC70", Offset = "0x233A670", VA = "0x18233BC70", Slot = "48")]
    public void SetBool(int valueNameHash, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AC token=0x60081AC RVA=0x233BC70");
    }

    [Token(Token = "0x60081AD")]
    [Address(RVA = "0x233BD00", Offset = "0x233A700", VA = "0x18233BD00", Slot = "50")]
    public void SetInteger(string valueName, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AD token=0x60081AD RVA=0x233BD00");
    }

    [Token(Token = "0x60081AE")]
    [Address(RVA = "0x233BD60", Offset = "0x233A760", VA = "0x18233BD60", Slot = "49")]
    public void SetInteger(int valueNameHash, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AE token=0x60081AE RVA=0x233BD60");
    }

    [Token(Token = "0x60081AF")]
    [Address(RVA = "0x233BDF0", Offset = "0x233A7F0", VA = "0x18233BDF0", Slot = "51")]
    public void SetFloat(int valueNameHash, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081AF token=0x60081AF RVA=0x233BDF0");
    }

    [Token(Token = "0x60081B0")]
    [Address(RVA = "0x233BE60", Offset = "0x233A860", VA = "0x18233BE60", Slot = "52")]
    public void SetFloat(string valueName, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B0 token=0x60081B0 RVA=0x233BE60");
    }

    [Token(Token = "0x60081B1")]
    [Address(RVA = "0x233BEA0", Offset = "0x233A8A0", VA = "0x18233BEA0", Slot = "53")]
    public void SetTrigger(int valueNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B1 token=0x60081B1 RVA=0x233BEA0");
    }

    [Token(Token = "0x60081B2")]
    [Address(RVA = "0x233BF30", Offset = "0x233A930", VA = "0x18233BF30", Slot = "54")]
    public void SetTrigger(string triggerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B2 token=0x60081B2 RVA=0x233BF30");
    }

    [Token(Token = "0x60081B3")]
    [Address(RVA = "0x233BF90", Offset = "0x233A990", VA = "0x18233BF90", Slot = "55")]
    public void ResetTrigger(int triggerNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B3 token=0x60081B3 RVA=0x233BF90");
    }

    [Token(Token = "0x60081B4")]
    [Address(RVA = "0x233C020", Offset = "0x233AA20", VA = "0x18233C020", Slot = "56")]
    public void ResetTrigger(string triggerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B4 token=0x60081B4 RVA=0x233C020");
    }

    [Token(Token = "0x60081B5")]
    [Address(RVA = "0x233C080", Offset = "0x233AA80", VA = "0x18233C080", Slot = "62")]
    public bool HasParameter(int parameterHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B5 token=0x60081B5 RVA=0x233C080");
    }

    [Token(Token = "0x60081B6")]
    [Address(RVA = "0x233C120", Offset = "0x233AB20", VA = "0x18233C120", Slot = "57")]
    public void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B6 token=0x60081B6 RVA=0x233C120");
    }

    [Token(Token = "0x60081B7")]
    [Address(RVA = "0x233C210", Offset = "0x233AC10", VA = "0x18233C210", Slot = "58")]
    public void Play(string stateName, int layer, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B7 token=0x60081B7 RVA=0x233C210");
    }

    [Token(Token = "0x60081B8")]
    [Address(RVA = "0x233C3E0", Offset = "0x233ADE0", VA = "0x18233C3E0", Slot = "59")]
    public void Play(int stateNameHash, int layer, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B8 token=0x60081B8 RVA=0x233C3E0");
    }

    [Token(Token = "0x60081B9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "60")]
    public void RebindBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081B9 token=0x60081B9 RVA=0x6C2000");
    }

    [Token(Token = "0x60081BA")]
    [Address(RVA = "0x233C500", Offset = "0x233AF00", VA = "0x18233C500")]
    private void ProcessLayer(
        float deltaTime,
        int layerIndex,
        FastAnimatorController fastAnimatorController,
        FastControllerInfo fastControllerInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BA token=0x60081BA RVA=0x233C500");
    }

    [Token(Token = "0x60081BB")]
    [Address(RVA = "0x233C560", Offset = "0x233AF60", VA = "0x18233C560")]
    private void ProcessState(FastLayerInfo layerInfo, float deltaTime, int layerIndex, int recursionLevel = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BB token=0x60081BB RVA=0x233C560");
    }

    [Token(Token = "0x60081BC")]
    [Address(RVA = "0x233D8D0", Offset = "0x233C2D0", VA = "0x18233D8D0")]
    private void ResetTriggeredTriggers(AnimatorControllerTransition triggeredTransition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BC token=0x60081BC RVA=0x233D8D0");
    }

    [Token(Token = "0x60081BD")]
    [Address(RVA = "0x233D990", Offset = "0x233C390", VA = "0x18233D990")]
    private AnimatorControllerTransition GetInterruptedTriggeredTransition(
        AbstractAnimatorControllerState current,
        AbstractAnimatorControllerState next,
        float currentStateAbsTime,
        float nextStateAbsTime,
        float dt,
        AnimatorControllerTransition transition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BD token=0x60081BD RVA=0x233D990");
    }

    [Token(Token = "0x60081BE")]
    [Address(RVA = "0x233DBC0", Offset = "0x233C5C0", VA = "0x18233DBC0")]
    private AnimatorControllerTransition GetTriggeredTransition(
        AbstractAnimatorControllerState state,
        float absoluteStartFrameTime,
        float absoluteEndFrameTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BE token=0x60081BE RVA=0x233DBC0");
    }

    [Token(Token = "0x60081BF")]
    [Address(RVA = "0x233DBF0", Offset = "0x233C5F0", VA = "0x18233DBF0")]
    private void ProcessImmediateTransition(
        FastLayerInfo layerInfo,
        float destStateDT,
        int recursionLevel,
        AnimatorControllerTransition triggeredTransition,
        int layerIndex,
        float prevstatDt
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081BF token=0x60081BF RVA=0x233DBF0");
    }

    [Token(Token = "0x60081C0")]
    [Address(RVA = "0x233DFE0", Offset = "0x233C9E0", VA = "0x18233DFE0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C0 token=0x60081C0 RVA=0x233DFE0");
    }

    [Token(Token = "0x60081C3")]
    [Address(RVA = "0x233A870", Offset = "0x2339270", VA = "0x18233A870", Slot = "29")]
    private string IAnimator_002EGetStateName(in AnimatorStateInfoWrapper stateInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060081C3 token=0x60081C3 RVA=0x233A870");
    }
}
