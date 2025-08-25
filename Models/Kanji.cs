using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanjiLearningApp.Models
{
    internal class Kanji
    {

        public int id { get; set; }
        public string Character { get; set; }
        public string Radical { get; set; }
        public int Strokes { get; set; }
        public int JlptLvl { get; set; }

    }
}
