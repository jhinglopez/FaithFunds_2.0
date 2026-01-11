Imports System.Reflection
Imports System.Diagnostics

Public Class Library

    Public Shared Function BuildVersion() As String
        Dim assembly As Assembly = Assembly.GetExecutingAssembly()
        Dim fvi As FileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location)
        Dim version As String = "Build " & fvi.FileVersion
        Return version
    End Function

End Class
