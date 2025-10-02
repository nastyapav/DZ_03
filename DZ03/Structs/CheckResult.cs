using DZ03.Enums;
namespace DZ03.Structs;

public struct CheckResult
{
    public OrderStatus Status;
    public int ViolationIndex; 

    public CheckResult(OrderStatus status, int violationIndex = 0)
    {
        Status = status;
        ViolationIndex = violationIndex;
    }
}
