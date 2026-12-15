param(
    [string]$Dir = "F:\study\captures\ch01",
    [int]$Seconds = 900,
    [int]$Width = 1600,          # 0 = keep the current window size
    [int]$Height = 900,
    [string]$Title = "MMORPG-Part3"
)
# Watcher for BookTour.cs.
# When the editor writes <name>.req into $Dir, capture the main Unity window and write <name>.done.
# Each request is saved twice: <name>.png (PrintWindow, window content only)
# and <name>_screen.png (CopyFromScreen, what is on screen). Use <name>.png for posts.
# When the editor writes <name>.key (text like "W 500" or "W+D 500" or "ENTER 80",
# optionally followed by "@x,y" to click that window-relative point first, e.g. "W 500 @460,800"),
# bring Unity to the front, hold those keys for the given milliseconds, release them,
# and write <name>.keydone. Used to drive Input.GetKey in Play Mode.
# Exits when tour.finished appears or after $Seconds.
# NOTE: keep this file ASCII-only. Windows PowerShell 5.1 reads BOM-less UTF-8 as ANSI
# and Korean comments can break parsing.

Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;
public static class W {
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int hh, bool repaint);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint code, uint mapType);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, int dx, int dy, uint data, UIntPtr extra);
    public static void Click(int x, int y) {
        SetCursorPos(x, y);
        mouse_event(0x02, 0, 0, 0, UIntPtr.Zero);
        mouse_event(0x04, 0, 0, 0, UIntPtr.Zero);
    }
    // Unity's game input reads the hardware scan code, so send it together with the virtual key.
    public static void Key(int vk, bool up) {
        byte scan = (byte)MapVirtualKey((uint)vk, 0);
        keybd_event((byte)vk, scan, up ? 2u : 0u, UIntPtr.Zero);
    }
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
    public static List<IntPtr> Visible() {
        var list = new List<IntPtr>();
        EnumWindows((h, l) => { if (IsWindowVisible(h)) list.Add(h); return true; }, IntPtr.Zero);
        return list;
    }
    public static string Title(IntPtr h) { var sb = new StringBuilder(512); GetWindowText(h, sb, 512); return sb.ToString(); }
}
"@

# The largest visible window owned by a Unity process is the main editor window.
function Get-UnityMain {
    $best = [IntPtr]::Zero; $bestArea = 0
    foreach ($h in [W]::Visible()) {
        $procId = 0; [void][W]::GetWindowThreadProcessId($h, [ref]$procId)
        $p = Get-Process -Id $procId -ErrorAction SilentlyContinue
        if (-not $p -or $p.ProcessName -ne 'Unity') { continue }
        $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
        $area = ($r.R - $r.L) * ($r.B - $r.T)
        if ($area -gt $bestArea) { $best = $h; $bestArea = $area }
    }
    return $best
}

function Save-Window($h, $file) {
    $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
    $w = $r.R - $r.L; $hh = $r.B - $r.T
    $bmp = New-Object System.Drawing.Bitmap $w, $hh
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    # flag 2 = PW_RENDERFULLCONTENT, needed for the DX12 editor window
    $hdc = $g.GetHdc(); [void][W]::PrintWindow($h, $hdc, 2); $g.ReleaseHdc($hdc); $g.Dispose()
    $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
    $bmp2 = New-Object System.Drawing.Bitmap $w, $hh
    $g2 = [System.Drawing.Graphics]::FromImage($bmp2)
    $g2.CopyFromScreen($r.L, $r.T, 0, 0, $bmp2.Size); $g2.Dispose()
    $bmp2.Save(($file -replace '\.png$', '_screen.png'), [System.Drawing.Imaging.ImageFormat]::Png); $bmp2.Dispose()
}

function Get-VK([string]$k) {
    switch ($k.ToUpper()) {
        'ENTER' { return 0x0D }
        'ESC'   { return 0x1B }
        'SPACE' { return 0x20 }
        default { return [int][char]$k.ToUpper() }
    }
}

function Press-Keys($h, [string]$spec) {
    $parts = $spec.Trim() -split '\s+'
    $keys = $parts[0] -split '\+'
    $ms = [int]$parts[1]
    $procId = 0; [void][W]::GetWindowThreadProcessId($h, [ref]$procId)
    [void]$shell.AppActivate([int]$procId)
    Start-Sleep -Milliseconds 400
    if ($parts.Count -gt 2 -and $parts[2].StartsWith('@')) {
        $xy = $parts[2].Substring(1) -split ','
        $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
        [W]::Click($r.L + [int]$xy[0], $r.T + [int]$xy[1])
        Start-Sleep -Milliseconds 300
    }
    $front = ([W]::GetForegroundWindow() -eq $h)
    foreach ($k in $keys) { [W]::Key((Get-VK $k), $false) }
    Start-Sleep -Milliseconds $ms
    [array]::Reverse($keys)
    foreach ($k in $keys) { [W]::Key((Get-VK $k), $true) }
    return $front
}

$shell = New-Object -ComObject WScript.Shell
New-Item -ItemType Directory -Force $Dir | Out-Null
$end = (Get-Date).AddSeconds($Seconds)
$sized = ($Width -le 0)
while ((Get-Date) -lt $end) {
    if (-not $sized) {
        $h = Get-UnityMain
        if ($h -ne [IntPtr]::Zero -and ([W]::Title($h) -match [regex]::Escape($Title))) {
            [void][W]::ShowWindow($h, 9)   # SW_RESTORE
            [void][W]::MoveWindow($h, 40, 40, $Width, $Height, $true)
            $sized = $true
            "sized: $([W]::Title($h))"
        }
    }
    foreach ($req in Get-ChildItem $Dir -Filter *.req -ErrorAction SilentlyContinue) {
        $name = [IO.Path]::GetFileNameWithoutExtension($req.Name)
        Start-Sleep -Milliseconds 300
        $h = Get-UnityMain
        if ($h -ne [IntPtr]::Zero) { Save-Window $h (Join-Path $Dir "$name.png"); "captured $name" }
        else { "no unity window for $name" }
        Remove-Item $req.FullName -Force
        Set-Content -Path (Join-Path $Dir "$name.done") -Value "ok"
    }
    foreach ($kr in Get-ChildItem $Dir -Filter *.key -ErrorAction SilentlyContinue) {
        $name = [IO.Path]::GetFileNameWithoutExtension($kr.Name)
        $spec = (Get-Content $kr.FullName -Raw)
        $h = Get-UnityMain
        $front = $false
        if ($h -ne [IntPtr]::Zero) { $front = Press-Keys $h $spec; "keys $name [$($spec.Trim())] front=$front" }
        else { "no unity window for key $name" }
        Remove-Item $kr.FullName -Force
        Set-Content -Path (Join-Path $Dir "$name.keydone") -Value "front=$front"
    }
    if (Test-Path (Join-Path $Dir 'tour.finished')) { "tour finished"; break }
    Start-Sleep -Milliseconds 250
}
"watcher exit"
