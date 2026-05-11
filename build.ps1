# Build script for Cloudmersive.APIClient.NET.SharePoint.VirusScan
#
# Mirrors the structure of the upstream Cloudmersive.APIClient.NET.VirusScan
# build.ps1 (build -> strong-name diagnostic -> Authenticode sign -> diagnostic
# -> pack), but adapted for this project: there is no swagger regeneration
# step and no NuGet restore step (the library has zero third-party
# dependencies).
#
# The two signing steps are optional and auto-skip when the corresponding
# tools aren't present on the machine, so the script also works on a plain
# dev box.

param(
    [string]$Configuration = 'Release',
    [string]$StrongNameKey = 'C:\CodeSigning\StrongNameKeysDotNet\StrongNameKey.snk',
    [string]$AuthenticodeSigner = 'C:\CodeSigning\sign-gcp.ps1',
    [switch]$SkipPack
)

$ErrorActionPreference = 'Stop'
$repoRoot = $PSScriptRoot
if (-not $repoRoot) { $repoRoot = (Get-Location).Path }
Set-Location -LiteralPath $repoRoot

$slnPath        = Join-Path $repoRoot 'Cloudmersive.APIClient.NET.SharePoint.VirusScan.sln'
$libCsprojPath  = Join-Path $repoRoot 'Cloudmersive.APIClient.NET.SharePoint.VirusScan\Cloudmersive.APIClient.NET.SharePoint.VirusScan.csproj'
$builtDll       = Join-Path $repoRoot "Cloudmersive.APIClient.NET.SharePoint.VirusScan\bin\$Configuration\netstandard2.0\Cloudmersive.APIClient.NET.SharePoint.VirusScan.dll"
$nupkgOutDir    = Join-Path $repoRoot 'nupkgs'

foreach ($p in @($slnPath, $libCsprojPath)) {
    if (-not (Test-Path -LiteralPath $p)) {
        throw "Required path not found: $p"
    }
}

# --- Build -------------------------------------------------------------------

$haveStrongNameKey = Test-Path -LiteralPath $StrongNameKey

if ($haveStrongNameKey) {
    Write-Host "Strong-name key found at $StrongNameKey - building with SignAssembly=true" -ForegroundColor Cyan
    dotnet build $slnPath -c $Configuration /p:SignAssembly=true /p:AssemblyOriginatorKeyFile=$StrongNameKey
} else {
    Write-Host "Strong-name key not found at $StrongNameKey - building without strong-name signing" -ForegroundColor Yellow
    dotnet build $slnPath -c $Configuration
}
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

# --- Strong-name diagnostic helper ------------------------------------------

function Test-StrongNameDiagnostic {
    param([string]$DllPath, [string]$Stage)

    Write-Host ""
    Write-Host "=== Strong-name check ($Stage) ===" -ForegroundColor Cyan
    Write-Host "DLL: $DllPath"

    $snCandidates = @()
    foreach ($root in 'C:\Program Files (x86)\Windows Kits\10\bin','C:\Program Files\Windows Kits\10\bin') {
        if (Test-Path -LiteralPath $root) {
            $snCandidates += Get-ChildItem $root -Recurse -Filter sn.exe -ErrorAction SilentlyContinue |
                Where-Object { $_.FullName -match 'NETFX 4' -and $_.FullName -match 'x64' } |
                Sort-Object FullName -Descending | Select-Object -ExpandProperty FullName
        }
    }
    foreach ($root in 'C:\Program Files (x86)\Microsoft SDKs\Windows','C:\Program Files\Microsoft SDKs\Windows') {
        if (Test-Path -LiteralPath $root) {
            $snCandidates += Get-ChildItem $root -Recurse -Filter sn.exe -ErrorAction SilentlyContinue |
                Where-Object { $_.FullName -match 'NETFX 4' -and $_.FullName -match 'x64' } |
                Sort-Object FullName -Descending | Select-Object -ExpandProperty FullName
        }
    }
    $snCandidates += (Get-Command sn.exe -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source)
    foreach ($root in 'C:\Program Files (x86)\Microsoft SDKs\Windows','C:\Program Files\Microsoft SDKs\Windows') {
        if (Test-Path -LiteralPath $root) {
            $snCandidates += Get-ChildItem $root -Recurse -Filter sn.exe -ErrorAction SilentlyContinue |
                Sort-Object FullName -Descending | Select-Object -ExpandProperty FullName
        }
    }
    $snExe = $snCandidates | Where-Object { $_ -and (Test-Path -LiteralPath $_) } | Select-Object -First 1

    try {
        $asm = [System.Reflection.AssemblyName]::GetAssemblyName((Resolve-Path $DllPath))
        $token = ($asm.GetPublicKeyToken() | ForEach-Object { $_.ToString('x2') }) -join ''
        $pubKey = $asm.GetPublicKey()
        Write-Host "PublicKeyToken : $token"
        Write-Host "PublicKey size : $($pubKey.Length) bytes (160 = typical 2048-bit RSA public key blob)"
    } catch {
        Write-Host "Could not read assembly metadata: $($_.Exception.Message)" -ForegroundColor Red
    }

    try {
        $bytes = [System.IO.File]::ReadAllBytes((Resolve-Path $DllPath))
        $peOffset = [BitConverter]::ToInt32($bytes, 0x3C)
        $optHdrOffset = $peOffset + 24
        $magic = [BitConverter]::ToUInt16($bytes, $optHdrOffset)
        $cliHdrRvaOffset = if ($magic -eq 0x20B) { $optHdrOffset + 112 + 14*8 } else { $optHdrOffset + 96 + 14*8 }
        $cliHdrRva  = [BitConverter]::ToInt32($bytes, $cliHdrRvaOffset)
        $cliHdrSize = [BitConverter]::ToInt32($bytes, $cliHdrRvaOffset + 4)

        $numSections = [BitConverter]::ToUInt16($bytes, $peOffset + 6)
        $sizeOfOptHdr = [BitConverter]::ToUInt16($bytes, $peOffset + 20)
        $sectionTableOffset = $peOffset + 24 + $sizeOfOptHdr
        function Rva2Offset {
            param([int]$Rva, [byte[]]$Bytes, [int]$SectionTableOffset, [int]$NumSections)
            for ($i = 0; $i -lt $NumSections; $i++) {
                $s = $SectionTableOffset + 40*$i
                $vSize = [BitConverter]::ToInt32($Bytes, $s + 8)
                $vAddr = [BitConverter]::ToInt32($Bytes, $s + 12)
                $rawPtr = [BitConverter]::ToInt32($Bytes, $s + 20)
                if ($Rva -ge $vAddr -and $Rva -lt ($vAddr + $vSize)) {
                    return $rawPtr + ($Rva - $vAddr)
                }
            }
            return -1
        }
        $cliHdrFileOffset = Rva2Offset $cliHdrRva $bytes $sectionTableOffset $numSections
        $snRva  = [BitConverter]::ToInt32($bytes, $cliHdrFileOffset + 32)
        $snSize = [BitConverter]::ToInt32($bytes, $cliHdrFileOffset + 36)
        $clrFlags = [BitConverter]::ToInt32($bytes, $cliHdrFileOffset + 16)
        Write-Host ("CLR flags      : 0x{0:X8}  (bit 0x8 = StrongNameSigned)" -f $clrFlags)
        Write-Host ("StrongNameSig  : RVA=0x{0:X} size={1} bytes" -f $snRva, $snSize)
        if ($snSize -gt 0) {
            $snOffset = Rva2Offset $snRva $bytes $sectionTableOffset $numSections
            $allZero = $true
            for ($i = 0; $i -lt $snSize; $i++) { if ($bytes[$snOffset + $i] -ne 0) { $allZero = $false; break } }
            if ($allZero) {
                Write-Host "Signature slot : ALL ZEROS -> assembly is DELAY-SIGNED (no real signature)" -ForegroundColor Red
            } else {
                Write-Host "Signature slot : contains non-zero data (fully signed or signature present)" -ForegroundColor Green
            }
        } else {
            Write-Host "Signature slot : NOT ALLOCATED -> assembly is not strong-named at all" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "PE header inspection failed: $($_.Exception.Message)" -ForegroundColor Yellow
    }

    if ($snExe) {
        Write-Host "Verifying with : $snExe"
        & $snExe -vf $DllPath
        Write-Host "sn.exe exit code: $LASTEXITCODE"
    } else {
        Write-Host "sn.exe not found; skipping signature verification." -ForegroundColor Yellow
    }
    Write-Host "=== end strong-name check ($Stage) ===" -ForegroundColor Cyan
    Write-Host ""
}

Test-StrongNameDiagnostic -DllPath $builtDll -Stage 'after dotnet build (pre-Authenticode)'

# --- Authenticode signing (optional) ----------------------------------------

if (Test-Path -LiteralPath $AuthenticodeSigner) {
    Write-Host "Authenticode signing $builtDll via $AuthenticodeSigner" -ForegroundColor Cyan
    & $AuthenticodeSigner $builtDll
    if ($LASTEXITCODE -ne 0) { throw "Authenticode signing failed with exit code $LASTEXITCODE" }
    Test-StrongNameDiagnostic -DllPath $builtDll -Stage 'after Authenticode signing'
} else {
    Write-Host "Authenticode signer not found at $AuthenticodeSigner - skipping signing step" -ForegroundColor Yellow
}

# --- Pack --------------------------------------------------------------------

if (-not $SkipPack) {
    Write-Host "Packing..." -ForegroundColor Cyan
    dotnet pack $libCsprojPath -c $Configuration -o $nupkgOutDir --no-build
    if ($LASTEXITCODE -ne 0) { throw "dotnet pack failed with exit code $LASTEXITCODE" }
    Write-Host "NuGet packages written to $nupkgOutDir" -ForegroundColor Green
}

Write-Host ""
Write-Host "Build complete." -ForegroundColor Green
