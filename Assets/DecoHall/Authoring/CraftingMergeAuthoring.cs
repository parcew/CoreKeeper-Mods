using System.Collections.Generic;
using UnityEngine;

namespace DecoHall.Authoring
{
    public class CraftingMergeAuthoring : MonoBehaviour
    {
        [Tooltip("Add modded workbench")]
        public List<GameObject> includedBuildings = new List<GameObject>();
    }
}