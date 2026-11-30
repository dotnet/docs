// <CacheUsage>
var fixedName = new FixedName { FirstName = "Ada", LastName = "Lovelace" };
Console.WriteLine(fixedName.FullName); // => Ada Lovelace
Console.WriteLine(fixedName.FullName); // => Ada Lovelace

var editableName = new EditableName { FirstName = "Ada", LastName = "Byron" };
Console.WriteLine(editableName.FullName); // => Ada Byron
editableName.LastName = "Lovelace";
Console.WriteLine(editableName.FullName); // => Ada Lovelace
// </CacheUsage>

// <FactoryUsage>
var badge = Badge.Create("Guest");
Console.WriteLine(badge.Text); // => Guest
Console.WriteLine(Badge.Count); // => 1
// </FactoryUsage>

// <OverrideUsage>
Reading reading = new PositiveReading();
reading.Update(-5);
Console.WriteLine(reading.Value); // => 0
reading.Update(5);
Console.WriteLine(reading.Value); // => 5
// </OverrideUsage>

// <InterfaceUsage>
var named = new NamedItem();
named.Rename("Draft");
IName contract = named;
Console.WriteLine(contract.Name); // => Draft

var names = new TwoNames();
Console.WriteLine(((IName)names).Name); // => File
Console.WriteLine(((ILabel)names).Name); // => Label
// </InterfaceUsage>

// <AbstractUsage>
Shape shape = new Square(3);
Console.WriteLine(shape.Area); // => 9
// </AbstractUsage>

// <AbstractGetSetUsage>
var length = new MeterLength { Meters = 2 };
Length measurement = length;
Console.WriteLine(measurement.Centimeters); // => 200
measurement.Centimeters = 300;
Console.WriteLine(length.Meters); // => 3
// </AbstractGetSetUsage>

// <HidingUsage>
var derived = new DerivedItem();
Console.WriteLine(derived.Name); // => Derived
Console.WriteLine(((BaseItem)derived).Name); // => Base
// </HidingUsage>

// <FixedCache>
public class FixedName
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    private string? _fullName;
    public string FullName => _fullName ??= $"{FirstName} {LastName}";
}
// </FixedCache>

// <MutableCache>
public class EditableName
{
    private string _firstName = "";
    private string _lastName = "";
    private string? _fullName;

    public string FirstName
    {
        get => _firstName;
        set
        {
            _firstName = value;
            _fullName = null;
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            _fullName = null;
        }
    }

    public string FullName => _fullName ??= $"{FirstName} {LastName}";
}
// </MutableCache>

// <Factory>
public class Badge
{
    private Badge(string text)
    {
        Text = text;
        Count++;
    }

    public string Text { get; }
    public static int Count { get; private set; }

    public static Badge Create(string text) => new Badge(text);
}
// </Factory>

// <Override>
public class Reading
{
    public virtual int Value { get; protected set; }

    public void Update(int value) => Value = value;
}

public class PositiveReading : Reading
{
    public override int Value
    {
        get;
        protected set => field = Math.Max(0, value);
    }
}
// </Override>

// <Interface>
public interface IName
{
    string Name { get; }
}

public class NamedItem : IName
{
    public string Name { get; private set; } = "";

    public void Rename(string name) => Name = name;
}
// </Interface>

// <ExplicitInterface>
public interface ILabel
{
    string Name { get; }
}

public class TwoNames : IName, ILabel
{
    string IName.Name => "File";
    string ILabel.Name => "Label";
}
// </ExplicitInterface>

// <Abstract>
public abstract class Shape
{
    public abstract double Area { get; }
}

public class Square(double side) : Shape
{
    public override double Area => side * side;
}
// </Abstract>

// <AbstractGetSet>
public abstract class Length
{
    public abstract double Centimeters { get; set; }
}

public class MeterLength : Length
{
    public double Meters { get; set; }

    public override double Centimeters
    {
        get => Meters * 100;
        set => Meters = value / 100;
    }
}
// </AbstractGetSet>

// <Hiding>
public class BaseItem
{
    public string Name { get; set; } = "Base";
}

public class DerivedItem : BaseItem
{
    public new string Name { get; private set; } = "Derived";
}
// </Hiding>
