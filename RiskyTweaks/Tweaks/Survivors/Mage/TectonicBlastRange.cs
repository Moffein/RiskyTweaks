using RoR2.Projectile;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RiskyTweaks.Tweaks.Survivors.Mage
{
    public class TectonicBlastRange : TweakBase<TectonicBlastRange>
    {
        public override string ConfigCategoryString => "Survivors - Artificer";

        public override string ConfigOptionName => "(Server-Side) Tectonic Blast - Increase Range";

        public override string ConfigDescriptionString => "Increases the range of Tectonic Blast's projectiles.";

        protected override void ApplyChanges()
        {
            //Base speed is 120, base duration is 0.3, means 36 range
            ProjectileSimple ps = Addressables.LoadAssetAsync<GameObject>("62136b3ae1454f549965d26e996731cf").WaitForCompletion().GetComponent<ProjectileSimple>();
            if (ps.lifetime < 0.4f) ps.lifetime = 0.4f;
        }
    }
}
