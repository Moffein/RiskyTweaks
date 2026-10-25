using EntityStates;
using EntityStates.Mage.Weapon;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2;
using System;
using UnityEngine;

namespace RiskyTweaks.Tweaks.Survivors.Mage
{
    public class TectonicBlastHover : TweakBase<TectonicBlastHover>
    {
        public override string ConfigCategoryString => "Survivors - Artificer";

        public override string ConfigOptionName => "(Client-Side) Tectonic Blast - Hover Negates Self-Knockback";

        public override string ConfigDescriptionString => "If Artificer is hovering with her jetpack, Tectonic Blast applies no self-knockback.";

        protected override void ApplyChanges()
        {
            IL.EntityStates.Mage.Weapon.FireEarthShards.PlayAttackEffect += FireEarthShards_PlayAttackEffect;
        }

        private void FireEarthShards_PlayAttackEffect(MonoMod.Cil.ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After, x => x.MatchCall<BaseState>("get_isGrounded")))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate<Func<bool, FireEarthShards, bool>>((isGrounded, self) =>
                {
                    //Check jetpack if midair
                    if (!isGrounded)
                    {
                        EntityStateMachine jetMachine = EntityStateMachine.FindByCustomName(self.gameObject, "Jet");
                        if (jetMachine && jetMachine.state.GetType() == typeof(EntityStates.Mage.JetpackOn))
                        {
                            //If jetpack is on, say you're grounded to prevent the knockback from being applied.
                            return true;
                        }
                    }

                    return isGrounded;
                });
            }
            else
            {
                Debug.LogError("RiskyTweaks: TectonicBlastHover IL hook failed.");
            }
        }
    }
}
