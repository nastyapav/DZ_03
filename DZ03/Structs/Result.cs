namespace DZ03.Structs;
public struct Result
{
    public string Drink;
    public bool Found;

    public Result(string drink, bool found)
    {
        Drink = drink;
        Found = found;
    }
}