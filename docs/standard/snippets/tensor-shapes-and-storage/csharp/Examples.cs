using System.Buffers;
using System.Numerics.Tensors;

namespace TensorSnippets;

public static class Examples
{
    public static void Primitives()
    {
        // <Primitives>
        float[] x = [1, 2, 3];
        float[] y = [10, 20, 30];
        float[] destination = new float[3];

        TensorPrimitives.Add(x, y, destination);
        Console.WriteLine(string.Join(", ", destination)); // 11, 22, 33
        // </Primitives>
    }

    public static void Broadcasting()
    {
        // <Broadcasting>
        Tensor<float> matrix = Tensor.Create(new float[] { 1, 2, 3, 4, 5, 6 }, [2, 3]);
        Tensor<float> row = Tensor.Create(new float[] { 10, 20, 30 }, [3]);
        Tensor<float> column = Tensor.Create(new float[] { 100, 200 }, [2, 1]);

        Tensor<float> rowSum = Tensor.Add<float>(matrix, row);
        Tensor<float> columnSum = Tensor.Add<float>(matrix, column);

        Console.WriteLine(string.Join(", ", rowSum));    // 11, 22, 33, 14, 25, 36
        Console.WriteLine(string.Join(", ", columnSum)); // 101, 102, 103, 204, 205, 206
        // </Broadcasting>
    }

    public static void EmptyBroadcasting()
    {
        // <EmptyBroadcasting>
        Tensor<float> empty = Tensor.Create(Array.Empty<float>(), [0, 3]);
        Tensor<float> row = Tensor.Create(new float[] { 10, 20, 30 }, [1, 3]);
        Tensor<float> result = Tensor.Add<float>(empty, row);

        Console.WriteLine(string.Join(", ", result.Lengths.ToArray())); // 0, 3
        Console.WriteLine(result.FlattenedLength);                       // 0
        // </EmptyBroadcasting>
    }

    public static void ShapedSpan()
    {
        // <ShapedSpan>
        Span<float> storage = stackalloc float[] { 1, 2, 3, 4, 5, 6 };
        TensorSpan<float> matrix = new(storage, [2, 3]);
        TensorSpan<float> secondRow = matrix.Slice([new NRange(1, 2), NRange.All]);
        secondRow[0, 0] = 40;

        Tensor<float> doubled = Tensor.Add<float>(matrix, matrix);
        Console.WriteLine(string.Join(", ", doubled)); // 2, 4, 6, 80, 10, 12
        Console.WriteLine(storage[3]);                 // 40
        // </ShapedSpan>
    }

    public static void Views()
    {
        // <Views>
        float[] storage = [1, 2, 3, 4, 5, 6];
        Tensor<float> matrix = Tensor.Create(storage, [2, 3]);

        Tensor<float> secondRow = matrix.Slice([new NRange(1, 2), NRange.All]);
        secondRow[0, 0] = 40;

        Tensor<float> reshaped = matrix.Reshape([3, 2]);
        reshaped[0, 0] = 10;

        Console.WriteLine(string.Join(", ", storage));   // 10, 2, 3, 40, 5, 6

        Tensor<float> copy = Tensor.Create(storage.ToArray(), [2, 3]);
        copy[0, 0] = 0;
        Console.WriteLine(storage[0]);                   // 10
        // </Views>
    }
}
