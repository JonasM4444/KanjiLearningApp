using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

using KanjiLearningApp.Models;
using MySqlConnector;

namespace KanjiLearningApp.DB
{
      class KanjiDB
    {

        
        
        

        public MySqlConnection conn = new MySqlConnection();
        public MySqlCommand cmd = new MySqlCommand();
        
        private string myConnectionString = "server=localhost;user=root;database=kanjilearning;port=3306;password="";Charset=utf8mb4";
       
        
        public void connectToDatabase()
        {

            try
            {
                
                conn.ConnectionString = myConnectionString;
                conn.Open();
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Connection to Database succeeded.");
                string sqlQuery = "SELECT * FROM kanjitable";
                MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        { Console.WriteLine(reader[0]+" -- "+ reader[1]); }
                    reader.Close();

            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex);
            }
        }

        public List<Kanji> getSpecifiedKanjiList(string sqlQuery)
        {
            List<Kanji> kanjiList = new List<Kanji>();

            using (MySqlConnection conn  = new MySqlConnection(myConnectionString)) 
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();
                    
                    while (reader.Read())
                    {
                        Kanji kanji = new Kanji();

                        kanji.id = reader.GetInt32(0);
                        kanji.Character = reader.GetString(1);
                        kanji.Strokes = reader.GetInt32(2);
                        kanji.JlptLvl = reader.GetInt32(3);
                        kanji.Radical = reader.GetString(4);

                        kanjiList.Add(kanji);
                    }
                    
                }
            catch(MySqlException ex)
                {
                    Console.WriteLine(ex);
                }
            }
            return kanjiList;
        }

    }
}
