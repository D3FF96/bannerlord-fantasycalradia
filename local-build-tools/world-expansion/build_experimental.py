"""Build a local-only manual-test package without pretending to bake navigation."""
from pathlib import Path
import hashlib
import json
import math
import shutil
import zipfile
import xml.etree.ElementTree as E

ROOT = Path(__file__).resolve().parent
GAME = Path(r'D:\Games\Mount & Blade II Bannerlord')
MODULE = 'FantasyCalradiaSouthAserai'
DRAFT_MODULE = MODULE
VERSION = '0.1.0-test1'
DISPLAY_NAME = 'Fantasy Calradia - South Aserai TEST 1'
ARCHIVE_STEM = 'FantasyCalradia-SouthAserai'
REPORT_NAME = 'experimental-validation.json'
DEST = ROOT / 'experimental' / 'Modules' / MODULE

def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()

def subtree(node):
    tail=node.tail
    node.tail=None
    data=E.tostring(node)
    node.tail=tail
    return data

def main():
    source = GAME / 'Modules/WarSailsExpanded'
    assert E.parse(source/'SubModule.xml').find('Version').get('value')=='v0.12.10'
    assert E.parse(GAME/'Modules/NavalDLC/SubModule.xml').find('Version').get('value')=='v1.3.7'
    assert 'PC@v1.5.7' in (GAME/'package_info.txt').read_text()
    draft = ROOT/'authoring'/DRAFT_MODULE
    for f in sorted(draft.rglob('*.xml')):
        out=DEST/f.relative_to(draft); out.parent.mkdir(parents=True,exist_ok=True)
        shutil.copyfile(f,out)
    manifest=E.parse(DEST/'SubModule.xml')
    manifest.find('Name').set('value',DISPLAY_NAME)
    manifest.find('Id').set('value',MODULE)
    manifest.find('Version').set('value','v0.1.0')
    manifest.write(DEST/'SubModule.xml',encoding='utf-8',xml_declaration=True)
    fragments=E.parse(ROOT/'authoring/map-entities.fragment.xml').getroot()
    scene_file=source/'SceneObj/Main_map/scene.xscene'
    original_bytes=scene_file.read_bytes()
    original=E.fromstring(original_bytes)
    assert len(fragments)==3
    existing=original.find('entities')
    existing_names={x.get('name') for x in existing}
    assert all(x.get('name') not in existing_names for x in fragments)
    for f in sorted((source/'SceneObj/Main_map').rglob('*')):
        if not f.is_file() or f.name.startswith('__folder_') or 'ShaderCache' in f.parts:
            continue
        out=DEST/f.relative_to(source); out.parent.mkdir(parents=True,exist_ok=True)
        if f==scene_file:
            closing=b'</entities>'
            assert original_bytes.count(closing)==1
            added=b'\n'+b'\n'.join(E.tostring(x,encoding='utf-8') for x in fragments)
            out.write_bytes(original_bytes.replace(closing,added+closing,1))
        else:
            shutil.copyfile(f,out)
    final=E.parse(DEST/'SceneObj/Main_map/scene.xscene').getroot()
    assert len(final.find('entities'))==len(existing)+3
    # Existing entities and all scene sections are preserved, including duplicate
    # root names in the source; do not collapse the scene through a dict by name.
    for old,new in zip(existing, list(final.find('entities'))[:len(existing)]):
        assert subtree(old)==subtree(new)
    for old,new in zip(original,final):
        if old.tag!='entities': assert E.tostring(old)==E.tostring(new)
    settlements=E.parse(DEST/'ModuleData/fc_south_aserai.xml').getroot()
    gate_checks=[]
    for s in settlements:
        matches=final.findall("./entities/game_entity[@name='%s']"%s.get('id'))
        assert len(matches)==1
        tr=matches[0].find('transform')
        xyz=list(map(float,tr.get('position').split(',')))
        assert xyz[:2]==[float(s.get('posX')),float(s.get('posY'))]
        if s.get('gate_posX'):
            gate=matches[0].find(".//game_entity[@name='town_gate']/transform")
            local=list(map(float,gate.get('position').split(',')))
            rotation=list(map(float,tr.get('rotation_euler','0,0,0').split(',')))
            scale=list(map(float,tr.get('scale','1,1,1').split(',')))
            assert abs(rotation[0])<1e-5 and abs(rotation[1])<1e-5
            a=rotation[2]; x,y=local[0]*scale[0],local[1]*scale[1]
            wx=xyz[0]+x*math.cos(a)-y*math.sin(a)
            wy=xyz[1]+x*math.sin(a)+y*math.cos(a)
            assert math.hypot(wx-float(s.get('gate_posX')),wy-float(s.get('gate_posY')))<0.001
            gate_checks.append({'id':s.get('id'),'world_xy':[wx,wy]})
    assets={str(p.relative_to(DEST)):digest(p) for p in (DEST/'SceneObj/Main_map').rglob('*')
            if p.is_file() and p.name!='scene.xscene'}
    for rel,h in assets.items(): assert digest(source/rel)==h
    archive=ROOT.parent/f'{ARCHIVE_STEM}-{VERSION}.zip'
    files=sorted(p for p in DEST.rglob('*') if p.is_file())
    assert not any('DistanceCaches' in p.parts for p in files)
    with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for p in files:
            name=p.relative_to(ROOT/'experimental').as_posix()
            info=zipfile.ZipInfo(name,(2026,11,26,0,0,0));info.compress_type=zipfile.ZIP_DEFLATED
            z.writestr(info,p.read_bytes())
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert len(z.namelist())==len(files)==len(set(z.namelist()))
        for p in files:
            name=p.relative_to(ROOT/'experimental').as_posix()
            assert name.startswith('Modules/'+MODULE+'/') and '..' not in name.split('/')
            assert z.read(name)==p.read_bytes()
            if p.suffix in ('.xml','.xscene'): E.fromstring(z.read(name))
    report={'status':'EXPERIMENTAL_MANUAL_TEST_ONLY','version':VERSION,
            'archive':str(archive),'zip_crc_and_content':'PASS','zip_sha256':digest(archive),
            'files':{p.relative_to(DEST).as_posix():digest(p) for p in files},
            'original_map_scene_sha256':digest(scene_file),
            'new_settlements':3,'original_root_entities':len(existing),
            'new_root_entities':len(final.find('entities')),
            'existing_entities_and_scene_sections_preserved':True,'gate_transform_checks':gate_checks,
            'source_map_binary_assets_unchanged':assets,
            'distance_caches':'NOT_REBUILT; no cache shipped by this module. WSE caches remain installed; runtime fallback or failure is unverified.',
            'terrain_height':'UNVERIFIED donor Z placeholders',
            'navigation':'Existing WSE navmesh retained; new positions and routes unverified',
            'game_test':'USER_WILL_RUN','deployment':'NOT_ATTEMPTED'}
    (ROOT/REPORT_NAME).write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    archive.with_suffix('.zip.sha256').write_text(digest(archive)+'  '+archive.name+'\n',encoding='ascii')
    print(json.dumps({k:v for k,v in report.items() if k not in ('files','source_map_binary_assets_unchanged')},indent=2))

if __name__=='__main__': main()
