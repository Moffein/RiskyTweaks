using EntityStates;
using EntityStates.Mage.Weapon;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using System;
using UnityEngine;

namespace RiskyTweaks.Tweaks.Survivors.Mage
{
    public class FasterTectonicBlast: TweakBase<FasterTectonicBlast>
    {
        public override string ConfigCategoryString => "Survivors - Artificer";

        public override string ConfigOptionName => "(Client-Side) Tectonic Blast - Faster Cast";

        public override string ConfigDescriptionString => "Makes Tectonic Blast's cast time comparable to her other projectile skills.";

        protected override void ApplyChanges()
        {
            //0.8 is the base duration
            SneedUtils.SetAddressableEntityStateField("126d67b4a47fd064b8a1e0e3ee27ce1e", "baseDuration", "0.4");   //ThrowNanoBomb is 0.4
        }
    }
}
