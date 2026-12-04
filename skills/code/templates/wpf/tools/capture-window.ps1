<#
.SYNOPSIS
    Captures a running WPF app's windows to PNG and audits control sizing.

.DESCRIPTION
    Two jobs, because a screenshot alone is not verification:

    1. CAPTURE - PrintWindow with PW_RENDERFULLCONTENT (2) renders from the window's
       own device context, so the window does not need to be foreground and nothing
       on top of it leaks in. CopyFromScreen is wrong here: Windows refuses to raise
       a window from a background process, so it silently captures whatever happens
       to sit at those coordinates - a different app entirely, and you may not notice.

       RTL windows carry WS_EX_LAYOUTRTL (WPF sets it for FlowDirection=RightToLeft)
       and their graphics context comes out horizontally mirrored. This script READS
       that style bit and flips only when it is set. Do not make this a manual switch:
       flipping an LTR window produces a mirrored image that reads as a real defect -
       it cost a full debugging detour once already.

    2. AUDIT - writes a .txt next to each PNG with the measured height of every input,
       combo box and button, and flags anything off the grid:
         - control height must be on the grid: small / regular / large
         - button width must not exceed the maximum (longer label -> shorten the label)
       Grid defaults are Dis / Spectrum 2 Dark (28 / 32 / 40, buttons 72 to 240).
       For a product on a different grid pass it explicitly:
         -ControlHeightSmall 30 -ControlHeight 35 -ControlHeightLarge 35 -ButtonMinWidthValue 112 -ButtonMaxWidth 112
       Deliberately exempt, and labelled as such in the report: WPF template parts
       (no AutomationId, or PART_*), fields taller than one grid row (multiline by
       design), and block buttons (twice the unified width or more - sidebar nav,
       footers). A control SHORTER than the grid is never exempt: that is the silent
       failure, because it clips Arabic marks with no other symptom on screen.
       The 46-vs-63 discrepancy was invisible to the eye and obvious in the numbers.

    Comments and messages are English only: .ps1 does not carry Arabic reliably across
    PowerShell hosts, whatever the application's own language. This file used to break
    with a ParserError on Windows PowerShell 5.1 for exactly that reason.

.PARAMETER Process
    Process name without .exe, e.g. StarterApp

.PARAMETER Out
    Output PNG path. With -Which All, each extra window gets a -2, -3 ... suffix.

.PARAMETER Which
    Main   - the main window only (default)
    Dialog - the newest visible top-level window that is NOT the main one
    All    - every visible top-level window of the process

.PARAMETER NoAudit
    Skip the sizing audit (capture only).

.EXAMPLE
    .\capture-window.ps1 -Process StarterApp -Out shot.png
    .\capture-window.ps1 -Process StarterApp -Out all.png -Which All
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Process,
    [Parameter(Mandatory)][string]$Out,
    [ValidateSet('Main', 'Dialog', 'All')][string]$Which = 'Main',
    [switch]$NoAudit,
    [double]$ControlHeightSmall = 28,
    [double]$ControlHeight = 32,
    [double]$ControlHeightLarge = 40,
    [double]$ButtonMinWidthValue = 72,
    [double]$ButtonMaxWidth = 240
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName WindowsBase

# التحجيم يُقرأ من النافذة لا من النظام: الشاشات المتعدّدة قد تختلف.
if (-not ([System.Management.Automation.PSTypeName]'SpectrumDpi').Type) {
    Add-Type -Namespace '' -Name 'SpectrumDpi' -MemberDefinition @'
[DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr hWnd);
'@
}

if (-not ('WinCapture' -as [type])) {
    Add-Type @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public class WinCapture {
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint f);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowTextW(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", SetLastError = true)] public static extern int GetWindowLongW(IntPtr h, int index);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr p);

    public delegate bool EnumProc(IntPtr h, IntPtr p);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }

    public const int  GWL_EXSTYLE      = -20;
    public const uint WS_EX_LAYOUTRTL  = 0x00400000;
    public const uint WS_EX_LAYERED    = 0x00080000;

    // Enumeration order is top-of-z-order first, so a freshly opened dialog leads.
    public static List<IntPtr> VisibleWindowsOf(uint targetPid) {
        var list = new List<IntPtr>();
        EnumWindows(delegate(IntPtr h, IntPtr p) {
            uint pid; GetWindowThreadProcessId(h, out pid);
            if (pid == targetPid && IsWindowVisible(h)) list.Add(h);
            return true;
        }, IntPtr.Zero);
        return list;
    }

    public static string TitleOf(IntPtr h) {
        var sb = new StringBuilder(512);
        GetWindowTextW(h, sb, sb.Capacity);
        return sb.ToString();
    }

    public static bool IsRtl(IntPtr h) {
        return (GetWindowLongW(h, GWL_EXSTYLE) & WS_EX_LAYOUTRTL) != 0;
    }

    // WPF windows with AllowsTransparency=True are layered windows. PrintWindow returns
    // their content already in screen orientation, so they must not be flipped.
    public static bool IsLayered(IntPtr h) {
        return (GetWindowLongW(h, GWL_EXSTYLE) & WS_EX_LAYERED) != 0;
    }
}
"@
}

# Grid constants come from the parameters above (defaults = Dis / Spectrum 2 Dark).

function Save-Window {
    param([IntPtr]$Handle, [string]$Path)

    $r = New-Object WinCapture+RECT
    [void][WinCapture]::GetWindowRect($Handle, [ref]$r)
    $w = $r.R - $r.L
    $h = $r.B - $r.T
    if ($w -le 0 -or $h -le 0) { throw "Window rect is empty: ${w}x${h}" }

    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc()
    $ok = [WinCapture]::PrintWindow($Handle, $hdc, 2)   # PW_RENDERFULLCONTENT
    $g.ReleaseHdc($hdc)
    $g.Dispose()
    if (-not $ok) { $bmp.Dispose(); throw 'PrintWindow failed.' }

    # Read the window's own layout direction. Never ask the caller to remember it.
    $rtl = [WinCapture]::IsRtl($Handle)
    $layered = [WinCapture]::IsLayered($Handle)
    if ($rtl -and -not $layered) { $bmp.RotateFlip([System.Drawing.RotateFlipType]::RotateNoneFlipX) }

    $bmp.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()

    [pscustomobject]@{ Path = $Path; Width = $w; Height = $h; Rtl = $rtl; Layered = $layered }
}

function Get-SizingAudit {
    param([IntPtr]$Handle)

    $ControlHeight = $script:ControlHeight
    $ControlHeightSmall = $script:ControlHeightSmall
    $ControlHeightLarge = $script:ControlHeightLarge
    $ButtonMaxWidth = $script:ButtonMaxWidth
    $ButtonMinWidthValue = $script:ButtonMinWidthValue

    Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes

    # معامل تحجيم هذه النافذة: القياس يقع ببكسلات الجهاز والشبكة وحدات منطقية.
    [double]$scale = 1.0
    try {
        [uint32]$dpi = [SpectrumDpi]::GetDpiForWindow($Handle)
        if ($dpi -gt 0) { $scale = [double]$dpi / 96.0 }
    } catch { $scale = 1.0 }

    $lines = New-Object System.Collections.ArrayList
    $problems = New-Object System.Collections.ArrayList

    $root = [System.Windows.Automation.AutomationElement]::FromHandle($Handle)
    if ($null -eq $root) { return @{ Lines = $lines; Problems = $problems } }

    $types = @(
        @{ Name = 'Edit';     Type = [System.Windows.Automation.ControlType]::Edit }
        @{ Name = 'ComboBox'; Type = [System.Windows.Automation.ControlType]::ComboBox }
        @{ Name = 'Button';   Type = [System.Windows.Automation.ControlType]::Button }
    )

    # Only controls the app named itself are audited. Everything else in the tree is
    # WPF template plumbing - scroll bar arrows, thumbs, popup parts - and flagging
    # those buries the real findings. An audit that cries wolf gets ignored.
    $ignoredIds = @('PageUp', 'PageDown', 'HorizontalScrollBar', 'VerticalScrollBar')

    foreach ($t in $types) {
        $cond = New-Object System.Windows.Automation.PropertyCondition (
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty), $t.Type
        $found = $root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $cond)
        $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker

        foreach ($el in $found) {
            $rect = $el.Current.BoundingRectangle
            if ($rect.Width -le 0 -or $rect.Height -le 0) { continue }   # collapsed

            $id = $el.Current.AutomationId
            if ($id -and $id.StartsWith('PART_')) { continue }
            if ($id -and ($ignoredIds -contains $id)) { continue }

            # A part of another control, not a control of its own: the Edit inside a
            # ComboBox, the Button inside a DatePicker. The old test was "has no
            # AutomationId" - but almost no ordinary control is named either, so the
            # audit silently measured only the handful of x:Named ones. On a whole
            # screen that was ONE control, and it reported "all on the grid".
            $parent = $walker.GetParent($el)
            $isPart = $false
            while ($parent -ne $null -and $parent -ne $root) {
                $pt = $parent.Current.ControlType
                if ($pt -eq [System.Windows.Automation.ControlType]::ComboBox -or
                    $pt -eq [System.Windows.Automation.ControlType]::Edit -or
                    $pt -eq [System.Windows.Automation.ControlType]::Spinner) { $isPart = $true; break }
                $parent = $walker.GetParent($parent)
            }
            if ($isPart) { continue }

            if ([string]::IsNullOrEmpty($id)) {
                $label = $el.Current.Name
                if ([string]::IsNullOrEmpty($label)) { $label = '<unnamed>' }
                if ($label.Length -gt 30) { $label = $label.Substring(0, 29) + '…' }
                $id = $label
            }

            # Device pixels -> logical units, or the grid check is wrong on any
            # display that is not at 100%.
            $rect = New-Object System.Windows.Rect (
                ([double]$rect.X / $scale), ([double]$rect.Y / $scale),
                ([double]$rect.Width / $scale), ([double]$rect.Height / $scale))

            $h = [math]::Round($rect.Height)
            $note = ''

            # An Edit taller than the grid row is a multiline field (InputMultiline):
            # its height comes from content. Only a control SHORTER than the grid is
            # reported - that is the silent one, because it clips Arabic marks with no
            # other symptom. Too tall is visible on the screenshot; too short is not.
            $isMultiline = $t.Name -ne 'Button' -and $rect.Height -gt $ControlHeightLarge

            # A button wider than two unified widths is a block button by design
            # (sidebar nav, dialog footer) - it is not sitting in a form row.
            $isBlock = $t.Name -eq 'Button' -and $rect.Width -ge ($ButtonMinWidthValue * 2)

            if ($isMultiline) { $note = '  [taller than the grid - multiline field]' }
            elseif ($isBlock) { $note = '  [block button - width not unified by design]' }

            [void]$lines.Add(('{0,-10} {1,-32} h={2,6:0.##}  w={3,7:0.##}{4}' -f $t.Name, $id, $rect.Height, $rect.Width, $note))

            if (-not $isMultiline -and -not $isBlock) {
                if ($h -ne $ControlHeight -and $h -ne $ControlHeightSmall -and $h -ne $ControlHeightLarge) {
                    [void]$problems.Add(('HEIGHT  {0} "{1}" is {2} - expected {3}, {4} or {5}' -f $t.Name, $id, $h, $ControlHeightSmall, $ControlHeight, $ControlHeightLarge))
                }
                if ($t.Name -eq 'Button' -and $rect.Width -gt ($ButtonMaxWidth + 0.5)) {
                    [void]$problems.Add(('WIDTH   Button "{0}" is {1:0.##} - over the unified {2}. Shorten the label; do not widen the button.' -f $id, $rect.Width, $ButtonMaxWidth))
                }
            }
        }
    }

    @{ Lines = $lines; Problems = $problems }
}

# ---------------------------------------------------------------- main

$proc = Get-Process -Name $Process -ErrorAction Stop
if ($proc -is [array]) { $proc = $proc[0] }

$main = $proc.MainWindowHandle
if ($main -eq [IntPtr]::Zero) { throw "No main window for '$Process' - still starting up?" }

$all = [WinCapture]::VisibleWindowsOf([uint32]$proc.Id)

switch ($Which) {
    'Main'   { $targets = @($main) }
    'Dialog' {
        $targets = @($all | Where-Object { $_ -ne $main })
        if ($targets.Count -eq 0) { throw "No dialog window is open in '$Process'." }
        $targets = @($targets[0])   # topmost of the z-order = the newest dialog
    }
    'All'    { $targets = @($all) }
}

$index = 0
foreach ($handle in $targets) {
    $index++
    $path = if ($index -eq 1) { $Out } else {
        [IO.Path]::Combine(
            [IO.Path]::GetDirectoryName($Out),
            ('{0}-{1}{2}' -f [IO.Path]::GetFileNameWithoutExtension($Out), $index, [IO.Path]::GetExtension($Out)))
    }

    $shot = Save-Window -Handle $handle -Path $path
    $title = [WinCapture]::TitleOf($handle)
    $dir = if ($shot.Rtl -and $shot.Layered) { 'RTL (layered, not flipped)' } elseif ($shot.Rtl) { 'RTL (flipped)' } else { 'LTR' }
    Write-Host ("Saved {0}  [{1}]  {2}x{3}  {4}" -f $shot.Path, $title, $shot.Width, $shot.Height, $dir)

    if ($NoAudit) { continue }

    $audit = Get-SizingAudit -Handle $handle
    $report = New-Object System.Text.StringBuilder
    [void]$report.AppendLine("window : $title")
    [void]$report.AppendLine("layout : $dir")
    [void]$report.AppendLine("grid   : small=$ControlHeightSmall control=$ControlHeight large=$ControlHeightLarge buttonMin=$ButtonMinWidthValue buttonMax=$ButtonMaxWidth")
    [void]$report.AppendLine()
    foreach ($l in $audit.Lines) { [void]$report.AppendLine($l) }
    [void]$report.AppendLine()

    if ($audit.Problems.Count -eq 0) {
        [void]$report.AppendLine('OK - every control sits on the grid.')
    } else {
        [void]$report.AppendLine("$($audit.Problems.Count) problem(s):")
        foreach ($p in $audit.Problems) {
            [void]$report.AppendLine("  $p")
            Write-Warning $p
        }
    }

    $txt = [IO.Path]::ChangeExtension($path, '.txt')
    [IO.File]::WriteAllText($txt, $report.ToString(), [Text.Encoding]::UTF8)
    Write-Host "Audit  $txt"
}
