import msilib as m,os
from msilib import schema,sequence
from PIL import Image
out='NovaLite-1.1.0.msi'
db=m.init_database(out,schema,'Nova Lite','{04BC38A2-20AF-420F-A219-770533F18DB6}','1.1.0','Nova Lite')
def add(t,*rows):m.add_data(db,t,list(rows))
summary=db.GetSummaryInformation(5)
summary.SetProperty(m.PID_WORDCOUNT,10)
summary.SetProperty(m.PID_TEMPLATE,'Intel;1033')
summary.Persist()
up='{2EB6467E-B598-498E-BA2B-F4FACE2FBF88}'
add('Property',('UpgradeCode',up),('ARPPRODUCTICON','Nova.ico'),('ARPNOMODIFY','1'),('DefaultUIFont','Normal'),('SecureCustomProperties','PRIOR;NEWER'))
add('Upgrade',(up,None,'1.1.0',None,1,None,'PRIOR'),(up,'1.1.0',None,None,2,None,'NEWER'))
add('LaunchCondition',('NOT NEWER','Er is al een nieuwere versie van Nova Lite.'))
for table in ['InstallUISequence','InstallExecuteSequence']:
 for a,c,i in getattr(sequence,table):
  if i<0:continue
  if a=='LaunchConditions':i=450
  if a=='RemoveExistingProducts':i=1501
  add(table,(a,c,i))
add('Directory',('TARGETDIR',None,'SourceDir'),('LocalAppDataFolder','TARGETDIR','.'),('Apps','LocalAppDataFolder','Programs'),('APPDIR','Apps','NovaLite'),('StartupFolder','TARGETDIR','.'),('DesktopFolder','TARGETDIR','.'),('ProgramMenuFolder','TARGETDIR','.'))
add('Feature',('Nova',None,'Nova Lite',None,1,1,'APPDIR',0))
add('Component',('Main','{B00ED5CA-4ABC-4420-A2B5-72C50296944D}','APPDIR',4,None,'Installed'))
add('Registry',('Installed',1,r'Software\NovaLite','InstallDir','[APPDIR]','Main'))
add('FeatureComponents',('Nova','Main'))
# Only remove the application-specific Startup shortcut on a full uninstall.
# A major upgrade must preserve its existing delay and opt-in.
add('CustomAction',('LoginDir',51,'NovaLoginFolder','[APPDIR]'),('CleanupLogin',51,'NovaLoginFolder','[StartupFolder]'))
add('InstallExecuteSequence',('LoginDir',None,1511),('CleanupLogin','REMOVE~="ALL" AND NOT UPGRADINGPRODUCTCODE',1512))
add('RemoveFile',('LoginShortcut','Main','NOVALG~1.LNK|NovaLite-Login.lnk','NovaLoginFolder',2))
add('Icon',('Nova.ico',m.Binary('Nova.ico')))
cab=m.CAB('Nova.cab')
for fn,key,ver in [('NovaLite.exe','NovaExe','1.1.0.0'),('Leesmij.txt','Guide',None)]:
 i,_=cab.append(fn,fn,key)
 add('File',(key,'Main',fn,os.stat(fn).st_size,ver,None,512,i))
for dest in ['DesktopFolder','ProgramMenuFolder']:
 add('Shortcut',('Link'+dest,dest,'NovaLite|Nova Lite','Main','[#NovaExe]',None,'Nova Lite',None,'Nova.ico',0,1,'APPDIR'))
add('TextStyle',('Normal','Segoe UI',9,0,0),('Title','Segoe UI',15,0,1))
Image.open('Intro.png').convert('RGB').resize((240,145)).save('Welcome.bmp')
add('Binary',('Brand',m.Binary('Welcome.bmp')))
for name,cond,seq,button,title,desc in [
 ('Welcome','NOT Installed',1250,'Installeren / Install','Nova Lite 1.1.0','Sluit Nova Lite af via het systeemvak.\r\n\r\nExit Nova Lite from the system tray before installing.'),
 ('Maintenance','Installed AND NOT REMOVE',1251,'Herstellen / Repair','Nova Lite 1.1.0','Installeer Nova Lite opnieuw.\r\n\r\nReinstall Nova Lite to repair the app.'),
 ('Ready','NOT REMOVE',-1,'Sluiten / Close','Gereed / Ready','Open Nova Lite via het startmenu.\r\n\r\nOpen Nova Lite from the Start menu.')]:
 d=m.Dialog(db,name,50,50,340,143,3,'Nova Lite 1.1.0','Next','Next','Cancel' if seq>0 else 'Next')
 d.control('Art','Bitmap',10,12,126,76,3,None,'Brand',None,None)
 d.text('Headline',146,17,190,25,3,r'{\Title}'+title)
 d.text('Detail',146,46,182,55,3,desc)
 b=d.pushbutton('Next',222,110,106,22,3,button,'Cancel' if seq>0 else 'Next')
 if name=='Maintenance':
  b.event('[REINSTALL]','ALL','1',1)
  b.event('[REINSTALLMODE]','vomus','1',2)
 b.event('EndDialog','Return','1',3)
 if seq>0:d.pushbutton('Cancel',107,110,106,22,3,'Annuleren / Cancel','Next').event('EndDialog','Exit')
 add('InstallUISequence',(name,cond,seq))
cab.commit(db)
db.Commit()
