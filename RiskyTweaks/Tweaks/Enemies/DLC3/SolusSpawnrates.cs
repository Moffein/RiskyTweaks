using RoR2;
using UnityEngine.AddressableAssets;

namespace RiskyTweaks.Tweaks.Enemies.DLC3
{
    public class SolusSpawnrates : TweakBase<SolusSpawnrates>
    {
        public override string ConfigCategoryString => "Enemies - DLC3";

        public override string ConfigOptionName => "Adjust Spawncosts.";

        public override string ConfigDescriptionString => "Adjusts the spawncosts of some DLC3 enemies.";

        protected override void ApplyChanges()
        {
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/Tanker/cscTanker.asset").WaitForCompletion(), 35);  //Scorcher 18->35, Ratio 9.72 -> 5 uses standard ratio, could go lower since this is a really fast flying enemy.
            SetSpawnCost(Addressables.LoadAssetAsync<CharacterSpawnCard>("RoR2/DLC3/MinePod/cscMinePod.asset").WaitForCompletion(), 40);  //Distributor 20->40, Ratio 13 -> 6.25 uses same cost as Mushrums, but lower ratio than them
        }

        private void SetSpawnCost(CharacterSpawnCard csc, int cost)
        {
            if (csc.directorCreditCost < cost) csc.directorCreditCost = cost;
        }
    }
}