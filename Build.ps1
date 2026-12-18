# Windows, .NET Framework 4.8, Python 3.12 met Pillow. Sluit Nova Lite voor de lokale HTTPS-test op poort 8443.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$csc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$b="Nova.cs Auto.cs Mixer.cs Sessions.cs Glass.cs Paint.cs Headset.cs LiveMic.cs Tools.cs Hud.cs Studio.cs Remote.cs Recorder.cs Accent.cs Pairing.cs V16.cs Launch.cs Release.cs Compatibility.cs Language.cs".Split(" ")
$refs=@("/resource:English.tsv,English.tsv","/r:System.Web.Extensions.dll","/r:System.Security.dll","/r:Microsoft.CSharp.dll")
& $csc /nologo /target:winexe /win32icon:Nova.ico /optimize+ @refs /out:NovaLite.exe @b
if($LASTEXITCODE){exit 1}
function Build-Nova($name,$entry,$src){
& $csc /nologo /optimize+ @refs /out:$name.exe /main:$entry @b @src
if($LASTEXITCODE){exit 1}
& ".\$name.exe";if($LASTEXITCODE){exit 1}
}
$src=@('Validate.cs','Regression.cs','NewChecks.cs')
Build-Nova LaunchTest LaunchTest @('LaunchTest.cs')
$p=Start-Process .\NovaLite.exe -ArgumentList '--test' -WindowStyle Hidden -PassThru -Wait;if($p.ExitCode){throw 'test failed'}
Build-Nova Preview Preview ($src+'Preview.cs')
Build-Nova StudioTest RunStudio ($src+'StudioTest.cs')
Build-Nova Verify UiVerify ($src+'UITest.cs')
Build-Nova Validation Validation $src
Build-Nova ReleaseTest ReleaseTest @('ReleaseTest.cs')
python Setup.py
if($LASTEXITCODE){exit 1}
python VerifySetup.py
if($LASTEXITCODE){exit 1}
