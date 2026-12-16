param([string]$Game='C:\Program Files (x86)\Steam\steamapps\common\Kerbal Space Program')
$ErrorActionPreference='Stop'
$m="$Game\KSP_x64_Data\Managed"
$refs=@('Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.InputLegacyModule','UnityEngine.TextRenderingModule','UnityEngine.UI') |ForEach-Object {"/reference:$m\$_.dll"}
Push-Location $PSScriptRoot
try{
New-Item -ItemType Directory -Path ..\GameData\LunarEarthshine -Force | Out-Null
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:library /out:..\GameData\LunarEarthshine\LunarEarthshine.dll $refs Lighting.cs LunarEarthshine.cs
if($LASTEXITCODE){throw 'Build failed'}
}finally{Pop-Location}
