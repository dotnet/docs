Imports System.Globalization

Module Program
    Sub Main()
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture

        Examples.Representation()
        Console.WriteLine()
        Examples.SpecialValues()
        Console.WriteLine()
        Examples.Comparisons()
        Console.WriteLine()
        Examples.MinMax()
        Console.WriteLine()
        Examples.FusedMultiplyAdd(0.1, 10.0, -1.0)
        Console.WriteLine()
        Examples.DoubleRounding()
        Console.WriteLine()
        Examples.IntegerConversions({Double.NaN, 1.0E10, 300.7, 2.5})
        Console.WriteLine()
        Examples.Tolerances()
        Console.WriteLine()
        Examples.Formatting()

        Dim cases = {
            (Double.MaxValue, -Double.MaxValue, 1.5, 0.0, False),
            (Double.MaxValue, -Double.MaxValue, 2.0, 0.0, True),
            (Double.MaxValue, -Double.MaxValue, 0.0, Double.MaxValue, False),
            (Double.MaxValue, Double.BitDecrement(Double.MaxValue), 1.0E-15, 0.0, True),
            (Double.MaxValue, Double.BitDecrement(Double.MaxValue), 0.0, 0.0, False),
            (0.0, Double.Epsilon, 0.0, 0.0, False),
            (0.0, Double.Epsilon, 0.0, Double.Epsilon, True),
            (Double.NaN, Double.NaN, 0.0, 0.0, True),
            (Double.NaN, 0.0, 1.0, 1.0, False),
            (Double.PositiveInfinity, Double.PositiveInfinity, 0.0, 0.0, True),
            (Double.PositiveInfinity, Double.MaxValue, 1.0, 0.0, False),
            (Double.PositiveInfinity, Double.NegativeInfinity, 1.0, 0.0, False),
            (Double.NegativeZero, 0.0, 0.0, 0.0, True)
        }
        For Each item In cases
            If Examples.AreClose(item.Item1, item.Item2, item.Item3, item.Item4) <> item.Item5 Then
                Throw New InvalidOperationException("Unexpected tolerance result.")
            End If
        Next

        For Each invalid In { -1.0, Double.NaN, Double.PositiveInfinity, Double.NegativeInfinity }
            For Each isRelative In { True, False }
                Try
                    Examples.AreClose(1, 1, If(isRelative, invalid, 0), If(isRelative, 0, invalid))
                    Throw New InvalidOperationException("An invalid tolerance was accepted.")
                Catch ex As ArgumentOutOfRangeException When ex.ParamName = If(isRelative, "relativeTolerance", "absoluteTolerance")
                End Try
            Next
        Next
    End Sub
End Module
