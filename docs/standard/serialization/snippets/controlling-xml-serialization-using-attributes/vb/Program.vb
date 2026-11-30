Imports System.IO
Imports System.Xml.Serialization

Module Program
    Sub Main()
        Dim item As New InventoryItem With {.Name = "Widget"}
        Serialize(item)
        ' The Tags element is omitted because ShouldSerializeTags() returns False.

        Dim order As New Order With {.OrderId = 1, .DeliveryDate = New DateTime(2026, 1, 15)}
        Serialize(order)
        ' The DeliveryDate element is omitted because DeliveryDateSpecified is False.

        order.DeliveryDateSpecified = True
        Serialize(order)
        ' The DeliveryDate element is included.
    End Sub

    Private Sub Serialize(Of T)(value As T)
        Dim serializer As New XmlSerializer(GetType(T))
        Using writer As New StringWriter()
            serializer.Serialize(writer, value)
            Console.WriteLine(writer)
        End Using
    End Sub
End Module

' <ShouldSerialize>
Public Class InventoryItem
    Public Property Name As String = String.Empty

    Public Property Tags As String() = Array.Empty(Of String)()

    Public Function ShouldSerializeTags() As Boolean
        Return Tags IsNot Nothing AndAlso Tags.Length > 0
    End Function
End Class
' </ShouldSerialize>

' <Specified>
Public Class Order
    Public Property OrderId As Integer

    Public Property DeliveryDate As DateTime

    ' When DeliveryDateSpecified is False, DeliveryDate is not serialized.
    ' XmlIgnore keeps the flag itself out of the XML.
    <XmlIgnore>
    Public Property DeliveryDateSpecified As Boolean
End Class
' </Specified>
