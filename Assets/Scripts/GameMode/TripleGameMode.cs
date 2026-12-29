public class TripleGameMode : GameModeRule
{
    public override int GetCardsToMatch()
    {
        return 3;
    }

    public override int GetCardRepetition()
    {
        return 2;
    }

    public override string GetModeDescription()
    {
        return "Find matching sets of 3 cards";
    }
}