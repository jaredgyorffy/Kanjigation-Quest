using System;

[Serializable]
public class WeightedChoice<T>
{
    public T Value;
    public int Weight;

    public WeightedChoice(T value, int weight)
    {
        Value = value;
        Weight = weight;
    }
}