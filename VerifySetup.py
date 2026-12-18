from pathlib import Path
import msilib as m,ctypes as ct,subprocess,tempfile
name='NovaLite-1.1.0.msi'
db=m.OpenDatabase(name,m.MSIDBOPEN_READONLY)
def rows(sql,n):
 view=db.OpenView(sql)
 view.Execute(None)
 result=[]
 while True:
  r=view.Fetch()
  if not r:break
  result.append([r.GetString(j+1) for j in range(n)])
 return result
props=dict(rows('SELECT Property, Value FROM Property',2))
assert props['ProductVersion']=='1.1.0' and props['ProductCode']!='{D53637FD-6B4A-40D3-87AF-19BA264EB3B8}'
assert props['UpgradeCode']=='{2EB6467E-B598-498E-BA2B-F4FACE2FBF88}'
assert ['1.1.0','PRIOR'] in rows('SELECT VersionMax,ActionProperty FROM Upgrade',2)
assert len(rows('SELECT Shortcut FROM Shortcut',1))==2
assert ['CleanupLogin','REMOVE~="ALL" AND NOT UPGRADINGPRODUCTCODE'] in rows('SELECT Action,Condition FROM InstallExecuteSequence',2)
print('OK upgrade, shortcuts, uninstall condition')
w=ct.windll.msi
w.MsiSetInternalUI(2,None)
h=ct.c_uint()
def ok(i):assert i==0,i
ok(w.MsiOpenPackageExW(str(Path(name).resolve()),1,ct.byref(h)))
try:
 for action in ['CostInitialize','FileCost','CostFinalize']:
  ok(w.MsiDoActionW(h,action))
 b=ct.create_unicode_buffer(512)
 ok(w.MsiGetTargetPathW(h,'APPDIR',b,ct.byref(ct.c_uint(512))))
 assert b.value.rstrip('\\').endswith(r'\Programs\NovaLite')
 print('OK Windows Installer path resolution')
finally:w.MsiCloseHandle(h)
hd=ct.c_uint();view=ct.c_uint();row=ct.c_uint()
ok(w.MsiOpenDatabaseW(str(Path(name).resolve()),None,ct.byref(hd)))
try:
 ok(w.MsiDatabaseOpenViewW(hd,"SELECT "+chr(96)+"Data"+chr(96)+" FROM "+chr(96)+"_Streams"+chr(96)+" WHERE "+chr(96)+"Name"+chr(96)+"='Nova.cab'",ct.byref(view)))
 ok(w.MsiViewExecute(view,0));ok(w.MsiViewFetch(view,ct.byref(row)))
 with tempfile.TemporaryDirectory() as d:
  cab=Path(d)/'archive.cab'
  with cab.open('wb') as f:
   while True:
    buf=ct.create_string_buffer(16384);size=ct.c_uint(16384)
    ok(w.MsiRecordReadStream(row,1,buf,ct.byref(size)))
    f.write(buf.raw[:size.value])
    if size.value<16384:break
  subprocess.run(['expand.exe',str(cab),'-F:*',d],check=True,capture_output=True)
  for key,file in [('NovaExe','NovaLite.exe'),('Guide','Leesmij.txt')]:
   assert (Path(d)/key).read_bytes()==Path(file).read_bytes()
 print('OK MSI contents match executable and guide')
finally:
 for handle in (row,view,hd):w.MsiCloseHandle(handle)
