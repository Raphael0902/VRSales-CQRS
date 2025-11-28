<#
.SYNOPSIS
  Substitui/insere um cabeçalho padrão em .cs, .go e .csproj.

.NOTES
  Corrigido bug: uso incorreto de overload do Regex.Replace que causava conversão para TimeSpan.
#>

param(
    [string]$Path = "."
)

$headerBody = @'
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
'@

$cHeader = "/*`r`n$headerBody`r`n*/`r`n"
$xmlHeader = "<!--`r`n$headerBody`r`n-->`r`n"

$blockCommentsAtStart = '^\s*(?:/\*[\s\S]*?\*/\s*)+'
$xmlCommentsAtStart   = '^\s*(?:<!--[\s\S]*?-->\s*)+'
$xmlDeclPattern       = '^\s*<\?xml[\s\S]*?\?>\s*'
$shebangPattern       = '^\s*#!.*\r?\n'

$extensions = @("*.cs", "*.go", "*.ts", "*.tsx")

[int]$scanned = 0
[int]$modified = 0

Get-ChildItem -Path $Path -Recurse -Include $extensions -File | ForEach-Object {
    $file = $_.FullName
    $scanned++

    try {
        $raw = [System.IO.File]::ReadAllText($file)

        $hasBom = $false
        if ($raw.Length -gt 0 -and [int][char]$raw[0] -eq 0xFEFF) {
            $hasBom = $true
            $raw = $raw.Substring(1)
        }

        $orig = $raw

        # preserve shebang
        $shebang = ""
        $rest = $raw
        $shMatch = [regex]::Match($raw, $shebangPattern, [System.Text.RegularExpressions.RegexOptions]::Singleline)
        if ($shMatch.Success) {
            $shebang = $shMatch.Value
            $rest = $raw.Substring($shebang.Length)
        }

        $ext = $_.Extension.ToLowerInvariant()
        if ($ext -eq ".csproj") {
            # preserve xml decl if present
            $xmlDecl = ""
            $declMatch = [regex]::Match($rest, $xmlDeclPattern, [System.Text.RegularExpressions.RegexOptions]::Singleline)
            if ($declMatch.Success) {
                $xmlDecl = $declMatch.Value
                $rest = $rest.Substring($xmlDecl.Length)
            }

            if ([regex]::IsMatch($rest, $xmlCommentsAtStart, [System.Text.RegularExpressions.RegexOptions]::Singleline)) {
                # replace the whole leading XML-comment block (one match)
                $rest = [regex]::Replace($rest, $xmlCommentsAtStart, $xmlHeader, [System.Text.RegularExpressions.RegexOptions]::Singleline)
            } elseif ([regex]::IsMatch($rest, $blockCommentsAtStart, [System.Text.RegularExpressions.RegexOptions]::Singleline)) {
                # replace C-style blocks if present
                $rest = [regex]::Replace($rest, $blockCommentsAtStart, $xmlHeader, [System.Text.RegularExpressions.RegexOptions]::Singleline)
            } else {
                $rest = $xmlHeader + $rest
            }

            $new = $shebang + $xmlDecl + $rest
        } else {
            if ([regex]::IsMatch($rest, $blockCommentsAtStart, [System.Text.RegularExpressions.RegexOptions]::Singleline)) {
                $rest = [regex]::Replace($rest, $blockCommentsAtStart, $cHeader, [System.Text.RegularExpressions.RegexOptions]::Singleline)
            } else {
                $rest = $cHeader + $rest
            }

            $new = $shebang + $rest
        }

        if ($hasBom) { $new = [char]0xFEFF + $new }

        if ($new -ne $orig) {
            if ($hasBom) {
                [System.IO.File]::WriteAllText($file, $new, [System.Text.Encoding]::UTF8)
            } else {
                $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
                [System.IO.File]::WriteAllText($file, $new, $utf8NoBom)
            }
            Write-Host "Modificado: $file"
            $modified++
        } else {
            Write-Host "Sem alteração: $file"
        }

    } catch {
        Write-Warning "Erro processando $file : $_"
    }
}

Write-Host "`nScan concluído. Arquivos verificados: $scanned. Modificados: $modified."
