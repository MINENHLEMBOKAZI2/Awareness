using System;
using System.Media;

namespace Awareness
{
    public class Sound
    {
        public void PlayWelcomeSound()
        {
            try
            {
                SoundPlayer player =
                    new SoundPlayer(Awareness.Properties.Resources.Voice_wav);

                player.Play();
            }
            catch (Exception)
            {
            }
        }
    }
}
