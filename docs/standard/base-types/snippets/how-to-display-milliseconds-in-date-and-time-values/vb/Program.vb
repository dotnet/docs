' Visual Basic .NET Document
Option Strict On

' <Main>
Imports System.Globalization
Imports System.Text

Module MillisecondDisplay
    Public Sub Main()

        Dim dateString As String = "7/16/2008 8:32:45.126 AM"

        Try
            Dim dateValue As Date = Date.Parse(dateString, CultureInfo.InvariantCulture)
            Dim dateOffsetValue As DateTimeOffset = DateTimeOffset.Parse(dateString, CultureInfo.InvariantCulture)

            ' Display Millisecond component alone.
            Console.WriteLine("Millisecond component only: {0}", _
                              dateValue.ToString("fff"))
            Console.WriteLine("Millisecond component only: {0}", _
                              dateOffsetValue.ToString("fff"))

            ' Display Millisecond component with full date and time.
            Console.WriteLine("Date and Time with Milliseconds: {0}", _
                              dateValue.ToString("MM/dd/yyyy hh:mm:ss.fff tt"))
            Console.WriteLine("Date and Time with Milliseconds: {0}", _
                              dateOffsetValue.ToString("MM/dd/yyyy hh:mm:ss.fff tt"))

            Dim fullPattern As String = DateTimeFormatInfo.CurrentInfo.FullDateTimePattern

            ' Create a format similar to .fff, escaping each separator character so quotes or backslashes remain literals.
            Dim millisecondFormat As New StringBuilder()
            For Each ch As Char In NumberFormatInfo.CurrentInfo.NumberDecimalSeparator
                millisecondFormat.Append("\"c).Append(ch)
            Next
            millisecondFormat.Append("fff")

            ' Append millisecond pattern to current culture's full date time pattern after its seconds specifier.
            fullPattern = AddMilliseconds(fullPattern, millisecondFormat.ToString())

            ' Display Millisecond component with modified full date and time pattern.
            Console.WriteLine("Modified full date time pattern: {0}", _
                              dateValue.ToString(fullPattern))
            Console.WriteLine("Modified full date time pattern: {0}", _
                              dateOffsetValue.ToString(fullPattern))
        Catch e As FormatException
            Console.WriteLine("Unable to convert {0} to a date.", dateString)
        End Try
    End Sub

    ' Scans the pattern from left to right, copies quoted and backslash-escaped literal text unchanged,
    ' leaves patterns that already contain an unquoted fractional-seconds specifier (f or F) unchanged,
    ' and appends the millisecond pattern after each seconds specifier (s or ss).
    Private Function AddMilliseconds(pattern As String, millisecondFormat As String) As String
        Dim result As New StringBuilder()
        Dim i As Integer = 0
        While i < pattern.Length
            Dim c As Char = pattern(i)
            If c = "\"c AndAlso i + 1 < pattern.Length Then
                ' Escaped literal character.
                result.Append(c).Append(pattern(i + 1))
                i += 2
            ElseIf c = "'"c OrElse c = """"c Then
                ' Quoted literal string, which can itself contain escaped characters.
                result.Append(c)
                i += 1
                While i < pattern.Length AndAlso pattern(i) <> c
                    If pattern(i) = "\"c AndAlso i + 1 < pattern.Length Then
                        result.Append(pattern(i))
                        i += 1
                    End If
                    result.Append(pattern(i))
                    i += 1
                End While
                If i < pattern.Length Then
                    result.Append(c)
                    i += 1
                End If
            ElseIf c = "f"c OrElse c = "F"c Then
                ' Pattern already includes fractional seconds.
                Return pattern
            ElseIf c = "s"c Then
                ' Seconds specifier.
                Dim start As Integer = i
                While i < pattern.Length AndAlso pattern(i) = "s"c
                    i += 1
                End While
                result.Append(pattern, start, i - start).Append(millisecondFormat)
            Else
                result.Append(c)
                i += 1
            End If
        End While
        Return result.ToString()
    End Function
End Module
' The example displays the following output if the current culture is en-US:
'    Millisecond component only: 126
'    Millisecond component only: 126
'    Date and Time with Milliseconds: 07/16/2008 08:32:45.126 AM
'    Date and Time with Milliseconds: 07/16/2008 08:32:45.126 AM
'    Modified full date time pattern: Wednesday, July 16, 2008 8:32:45.126 AM
'    Modified full date time pattern: Wednesday, July 16, 2008 8:32:45.126 AM
' </Main>

Public Module AdditionalSnippets

    Public Sub Show
        ' <TrailingZero>
        Dim dateValue As New Date(2008, 7, 16, 8, 32, 45, 180)
        Console.WriteLIne(dateValue.ToString("fff"))
        Console.WriteLine(dateValue.ToString("FFF"))
        ' The example displays the following output to the console:
        '    180
        '    18      
        ' </TrailingZero>
    End Sub

    Public Sub Show2()
        ' <Fraction>
        Dim dateValue As New DateTime(2008, 7, 16, 8, 32, 45, 180)
        Console.WriteLine("{0} seconds", dateValue.ToString("s.f"))
        Console.WriteLine("{0} seconds", dateValue.ToString("s.ff"))
        Console.WriteLine("{0} seconds", dateValue.ToString("s.ffff"))
        ' The example displays the following output to the console:
        '    45.1 seconds
        '    45.18 seconds
        '    45.1800 seconds
        ' </Fraction>      
    End Sub

End Module
