<#
.SYNOPSIS
  Converts SQLIndexManager.cfg (SQL Index Manager 1.0.x) to SQLIndexManager.UI.settings, the new format.

.DESCRIPTION
  Takes SQLIndexManager.cfg of the current folder (or the one next to this script) and makes SQLIndexManager.UI.settings there:
  the connections with their databases and passwords, and the options. The old file is not changed.
  Put the new one into the folder of the new version while the program is closed.
  Passwords are encrypted for the current Windows user: run it as the user who works with the program.

.EXAMPLE
  .\ConvertSettings.ps1
#>

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Security

$utf8 = New-Object System.Text.UTF8Encoding($false)

# The fixed key of 1.0.x (AES.cs)
function Unprotect-OldPassword([string]$value) {
  $aes = [System.Security.Cryptography.Aes]::Create()
  try {
    $aes.Key = $utf8.GetBytes('_SQLIndexManager')
    $aes.IV = [byte[]](0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF, 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF)
    $bytes = [Convert]::FromBase64String($value)
    $utf8.GetString($aes.CreateDecryptor().TransformFinalBlock($bytes, 0, $bytes.Length))
  }
  finally { $aes.Dispose() }
}

function Protect-NewPassword([string]$password) {
  $scope = [System.Security.Cryptography.DataProtectionScope]::CurrentUser
  [Convert]::ToBase64String([System.Security.Cryptography.ProtectedData]::Protect($utf8.GetBytes($password), $null, $scope))
}

# The current folder, or the one of this script when it is started from elsewhere
$folder = (Get-Location -PSProvider FileSystem).ProviderPath
if ($PSScriptRoot -and -not (Test-Path -LiteralPath (Join-Path $folder 'SQLIndexManager.cfg'))) { $folder = $PSScriptRoot }
$source = Join-Path $folder 'SQLIndexManager.cfg'
if (-not (Test-Path -LiteralPath $source -PathType Leaf)) { throw "File not found: $source" }

$target = Join-Path $folder 'SQLIndexManager.UI.settings'
if (Test-Path -LiteralPath $target) { throw "The file exists already, delete or move it first: $target" }

$xml = New-Object System.Xml.XmlDocument
$xml.Load($source)
if ($xml.DocumentElement.LocalName -ne 'GlobalSettings') { throw "Not a settings file of SQL Index Manager 1.0.x: $source" }

$values = [ordered]@{}

# Options: the names are the same
$options = $xml.SelectSingleNode('/GlobalSettings/Options')
if ($options) {
  foreach ($attribute in $options.Attributes) {
    $values["options.$($attribute.LocalName)"] = switch -CaseSensitive ($attribute.Value) { 'true' { '1' } 'false' { '0' } default { $_ } }
  }
  foreach ($name in 'IncludeSchemas', 'ExcludeSchemas', 'IncludeObject', 'ExcludeObject') {
    $values["options.$name"] = @($options.SelectNodes($name) | ForEach-Object { $_.InnerText }) -join "`n"
  }
}

# Connections, a line each: server, authentication, login, password, databases
$passwords = 0
$hosts = @(foreach ($node in $xml.SelectNodes('/GlobalSettings/Hosts')) {
  $server = $node.GetAttribute('Server')
  if (-not $server) { continue }

  $sql = $node.GetAttribute('AuthType') -eq 'Sql'
  $auth = if ($sql) { 'Sql' } else { 'Windows' }
  $user = if ($sql) { $node.GetAttribute('User') } else { '' }
  $password = ''

  if ($sql -and $node.GetAttribute('Password')) {
    try {
      $plain = Unprotect-OldPassword $node.GetAttribute('Password')
      if ($plain) {
        $password = Protect-NewPassword $plain
        $passwords++
      }
    }
    catch { Write-Warning "The password of $server cannot be read: enter it again in the program." }
  }

  $databases = @($node.SelectNodes('Databases') | ForEach-Object { $_.InnerText } | Where-Object { $_ })
  @(@($server, $auth, $user, $password) + $databases | ForEach-Object { [Uri]::EscapeDataString($_) }) -join "`t"
})
$values['connections.recent'] = $hosts -join "`n"

$lines = foreach ($key in $values.Keys) { "$key=" + [Convert]::ToBase64String($utf8.GetBytes($values[$key])) }
[System.IO.File]::WriteAllLines($target, [string[]]$lines, $utf8)

Write-Host "Connections: $($hosts.Count) (with a password: $passwords)"
Write-Host "Saved: $target"
