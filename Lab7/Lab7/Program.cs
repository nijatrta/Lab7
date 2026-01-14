namespace Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string filepath = "data.txt";
            //File.WriteAllText(filepath, "Nicat");
            //string content = File.ReadAllText(filepath);
            //Console.WriteLine(content);

            //string text1 = Console.ReadLine();
            //string text2 = Console.ReadLine();
            //string text3 = Console.ReadLine();
            //File.WriteAllLines("data.txt", new string[] { text1, text2, text3 });
            //string[] lines = File.ReadAllLines("data.txt");
            //Console.WriteLine(string.Join(", ", lines));

            //string file = "data.txt";

            //using (StreamWriter writer = new StreamWriter(file, false))
            //{
            //    writer.WriteLine("Salam dünya!");
            //    writer.WriteLine("Netersen");
            //    writer.WriteLine("Salam, necesen?");
            //    writer.WriteLine("Proqramlaşdırma öyrenirem");
            //    writer.WriteLine("Salam sözü nece dene var");
            //}

            //string[] words = File.ReadAllLines(file);
            //foreach(string word in words)
            //{
            //    Console.WriteLine(word.ToUpper());
            //}




            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══════════════════════════════════");
                Console.WriteLine("    NUMBER GUESS OYUNU");
                Console.WriteLine("═══════════════════════════════════");
                Console.WriteLine();

                // Oyunçu adı
                Console.Write("Adınızı daxil edin: ");
                string playerName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(playerName))
                {
                    playerName = "Anonim";
                }

                
                PlayGame(playerName);

                
                Console.WriteLine();
                Console.Write("Yenidən oynamaq istəyirsiniz? (b/x): ");
                string answer = Console.ReadLine().ToLower();

                if (answer != "b")
                {
                    Console.WriteLine();
                    Console.WriteLine("Oynadığınız üçün təşəkkürlər! 🎮");
                    break;
                }
            }
        }

        static void PlayGame(string playerName)
        {
            Random random = new Random();
            int secretNumber = random.Next(1, 101);
            int attempts = 0;
            bool found = false;

            Console.WriteLine();
            Console.WriteLine("Kompüter 1 ilə 100 arasında rəqəm seçdi.");
            Console.WriteLine("Tapmağa çalışın!");
            Console.WriteLine("───────────────────────────────────");

            while (!found)
            {
                Console.WriteLine();
                Console.Write("Rəqəminizi daxil edin: ");
                string input = Console.ReadLine();

                
                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("❌ Xahiş edirik rəqəm daxil edin!");
                    continue;
                }

                if (guess < 1 || guess > 100)
                {
                    Console.WriteLine("❌ Rəqəm 1-100 arasında olmalıdır!");
                    continue;
                }

                attempts++;

                if (guess < secretNumber)
                {
                    Console.WriteLine("📈 Daha böyük rəqəm daxil edin!");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("📉 Daha kiçik rəqəm daxil edin!");
                }
                else
                {
                    found = true;
                    Console.WriteLine();
                    Console.WriteLine("═══════════════════════════════════");
                    Console.WriteLine($"🎉 Təbriklər! Tapdınız!");
                    Console.WriteLine($"Rəqəm: {secretNumber}");
                    Console.WriteLine($"Cəhd sayı: {attempts}");
                    Console.WriteLine("═══════════════════════════════════");

                    
                    SaveRecord(playerName, attempts);
                    SaveBestScore(playerName, attempts);

                    
                    ShowBestScore();
                }
            }
        }

        static void SaveRecord(string playerName, int attempts)
        {
            try
            {
                string record = $"{playerName} | {attempts} | {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
                File.AppendAllText("record.txt", record + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta (record.txt): {ex.Message}");
            }
        }

        static void SaveBestScore(string playerName, int attempts)
        {
            try
            {
                int currentBest = int.MaxValue;

                
                if (File.Exists("best_score.txt"))
                {
                    string[] lines = File.ReadAllLines("best_score.txt");
                    if (lines.Length > 0)
                    {
                        string[] parts = lines[0].Split('|');
                        if (parts.Length >= 2)
                        {
                            int.TryParse(parts[1].Trim(), out currentBest);
                        }
                    }
                }

                
                if (attempts < currentBest)
                {
                    string bestRecord = $"{playerName} | {attempts} | {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
                    File.WriteAllText("best_score.txt", bestRecord);

                    Console.WriteLine();
                    Console.WriteLine("🏆 YENİ REKORD! 🏆");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta (best_score.txt): {ex.Message}");
            }
        }

        static void ShowBestScore()
        {
            try
            {
                if (File.Exists("best_score.txt"))
                {
                    string bestScore = File.ReadAllText("best_score.txt");
                    if (!string.IsNullOrWhiteSpace(bestScore))
                    {
                        string[] parts = bestScore.Split('|');
                        if (parts.Length >= 2)
                        {
                            Console.WriteLine();
                            Console.WriteLine("───────────────────────────────────");
                            Console.WriteLine($"En yaxşı netice: {parts[0].Trim()} - {parts[1].Trim()} cehd");
                            Console.WriteLine("───────────────────────────────────");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta (best_score gösterme): {ex.Message}");
            }

        }
    }
}
