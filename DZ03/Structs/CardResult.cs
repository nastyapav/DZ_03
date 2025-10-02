namespace DZ03.Structs;

public struct CardResult
{
    public string RankName; 
    public bool IsValid;   
    public CardResult(string rankName, bool isValid)
    {
        RankName = rankName;
        IsValid = isValid;
    }
}