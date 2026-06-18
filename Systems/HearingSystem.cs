using The_Sound.Core;
using The_Sound.Entities;
using The_Sound.Common;


namespace The_Sound.Systems
{
    public class HearingSystem
    {
        public void Update (GameState state)
        {
            foreach (var enemy in state.Enemies)
            {
                foreach (var sound in state.Sounds)
                {
                    int distanceX = enemy.Position.X - sound.Position.X;
                    int distanceY = enemy.Position.Y - sound.Position.Y;

                    int distance = Math.Abs(distanceX)+Math.Abs(distanceY);

                    if (distance < sound.Loudness)
                    {
                        Console.WriteLine("Enemy heard you!");
                    }


                }
            }
        }
    }
}
