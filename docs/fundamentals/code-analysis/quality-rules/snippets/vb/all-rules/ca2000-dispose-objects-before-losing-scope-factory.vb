Imports System.IO
Imports System.Text

Namespace ca2000factory
    Public Class StreamFactory
        ' <snippet1>
        Public Function CreateAndInitializeStream(ByVal path As String) As FileStream
            Dim tempStream As FileStream = Nothing
            Try
                tempStream = New FileStream(path, FileMode.OpenOrCreate)

                ' Write a file header. If this throws, tempStream is disposed in the Finally block.
                Dim header As Byte() = Encoding.UTF8.GetBytes("LOG1")
                tempStream.Write(header, 0, header.Length)

                Dim result As FileStream = tempStream
                tempStream = Nothing ' Ownership transferred to caller; suppress disposal in Finally.
                Return result
            Finally
                If tempStream IsNot Nothing Then
                    tempStream.Dispose()
                End If
            End Try
        End Function
        ' </snippet1>
    End Class
End Namespace
