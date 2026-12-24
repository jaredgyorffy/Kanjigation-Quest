using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class DungeonGenerator : MonoBehaviour
{
    private DungeonCrawler dungeonCrawler;
    [SerializeField] private List<WeightedChoice<GameObject>> tiles;
    private WeightedChooser<GameObject> weightedChooser;
    private List<DungeonTile> dungeonLayout = new();
    [SerializeField] private int DungeonSize;
    public DungeonTile CurrentTile {get; private set;}
    public DungeonTile PreviousTile { get; private set; }

    public event Action TileSequenceComplete;
    public event Action TileSequenceStart;

    private void Start()
    {
        dungeonCrawler = GetComponent<DungeonCrawler>();
        dungeonCrawler.Initialize(transform);
        dungeonCrawler.TileSequenceComplete += TileSequenceComplete;
        dungeonCrawler.TileSequenceStart += TileSequenceStart;

        weightedChooser = new WeightedChooser<GameObject>();
        foreach (var item in tiles)
        {
            weightedChooser.AddChoice(item.Value, item.Weight);
        }

        DungeonTile tile = GenerateTile(this.transform);
        CurrentTile = tile;
    }

    private void EndTileSequence()
    {
        TileSequenceComplete.Invoke();
    }

    public void MoveToDecisionPoint(Action endAction)
    {
        dungeonCrawler.MoveToDecision(CurrentTile.Start, CurrentTile.DecisionPoint, endAction);
    }

    public DungeonTile GenerateNextTile(DungeonDirection direction)
    {
        if (PreviousTile)
        {
            Destroy(PreviousTile.gameObject);
        }

        PreviousTile = CurrentTile;
        CurrentTile = GenerateTile(SelectDirection(PreviousTile, direction));
        if (PreviousTile.Endpoints.Count > 1)
        {
            dungeonCrawler.CrawlForwards(PreviousTile.DecisionPoint, PreviousTile.Center, CurrentTile.Start);
        }
        else
        {
            dungeonCrawler.CrawlForwards(PreviousTile.Start, PreviousTile.Center, CurrentTile.Start);
        }

        return CurrentTile;
    }

    private Transform SelectDirection(DungeonTile tile, DungeonDirection direction)
    {
        foreach (DungeonEndPoint end in tile.Endpoints)
        {
            if (end.Direction == direction)
            {
                return end.Endpoint;
            }
        }
        return tile.Endpoints[0].Endpoint;
    }

    private DungeonTile GenerateTile(Transform transform)
    {
        weightedChooser.Choose(out var choice);
        GameObject tile = Instantiate(choice, transform);
        tile.transform.parent = this.transform;
        DungeonTile dungeonTile = tile.GetComponent<DungeonTile>();
        return dungeonTile;
    }
}
