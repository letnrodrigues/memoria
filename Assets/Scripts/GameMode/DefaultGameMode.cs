public class DefaultGameMode : GameModeRule
{
    public override int GetCardsToMatch()
    {
        return 2;
    }

    public override int GetCardRepetition()
    {
        return 1;
    }
}