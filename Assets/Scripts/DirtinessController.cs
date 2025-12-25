using System;
using System.Linq;
using UnityEngine;

namespace MainGame
{
    public class DirtinessController : MonoBehaviour
    {
        public GameObject[] mudSplatters;

        public ParticleSystem smellCloud;
        public ParticleSystem flyParticles;

        public void ManageSplatters(PetStatsBase stats)
        {
            var splashesNo = stats.Cleanliness switch
            {
                >= 75f => (int)Math.Ceiling(mudSplatters.Length * 0.25),
                >= 50f => (int)Math.Ceiling(mudSplatters.Length * 0.5),
                >= 25f => (int)Math.Ceiling(mudSplatters.Length * 0.75),
                _ => mudSplatters.Length
            };

            // Manage smell cloud
            if (stats.Cleanliness <= 50f)
            {
                var particlesMain = smellCloud.main;
                particlesMain.maxParticles = stats.Cleanliness switch
                {
                    >= 25f => 5,
                    _ => 15
                };

                smellCloud.Play(true);
            }
            else
            {
                smellCloud.Stop(true);
            }

            // Manage fly
            if (stats.Cleanliness <= 35f)
                flyParticles.Play();
            else
                flyParticles.Stop();

            GameObject[] randomMudSplatters = new GameObject[mudSplatters.Length];
            Array.Copy(mudSplatters, 0, randomMudSplatters, 0, mudSplatters.Length);

            randomMudSplatters = randomMudSplatters.OrderBy(x => Guid.NewGuid()).ToArray();

            for (int i = 0; i < randomMudSplatters.Length; i++)
            {
                randomMudSplatters[i].SetActive(i <= splashesNo);
            }
        }
    }
}