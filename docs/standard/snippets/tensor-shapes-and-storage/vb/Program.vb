Imports System.Buffers
Imports System.Numerics.Tensors

Module Program
    Sub Main()
        Primitives()
        Console.WriteLine()
        Broadcasting()
        Console.WriteLine()
        EmptyBroadcasting()
        Console.WriteLine()
        Views()
    End Sub

    Private Sub Primitives()
        ' <Primitives>
        Dim x As Single() = {1, 2, 3}
        Dim y As Single() = {10, 20, 30}
        Dim destination(2) As Single

        TensorPrimitives.Add(Of Single)(x, y, destination)
        Console.WriteLine(String.Join(", ", destination)) ' 11, 22, 33
        ' </Primitives>
    End Sub

    Private Sub Broadcasting()
        ' <Broadcasting>
        Dim matrix = Tensor.Create(Of Single)({1, 2, 3, 4, 5, 6}, {New IntPtr(2), New IntPtr(3)})
        Dim row = Tensor.Create(Of Single)({10, 20, 30}, {New IntPtr(3)})
        Dim column = Tensor.Create(Of Single)({100, 200}, {New IntPtr(2), New IntPtr(1)})

        Dim rowSum = Tensor.Add(Of Single)(matrix.AsReadOnlyTensorSpan(), row.AsReadOnlyTensorSpan())
        Dim columnSum = Tensor.Add(Of Single)(matrix.AsReadOnlyTensorSpan(), column.AsReadOnlyTensorSpan())

        Console.WriteLine(String.Join(", ", rowSum))    ' 11, 22, 33, 14, 25, 36
        Console.WriteLine(String.Join(", ", columnSum)) ' 101, 102, 103, 204, 205, 206
        ' </Broadcasting>
    End Sub

    Private Sub EmptyBroadcasting()
        ' <EmptyBroadcasting>
        Dim empty = Tensor.Create(Of Single)(Array.Empty(Of Single)(), {IntPtr.Zero, New IntPtr(3)})
        Dim row = Tensor.Create(Of Single)({10, 20, 30}, {New IntPtr(1), New IntPtr(3)})
        Dim result = Tensor.Add(Of Single)(empty.AsReadOnlyTensorSpan(), row.AsReadOnlyTensorSpan())

        Console.WriteLine(String.Join(", ", result.Lengths.ToArray())) ' 0, 3
        Console.WriteLine(result.FlattenedLength)                       ' 0
        ' </EmptyBroadcasting>
    End Sub

    Private Sub Views()
        ' <Views>
        Dim storage As Single() = {1, 2, 3, 4, 5, 6}
        Dim matrix = Tensor.Create(Of Single)(storage, {New IntPtr(2), New IntPtr(3)})

        Dim secondRow = matrix.Slice({New NRange(New NIndex(New IntPtr(1)), New NIndex(New IntPtr(2))), NRange.All})
        Dim reshaped = matrix.Reshape({New IntPtr(3), New IntPtr(2)})
        storage(3) = 40
        storage(0) = 10

        Console.WriteLine(String.Join(", ", secondRow)) ' 40, 5, 6
        Console.WriteLine(String.Join(", ", reshaped))  ' 10, 2, 3, 40, 5, 6

        Dim copiedStorage = storage.ToArray()
        Dim copy = Tensor.Create(Of Single)(copiedStorage, {New IntPtr(2), New IntPtr(3)})
        copiedStorage(0) = 0
        Console.WriteLine(String.Join(", ", copy))      ' 0, 2, 3, 40, 5, 6
        Console.WriteLine(storage(0))                   ' 10
        ' </Views>
    End Sub
End Module
