using UnityEngine;
using System.Collections.Generic;

public class Selector
{
    public static BaseClone FindBest(int prefRank , List<BaseClone> clones) // returns best person for the job
    {
        return Pick(prefRank, clones, condition: false) ?? Pick(prefRank, clones, condition: true); // try left then fallback to right side
    }
    
    private static BaseClone Pick(int prefRank, List<BaseClone> list, bool condition) // returns the best candidate
    {
        BaseClone best =  null; // local var must be initialized
        int bestScore = int.MaxValue; // score to beat
        
        foreach (var c in list) 
        {
            if(c.DoingSomething != condition) continue;

            int difference = c.Rank - prefRank;
            int score;
            if (difference == 0)
            {
                best = c;
                break;
            }
            if (difference < 0) score = -difference;
            else score = 100 + difference;
            
            if (score < bestScore)
            {
                bestScore = score;
                best = c;
            }
        }
        return best;
    }
    
    // cases
    // 1: if they prioritize matches fit the position put them there because they are perfect
    // 2: if their priority is higher don't pick them first. For example a sniper should not be placed at an assault position
    // if others are available
    // 3: if everyone else is not 
    
    
    // Order of operations to be done on queue
    
    // first check for a best fit in priority que
    //      check for busy 
    // if they are not check for busy 
    //      if they are go next
    // cant find any pick from the queue
}
