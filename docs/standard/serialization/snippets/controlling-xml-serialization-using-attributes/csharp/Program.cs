using System.Xml.Serialization;

var basicOrder = new XmlIgnoreExample.Order
{
    OrderId = 1,
    InternalNotes = "Reviewed by billing"
};
Serialize(basicOrder);
// InternalNotes is omitted because of [XmlIgnore].

var conditionalOrder = new ShouldSerializeExample.Order
{
    OrderId = 2
};
Serialize(conditionalOrder);
// Tags is omitted because ShouldSerializeTags() returns false.

conditionalOrder.Tags = ["Priority", "Fragile"];
Serialize(conditionalOrder);
// Tags is included because it has items.

var scheduledOrder = new SpecifiedExample.Order
{
    OrderId = 3
};
Serialize(scheduledOrder);
// DeliveryDate is omitted because DeliveryDateSpecified computes to false.

scheduledOrder.DeliveryDate = new DateTime(2026, 1, 15);
Serialize(scheduledOrder);
// DeliveryDate is included because DeliveryDateSpecified computes to true.

static void Serialize<T>(T value)
{
    var serializer = new XmlSerializer(typeof(T));
    using var writer = new StringWriter();
    serializer.Serialize(writer, value);
    Console.WriteLine(writer);
}

namespace XmlIgnoreExample
{
    // <XmlIgnore>
    public class Order
    {
        // Serialized by default because it is public.
        public int OrderId { get; set; }

        // Never serialized because XmlIgnore is applied.
        [XmlIgnore]
        public string InternalNotes { get; set; } = string.Empty;
    }
    // </XmlIgnore>
}

namespace ShouldSerializeExample
{
    // <ShouldSerialize>
    public class Order
    {
        public int OrderId { get; set; }

        [XmlIgnore]
        public string InternalNotes { get; set; } = string.Empty;

        public string[] Tags { get; set; } = [];

        // The method must be public, return bool, take no parameters,
        // and match the pattern ShouldSerialize<PropertyName>().
        public bool ShouldSerializeTags()
        {
            return Tags is { Length: > 0 };
        }
    }
    // </ShouldSerialize>
}

namespace SpecifiedExample
{
    // <Specified>
    public class Order
    {
        public int OrderId { get; set; }

        [XmlIgnore]
        public string InternalNotes { get; set; } = string.Empty;

        public DateTime DeliveryDate { get; set; }

        // Computed from DeliveryDate so unset default dates are omitted.
        // XmlIgnore prevents serializing the companion flag itself.
        [XmlIgnore]
        public bool DeliveryDateSpecified
        {
            get => DeliveryDate != default;
            set
            {
                if (!value)
                {
                    DeliveryDate = default;
                }
            }
        }
    }
    // </Specified>
}
