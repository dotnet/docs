using TensorSnippets;
using System.Numerics.Tensors;

// Verification runner. Not part of the published snippets.

Examples.Primitives();
Console.WriteLine();
Examples.ShapedSpan();
Console.WriteLine();
Examples.Broadcasting();
Console.WriteLine();
Examples.EmptyBroadcasting();
Console.WriteLine();
Examples.Views();

foreach (var (leftShape, rightShape, expectedShape) in new (nint[], nint[], nint[])[]
{
    ([0, 3], [1, 3], [0, 3]),
    ([1, 3], [0, 3], [0, 3]),
    ([2, 3], [1, 3], [2, 3]),
    ([2, 1], [3], [2, 3])
})
{
    static int Count(nint[] shape) => checked((int)shape.Aggregate((nint)1, (product, length) => product * length));

    var left = Tensor.Create(new float[Count(leftShape)], leftShape);
    var right = Tensor.Create(new float[Count(rightShape)], rightShape);
    var result = Tensor.Add<float>(left, right);
    if (!result.Lengths.SequenceEqual(expectedShape))
    {
        throw new InvalidOperationException("Unexpected broadcast shape.");
    }
}
