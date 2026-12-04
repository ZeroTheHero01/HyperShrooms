using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

// Tells MelonLoader your mod's name and which game it belongs to
[assembly: MelonInfo(typeof(fastshrooms.ModMain), "HyperShrooms", "1.0.0", "Zero_the_hero")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace fastshrooms
{
    // Main entry point so MelonLoader loads your mod
    public class ModMain : MelonMod
    {
        //fixes a certain issue at launch where the game crashes
        public override void OnInitializeMelon()
        {
            HarmonyInstance.Patch(
                AccessTools.Method(typeof(SunShroom), "Start"),
                postfix: new HarmonyMethod(typeof(SunShroomPatch), nameof(SunShroomPatch.Postfix))
            );

            HarmonyInstance.Patch(
                AccessTools.Method(typeof(FireSunshroom), "Start"),
                postfix: new HarmonyMethod(typeof(FireSunshroomPatch), nameof(FireSunshroomPatch.Postfix))
            );

            HarmonyInstance.Patch(
                AccessTools.Method(typeof(SunShroom), "ProduceSun"),
                prefix: new HarmonyMethod(typeof(BigsunPatch), nameof(BigsunPatch.Prefix))
            );

            HarmonyInstance.Patch(
                AccessTools.Method(typeof(FireSunshroom), "ProduceSun"),
                prefix: new HarmonyMethod(typeof(FireSunshroomProduceSunPatch), nameof(FireSunshroomProduceSunPatch.Prefix))
            );

            HarmonyInstance.Patch(
                AccessTools.Method(typeof(CoinSun), "SetCost"),
                postfix: new HarmonyMethod(typeof(BigBlueSunCostPatch), nameof(BigBlueSunCostPatch.Postfix))
            );
        }
    }

    // Hooks onto SunShroom's Start() method
    public class SunShroomPatch
    {
        // Runs right after the game's Start() finishes
        [HarmonyPostfix]
        public static void Postfix(SunShroom __instance)
        {
            {
                __instance.AttributeCountdown = 35f;
                __instance.timer = 75f;
            }
        }
    }

    // Hooks onto FireSunShroom's Start() method
    public class FireSunshroomPatch
    {
        // Runs right after the game's Start() finishes
        [HarmonyPostfix]
        public static void Postfix(FireSunshroom __instance)
        {
            __instance.timer = 75f;
            __instance.AttributeCountdown = 35f;
        }
    }

    // Makes sunshrooms produce bigger sun orbs
    public class BigsunPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(SunShroom __instance)
        {
            if (__instance.isGrowen)
            {
                CreateItem.Instance.SetCoin(__instance.thePlantColumn, __instance.thePlantRow, (int)SunType.BigSun, 0);
            }
            else
            {
                CreateItem.Instance.SetCoin(__instance.thePlantColumn, __instance.thePlantRow, (int)SunType.NormalSun, 0);
            }

            return false;
        }
    }
    public class FireSunshroomProduceSunPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(FireSunshroom __instance)
        {
            if (__instance.AttributeCountdown <= 0f)

            {
                GameObject bigBlue = CreateItem.Instance.SetCoin(__instance.thePlantColumn, __instance.thePlantRow, (int)SunType.BlueSun, 0);
                if (bigBlue != null)
                {
                    bigBlue.transform.localScale *= 1.5f;
                    CoinSun sunScript = bigBlue.GetComponent<CoinSun>();
                    if (sunScript != null)
                    {
                        sunScript.sunPrice = 75;
                        sunScript.realCost = 75;
                    }
                }
            }
            else
            {
                CreateItem.Instance.SetCoin(__instance.thePlantColumn, __instance.thePlantRow, (int)SunType.BlueSun, 0);
            }

            return false;
        }
    }


    [HarmonyPatch(typeof(CoinSun), nameof(CoinSun.SetCost))]
    public class BigBlueSunCostPatch
    {
        [HarmonyPostfix]
        public static void Postfix(CoinSun __instance)
        {
            if (__instance.theCoinType == (int)SunType.BlueSun && __instance.transform.localScale.x > 1.2f)
            {
                __instance.sunPrice = 75;
                __instance.realCost = 75;
            }
        }
    }

}