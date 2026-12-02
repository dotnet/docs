Imports System.IO
Imports System.Xml.Serialization

Module Program
    Sub Main()
        Dim basicOrder As New XmlIgnoreExample.Order With {
            .OrderId = 1,
            .InternalNotes = "Reviewed by billing"
        }
        Serialize(basicOrder)
        ' InternalNotes is omitted because of <XmlIgnore>.

        Dim conditionalOrder As New ShouldSerializeExample.Order With {
            .OrderId = 2
        }
        Serialize(conditionalOrder)
        ' Tags is omitted because ShouldSerializeTags() returns False.

        conditionalOrder.Tags = {"Priority", "Fragile"}
        Serialize(conditionalOrder)
        ' Tags is included because it has items.

        Dim scheduledOrder As New SpecifiedExample.Order With {
            .OrderId = 3
        }
        Serialize(scheduledOrder)
        ' DeliveryDate is omitted because DeliveryDateSpecified computes to False.

        scheduledOrder.DeliveryDate = New DateTime(2026, 1, 15)
        Serialize(scheduledOrder)
        ' DeliveryDate is included because DeliveryDateSpecified computes to True.
    End Sub

    Private Sub Serialize(Of T)(value As T)
        Dim serializer As New XmlSerializer(GetType(T))
        Using writer As New StringWriter()
            serializer.Serialize(writer, value)
            Console.WriteLine(writer)
        End Using
    End Sub
End Module

Namespace XmlIgnoreExample
    ' <XmlIgnore>
    Public Class Order
        ' Serialized by default because it is public.
        Public Property OrderId As Integer

        ' Never serialized because XmlIgnore is applied.
        <XmlIgnore>
        Public Property InternalNotes As String = String.Empty
    End Class
    ' </XmlIgnore>
End Namespace

Namespace ShouldSerializeExample
    ' <ShouldSerialize>
    Public Class Order
        Public Property OrderId As Integer

        <XmlIgnore>
        Public Property InternalNotes As String = String.Empty

        Public Property Tags As String() = Array.Empty(Of String)()

        Public Function ShouldSerializeTags() As Boolean
            Return Tags IsNot Nothing AndAlso Tags.Length > 0
        End Function
    End Class
    ' </ShouldSerialize>
End Namespace

Namespace SpecifiedExample
    ' <Specified>
    Public Class Order
        Public Property OrderId As Integer

        <XmlIgnore>
        Public Property InternalNotes As String = String.Empty

        Public Property DeliveryDate As DateTime

        ' Computed from DeliveryDate so unset default dates are omitted.
        ' XmlIgnore prevents serializing the companion flag itself.
        <XmlIgnore>
        Public Property DeliveryDateSpecified As Boolean
            Get
                Return DeliveryDate <> Nothing
            End Get
            Set(value As Boolean)
                If Not value Then
                    DeliveryDate = Nothing
                End If
            End Set
        End Property
    End Class
    ' </Specified>
End Namespace
