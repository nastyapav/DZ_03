using Tumakov.Enums;

namespace Tumakov.Structs;
public struct DataResult
{
    public Month Month;
    public int Day;
    public DataResult(Month month, int day)
    {
        Month = month;
        Day = day;
    }
}

