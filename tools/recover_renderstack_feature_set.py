"""Publish the native-backed FeatureSet and feature default/factory closure."""
from pathlib import Path
import argparse
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-feature-set-native.json'
PROOF='evidence/renderstack-feature-set-recovery.json'
SOURCES={'FeatureSet':'RenderStackStructure/Core/FeatureSet.cs','IFeature':'RenderStackStructure/Core/IFeature.cs','FeatureProfileBase':'RenderStackStructure/Data/FeatureProfileBase.cs'}
BODIES={
0x1867:('FeatureProfileBase','''T profile = ScriptableObject.CreateInstance<T>();
profile._cameraPurpose = cameraPurpose;
return profile;'''),
0x1868:('FeatureProfileBase',''),
0x18AB:('IFeature',''),
0x1895:('FeatureSet','return "_features";'),
0x1896:('FeatureSet','''_features = new List<IFeature>();
_cache = new Dictionary<Type, IFeature>();
_profileMap = new Dictionary<IFeature, FeatureProfileBase>();
foreach (FeatureProfileBase profile in profiles)
{
    IFeature feature = profile.Create();
    _profileMap[feature] = profile;
    _features.Add(feature);
}'''),
0x1897:('FeatureSet','''if (_cache.TryGetValue(typeof(T), out IFeature cached))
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
return null;'''),
0x1898:('FeatureSet','''foreach (IFeature feature in _features)
{
    feature.Dispose();
}
_features.Clear();
_cache.Clear();
_profileMap.Clear();'''),
0x1899:('FeatureSet','''foreach (IFeature feature in _features)
{
    feature.Initialize(this, cameraRegistry);
}
foreach (IFeature feature in _features)
{
    if (feature is IRenderStackObjectHost host)
    {
        host.Collect();
    }
}'''),
0x189A:('FeatureSet','''foreach (IFeature feature in _features)
{
    if (feature is IRenderStackObjectHost host)
    {
        host.Flush();
    }
}'''),
0x189B:('FeatureSet','''foreach (IFeature feature in _features)
{
    feature.EarlyUpdate();
}'''),
0x189C:('FeatureSet','''foreach (IFeature feature in _features)
{
    feature.LateUpdate();
}'''),
0x189D:('FeatureSet','''return new _003CCreateRenderers_003Ed__12(-2)
{
    _003C_003E4__this = this,
    _003C_003E3__featureContext = featureContext
};'''),
0x189E:('FeatureSet','''this._003C_003E1__state = _003C_003E1__state;
_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;'''),
0x189F:('FeatureSet','''if (_003C_003E1__state == -3 || _003C_003E1__state == 1)
{
    _003C_003Em__Finally1();
}'''),
0x18A0:('FeatureSet','''try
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
}'''),
0x18A1:('FeatureSet','''_003C_003E1__state = -1;
_003C_003E7__wrap1.Dispose();'''),
0x18A2:('FeatureSet','return _003C_003E2__current;'),
0x18A3:('FeatureSet','throw new NotSupportedException();'),
0x18A4:('FeatureSet','return _003C_003E2__current;'),
0x18A5:('FeatureSet','''_003CCreateRenderers_003Ed__12 enumerator;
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
return enumerator;'''),
0x18A6:('FeatureSet','return ((IEnumerable<IFeatureRenderer>)this).GetEnumerator();'),
}
SIGNATURES={
 'private IFeatureRenderer System_002ECollections_002EGeneric_002EIEnumerator_003CRenderStackStructure_002ECore_002EIFeatureRenderer_003E_002ECurrent':'IFeatureRenderer IEnumerator<IFeatureRenderer>.Current',
 'private object System_002ECollections_002EIEnumerator_002ECurrent':'object IEnumerator.Current',
 'private void System_002EIDisposable_002EDispose()':'void IDisposable.Dispose()',
 'private bool MoveNext()':'bool IEnumerator.MoveNext()',
 'private void System_002ECollections_002EIEnumerator_002EReset()':'void IEnumerator.Reset()',
 'private IEnumerator<IFeatureRenderer> System_002ECollections_002EGeneric_002EIEnumerable_003CRenderStackStructure_002ECore_002EIFeatureRenderer_003E_002EGetEnumerator()':'IEnumerator<IFeatureRenderer> IEnumerable<IFeatureRenderer>.GetEnumerator()',
 'private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()':'IEnumerator IEnumerable.GetEnumerator()',
}

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;text=texts[name];_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith('get')else'        '
        if name=='FeatureSet'and rid>=0x189E:indent+='    '
        comments=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'
        content=comments+('\n'+body if body else '')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    for old,new in SIGNATURES.items():texts['FeatureSet']=texts['FeatureSet'].replace(old,new)
    for name,text in texts.items():
        text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',f'// REIMPLEMENTED GAME SOURCE. Native-backed feature collection/iterator and default behavior.\n// Evidence: {PROOF}.')
        if name=='FeatureProfileBase':text=text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.',f'// REIMPLEMENTED GAME SOURCE. Native-backed feature profile factory with retained reviewed leaf.\n// Evidence: {PROOF}; evidence/renderstack-leaf-accessors-recovery.json.')
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(f'{len(BODIES)} supported new methods; apply={args.apply}')
if __name__=='__main__':main()
