using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace crazee.thirdpersonoverhaul;

internal sealed partial class Controller
{
    // Match plant prefab names at the start of a hierarchy node. A substring
    // search for "tree" would also match Street_Bench, Tree_grate and Tree_planter.
    private static readonly Regex PlantName = new Regex(
        @"^(?:tree[_ -])?(?:tree|trees|bush|bushes|shrub|shrubs|sapling|speedtree|olive_tree|ash_bush|ash|birch|pine|spruce|fir|cedar|oak|aspen|poplar|alder|willow|maple|filbert|hazel|juniper|rowan|linden|cypress|palm_plant|city_palm_plant)(?=$|\d|\(|[ _-](?:\d|\(|big|small|medium|dry|dead|bush|trunk|branches|lod|collider|clone|group|forest))",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private readonly Dictionary<System.IntPtr, (Collider item, bool plant)> cameraPlants = new();
    private bool warnedVegetation;

    private bool IsCameraVegetation(Collider obstacle)
    {
        try
        {
            var key = obstacle.Pointer;
            if (cameraPlants.TryGetValue(key, out var saved) && saved.item && saved.item == obstacle)
                return saved.plant;

            bool plant = obstacle.GetComponentInParent<EFT.Interactive.TreeInteractive>() ||
                         obstacle.GetComponentInParent<TreeInteractivePart>();
            // A trunk can have a generic LOD0Collider on the same layer as a wall.
            for (var node = obstacle.transform; !plant && node; node = node.parent)
                plant = PlantName.IsMatch(node.name);
            if (cameraPlants.Count >= 512) cameraPlants.Clear();
            cameraPlants[key] = (obstacle, plant);
            return plant;
        }
        catch (System.Exception error)
        {
            if (!warnedVegetation)
                Plugin.Logger.LogWarning("Keeping unrecognized camera collider solid. " + error.Message);
            warnedVegetation = true;
            return false;
        }
    }
}
