using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Sound.Core;
using The_Sound.Core.Events;

namespace The_Sound.Systems
{
    public class SoundSystem
    {
        public List<SoundEvent> Update (GameState state)
        {
           var sounds = new List<SoundEvent>();

            if (state.Player.Position != state.Player.PreviousPosition)
            {
                sounds.Add(new SoundEvent
                {
                    Position = state.Player.Position,
                    Loudness = 5
                });
            }
            return sounds;
        }

    }
}
