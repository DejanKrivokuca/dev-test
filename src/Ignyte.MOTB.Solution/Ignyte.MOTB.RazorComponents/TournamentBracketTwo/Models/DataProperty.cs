using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models
{
    public readonly struct DataProperty
    {
        public const string Timestamp = "timestamp";
        public const string TopName = "topname";
        public const string TopSeed = "topseed";
        public const string TopConferenceRecord = "topconferencerecord";
        public const string TopOverallRecord = "topoverallrecord";
        public const string BottomName = "bottomname";
        public const string BottomSeed = "bottomseed";
        public const string BottomConferenceRecord = "bottomconferencerecord";
        public const string BottomOverallRecord = "bottomoverallrecord";
    }
}