Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

baseDir = fso.GetParentFolderName(WScript.ScriptFullName)
exePath = fso.BuildPath(baseDir, "bin\Release\net8.0-windows\PopupNote.exe")

If Not fso.FileExists(exePath) Then
    exePath = fso.BuildPath(baseDir, "bin\Debug\net8.0-windows\PopupNote.exe")
End If

If fso.FileExists(exePath) Then
    shell.Run """" & exePath & """", 0, False
Else
    MsgBox "PopupNote.exe not found. Please build the project first.", vbExclamation, "PopupNote"
End If
