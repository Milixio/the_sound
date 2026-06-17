using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Sound.Core;
using The_Sound.Entities;

namespace The_Sound.Systems
{
    public class ApplyMovementSystem
    {
        public void Apply(GameState state)
        {
            
            foreach (var movingEntity in state.GetMovingEntities())
            {
                if (movingEntity.Position != movingEntity.NextPosition)
                {
                    movingEntity.PreviousPosition = movingEntity.Position;
                    movingEntity.Position = movingEntity.NextPosition;
                }
            }
        }
    }
}
