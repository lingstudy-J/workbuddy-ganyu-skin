@echo off
setlocal
pushd "%~dp0" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /optimize+ /target:winexe /out:CloudNap.exe /win32icon:cloud.ico /r:System.dll /r:System.Core.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:cloud.css,css /resource:panel.js,panel /resource:cloudnap.png,original /r:System.IO.Compression.dll /resource:direct.js,direct Direct.cs Skin.cs Live.cs Window.cs Updates.cs
set "code=%errorlevel%"
popd
exit /b %code%
