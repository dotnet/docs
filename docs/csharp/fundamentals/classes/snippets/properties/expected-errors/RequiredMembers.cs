using System.Diagnostics.CodeAnalysis;

#if REQUIRED_UNANNOTATED
_ = new Unannotated("Assigned"); // CS9035
#elif REQUIRED_MISSING
_ = new Track(); // CS9035
#elif REQUIRED_NULL
_ = new Track { Title = null }; // CS8625
#elif REQUIRED_CHAIN
_ = new InvalidChain("Assigned") { Title = "Assigned" };
#elif REQUIRED_THIS_CHAIN
_ = new InvalidThisChain { Title = "Assigned" };
#elif REQUIRED_TRUST_WARNING
_ = new UncheckedTrack();
#elif PROPERTY_GETONLY
_ = new Ticket("A12") { Code = "B13" }; // CS0200
#elif PROPERTY_INIT
var options = new ExportOptions();
options.Format = "pdf"; // CS8852
#elif PROPERTY_PRIVATE
var counter = new Counter();
counter.Count = 1; // CS0272
#else
Console.WriteLine(new Unannotated("Constructor") { Title = "Initializer" }.Title); // => Initializer
Console.WriteLine(new Track("Assigned").Title); // => Assigned
Console.WriteLine(new DerivedTrack("Base", "Derived").Detail); // => Derived
Console.WriteLine(new ChainedTrack().Title); // => Default
Console.WriteLine(new TrustedNullable().Text is null); // => True

var options = new ExportOptions();
options.Values.Add(1);
Console.WriteLine(options.Values.Count); // => 1
#endif

public class Unannotated
{
    public Unannotated(string title) => Title = title;

    public required string Title { get; init; }
}

public class Track
{
    public Track() { }

    [SetsRequiredMembers]
    public Track(string title) => Title = title;

    public required string Title { get; init; }
}

public class DerivedTrack : Track
{
    [SetsRequiredMembers]
    public DerivedTrack(string title, string detail) : base(title) => Detail = detail;

    public required string Detail { get; init; }
}

public class ChainedTrack : Track
{
    [SetsRequiredMembers]
    public ChainedTrack() : this("Default") { }

    [SetsRequiredMembers]
    public ChainedTrack(string title) : base(title) { }
}

public class TrustedNullable
{
    [SetsRequiredMembers]
    public TrustedNullable() { }

    public required string? Text { get; init; }
}

public class Ticket
{
    public Ticket(string code) => Code = code;

    public string Code { get; }
}

public class ExportOptions
{
    public string Format { get; init; } = "png";
    public List<int> Values { get; init; } = [];
}

public class Counter
{
    public int Count { get; private set; }
}

#if REQUIRED_CHAIN
public class InvalidChain : Track
{
    public InvalidChain(string title) : base(title) { } // CS9039
}
#endif

#if REQUIRED_THIS_CHAIN
public class InvalidThisChain : Track
{
    public InvalidThisChain() : this("Assigned") { } // CS9039

    [SetsRequiredMembers]
    public InvalidThisChain(string title) : base(title) { }
}
#endif

#if REQUIRED_TRUST_WARNING
public class UncheckedTrack
{
    [SetsRequiredMembers]
    public UncheckedTrack() { } // CS8618

    public required string Title { get; init; }
}
#endif
