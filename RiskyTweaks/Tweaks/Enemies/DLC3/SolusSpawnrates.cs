using RoR2;
using UnityEngine.AddressableAssets;

namespace RiskyTweaks.Tweaks.Enemies.DLC3
{
    public class SolusSpawnrates : TweakBase<SolusSpawnrates>
    {
        public override string ConfigCategoryString => "Enenemies - DLC3";

        public override string ConfigOptionName => "Fix spawncosts.";

        public override string ConfigDescriptionString => "Fix spawncosts for most DLC3 enemies being set too low.";

        protected override void ApplyChanges()
        {
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/WorkerUnit/cscWorkerUnit.asset").WaitForCompletion(), 16);  //Prospector 11->16, Ratio 14.5->10 matches Beetles, Ratio of 5 is standard and what Imps (closest gameplay relative) use
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/Tanker/cscTanker.asset").WaitForCompletion(), 35);  //Scorcher 18->35, Ratio 9.72 -> 5 uses standard ratio, could go lower since this is a really fast flying enemy.
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/MinePod/cscMinePod.asset").WaitForCompletion(), 52);  //Distributor 20->52, Ratio 13 -> 5 uses standard ratio
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/DefectiveUnit/cscDefectiveUnit.asset").WaitForCompletion(), 54);  //Invalidator 40->54, Ratio 10 -> 7.4, hesitant to go further due to high credits, but 5 is probably fine
        }

        private void SetSpawnCost(CharacterSpawnCard csc, int cost)
        {
            if (csc.directorCreditCost < cost) csc.directorCreditCost = cost;
        }
    }
}
