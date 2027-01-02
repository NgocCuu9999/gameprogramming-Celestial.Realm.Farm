using UnityEngine;

namespace CelestialFarm
{
    // The storm inside a gate of the tribulation. It sleeps until the way is free.
    public sealed class Portal : MonoBehaviour
    {
        public SpriteRenderer swirl;
        public Ornament spin;
        public LightSpot glow;
        static readonly Color Asleep = new Color(.30f, .28f, .46f, .55f);
        GardenController game;
        Station station;
        float awake = -1;

        void Start()
        {
            game = FindFirstObjectByType<GardenController>();
            station = GetComponent<Station>();
        }

        void Update()
        {
            if (!game || game.Farm == null || game.Paused) return;
            bool open = game.State.journey.within || game.Farm.Tribulation.Ready;
            float goal = open ? 1 : 0;
            station.Shut = !open;
            awake = awake < 0 ? goal : Mathf.MoveTowards(awake, goal, Time.deltaTime * 1.2f);
            swirl.color = Color.Lerp(Asleep, Color.white, awake);
            spin.rate = Mathf.Lerp(.15f, 1.3f, awake);
            glow.enabled = awake > .5f;
        }
    }
}
