// REIMPLEMENTED GAME SOURCE. Native-backed feature collection/iterator and default behavior.
// Evidence: evidence/renderstack-feature-set-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003A6")]
public class FeatureSet : IFeatureSet
{
    [Token(Token = "0x20003A7")]
    [CompilerGenerated]
    private sealed class _003CCreateRenderers_003Ed__12
        : IEnumerable<IFeatureRenderer>,
            IEnumerable,
            IEnumerator<IFeatureRenderer>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4001888")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4001889")]
        [FieldOffset(Offset = "0x18")]
        private IFeatureRenderer _003C_003E2__current;

        [Token(Token = "0x400188A")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400188B")]
        [FieldOffset(Offset = "0x28")]
        public FeatureSet _003C_003E4__this;

        [Token(Token = "0x400188C")]
        [FieldOffset(Offset = "0x30")]
        private FeatureContext featureContext;

        [Token(Token = "0x400188D")]
        [FieldOffset(Offset = "0x38")]
        public FeatureContext _003C_003E3__featureContext;

        [Token(Token = "0x400188E")]
        [FieldOffset(Offset = "0x40")]
        private List<IFeature>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x17000916")]
        IFeatureRenderer IEnumerator<IFeatureRenderer>.Current
        {
            [Token(Token = "0x60018A2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get
            {
                // Reimplemented token=0x060018A2; native variants in evidence/renderstack-feature-set-native.json.
                // Evidence: evidence/renderstack-feature-set-recovery.json.
                return _003C_003E2__current;
            }
        }

        [Token(Token = "0x17000917")]
        object IEnumerator.Current
        {
            [Token(Token = "0x60018A4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get
            {
                // Reimplemented token=0x060018A4; native variants in evidence/renderstack-feature-set-native.json.
                // Evidence: evidence/renderstack-feature-set-recovery.json.
                return _003C_003E2__current;
            }
        }

        [Token(Token = "0x600189E")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CCreateRenderers_003Ed__12(int _003C_003E1__state)
        {
            // Reimplemented token=0x0600189E; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            this._003C_003E1__state = _003C_003E1__state;
            _003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
        }

        [Token(Token = "0x600189F")]
        [Address(RVA = "0x4A77B80", Offset = "0x4A76580", VA = "0x184A77B80", Slot = "7")]
        [DebuggerHidden]
        void IDisposable.Dispose()
        {
            // Reimplemented token=0x0600189F; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            if (_003C_003E1__state == -3 || _003C_003E1__state == 1)
            {
                _003C_003Em__Finally1();
            }
        }

        [Token(Token = "0x60018A0")]
        [Address(RVA = "0x4A77C50", Offset = "0x4A76650", VA = "0x184A77C50", Slot = "8")]
        bool IEnumerator.MoveNext()
        {
            // Reimplemented token=0x060018A0; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            try
            {
                FeatureSet owner = _003C_003E4__this;
                if (_003C_003E1__state == 0)
                {
                    _003C_003E1__state = -1;
                    _003C_003E7__wrap1 = owner._features.GetEnumerator();
                }
                else if (_003C_003E1__state != 1)
                {
                    return false;
                }
                _003C_003E1__state = -3;
                while (_003C_003E7__wrap1.MoveNext())
                {
                    IFeature feature = _003C_003E7__wrap1.Current;
                    if (owner._profileMap[feature].CameraPurpose.IsValid(featureContext.CameraType))
                    {
                        IFeatureRenderer renderer = feature.CreateRenderer(featureContext);
                        if (renderer != null)
                        {
                            _003C_003E2__current = renderer;
                            _003C_003E1__state = 1;
                            return true;
                        }
                    }
                }
                _003C_003Em__Finally1();
                _003C_003E7__wrap1 = default;
                return false;
            }
            catch
            {
                ((IDisposable)this).Dispose();
                throw;
            }
        }

        [Token(Token = "0x60018A1")]
        [Address(RVA = "0x4A78010", Offset = "0x4A76A10", VA = "0x184A78010")]
        private void _003C_003Em__Finally1()
        {
            // Reimplemented token=0x060018A1; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            _003C_003E1__state = -1;
            _003C_003E7__wrap1.Dispose();
        }

        [Token(Token = "0x60018A3")]
        [Address(RVA = "0x4A78060", Offset = "0x4A76A60", VA = "0x184A78060", Slot = "10")]
        [DebuggerHidden]
        void IEnumerator.Reset()
        {
            // Reimplemented token=0x060018A3; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            throw new NotSupportedException();
        }

        [Token(Token = "0x60018A5")]
        [Address(RVA = "0x4A780A0", Offset = "0x4A76AA0", VA = "0x184A780A0", Slot = "4")]
        [DebuggerHidden]
        IEnumerator<IFeatureRenderer> IEnumerable<IFeatureRenderer>.GetEnumerator()
        {
            // Reimplemented token=0x060018A5; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            _003CCreateRenderers_003Ed__12 enumerator;
            if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
            {
                _003C_003E1__state = 0;
                enumerator = this;
            }
            else
            {
                enumerator = new _003CCreateRenderers_003Ed__12(0) { _003C_003E4__this = _003C_003E4__this };
            }
            enumerator.featureContext = _003C_003E3__featureContext;
            return enumerator;
        }

        [Token(Token = "0x60018A6")]
        [Address(RVA = "0x4A780A0", Offset = "0x4A76AA0", VA = "0x184A780A0", Slot = "5")]
        [DebuggerHidden]
        IEnumerator IEnumerable.GetEnumerator()
        {
            // Reimplemented token=0x060018A6; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            return ((IEnumerable<IFeatureRenderer>)this).GetEnumerator();
        }
    }

    [Token(Token = "0x4001885")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<IFeature> _features;

    [Token(Token = "0x4001886")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<Type, IFeature> _cache;

    [Token(Token = "0x4001887")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<IFeature, FeatureProfileBase> _profileMap;

    [Token(Token = "0x17000915")]
    public static string FeaturesName
    {
        [Token(Token = "0x6001895")]
        [Address(RVA = "0x4A76A40", Offset = "0x4A75440", VA = "0x184A76A40")]
        get
        {
            // Reimplemented token=0x06001895; native variants in evidence/renderstack-feature-set-native.json.
            // Evidence: evidence/renderstack-feature-set-recovery.json.
            return "_features";
        }
    }

    [Token(Token = "0x6001896")]
    [Address(RVA = "0x4A76A80", Offset = "0x4A75480", VA = "0x184A76A80")]
    public FeatureSet(IEnumerable<FeatureProfileBase> profiles)
    {
        // Reimplemented token=0x06001896; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        _features = new List<IFeature>();
        _cache = new Dictionary<Type, IFeature>();
        _profileMap = new Dictionary<IFeature, FeatureProfileBase>();
        foreach (FeatureProfileBase profile in profiles)
        {
            IFeature feature = profile.Create();
            _profileMap[feature] = profile;
            _features.Add(feature);
        }
    }

    [Token(Token = "0x6001897")]
    public T Get<T>()
        where T : class, IFeature
    {
        // Reimplemented token=0x06001897; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        if (_cache.TryGetValue(typeof(T), out IFeature cached))
        {
            return cached as T;
        }
        foreach (IFeature feature in _features)
        {
            if (feature is T result)
            {
                _cache.Add(typeof(T), result);
                return result;
            }
        }
        return null;
    }

    [Token(Token = "0x6001898")]
    [Address(RVA = "0x4A76F10", Offset = "0x4A75910", VA = "0x184A76F10")]
    public void Dispose()
    {
        // Reimplemented token=0x06001898; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        foreach (IFeature feature in _features)
        {
            feature.Dispose();
        }
        _features.Clear();
        _cache.Clear();
        _profileMap.Clear();
    }

    [Token(Token = "0x6001899")]
    [Address(RVA = "0x4A771A0", Offset = "0x4A75BA0", VA = "0x184A771A0")]
    public void Initialize(ICameraRegistry cameraRegistry)
    {
        // Reimplemented token=0x06001899; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        foreach (IFeature feature in _features)
        {
            feature.Initialize(this, cameraRegistry);
        }
        foreach (IFeature feature in _features)
        {
            if (feature is IRenderStackObjectHost host)
            {
                host.Collect();
            }
        }
    }

    [Token(Token = "0x600189A")]
    [Address(RVA = "0x4A77510", Offset = "0x4A75F10", VA = "0x184A77510")]
    public void FlushObjects()
    {
        // Reimplemented token=0x0600189A; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        foreach (IFeature feature in _features)
        {
            if (feature is IRenderStackObjectHost host)
            {
                host.Flush();
            }
        }
    }

    [Token(Token = "0x600189B")]
    [Address(RVA = "0x4A77690", Offset = "0x4A76090", VA = "0x184A77690")]
    public void EarlyUpdate()
    {
        // Reimplemented token=0x0600189B; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        foreach (IFeature feature in _features)
        {
            feature.EarlyUpdate();
        }
    }

    [Token(Token = "0x600189C")]
    [Address(RVA = "0x4A77880", Offset = "0x4A76280", VA = "0x184A77880")]
    public void LateUpdate()
    {
        // Reimplemented token=0x0600189C; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        foreach (IFeature feature in _features)
        {
            feature.LateUpdate();
        }
    }

    [Token(Token = "0x600189D")]
    [Address(RVA = "0x4A77A70", Offset = "0x4A76470", VA = "0x184A77A70")]
    [IteratorStateMachine(typeof(_003CCreateRenderers_003Ed__12))]
    public IEnumerable<IFeatureRenderer> CreateRenderers(FeatureContext featureContext)
    {
        // Reimplemented token=0x0600189D; native variants in evidence/renderstack-feature-set-native.json.
        // Evidence: evidence/renderstack-feature-set-recovery.json.
        return new _003CCreateRenderers_003Ed__12(-2) { _003C_003E4__this = this, _003C_003E3__featureContext = featureContext };
    }
}
