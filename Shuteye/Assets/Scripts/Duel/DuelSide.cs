using System;
using System.Collections.Generic;

public enum DuelAction { None, Hit, Stand, Fold }

// Everything the duel knows about one side. The player and opponent each get one.
[Serializable]
public class DuelSide
{
    public const int ChamberCount = 6;
    
    public int currentHealth;
    public int maxHealth;

    // true = loaded, false = empty
    public bool[] chambers = new bool[ChamberCount];

    public int resourcePoints;

    // Card names for now. Swap this for a real card type once cards exist.
    public List<string> hand = new List<string>();

    public DuelAction chosenAction = DuelAction.None;
    public DuelAction lastAction = DuelAction.None;

    public DuelSide(int maxHealth, int resourcePoints = 0)
    {
        this.maxHealth = maxHealth;
        currentHealth = maxHealth;
        this.resourcePoints = resourcePoints;
    }

    // Use chamber numbers 1 to 6 here, the same as the dice.
    public bool IsLoaded(int chamber)
    {
        return chambers[ToIndex(chamber)];
    }

    public void SetLoaded(int chamber, bool loaded)
    {
        chambers[ToIndex(chamber)] = loaded;
    }

    // C# lists count from 0, but the dice count from 1.
    private static int ToIndex(int chamber)
    {
        if (chamber < 1 || chamber > ChamberCount)
        {
            throw new ArgumentOutOfRangeException(nameof(chamber), chamber, "Chamber must be 1 to 6.");
        }
        return chamber - 1;
    }
}