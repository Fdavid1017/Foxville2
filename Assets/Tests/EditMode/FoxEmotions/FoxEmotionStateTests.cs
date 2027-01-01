#if UNITY_EDITOR
using System;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class FoxEmotionStateTests
    {
        static object CreateState()
        {
            var type = Type.GetType("MainGame.FoxEmotionState, Assembly-CSharp", true);
            return Activator.CreateInstance(type);
        }

        static string Update(object state, float hunger, float fatigue, float mood, float enter, float exit)
        {
            return state.GetType().GetMethod("Update").Invoke(state, new object[] { hunger, fatigue, mood, enter, exit }).ToString();
        }

        static void Reset(object state) => state.GetType().GetMethod("Reset").Invoke(state, null);

        [Test]
        public void EachLowStatSelectsItsEmotion()
        {
            var state = CreateState();
            Assert.AreEqual("Hungry", Update(state, 20, 100, 100, 25, 33));
            Reset(state);
            Assert.AreEqual("Tired", Update(state, 100, 20, 100, 25, 33));
            Reset(state);
            Assert.AreEqual("Sad", Update(state, 100, 100, 20, 25, 33));
        }

        [Test]
        public void PriorityFallsBackToRemainingConditions()
        {
            var state = CreateState();
            Assert.AreEqual("Sad", Update(state, 10, 10, 10, 25, 33));
            Assert.AreEqual("Tired", Update(state, 10, 10, 40, 25, 33));
            Assert.AreEqual("Hungry", Update(state, 10, 40, 40, 25, 33));
            Assert.AreEqual("None", Update(state, 40, 40, 40, 25, 33));
        }

        [Test]
        public void ThresholdHysteresisPreventsFlicker()
        {
            var state = CreateState();
            Assert.AreEqual("None", Update(state, 26, 100, 100, 25, 33));
            Assert.AreEqual("Hungry", Update(state, 25, 100, 100, 25, 33));
            Assert.AreEqual("Hungry", Update(state, 32, 100, 100, 25, 33));
            Assert.AreEqual("None", Update(state, 34, 100, 100, 25, 33));
            Assert.AreEqual("None", Update(state, 30, 100, 100, 25, 33));
        }
    }
}
#endif
