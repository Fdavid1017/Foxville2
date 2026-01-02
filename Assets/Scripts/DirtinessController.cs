using System;
using UnityEngine;

namespace MainGame
{
    public class DirtinessController : MonoBehaviour
    {
        public ParticleSystem smellCloud;
        public ParticleSystem flyParticles;
        public SpriteRenderer[] dirtRenderers;

        MaterialPropertyBlock propBlock;
        static readonly int DirtAmountID = Shader.PropertyToID("_DirtAmount");

        void Awake()
        {
            propBlock = new();
        }

        public void SetDirtiness(PetStatsBase stats)
        {
            float dirtAmount = 1 - stats.Cleanliness / 100f;

            foreach (var r in dirtRenderers)
            {
                r.GetPropertyBlock(propBlock);
                propBlock.SetFloat(DirtAmountID, dirtAmount);
                r.SetPropertyBlock(propBlock);
            }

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
        }
    }
}