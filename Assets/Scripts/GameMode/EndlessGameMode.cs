public class EndlessGameMode : GameModeRule
{
    public override int GetCardsToMatch()
    {
        return 2;
    }

    public override int GetCardRepetition()
    {
        return 1;
    }

    public override bool ShouldRemoveMatchedCards()
    {
        return true;
    }
}