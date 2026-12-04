using System;
using System.Collections.Generic;
using System.Media;
using System.Text;

namespace CSBot_Part2
{
    internal class VoicePlayer
    {
        // Plays the welcome audio
        public static void AudioGreeting()
        {
            SoundPlayer player = new SoundPlayer("Recording.wav");
            player.Play();
        }

    }
}
