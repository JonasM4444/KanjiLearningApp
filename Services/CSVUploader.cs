using KanjiLearningApp.DB;
using KanjiLearningApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanjiLearningApp.Services
{
    internal class CSVUploader
    {

        List<Kanji> kanjiList = new List<Kanji>();
        List<Jukugo> jukugoList = new List<Jukugo>();
        public CSVUploader()
        {
        }

        public List<Kanji> KanjiLaden()
        { //kanjiliste aus datei laden und csv datei zu liste parsen
            Console.WriteLine(Directory.GetCurrentDirectory());

            if (File.Exists("Data\\KanjiAll2.csv"))
            {
                string[] kanjiListe = File.ReadAllLines("Data\\KanjiAll2.csv", Encoding.UTF8);

                foreach (var eintrag in kanjiListe.Skip(1))
                {
                    var kanjiListenTeil = eintrag.Split(';');
                    Kanji kanji = new Kanji()
                    {
                        id = int.Parse(kanjiListenTeil[0]),

                        Character = kanjiListenTeil[1],

                        Strokes = int.Parse(kanjiListenTeil[2]),

                        JlptLvl = int.Parse(kanjiListenTeil[3]),

                        Radical = kanjiListenTeil[4]

                    };

                    kanjiList.Add(kanji);
                }



            }
            else
            {
                Console.WriteLine("Data not found.");
            }
            return kanjiList;
        }
        /*public List<T> LoadCsv(List<> list ,string datapath)
        {
            return List<T>;
        }*/
        public List<Jukugo> JukugoLaden()
        { //load jukugo list from csv


            if (File.Exists("Data\\Jukugo_20250327_131757.csv"))
            {
                string[] jukugoArray = File.ReadAllLines("Data\\Jukugo_20250327_131757.csv", Encoding.UTF8);

                foreach (var eintrag in jukugoArray.Skip(1))
                {
                    var jukugoListenTeil = eintrag.Split(';');
                    Jukugo jukugo = new Jukugo()
                    {
                        id = int.Parse(jukugoListenTeil[0]),

                        word = jukugoListenTeil[1],

                        frequency = int.Parse(jukugoListenTeil[2]),

                        grammaticalFeat = (jukugoListenTeil[3]),

                        pronunciation = (jukugoListenTeil[4]),

                        translation = jukugoListenTeil[5]

                    };

                    jukugoList.Add(jukugo);
                }



            }
            else
            {
                Console.WriteLine("Data not found.");
            }
            return jukugoList;
        }
        public void KanjiAusgeben(List<Kanji> liste)
        {
            foreach (var e in liste)
            {
                Console.WriteLine("ID: " + e.id);
                Console.WriteLine("Character: " + e.Character);
                Console.WriteLine("Strokes: " + e.Strokes);
                Console.WriteLine("JLptLvl: " + e.JlptLvl);
                Console.WriteLine("Radikal: " + e.Radical);
            }
        }
    }
}
