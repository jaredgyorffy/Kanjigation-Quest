using System;
using System.Collections.Generic;
using UnityEngine;

public class WeightedChooser<T>
{
    private static readonly EqualityComparer<T> DefaultComparer = EqualityComparer<T>.Default;

    private List<WeightedChoice<T>> choices = new List<WeightedChoice<T>>();
    private IEqualityComparer<T> customComparer;

    public WeightedChooser()
    {
    }

    public WeightedChooser(IEqualityComparer<T> equalityComparer)
    {
        customComparer = equalityComparer;
    }
        
    public int GetChoiceWeight(T value)
    {
        foreach (var choice in choices)
        {
            if (AreValuesEqual(choice.Value, value))
            {
                return choice.Weight;
            }
        }

        throw new ArgumentException($"Choice with value '{value}' not found.");
    }
        
    public void AddChoice(T value, int weight)
    {
        if (weight < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Weight must be greater than 0");
        }

        var newChoice = new WeightedChoice<T>(value, weight);
        choices.Add(newChoice);
    }

    private bool AreValuesEqual(T a, T b)
    {
        if (customComparer != null)
        {
            return customComparer.Equals(a, b);
        }

        return DefaultComparer.Equals(a, b);
    }

    public void RemoveChoice(T value)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            if (AreValuesEqual(choices[i].Value, value))
            {
                choices.RemoveAt(i);
                return;
            }
        }
    }

    public void UpdateChoice(T value, int newWeight)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            if (AreValuesEqual(choices[i].Value, value))
            {
                choices[i].Weight = newWeight;
                return;
            }
        }
    }

    public IEnumerable<WeightedChoice<T>> GetChoices()
    {
        foreach (var choice in choices)
        {
            yield return choice;
        }
    }

    private int GetTotalWeight()
    {
        int total = 0;
        foreach (var choice in choices)
        {
            total += choice.Weight;
        }

        return total;
    }

    public bool Choose(out T choice)
    {
        choice = default(T);

        if (choices.Count == 0)
        {
            Debug.LogWarning("Must have at least one choice to choose from");
            return false;
        }

        int totalWeight = GetTotalWeight();

        if (totalWeight == 0)
        {
            Debug.LogWarning("Total weight must be greater than 0 to choose");
            return false;
        }

        int randomWeight = UnityEngine.Random.Range(0, totalWeight);
        int weightSum = 0;

        foreach (var c in choices)
        {
            if (c.Weight == 0)
            {
                continue;
            }

            weightSum += c.Weight;
            if (randomWeight < weightSum)
            {
                choice = c.Value;
                return true;
            }
        }

        Debug.LogError("Could not find a valid choice!");
        return false;
    }
}