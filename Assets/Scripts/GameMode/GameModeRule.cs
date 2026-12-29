using System;
using System.Collections.Generic;
using System.Linq;

public abstract class GameModeRule
{
    public abstract int GetCardsToMatch();

    public abstract int GetCardRepetition();

    public bool AreCardsMatched(List<Card> cardsToCheck)
    {
        return cardsToCheck.All(c => c.id == cardsToCheck[0].id);
    }

    public virtual bool ShouldRemoveMatchedCards()
    {
        return false;
    }

    public static GameModeRule Create(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.Default:
                return new DefaultGameMode();
            case GameMode.Triple:
                return new TripleGameMode();
            case GameMode.Quadruple:
                return new QuadrupleGameMode();
            case GameMode.Endless:
                return new DefaultGameMode(); // Not implemented yet

            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }

    public virtual string GetModeDescription()
    {
        return "Find the matching pairs";
    }
}

public enum GameMode
{
    Default,
    Triple,
    Quadruple,
    Endless
}