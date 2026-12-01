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
    public class Lesson1 : StoryboardObjectGenerator
    {
        public override void Generate()
        {
		    StoryboardLayer layer = GetLayer("lesson1");
            var sprite = layer.CreateSprite("sb/p.png",OsbOrigin.Centre);

            var songStart = GlobalVars.songStart;
            var mapStart = GlobalVars.mapStart;
            var mapKiai = GlobalVars.mapKiai;
            var mapEnd = GlobalVars.mapEnd;
            var songEnd = GlobalVars.songEnd;

            var white = "FFFFFF";
            var orange = "FF8000";

            sprite.Scale(songStart,100);
            sprite.Fade(songStart,180,0,1);
            sprite.Move(songStart,0,480/2);

            sprite.Move(mapStart,mapEnd,0,480/2,640,480/2);

            sprite.Rotate(mapKiai,mapEnd,0,Math.PI*30);
            sprite.Color(mapKiai,mapEnd,white,orange);
            sprite.Additive(mapKiai,mapEnd);

            sprite.Color(mapEnd,white);
            sprite.Rotate(mapEnd,0);
            sprite.Fade(mapEnd,songEnd,1,0);
        }
    }
}
