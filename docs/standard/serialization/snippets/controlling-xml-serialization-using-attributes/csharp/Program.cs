using System.Xml.Serialization;

var item = new InventoryItem { Name = "Widget" };
Serialize(item);
// The Tags element is omitted because ShouldSerializeTags() returns false.

var order = new Order { OrderId = 1, DeliveryDate = new DateTime(2026, 1, 15) };
Serialize(order);
// The DeliveryDate element is omitted because DeliveryDateSpecified is false.

order.DeliveryDateSpecified = true;
Serialize(order);
// The DeliveryDate element is included.

static void Serialize<T>(T value)
{
    var serializer = new XmlSerializer(typeof(T));
    using var writer = new StringWriter();
    serializer.Serialize(writer, value);
    Console.WriteLine(writer);
}

// <ShouldSerialize>
public class InventoryItem
{
    public string Name { get; set; } = string.Empty;

    public string[] Tags { get; set; } = Array.Empty<string>();

    // The method must be public, return bool, take no parameters,
    // and match the pattern ShouldSerialize<PropertyName>().
    public bool ShouldSerializeTags()
    {
        return Tags is not null && Tags.Length > 0;
    }
}
// </ShouldSerialize>

// <Specified>
public class Order
{
    public int OrderId { get; set; }

    public DateTime DeliveryDate { get; set; }

    // When DeliveryDateSpecified is false, DeliveryDate is not serialized.
    // XmlIgnore keeps the flag itself out of the XML.
    [XmlIgnore]
    public bool DeliveryDateSpecified { get; set; }
}
// </Specified>
