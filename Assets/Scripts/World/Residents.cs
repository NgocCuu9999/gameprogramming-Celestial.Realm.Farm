using UnityEngine;

namespace CelestialFarm
{
    // The people of the valley: where they stand, what they look like and who is close.
    public sealed class Residents
    {
        // Vân Du, Liễu, the smith, Vân, the disciples An, Nhiên and Tịnh, and Bạch Mi, the old keeper of the valley.
        public const int Count = 8, Keeper = 7;
        const int Disciples = 4;
        // The disciples wait here while they rest. Everybody keeps clear of plots and stations.
        static readonly Vector2[] Homes =
        {
            new Vector2(-3.9f, 2.3f), new Vector2(4.05f, -.92f), new Vector2(8.65f, 3.24f), new Vector2(-2.18f, 3.12f),
            new Vector2(1.15f, 2.2f), new Vector2(2.4f, 1.75f), new Vector2(3.65f, 2.2f), new Vector2(-10.27f, 4)
        };
        // One row for each job, one place for each disciple: along the northern path, beside the furnace, around the rift.
        static readonly Vector2[,] Posts =
        {
            { new Vector2(-7.15f, 2.72f), new Vector2(-4.85f, 2.62f), new Vector2(-.1f, 2.75f) },
            { new Vector2(.75f, -.55f), new Vector2(.85f, -1.4f), new Vector2(1.25f, -2.05f) },
            { new Vector2(9, -3.02f), new Vector2(11.55f, -2.35f), new Vector2(11.6f, -3.55f) }
        };
        const float Waist = .58f;
        readonly SpriteRenderer[] bodies = new SpriteRenderer[Count], shades = new SpriteRenderer[Count];
        readonly Vector2[] feet = new Vector2[Count];
        readonly Journey journey;

        public Residents(Journey save, Transform parent)
        {
            journey = save;
            for (int i = 0; i < Count; i++)
            {
                feet[i] = Homes[i];
                shades[i] = Art.Place(parent, "Resident shade", Art.Shadow, Homes[i], new Vector2(.8f, .24f), 17, Ui.Alpha(Ui.Deep, .5f));
                bodies[i] = Art.Place(parent, "Resident " + i, Face(i), Homes[i], Vector2.one * 1.35f, 0);
            }
        }

        public bool Here(int who) => bodies[who].enabled;
        public Vector2 Feet(int who) => feet[who];
        public Vector2 Head(int who) => feet[who] + Vector2.up * 1.32f;
        public static Sprite Face(int who) => Art.SpiritArt(who == Keeper ? 0 : 28 + who);

        bool Expected(int who) => who == 0 ? journey.festival == Festival.Trader :
            who < Disciples || who == Keeper || (journey.students & (1 << (who - Disciples))) != 0;

        public void Tick(Vector2 player, float time)
        {
            for (int i = 0; i < Count; i++)
            {
                bodies[i].enabled = shades[i].enabled = Expected(i);
                if (!bodies[i].enabled) continue;
                int job = i >= Disciples && i < Keeper ? journey.disciples[i - Disciples] : 0;
                feet[i] = job == 0 ? Homes[i] : Posts[job - 1, i - Disciples];
                // Somebody at work takes a few steps to and fro.
                if (job != 0) feet[i].x += .12f * Mathf.Sin(time * .7f + i);
                bodies[i].transform.position = feet[i] + Vector2.up * (Waist + .023f * Mathf.Sin(time * 3 + i));
                shades[i].transform.position = feet[i];
                bodies[i].flipX = player.x > feet[i].x;
                bodies[i].sortingOrder = Art.Depth(feet[i].y);
            }
        }

        public int Closest(Vector2 player, float range)
        {
            int id = -1;
            for (int i = 0; i < Count; i++)
            {
                if (!Here(i)) continue;
                float d = Vector2.Distance(player, feet[i]);
                if (d >= range) continue;
                id = i;
                range = d;
            }
            return id;
        }

        // Who was clicked. The circle ends before the next plot begins.
        public int At(Vector2 point)
        {
            for (int i = 0; i < Count; i++)
                if (Here(i) && Vector2.Distance(point, feet[i] + Vector2.up * Waist) < .45f) return i;
            return -1;
        }
    }
}
