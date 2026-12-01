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
    public class BackgroundFitting : StoryboardObjectGenerator
    {
        public override void Generate()
        {
            StoryboardLayer layer = GetLayer("bgfit");
            var sprite = layer.CreateSprite(Beatmap.BackgroundPath,OsbOrigin.Centre);
            var bitmap = GetMapsetBitmap(Beatmap.BackgroundPath);

            var mapStart = GlobalVars.mapStart;
            var mapEnd = GlobalVars.mapEnd;
            
            sprite.Scale(mapStart, 480f/bitmap.Height);
            sprite.Move(mapStart,mapEnd,640/2,480/2,640/2,480/2);

        }
    }
}
