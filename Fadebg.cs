using OpenTK;
using OpenTK.Graphics;
using StorybrewCommon.Mapset;
using StorybrewCommon.Scripting;
using StorybrewCommon.Storyboarding;
using StorybrewCommon.Storyboarding.Util;
using StorybrewCommon.Subtitles;
using StorybrewCommon.Util;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StorybrewScripts
{
    public class Fadebg : StoryboardObjectGenerator
    {
        public override void Generate()
        {
            StoryboardLayer layer = GetLayer("Background");
            var bg = Beatmap.BackgroundPath;
            var sprite = layer.CreateSprite(bg,OsbOrigin.Centre);
            sprite.Fade(0,0,0,0);
        }
    }
}
