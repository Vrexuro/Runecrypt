using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Ruang harta (spec M4a §6.6): dua tumpuan, ambil satu dan yang lain lenyap. Menukar skill (slot penuh)
    // juga dihitung mengambil, karena isi tumpuan skill berganti.
    public class TreasurePair : MonoBehaviour
    {
        RelicPickup relic;
        SkillPickup skill;
        SkillDefinition offered;
        bool done;

        public void Init(RelicPickup relic, SkillPickup skill)
        {
            this.relic = relic;
            this.skill = skill;
            offered = skill != null ? skill.Skill : null;
        }

        void Update()
        {
            if (done) return;
            bool relicTaken = relic == null;
            bool skillTaken = skill == null || skill.Skill != offered;
            if (!relicTaken && !skillTaken) return;
            done = true;
            if (!relicTaken) Destroy(relic.gameObject);
            if (relicTaken && skill != null) Destroy(skill.gameObject);
        }
    }
}
