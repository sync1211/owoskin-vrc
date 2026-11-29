using OWOGame;

namespace OWOVRC.Classes.Effects.Sensations
{
    public class InertiaSensation : DirectionalSensation
    {
        public InertiaSensation(float durationSeconds = 0.2f, string name = "InertiaSensation", int frequency = 100): base(name: name, frequency: frequency, durationSeconds: durationSeconds, loop: false) { }

        public static InertiaSensation CreateFromVelocity(float velocityX, float velocityY, float velocityZ, float durationSeconds = 0.2f)
        {
            InertiaSensation sensation = new(durationSeconds);
            sensation.UpdateDirection(velocityX, velocityY, velocityZ);
            return sensation;
        }
    }
}
