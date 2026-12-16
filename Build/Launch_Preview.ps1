$ErrorActionPreference = 'Stop'
$buildDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $buildDir
$srcDir = Join-Path $repoRoot 'PreviewClient\src'

$files = @(
    (Join-Path $srcDir 'NativeWin32OpenGL.cs'),
    (Join-Path $srcDir 'SimData.cs'),
    (Join-Path $srcDir 'TruckSimEngine.cs'),
    (Join-Path $srcDir 'WorldRenderer3D.cs'),
    (Join-Path $srcDir 'MainForm.cs')
)

Add-Type -Path $files -ReferencedAssemblies System.dll, System.Drawing.dll, System.Windows.Forms.dll, System.Web.Extensions.dll
[TNTruckPreview.SaveStorage]::CustomSaveDir = Join-Path $buildDir 'Saves'
[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
$form = New-Object TNTruckPreview.MainForm($buildDir)
[System.Windows.Forms.Application]::Run($form)
