public class QuadrupleGameMode : GameModeRule
{
    public override int GetCardsToMatch()
    {
        return 4;
    }

    public override int GetCardRepetition()
    {
        return 3;
    }

    public override string GetModeDescription()
    {
        return "Find matching sets of 4 cards";
    }
}