"""Publish native-backed RenderStack instance, behavior and setup lifecycle bodies."""
from pathlib import Path
import argparse
from recover_renderstack_volumes import member_body
ROOT=Path(__file__).resolve().parents[1]
NATIVE='evidence/renderstack-lifecycle-native.json'
PROOF='evidence/renderstack-lifecycle-recovery.json'
SOURCES={name:'RenderStackStructure/Core/'+name+'.cs'for name in ['RenderStackInstance','RenderStackBehavior','RenderStackSetup']}
BODIES={
0x1948:('RenderStackBehavior','return _renderStack?.GetImageEffect<T>(_cameraType);'),
0x1949:('RenderStackBehavior','return _renderStack?.GetFeature<T>();'),
0x194A:('RenderStackBehavior','''Initialize();
Camera camera = _camera;
RenderStackStructure.Data.CameraType cameraType = _cameraType;
EmptyPresenter presenter = new EmptyPresenter(camera);
_renderStack.RegisterCamera(new CameraInfo(camera, cameraType, presenter));'''),
0x194B:('RenderStackBehavior','Deinitialize();'),
0x194C:('RenderStackBehavior','_renderStack?.EarlyUpdate();'),
0x194D:('RenderStackBehavior','_renderStack?.LateUpdate();'),
0x194E:('RenderStackBehavior','''if (_renderStack != null)
{
    throw new InvalidOperationException("RenderStackBehavior is already initialized");
}
_renderStack = new RenderStack(Profile, null);'''),
0x194F:('RenderStackBehavior','''RenderStack current = _renderStack;
_renderStack = null;
current?.Dispose();'''),
0x1950:('RenderStackBehavior',''),
0x1951:('RenderStackInstance','return _instance;'),
0x1952:('RenderStackInstance','''Action current = m_Changed;
Action previous;
do
{
    previous = current;
    Action combined = (Action)Delegate.Combine(previous, value);
    current = Interlocked.CompareExchange(ref m_Changed, combined, previous);
}
while (!ReferenceEquals(current, previous));'''),
0x1953:('RenderStackInstance','''Action current = m_Changed;
Action previous;
do
{
    previous = current;
    Action removed = (Action)Delegate.Remove(previous, value);
    current = Interlocked.CompareExchange(ref m_Changed, removed, previous);
}
while (!ReferenceEquals(current, previous));'''),
0x1954:('RenderStackInstance','return _instance != null;'),
0x1955:('RenderStackInstance','return _instance?.VolumeSystem;'),
0x1956:('RenderStackInstance','return _instance?.FindRenderer(cameraType);'),
0x1957:('RenderStackInstance','''if (_instance != null)
{
    throw new InvalidOperationException("RenderStackInstance is already initialized");
}
if (!profile)
{
    throw new ArgumentNullException(nameof(profile));
}
if (volumeSystem == null)
{
    throw new ArgumentNullException(nameof(volumeSystem));
}
RenderStackVolume[] volumes = UnityEngine.Object.FindObjectsByType<RenderStackVolume>(
    FindObjectsInactive.Exclude,
    FindObjectsSortMode.InstanceID
);
RenderStack instance = new RenderStack(profile, volumeSystem);
try
{
    foreach (RenderStackVolume volume in volumes)
    {
        volume.Register(volumeSystem);
    }
    volumeSystem.Update();
}
catch
{
    instance.Dispose();
    throw;
}
_instance = instance;
NotifyChanged();'''),
0x1958:('RenderStackInstance','''RenderStack current = _instance;
if (current == null)
{
    return;
}
_instance = null;
try
{
    NotifyChanged();
}
finally
{
    current.Dispose();
}'''),
0x1959:('RenderStackInstance','''RenderStack current = _instance;
_instance = null;
current?.UnsubscribeCameraEvents();
return current;'''),
0x195A:('RenderStackInstance','''_instance = renderStack;
renderStack?.SubscribeCameraEvents();'''),
0x195B:('RenderStackInstance','_instance?.SetAntialiasing(settings);'),
0x195C:('RenderStackInstance','_instance?.SetAntialiasingForTargetCamera(cameraType, settings);'),
0x195D:('RenderStackInstance','_instance?.SetUpscaler(settings);'),
0x195E:('RenderStackInstance','_instance?.SetUpscalerForTargetCamera(cameraType, settings);'),
0x195F:('RenderStackInstance','_instance?.SetTemporalShaderKeywordsForTargetCamera(cameraType, taaEnabled, dlssEnabled);'),
0x1960:('RenderStackInstance','_instance?.EarlyUpdate();'),
0x1961:('RenderStackInstance','_instance?.LateUpdate();'),
0x1962:('RenderStackInstance','return _instance?.GetFeature<T>();'),
0x1963:('RenderStackInstance','''RenderStack current = _instance;
if (current != null)
{
    current.RegisterCamera(cameraInfo);
    NotifyChanged();
}'''),
0x1964:('RenderStackInstance','''if (_instance?.UnregisterCamera(cameraType) == true)
{
    NotifyChanged();
}'''),
0x1965:('RenderStackInstance','return _instance?.GetImageEffect<TImageEffect>(cameraType);'),
0x1966:('RenderStackInstance','return _instance?.GetImageEffect(cameraType, imageEffectType);'),
0x1967:('RenderStackInstance','''try
{
    m_Changed?.Invoke();
}
catch (Exception error)
{
    Debug.LogException(error);
}'''),
0x1974:('RenderStackSetup',''),
}


def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()}
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;text=texts[name];_,start,end=member_body(text,token)
        indent='            'if text[:start].rstrip().endswith(('get','add','remove'))else'        '
        comments=f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.'
        content=comments+('\n'+body if body else '')
        texts[name]=text[:start]+'{\n'+'\n'.join(indent+line for line in content.splitlines())+'\n'+indent[:-4]+'}'+text[end:]
    if 'using System.Threading;'not in texts['RenderStackInstance']:texts['RenderStackInstance']=texts['RenderStackInstance'].replace('using System.Runtime.CompilerServices;','using System.Runtime.CompilerServices;\nusing System.Threading;')
    if 'using UnityEngine;'not in texts['RenderStackInstance']:texts['RenderStackInstance']=texts['RenderStackInstance'].replace('using RenderStackStructure.Volumes;','using RenderStackStructure.Volumes;\nusing UnityEngine;')
    for name,text in texts.items():
        text=text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.',f'// REIMPLEMENTED GAME SOURCE. Native-backed lifecycle and forwarding behavior.\n// Evidence: {PROOF}.')
        if name=='RenderStackSetup':text=text.replace('// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.\n// Evidence: evidence/renderstack-leaf-accessors-recovery.json.',f'// REIMPLEMENTED GAME SOURCE. Native-backed setup constructor with retained reviewed leaf.\n// Evidence: {PROOF}; evidence/renderstack-leaf-accessors-recovery.json.')
        if args.apply:(ROOT/'src/RenderStack'/SOURCES[name]).write_text(text.rstrip()+'\n',encoding='utf-8',newline='\n')
    print(f'{len(BODIES)} supported new methods; apply={args.apply}')


if __name__=='__main__':main()
