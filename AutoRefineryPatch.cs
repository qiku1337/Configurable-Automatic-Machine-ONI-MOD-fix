using HarmonyLib;
using UnityEngine;
using XCroSs_ONI_Mod.AutomaticMachineConfig;

namespace OilRefineryMethaneFix
{
    // Patch który naprawia bug w XCroSs mod - zmienia Oxygen na Methane
    [HarmonyPatch(typeof(OilRefineryConfig))]
    [HarmonyPatch("DoPostConfigureComplete")]
    [HarmonyPriority(Priority.Last)] // Uruchamia się AFTER XCroSs mod
    public class OilRefinery_MethaneFix_Patch
    {
        public static void Postfix(GameObject go)
        {
            // Napraw tylko jeśli ElementConverter istnieje (znaczy że XCroSs mod zadziałał)
            ElementConverter converter = go.GetComponent<ElementConverter>();
            if (converter != null && converter.outputElements != null)
            {
                // Sprawdź czy to automatyczna rafineria (ma AutomaticOilRefinery component)
                var autoRefinery = go.GetComponent<AutomaticOilRefinery>();
                if (autoRefinery != null)
                {
                    Debug.Log("[OilRefineryMethaneFix] Fixing gas output from Oxygen to Methane");

                    // Napraw outputElements - ustaw prawidłowe wartości
                    converter.outputElements = new ElementConverter.OutputElement[]
                    {
                        // Petroleum (benzyna) - prawidłowe
                        new ElementConverter.OutputElement(
                            5f,                     // 5kg Petroleum
                            SimHashes.Petroleum,    // -486269331
                            348.15f,                // 75°C
                            false,
                            true,                   // to ciecz - storeOutput = true
                            0f,
                            1f,
                            1f,
                            byte.MaxValue,
                            0,
                            true
                        ),
                        // Methane (metan) - POPRAWKA
                        new ElementConverter.OutputElement(
                            0.09f,                  // 90g Methane (oryginalna wartość z gry)
                            SimHashes.Methane,      // -841236436 zamiast Oxygen -1528777920
                            348.15f,                // 75°C
                            false,
                            false,                  // to gaz - storeOutput = false
                            0f,
                            3f,                     // offset Y = 3 (gaz ulatuje wyżej)
                            1f,
                            byte.MaxValue,
                            0,
                            true
                        )
                    };

                    Debug.Log("[OilRefineryMethaneFix] Fixed! Now producing Methane instead of Oxygen");
                }
            }
        }
    }
}