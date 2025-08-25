using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanjiLearningApp.Models
{
    internal class Jukugo
    {
        public int id { get; set; }
        public string word { get; set; }

        public string grammaticalFeat { get; set; }
        public string pronunciation { get; set; }

        public string translation { get; set; }

        public int frequency { get; set; }
    }
}
