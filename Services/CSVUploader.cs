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

        StringBuilder sb = new StringBuilder();
        public void saveListAsCsv(string listName, List<Kanji> list)
        {
            foreach (var kanji in list)
            {
                sb.AppendLine($"{kanji.id};{kanji.Character};{kanji.Strokes};{kanji.JlptLvl};{kanji.Radical}");
            }
            File.WriteAllText($"{listName}.csv", sb.ToString(), Encoding.UTF8);
        }
        public List<Kanji> loadKanjiListfromCsv()
        { 
            //Console.WriteLine(Directory.GetCurrentDirectory());

            if (File.Exists("Data\\KanjiAll2.csv"))
            {
                string[] kanjiList = File.ReadAllLines("Data\\KanjiAll2.csv", Encoding.UTF8);

                foreach (var entry in kanjiList.Skip(1))
                {
                    var kanjiListPart = entry.Split(';');
                    Kanji kanji = new Kanji()
                    {
                        id = int.Parse(kanjiListPart[0]),

                        Character = kanjiListPart[1],

                        Strokes = int.Parse(kanjiListPart[2]),

                        JlptLvl = int.Parse(kanjiListPart[3]),

                        Radical = kanjiListPart[4]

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
        public List<Jukugo> loadJukugoListFromCsv()
        { 


            if (File.Exists("Data\\Jukugo_20250327_131757.csv"))
            {
                string[] jukugoArray = File.ReadAllLines("Data\\Jukugo_20250327_131757.csv", Encoding.UTF8);

                foreach (var entry in jukugoArray.Skip(1))
                {
                    var jukugoListPart = entry.Split(';');
                    Jukugo jukugo = new Jukugo()
                    {
                        id = int.Parse(jukugoListPart[0]),

                        word = jukugoListPart[1],

                        frequency = int.Parse(jukugoListPart[2]),

                        grammaticalFeat = (jukugoListPart[3]),

                        pronunciation = (jukugoListPart[4]),

                        translation = jukugoListPart[5]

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
        public void printKanjiFromList(List<Kanji> liste)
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
