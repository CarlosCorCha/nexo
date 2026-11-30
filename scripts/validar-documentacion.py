"""Comprueba los enlaces y las fuentes canónicas sin generar ni sustituir evidencias."""
from pathlib import Path
from urllib.parse import urlsplit,unquote
import json,re,hashlib,unicodedata,sys
ROOT=Path(__file__).resolve().parents[1]
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def anchors(p):
    out=set();counts={};fenced=False
    for line in p.read_text(encoding='utf-8-sig').splitlines():
        out.update(re.findall(r'<a\s+id="([^"]+)"',line))
        if line.startswith(('```','~~~')):fenced=not fenced;continue
        if fenced:continue
        m=re.match(r'^#{1,6}\s+(.+?)\s*#*$',line)
        if not m:continue
        title=re.sub(r'[^\w\- ]','',unicodedata.normalize('NFC',m[1]).lower()).replace(' ','-')
        n=counts.get(title,0);counts[title]=n+1;out.add(title if n==0 else title+'-'+str(n))
    return out
def main():
    errors=[];checked=0
    files=[ROOT/'README.md',ROOT/'soporte/README.md']+list((ROOT/'docs').rglob('*.md'))
    for p in files:
        for line in p.read_text(encoding='utf-8-sig').splitlines():
            for value in re.findall(r'\]\(([^)]+)\)',line):
                uri=urlsplit(value.strip('<>'));fragment=unquote(uri.fragment)
                if uri.scheme:
                    prefix='/CarlosCorCha/nexo/blob/main/'
                    if uri.netloc!='github.com' or not uri.path.startswith(prefix):continue
                    target=ROOT/unquote(uri.path[len(prefix):])
                else:
                    if value.startswith(('mailto:','data:')):continue
                    target=(p.parent/unquote(uri.path)).resolve() if uri.path else p
                checked+=1
                if not target.is_file():errors.append((str(p.relative_to(ROOT)),value,'archivo inexistente'));continue
                if fragment and target.suffix=='.md' and fragment not in anchors(target):errors.append((str(p.relative_to(ROOT)),value,'sección inexistente'))
    canonical=ROOT/'soporte/planificacion/reestimacion-02.json'
    expected=hashlib.sha256(canonical.read_bytes()).hexdigest()
    for file,key in [('soporte/planificacion/iteracion-02.json','reestimacion'),('soporte/planificacion/cierre-01.json','reestimacion_siguiente_iteracion'),('soporte/evidencias/entrega-20261130/revision-final.json','reestimacion')]:
        p=ROOT/file;ref=read(p)[key]
        if (p.parent/ref['ruta']).resolve()!=canonical.resolve() or ref['sha256']!=expected:errors.append((file,ref['ruta'],'referencia canónica o huella incorrecta'))
    plan=read(ROOT/'soporte/planificacion/iteracion-02.json')
    if len(plan['elementos'])!=7 or sum(t['horas'] for i in plan['elementos'] for t in i['tareas'])!=32:errors.append(('iteracion-02','selección','estimación o selección incoherentes'))
    if errors:
        print(json.dumps({'errores':errors},ensure_ascii=False,indent=2));return 1
    print(json.dumps({'resultado':'Correcto','enlaces_comprobados':checked,'fuente_canonica_reestimacion':True,'horas_previstas_segunda_iteracion':32},ensure_ascii=False));return 0
if __name__=='__main__':sys.exit(main())
