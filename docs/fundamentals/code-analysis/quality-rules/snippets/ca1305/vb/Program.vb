Imports System.Globalization

Module Program
    Sub Main()
        ' <Snippet1>
        Dim price As Decimal = 19.50D

        ' Violates CA1305: omits IFormatProvider.
        Dim example1 As String = price.ToString("N2")

        ' Violates CA1305: uses CurrentUICulture instead of CurrentCulture.
        Dim example2 As String = price.ToString("N2", CultureInfo.CurrentUICulture)

        ' Satisfies CA1305: uses CurrentCulture for user-facing output.
        Dim example3 As String = price.ToString("N2", CultureInfo.CurrentCulture)

        ' Satisfies CA1305: uses InvariantCulture for machine-readable output.
        Dim example4 As String = price.ToString("N2", CultureInfo.InvariantCulture)
        ' </Snippet1>

        Console.WriteLine($"{example1}, {example2}, {example3}, {example4}")
    End Sub
End Module
