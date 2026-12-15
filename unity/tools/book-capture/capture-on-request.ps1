param(
    [string]$Dir = "F:\study\captures\ch01",
    [int]$Seconds = 900,
    [int]$Width = 1600,          # 0 = keep the current window size
    [int]$Height = 900,
    [string]$Title = "MMORPG-Part3",
    [switch]$Behind              # keep Unity behind the user's windows (send it back if it pops up)
)
# Watcher for BookTour.cs.
# When the editor writes <name>.req into $Dir, capture the main Unity window and write <name>.done.
# Each request is saved as <name>.png (PrintWindow: the Unity window's own content,
# even when it is behind other windows). Nothing else on the screen is captured.
# When the editor writes <name>.key (text like "W 500" or "W+D 500" or "ENTER 80",
# optionally followed by "@x,y" to click that window-relative point first, e.g. "W 500 @460,800"),
# bring Unity to the front, hold those keys for the given milliseconds, release them,
# give focus and the mouse back to the previous window, and write <name>.keydone.
# If Unity does not become the foreground window, nothing is clicked or typed (front=False).
# Used to drive Input.GetKey in Play Mode.
# With -Behind, whenever Unity takes the foreground during the first minutes (editor start,
# entering Play Mode), it is pushed to the bottom of the window stack and focus goes back to
# the window the user was using. PrintWindow still captures Unity while it is covered.
# Exits when tour.finished appears or after $Seconds.
# NOTE: keep this file ASCII-only. Windows PowerShell 5.1 reads BOM-less UTF-8 as ANSI
# and Korean comments can break parsing.

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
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
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
    // HWND_BOTTOM, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE
    public static void SendToBack(IntPtr h) { SetWindowPos(h, new IntPtr(1), 0, 0, 0, 0, 0x0013); }
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr parent, EnumProc cb, IntPtr l);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    public static string Cls(IntPtr h) { var sb = new StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
    // Smallest visible child window of 'parent' that contains screen point (x, y), even if covered.
    public static IntPtr ChildAt(IntPtr parent, int x, int y) {
        IntPtr best = IntPtr.Zero; long bestArea = long.MaxValue;
        EnumChildWindows(parent, (h, l) => {
            if (!IsWindowVisible(h)) return true;
            RECT r; GetWindowRect(h, out r);
            if (x >= r.L && x < r.R && y >= r.T && y < r.B) {
                long a = (long)(r.R - r.L) * (r.B - r.T);
                if (a < bestArea) { bestArea = a; best = h; }
            }
            return true;
        }, IntPtr.Zero);
        return best;
    }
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
    # No CopyFromScreen copy any more: when Unity is behind other windows it would grab the user's screen.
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
    # Remember what the user was looking at, so we can give it back after the keys.
    $prev = [W]::GetForegroundWindow()
    $prevPid = 0; [void][W]::GetWindowThreadProcessId($prev, [ref]$prevPid)
    $mouse = [System.Windows.Forms.Cursor]::Position
    $procId = 0; [void][W]::GetWindowThreadProcessId($h, [ref]$procId)
    [void]$shell.AppActivate([int]$procId)
    Start-Sleep -Milliseconds 400
    # SAFETY: never click or type unless Unity is really the foreground window.
    # Otherwise the keys and the click would land in whatever window the user is using.
    if ([W]::GetForegroundWindow() -ne $h) { return $false }
    if ($parts.Count -gt 2 -and $parts[2].StartsWith('@')) {
        $xy = $parts[2].Substring(1) -split ','
        $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
        [W]::Click($r.L + [int]$xy[0], $r.T + [int]$xy[1])
        Start-Sleep -Milliseconds 300
    }
    if ([W]::GetForegroundWindow() -ne $h) { [System.Windows.Forms.Cursor]::Position = $mouse; return $false }
    $front = $true
    foreach ($k in $keys) { [W]::Key((Get-VK $k), $false) }
    Start-Sleep -Milliseconds $ms
    [array]::Reverse($keys)
    foreach ($k in $keys) { [W]::Key((Get-VK $k), $true) }
    # Give focus and the mouse back right away (Unity keeps running: Run In Background is on).
    Start-Sleep -Milliseconds 150
    if ($prev -ne $h -and $prevPid -ne 0 -and $prevPid -ne $procId) { [void]$shell.AppActivate([int]$prevPid) }
    [System.Windows.Forms.Cursor]::Position = $mouse
    return $front
}

# Post key messages straight to the Unity child window under window point (x, y),
# without activating Unity. spec: "D 500 @460,800"
function Post-Keys($h, [string]$spec) {
    $parts = $spec.Trim() -split '\s+'
    $keys = $parts[0] -split '\+'
    $ms = [int]$parts[1]
    $xy = @(460, 800)
    if ($parts.Count -gt 2 -and $parts[2].StartsWith('@')) { $xy = $parts[2].Substring(1) -split ',' }
    $r = New-Object W+RECT; [void][W]::GetWindowRect($h, [ref]$r)
    $c = [W]::ChildAt($h, $r.L + [int]$xy[0], $r.T + [int]$xy[1])
    if ($c -eq [IntPtr]::Zero) { $c = $h }
    $cr = New-Object W+RECT; [void][W]::GetWindowRect($c, [ref]$cr)
    $info = "target $([W]::Cls($c)) [$($cr.L),$($cr.T),$($cr.R),$($cr.B)]"
    $t0 = Get-Date; $first = $true
    while (((Get-Date) - $t0).TotalMilliseconds -lt $ms) {
        foreach ($k in $keys) {
            $vk = Get-VK $k; $scan = [W]::MapVirtualKey([uint32]$vk, 0)
            $l = 1 + ([long]$scan -shl 16); if (-not $first) { $l += (1L -shl 30) }
            [void][W]::PostMessage($c, 0x0100, [IntPtr]$vk, [IntPtr]$l)
        }
        $first = $false
        Start-Sleep -Milliseconds 33
    }
    foreach ($k in $keys) {
        $vk = Get-VK $k; $scan = [W]::MapVirtualKey([uint32]$vk, 0)
        $l = 1 + ([long]$scan -shl 16) + (1L -shl 30) + (1L -shl 31)
        [void][W]::PostMessage($c, 0x0101, [IntPtr]$vk, [IntPtr]$l)
    }
    return $info
}

$shell = New-Object -ComObject WScript.Shell
New-Item -ItemType Directory -Force $Dir | Out-Null
$end = (Get-Date).AddSeconds($Seconds)
$sized = ($Width -le 0)
$userWin = [W]::GetForegroundWindow()
while ((Get-Date) -lt $end) {
    if ($Behind) {
        $fg = [W]::GetForegroundWindow()
        $fgPid = 0; [void][W]::GetWindowThreadProcessId($fg, [ref]$fgPid)
        $fgProc = Get-Process -Id $fgPid -ErrorAction SilentlyContinue
        if ($fgProc -and $fgProc.ProcessName -eq 'Unity') {
            [W]::SendToBack($fg)
            $uPid = 0; [void][W]::GetWindowThreadProcessId($userWin, [ref]$uPid)
            if ($uPid -ne 0) { [void]$shell.AppActivate([int]$uPid) }
            "sent unity back: $([W]::Title($fg))"
        } elseif ($fg -ne [IntPtr]::Zero) { $userWin = $fg }
    }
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
    foreach ($pr in Get-ChildItem $Dir -Filter *.post -ErrorAction SilentlyContinue) {
        $name = [IO.Path]::GetFileNameWithoutExtension($pr.Name)
        $spec = (Get-Content $pr.FullName -Raw)
        $h = Get-UnityMain
        $info = "no unity window"
        if ($h -ne [IntPtr]::Zero) { $info = Post-Keys $h $spec }
        "post $name [$($spec.Trim())] $info"
        Remove-Item $pr.FullName -Force
        Set-Content -Path (Join-Path $Dir "$name.postdone") -Value $info
    }
    if (Test-Path (Join-Path $Dir 'tour.finished')) { "tour finished"; break }
    Start-Sleep -Milliseconds 250
}
"watcher exit"
