using HarmonyLib;
using KMod;
using UnityEngine;

namespace OilRefineryMethaneFix
{
    public class OilRefineryMethaneFixMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Debug.Log("[OilRefineryMethaneFix] Loading mod - fixing Oxygen -> Methane bug in XCroSs automatic machines");
        }
    }
}