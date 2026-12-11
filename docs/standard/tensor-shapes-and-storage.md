---
title: Tensor shapes, storage, and NumPy differences
description: Understand the shape, stride, resizing, and overlapping-storage behavior of System.Numerics.Tensors and how it differs from NumPy.
ms.date: 11/12/2026
ai-usage: ai-generated
dev_langs:
  - "csharp"
  - "vb"
---

# Tensor shapes, storage, and NumPy differences

The [System.Numerics.Tensors](https://www.nuget.org/packages/System.Numerics.Tensors) package provides <xref:System.Numerics.Tensors.Tensor`1>, <xref:System.Numerics.Tensors.TensorSpan`1>, and <xref:System.Numerics.Tensors.ReadOnlyTensorSpan`1> for multidimensional data. Tensor shapes describe the logical dimensions; strides describe the distance, in elements, between successive positions along each dimension.

The behavior described here ships in the package across its supported target frameworks. Updating the package can affect apps that target earlier .NET versions.

These types share many conventions with NumPy, but they aren't interchangeable. The sections after [Views and copies](#views-and-copies) describe the differences to account for when you port an algorithm.

## Choose an API

The package provides three levels of API:

| API | Storage | Use it for |
| --- | --- | --- |
| <xref:System.Numerics.Tensors.TensorPrimitives> | Spans that you supply | Vectorized operations over one-dimensional data, such as adding arrays, computing a dot product, or applying a function to every element. |
| <xref:System.Numerics.Tensors.TensorSpan`1> and <xref:System.Numerics.Tensors.ReadOnlyTensorSpan`1> | A view over existing memory | Multidimensional shapes, strides, slicing, and broadcasting without allocating, including over stack or native memory. |
| <xref:System.Numerics.Tensors.Tensor`1> | A managed array, either allocated or shared with its caller | Multidimensional data that you store, pass between methods, or return from allocating operations. |

Use `TensorPrimitives` when the data is already a flat buffer and your operation doesn't need shapes or broadcasting:

:::code language="csharp" source="snippets/tensor-shapes-and-storage/csharp/Examples.cs" id="Primitives":::
:::code language="vb" source="snippets/tensor-shapes-and-storage/vb/Program.vb" id="Primitives":::

In C#, use a tensor-span view when your operation needs a shape over existing storage. The following example changes a shaped view over stack memory, then calls an allocating overload to produce a `Tensor<float>` result with independent storage:

:::code language="csharp" source="snippets/tensor-shapes-and-storage/csharp/Examples.cs" id="ShapedSpan":::

Visual Basic doesn't support declarations of ref-like types such as `TensorSpan<T>`. Use `Tensor<T>` for shaped examples in Visual Basic.

For vectorization guidance and the floating-point behavior of reductions such as `Sum`, see [Use SIMD and hardware intrinsics in .NET](simd.md) and [Work with IEEE 754 floating-point in .NET](floating-point.md).

## Broadcasting

Elementwise operations broadcast inputs with different shapes. Shapes align from the last dimension. Two dimensions are compatible when they're equal or one of them is 1, and a missing leading dimension behaves as 1. Equal dimensions keep their length; otherwise, the result uses the length of the dimension that isn't 1:

:::code language="csharp" source="snippets/tensor-shapes-and-storage/csharp/Examples.cs" id="Broadcasting":::
:::code language="vb" source="snippets/tensor-shapes-and-storage/vb/Program.vb" id="Broadcasting":::

A `[3]` row is added to each row of the `[2, 3]` matrix, and a `[2, 1]` column is added to each column. Incompatible shapes, such as `[2, 3]` and `[2]`, throw an <xref:System.ArgumentException>.

A zero-length dimension paired with a singleton dimension stays zero, not one. For example, `[0, 3]` and `[1, 3]` broadcast to `[0, 3]`, with no elements:

:::code language="csharp" source="snippets/tensor-shapes-and-storage/csharp/Examples.cs" id="EmptyBroadcasting":::
:::code language="vb" source="snippets/tensor-shapes-and-storage/vb/Program.vb" id="EmptyBroadcasting":::

For how empty and rank-zero shapes align, see [Tensor operations align equivalent shapes and empty tensors](../core/compatibility/core-libraries/11/tensor-shape-alignment.md).

## Views and copies

Like NumPy, many operations return a view that shares storage instead of a copy. `Tensor.Create` over an existing array, `Slice`, `Reshape`, and `AsTensorSpan` don't copy elements, so a write through one view is visible through the others and in the original array:

:::code language="csharp" source="snippets/tensor-shapes-and-storage/csharp/Examples.cs" id="Views":::
:::code language="vb" source="snippets/tensor-shapes-and-storage/vb/Program.vb" id="Views":::

To get independent storage, copy the data first, as the last lines of the example do. Shared storage also means that a destination can overlap a source; for the supported cases, see [Overlapping sources and destinations](#overlapping-sources-and-destinations).

Keep the backing storage valid for every view that uses it. A view over a managed array keeps the array reachable by the garbage collector, but doesn't extend an `ArrayPool<T>` rental or another owner's lease. Likewise, a view over native memory doesn't prevent its owner from freeing that memory. For pooled and asynchronous buffer use, see [Memory\<T> and Span\<T> usage guidelines](memory-and-spans/memory-t-usage-guidelines.md).

## Empty shapes and scalar-like results

When you create a tensor from an empty shape (`[]`) without backing data, the tensor has shape `[0]` and no elements. In NumPy, shape `()` has rank zero and contains one scalar element. In particular, `np.empty(())` allocates a scalar with an uninitialized value; "empty" doesn't mean that it has no elements.

In contrast, when you omit lengths from a tensor-span constructor over existing data, the constructor infers a one-dimensional shape from the supplied array or span.

When you squeeze a tensor with shape `[1, 1]`, the result has shape `[1]`, not NumPy's rank-zero shape `()`. Both results contain one element and can broadcast as a scalar, but code that examines rank, selects axes, or indexes the result must account for the retained dimension.

When strides are omitted, any shape that contains a zero-length dimension has zero strides in every dimension. Its element count and required storage are zero, regardless of the other dimension lengths. Negative lengths remain invalid. Explicit strides must still satisfy layout validation.

## Strides and reversed data

Strides must be nonnegative. NumPy can represent a reversed view with a negative stride, for example `array[::-1]`.

To reverse the first axis, call `Tensor.ReverseDimension` with dimension `0`:

```csharp
using System.Numerics.Tensors;

Tensor<int> source = Tensor.Create(new[] { 1, 2, 3, 4 }, new nint[] { 2, 2 });
Tensor<int> reversed = Tensor.ReverseDimension<int>(source.AsReadOnlyTensorSpan(), 0);
```

The logical elements of `reversed` are `[3, 4, 1, 2]`. The allocating overload produces a new tensor; it isn't a negative-stride view over the original storage.

## Resize a tensor

`Tensor.Resize` and `Tensor.ResizeTo` fill added logical elements with `default(T)`. For example, if you grow `[1, 2]` to five `int` elements, the result contains `[1, 2, 0, 0, 0]`. NumPy's `np.resize` instead repeats the input and produces `[1, 2, 1, 2, 1]`.

If the destination is smaller, the operation discards elements after the destination's logical element count. If it's larger, the operation initializes the remaining logical destination elements even when the destination has gaps between elements. Storage outside the logical destination isn't part of the resize operation.

`Tensor.ResizeTo` and concatenation into an existing destination reject a zero-stride dimension that contains more than one logical element. Such a dimension causes multiple output positions to refer to the same storage and can't hold distinct output values. Zero strides in singleton dimensions and empty destinations don't create this conflict.

## Overlapping sources and destinations

Separate tensor objects and spans can refer to overlapping regions of the same array. Supported cases depend on both the operation and the layout:

| Operation | Supported overlap |
| --- | --- |
| `CopyTo` and `TryCopyTo` | Dense source and destination with equal element counts, or exactly identical views. Dense copies use overlap-safe span copying. |
| `FlattenTo` and `TryFlattenTo` | A dense source and the destination span. |
| Elementwise operations with a destination | An input and output with the same starting reference, lengths, and strides, provided the view has no repeated logical storage locations. Each input is checked independently. |
| `Tensor.ResizeTo` | Dense source and destination. Unsupported strided overlap is rejected. |
| Reversal into the same view | A dense view can be reversed in place. No-op reversals are also supported. |

Other unsupported overlapping layouts throw <xref:System.ArgumentException> before the operation writes output. A dense tensor alone doesn't guarantee support for every operation: for example, a shifted dense destination is supported for a copy, but not for an elementwise operation.

The `TryCopyTo` and `TryFlattenTo` methods return `false` without copying when the destination is too short. `TryCopyTo` also returns `false` for incompatible source and destination shapes. For compatible shapes with sufficient destination capacity, these methods can still throw for unsupported overlap; `Try` doesn't suppress invalid-layout exceptions.

For example, the following strided source and dense destination overlap:

```csharp
int[] storage = { 1, 2, 3, 4, 5, 6 };
ReadOnlyTensorSpan<int> source = new(storage, new nint[] { 2, 2 }, new nint[] { 3, 1 });
TensorSpan<int> destination = new(storage, new nint[] { 2, 2 });
```

To copy from this unsupported overlapping layout, first take a snapshot into independent storage:

```csharp
int[] snapshot = new int[checked((int)source.FlattenedLength)];
source.FlattenTo(snapshot);
ReadOnlyTensorSpan<int> independentSource = new(snapshot, source.Lengths);
independentSource.CopyTo(destination);
```

The snapshot contains `[1, 2, 4, 5]`. The copy writes those elements to the destination without changing the original values before they're read.

For a destination-taking elementwise operation, allocate a separate result tensor or snapshot each overlapping input before you write the output. For a broadcast destination with repeated storage locations, use independent output storage instead; an input snapshot doesn't make that destination capable of holding distinct values.

The library doesn't implicitly allocate a full-tensor snapshot to support arbitrary overlapping layouts. Nonoverlapping strided copies don't require that temporary storage.

## See also

- [Numerics in .NET](numerics.md)
- [Use SIMD and hardware intrinsics in .NET](simd.md)
- [Tensor storage-layout breaking change](../core/compatibility/core-libraries/11/tensor-storage-layout-validation.md)
- <xref:System.Numerics.Tensors>
