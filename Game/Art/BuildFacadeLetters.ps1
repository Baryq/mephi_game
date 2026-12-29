# Windows PowerShell, Arial and Python 3 with shapely >= 2.1.
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
Add-Type -AssemblyName System.Drawing
$font=[Drawing.FontFamily]::new('Arial')
$lines=@('МИФИ','НАЦИОНАЛЬНЫЙ ИССЛЕДОВАТЕЛЬСКИЙ ЯДЕРНЫЙ УНИВЕРСИТЕТ')
foreach($line in $lines){
 $g=[Drawing.Drawing2D.GraphicsPath]::new()
 $g.AddString($line,$font,1,[single]500,[Drawing.PointF]::Empty,[Drawing.StringFormat]::GenericTypographic)
 $g.Flatten($null,[single]0.65)
 $pts=$g.PathPoints
 $types=$g.PathTypes
 $rows=for($i=0;$i -lt $pts.Length;$i++){"$($pts[$i].X) $($pts[$i].Y) $($types[$i])"}
 $g.Dispose()
 $rows|Set-Content "$env:TEMP/letters$($line.Length).txt" -Encoding ascii
}
@'
import shapely as s,struct,tempfile,pathlib
out=open('Assets/Resources/FacadeLetters.bytes','wb')
for n,h,y,d in [(4,2.5,16.23,.43),(50,.68,14.46,.21)]:
 paths=[]
 for line in (pathlib.Path(tempfile.gettempdir())/f'letters{n}.txt').read_text().splitlines():
  x,v,t=map(float,line.split())
  if not int(t)&7:paths.append([])
  paths[-1].append((x,v))
 shape=s.orient_polygons(s.symmetric_difference_all([s.Polygon(p) for p in paths]))
 a,b,c,e=shape.bounds
 k=min(h/(e-b),27/(c-a))
 print(n,k*(c-a),k*(e-b))
 def pt(p,z):return (((a+c)/2-p[0])*k,y+((b+e)/2-p[1])*k,80.22+z)
 face=[];sides=[]
 for poly in s.get_parts(shape):
  for tri in s.get_parts(s.constrained_delaunay_triangles(poly)):
   pts=list(s.orient_polygons(tri).exterior.coords)[:3]
   face.extend(pt(p,d) for p in pts)
   sides.extend(pt(p,0) for p in reversed(pts))
  for ring in [poly.exterior,*poly.interiors]:
   for u,v in zip(ring.coords,ring.coords[1:]):
    sides.extend([pt(u,0),pt(v,0),pt(v,d),pt(u,0),pt(v,d),pt(u,d)])
 for vertices in [face,sides]:
  out.write(struct.pack('<i',len(vertices)))
  for v in vertices:out.write(struct.pack('<fff',*v))
'@ | py -3 -X utf8 -
if($LASTEXITCODE){throw 'Facade mesh generation failed'}
}finally{Pop-Location}


