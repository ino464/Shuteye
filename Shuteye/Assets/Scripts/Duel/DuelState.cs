using System;

public enum DuelPhase { Loading, Rolling, Choosing, Resolving, Finished }

public enum DuelWinner { None, Player, Opponent, Draw }

// Everything about one duel. Make a new one for each fight, so nothing carries over.
[Serializable]
public class DuelState
{
    public const int NotRolled = 0;

    public DuelSide player;
    public DuelSide opponent;

    public int roundNumber = 1;
    public int rolledChamber = NotRolled; // 0 = not rolled yet, otherwise 1 to 6
    public DuelPhase phase = DuelPhase.Loading;
    public DuelWinner winner = DuelWinner.None;
    
    public DuelState(DuelSide player, DuelSide opponent)
    {
        this.player = player;
        this.opponent = opponent;
    }
}