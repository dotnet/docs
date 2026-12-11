Imports System.Globalization
Imports System.Numerics

Public Module Examples
    Public Sub Representation()
        ' <Representation>
        Dim sum As Double = 0.1 + 0.2
        Console.WriteLine(sum = 0.3)                     ' False
        Console.WriteLine(sum)                           ' 0.30000000000000004
        Console.WriteLine(0.1D + 0.2D = 0.3D)             ' True

        Console.WriteLine(CType(1.0E22, BigInteger))      ' 10000000000000000000000
        Console.WriteLine(CType(1.0E23, BigInteger))      ' 99999999999999991611392
        Console.WriteLine(9007199254740993.0 = 9007199254740992.0) ' True
        ' </Representation>
    End Sub

    Public Sub SpecialValues()
        ' <SpecialValues>
        Dim nan As Double = Double.NaN
        Dim negativeZero As Double = Double.NegativeZero

        Console.WriteLine(nan = Double.NaN)              ' False
        Console.WriteLine(Double.IsNaN(nan))             ' True
        Console.WriteLine(negativeZero = 0.0)            ' True
        Console.WriteLine(Double.IsNegative(negativeZero)) ' True
        Console.WriteLine(1.0 / negativeZero)            ' -Infinity
        Console.WriteLine(Double.IsSubnormal(Double.Epsilon)) ' True
        ' </SpecialValues>
    End Sub

    Public Sub Comparisons()
        ' <Comparisons>
        Dim nan As Double = Double.NaN
        Console.WriteLine(nan.Equals(Double.NaN))        ' True
        Console.WriteLine(nan.CompareTo(Double.NegativeInfinity)) ' -1

        Console.WriteLine(Double.NegativeZero = 0.0)     ' True
        Console.WriteLine(Double.NegativeZero.CompareTo(0.0)) ' 0

        Dim totalOrder As New TotalOrderIeee754Comparer(Of Double)()
        Console.WriteLine(totalOrder.Compare(Double.NegativeZero, 0.0)) ' -1

        Dim values As Double() = {1.0, 0.0, Double.NegativeZero, -1.0}
        Array.Sort(values, totalOrder)
        Console.WriteLine(String.Join(", ", values))     ' -1, -0, 0, 1

        Console.WriteLine(BitConverter.DoubleToInt64Bits(Double.NegativeZero) =
                          BitConverter.DoubleToInt64Bits(0.0)) ' False
        ' </Comparisons>
    End Sub

    Public Sub MinMax()
        ' <MinMax>
        Console.WriteLine(Double.Max(1.0, Double.NaN))        ' NaN
        Console.WriteLine(Double.MaxNumber(1.0, Double.NaN))  ' 1
        Console.WriteLine(Double.Max(Double.NegativeZero, 0.0)) ' 0
        Console.WriteLine(Double.Min(Double.NegativeZero, 0.0)) ' -0
        Console.WriteLine(Double.MaxMagnitude(-3.0, 2.0))     ' -3
        ' </MinMax>
    End Sub

    ' <FusedMultiplyAdd>
    Public Sub FusedMultiplyAdd(a As Double, b As Double, c As Double)
        Console.WriteLine(a * b + c)                         ' 0
        Console.WriteLine(Double.FusedMultiplyAdd(a, b, c))  ' 5.551115123125783E-17
    End Sub
    ' </FusedMultiplyAdd>

    Public Sub DoubleRounding()
        ' <DoubleRounding>
        Dim value As Double = 1.0 + Double.ScaleB(1.0, -11) + Double.ScaleB(1.0, -40)

        Dim direct As Half = CType(value, Half)
        Dim throughSingle As Half = CType(CSng(value), Half)

        Console.WriteLine(direct)                            ' 1.001
        Console.WriteLine(throughSingle)                     ' 1
        ' </DoubleRounding>
    End Sub

    ' <IntegerConversions>
    Public Sub IntegerConversions(values As Double())
        For Each value As Double In values
            Console.WriteLine($"{value}: ConvertToInteger {Double.ConvertToInteger(Of Integer)(value)}, " &
                              $"Convert.ToInt32 {TryConvert(value)}")
        Next
    End Sub

    Private Function TryConvert(value As Double) As String
        Try
            Return Convert.ToInt32(value).ToString(CultureInfo.InvariantCulture)
        Catch ex As OverflowException
            Return "OverflowException"
        End Try
    End Function
    ' NaN: ConvertToInteger 0, Convert.ToInt32 OverflowException
    ' 10000000000: ConvertToInteger 2147483647, Convert.ToInt32 OverflowException
    ' 300.7: ConvertToInteger 300, Convert.ToInt32 301
    ' 2.5: ConvertToInteger 2, Convert.ToInt32 2
    ' </IntegerConversions>

    Public Sub Tolerances()
        ' <Tolerances>
        Dim machineEpsilon As Double = Double.BitIncrement(1.0) - 1.0
        Console.WriteLine(Double.Epsilon)                    ' 5E-324
        Console.WriteLine(machineEpsilon)                    ' 2.220446049250313E-16

        Dim nearZero As Double = Double.Sin(Double.Pi)
        Console.WriteLine(nearZero)                          ' 1.2246467991473532E-16
        Console.WriteLine(AreClose(0.0, nearZero, relativeTolerance:=1.0E-12, absoluteTolerance:=0.0)) ' False
        Console.WriteLine(AreClose(0.0, nearZero, relativeTolerance:=1.0E-12, absoluteTolerance:=1.0E-15)) ' True
        Console.WriteLine(AreClose(1.0E20, 1.0E20 + 1.0E5, relativeTolerance:=1.0E-12, absoluteTolerance:=1.0E-15)) ' True
        ' </Tolerances>
    End Sub

    ' <AreClose>
    Public Function AreClose(expected As Double, actual As Double,
                             relativeTolerance As Double, absoluteTolerance As Double) As Boolean
        If Not Double.IsFinite(relativeTolerance) OrElse relativeTolerance < 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(relativeTolerance))
        End If

        If Not Double.IsFinite(absoluteTolerance) OrElse absoluteTolerance < 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(absoluteTolerance))
        End If

        If Double.IsNaN(expected) OrElse Double.IsNaN(actual) Then
            Return Double.IsNaN(expected) AndAlso Double.IsNaN(actual)
        End If

        If expected = actual Then
            Return True
        End If

        If Double.IsInfinity(expected) OrElse Double.IsInfinity(actual) Then
            Return False
        End If

        Dim difference As Double = Double.Abs(expected - actual)
        If difference <= absoluteTolerance Then
            Return True
        End If

        Dim scale As Double = Double.Max(Double.Abs(expected), Double.Abs(actual))
        If Double.IsPositiveInfinity(difference) Then
            ' Opposite signs can overflow the subtraction, so normalize first.
            Return Double.Abs(expected / scale - actual / scale) <= relativeTolerance
        End If

        Return difference / scale <= relativeTolerance
    End Function
    ' </AreClose>

    Public Sub Formatting()
        ' <Formatting>
        Dim value As Single = 0.1F
        Console.WriteLine(value.ToString(CultureInfo.InvariantCulture)) ' 0.1
        Console.WriteLine(CDbl(value).ToString(CultureInfo.InvariantCulture)) ' 0.10000000149011612

        Dim text As String = Double.NegativeZero.ToString(CultureInfo.InvariantCulture)
        Console.WriteLine(text)                              ' -0
        Console.WriteLine(Double.IsNegative(Double.Parse(text, CultureInfo.InvariantCulture))) ' True
        ' </Formatting>
    End Sub
End Module
