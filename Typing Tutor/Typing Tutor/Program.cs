using System.Diagnostics;

namespace Typing_Tutor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch stopwatch = new Stopwatch();
            Stopwatch stopwatch2 = new Stopwatch();
            Stopwatch stopwatch3 = new Stopwatch();
            Stopwatch stopwatch4 = new Stopwatch();
            Stopwatch stopwatch5 = new Stopwatch();
            Stopwatch stopwatch6 = new Stopwatch();
            Stopwatch stopwatch7 = new Stopwatch();
            Stopwatch stopwatch8 = new Stopwatch();
            Stopwatch stopwatch9 = new Stopwatch();
            Stopwatch stopwatch10 = new Stopwatch();

            Console.WriteLine("FULL SCREEN FOR BEST EXPERIENCE");
            Console.ReadKey();
            Console.Clear();
            Console.Write("-------------------------------------------------------------------------------------------------Typing Tutor------------------------------------------------------------------------------------------------------");
            Console.Write("\n\n                                                                         The Following is a University project of Programming Fundamentals\n\nThis program helps you to improve your typing speed and accuracy.This program has 2 modes for the player. First Stage mode that consist of 5 stages that will get progessively harder and Time Attack that will present you with a difficult" +
                " paragraph that you have to complete in a certain time to achieve your goal.\n\nProgram consists of CAPITAL Alphabets, SMALL Alphabets, Number (0-9) and Punctuations which varies with the difficulty of the level.\n\nThis game also consist of score card which" +
                " displays your current score.\n\nPress ANY key to CONTINUE...");
            Console.ReadKey();

        //Page 1            
        Page1:
            Console.Clear();
            Console.Write("-------------------------------------------------------------------------------------------------Typing Tutor------------------------------------------------------------------------------------------------------");
            Console.Write("\n\n\n\nEnter Your Username: ");
            string usr = Console.ReadLine();
            goto Page2;


        //Page 2
        Page2:
            Console.Clear();
            Console.Write("-------------------------------------------------------------------------------------------------Typing Tutor------------------------------------------------------------------------------------------------------");
            Console.Write("\n\n                                                                                              *Welcome " + usr + "*");
            Console.Write("\n\n\nEnter the one of the following number to perform the action:\n\n1. Stage Mode \n2. Time Attack \n3. Leaderboard \n" +
                          "4. Customization \n5. Credits \n6. Back\n7. Exit \nAny Other Input If Dumb \n\nYour Input: ");
            int opt = int.Parse(Console.ReadLine());
            Console.Clear();

            //Stage Mode
            if (opt == 1)
            {
            stage0:

                Console.Clear();
                Console.Write("-------------------------------------------------------------------------------------------------Typing Tutor------------------------------------------------------------------------------------------------------");
                Console.Write("\n\n                                                                                                               *Stage Mode*");
                Console.Write("\n\n\nEnter the one of the following number to select the stage:\n\n1. Easy \n2. Medium \n3. Hard \n" +
                          "4. Expert \n5. Professional \n6. Back\nAny Other Input If Dumb \n\nYour Input: ");
                int stg = int.Parse(Console.ReadLine());

                //Stage 1
                if (stg == 1)
                {
                    string sen1 = ("the lazy dog and man discovers a cozy spot under the tall tree where they take nap in the warm sunlight surrounded by nature peaceful sounds");

                    Console.Clear();
                    Console.Write("Welcome to Stage 1\n\nIn this stage you would only type a simple paragraph with using small letters only");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen1);
                    stopwatch.Reset();
                    stopwatch.Start();

                    string ans1 = Console.ReadLine();
                    if (ans1 == sen1)
                    {
                        stopwatch.Stop();
                        Console.WriteLine();

                        double elapsedTimeInSeconds = stopwatch.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");

                        Console.WriteLine("\n\nPress ANY key to Return...");
                        Console.ReadKey();
                        goto stage0;
                    }
                    else
                    {
                        Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                        Console.ReadKey();
                        goto stage0;
                    }
                }

                //Stage 2

                if (stg == 2)
                {
                    string sen2 = ("The 2 Quick Brown Foxes Jump Over The Lazy 9 Dogs And Discover A Cozy Spot Under The 7 Tall Trees. They Take A Nap In The Warm Sunlight Surrounded By Nature's Peaceful Sounds.");

                    Console.Clear();
                    Console.Write("Welcome to Stage 2\n\nIn this stage you would type a longer than before paragraph with using both small and capital letters and some numbers");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen2);
                    stopwatch2.Reset();
                    stopwatch2.Start();

                    string ans2 = Console.ReadLine();
                    if (ans2 == sen2)
                    {
                        stopwatch2.Stop();
                        Console.WriteLine();

                        double elapsedTimeInSeconds = stopwatch2.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("CONGRATS YOU DID IT !!!!");

                        Console.WriteLine("\n\nPress ANY key to Return...");
                        Console.ReadKey();
                        goto stage0;
                    }
                    if (ans2 != sen2)
                    {
                        Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                        Console.ReadKey();
                        goto stage0;
                    }
                }

                //Stage 3
                if (stg == 3)
                {
                    string sen3 = ("Multitudinous inscrutable lexemes coalesce, propelling cognition into an enigmatic expanse of intricate esoterica, where myriad linguistic phenomena burgeon, fostering acuity amid opulent complexity.");

                    Console.Clear();
                    Console.Write("Welcome to Stage 3\n\nIn this stage you would type a longer than before paragraph with using both small and capital letters and on addition it has more difficult words.");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen3);
                    stopwatch3.Reset();
                    stopwatch3.Start();

                    string ans3 = Console.ReadLine();
                    if (ans3 == sen3)
                    {
                        stopwatch3.Stop();
                        Console.WriteLine();

                        double elapsedTimeInSeconds = stopwatch3.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("CONGRATS YOU DID IT !!!!");

                        Console.WriteLine("\n\nPress ANY key to Return...");
                        Console.ReadKey();
                        goto stage0;
                    }
                    if (ans3 != sen3)
                    {
                        Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                        Console.ReadKey();
                        goto stage0;
                    }
                }

                //Stage 4
                if (stg == 4)
                {
                    string sen4 = ("This is the, most challenging, Typing Test ever created (In recent memory).  The amount of punctuation is absolutely INCREDIBLE!!!! {At least thats what almost everyone likes to think....}");

                    Console.Clear();
                    Console.Write("Welcome to Stage 4\n\nIn this stage you would type a paragraph which is alot harder then what you have encountered before.");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen4);
                    stopwatch4.Reset();
                    stopwatch4.Start();

                    string ans4 = Console.ReadLine();
                    if (ans4 == sen4)
                    {
                        stopwatch4.Stop();
                        Console.WriteLine();

                        double elapsedTimeInSeconds = stopwatch4.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("CONGRATS YOU DID IT !!!!");

                        Console.WriteLine("\n\nPress ANY key to Return...");
                        Console.ReadKey();
                        goto stage0;
                    }
                    if (ans4 != sen4)
                    {
                        Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                        Console.ReadKey();
                        goto stage0;
                    }
                }

                //Stage 5
                if (stg == 5)
                {
                    string sen5 = ("This is the, most challenging, Typing Test ever created (In recent memory).  The amount of punctuation is absolutely INCREDIBLE!!!! {At least thats what almost everyone likes to think....}");

                    Console.Clear();
                    Console.Write("Welcome to Stage 5\n\nThis is the last stage. You would only get to look the sentence one time only but then it's gone and dont worry it's the same sentence as the last stage and you have to type it by yourself without looking. One Mistake and \n all gone. (GOOD LUCK YOU WILL NEED IT)");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen5 + "\n Press ANY key when you are ready....");
                    Console.ReadKey();
                    Console.Clear();

                    stopwatch5.Reset();
                    stopwatch5.Start();

                    string ans5 = Console.ReadLine();

                    if (ans5 == sen5)
                    {
                        stopwatch5.Stop();
                        Console.WriteLine();

                        double elapsedTimeInSeconds = stopwatch5.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("CONGRATS YOU DID IT !!!!");

                        Console.WriteLine("\n\nPress ANY key to Return...");
                        Console.ReadKey();
                        goto stage0;
                    }
                    if (ans5 != sen5)
                    {
                        Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                        Console.ReadKey();
                        goto stage0;
                    }
                }

                //Back
                if (stg == 6)
                {
                    goto Page2;
                }
                //Dumb Button
                if ((stg < 1) || (stg > 6))
                {
                    goto Page69;
                }
            }

            //Time Attack
            if (opt == 2)
            {
            stage6:
                Console.Clear();
                Console.Write("-------------------------------------------------------------------------------------------------Typing Tutor------------------------------------------------------------------------------------------------------");
                Console.Write("\n\n                                                                                                               *Time Attack*");
                Console.Write("\nWelcome to Time Attack. In this mode you will have 40 seconds to complete the tasks if ones not able to complete it within the giving time limit the task would failed and would be returned to Stage Select.");
                Console.Write("\n\n\nEnter the one of the following number to select the stage:\n\n1. Easy \n2. Medium \n3. Hard \n" +
                          "4. Expert \n5. Professional \n6. Back\nAny Other Input If Dumb \n\nYour Input: ");
                int stg = int.Parse(Console.ReadLine());

                //Stage 1
                if (stg == 1)
                {
                stage1:
                    string sen1 = ("beneath the radiant afternoon sun a contented cat peacefully slumbered on the sunlit windowsill enveloping it in a comforting warmth that seemed to embrace the serene atmosphere.");

                    Console.Clear();
                    Console.Write("Welcome to Stage 1\n\nIn this stage you would only type a simple paragraph with using small letters only");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen1);

                    stopwatch6.Reset();
                    stopwatch6.Start();

                    string ans1 = Console.ReadLine();
                    if (stopwatch6.Elapsed.TotalSeconds < 40)
                    {
                        if (ans1 == sen1)
                        {
                            stopwatch.Stop();
                            Console.WriteLine();

                            double elapsedTimeInSeconds = stopwatch6.Elapsed.TotalSeconds;
                            Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");

                            Console.WriteLine("\n\nPress ANY key to Return...");
                            Console.ReadKey();
                            goto stage6;
                        }
                        else
                        {
                            Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                            Console.ReadKey();
                            goto stage6;
                        }
                    }
                    else
                    {
                        stopwatch.Stop();
                        double elapsedTimeInSeconds = stopwatch6.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("The Task wasn't completed in the given time limit. Try Again Late ");
                        Console.ReadKey();
                        goto stage6;
                    }
                }

                //Stage 2

                if (stg == 2)
                {
                    string sen2 = ("OCEAN WAVES whispered secrets to the SHORELINE, SEAGULLS danced in the SALTY BREEZE, and a LIGHTHOUSE stood SENTINEL against the VAST, EVER-CHANGING CANVAS of the OPEN SEA.");

                    Console.Clear();
                    Console.Write("Welcome to Stage 2\n\nIn this stage you would type a longer than before paragraph with using both small and capital letters and some numbers");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen2);
                    stopwatch7.Reset();
                    stopwatch7.Start();

                    string ans2 = Console.ReadLine();
                    if (stopwatch7.Elapsed.TotalSeconds < 40)
                    {
                        if (ans2 == sen2)
                        {
                            stopwatch2.Stop();
                            Console.WriteLine();

                            double elapsedTimeInSeconds = stopwatch7.Elapsed.TotalSeconds;
                            Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                            Console.WriteLine("CONGRATS YOU DID IT !!!!");

                            Console.WriteLine("\n\nPress ANY key to Return...");
                            Console.ReadKey();
                            goto stage6;
                        }
                        if (ans2 != sen2)
                        {
                            Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                            Console.ReadKey();
                            goto stage6;
                        }
                    }
                    else
                    {
                        stopwatch.Stop();
                        double elapsedTimeInSeconds = stopwatch7.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("The Task wasn't completed in the given time limit. Try Again Late ");
                        Console.ReadKey();
                        goto stage6;
                    }
                }

                //Stage 3
                if (stg == 3)
                {
                    string sen3 = ("In the stillness of the night, a jarring ALARM, loud and insistent, suddenly pierced the SILENCE; its urgent DEMAND for immediate ATTENTION echoed, causing an abrupt interruption to the calm.");

                    Console.Clear();
                    Console.Write("Welcome to Stage 3\n\nIn this stage you would type a longer than before paragraph with using both small and capital letters and on addition it has more difficult words.");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen3);

                    stopwatch8.Reset();
                    stopwatch8.Start();

                    string ans3 = Console.ReadLine();
                    if (stopwatch8.Elapsed.TotalSeconds < 40)
                    {
                        if (ans3 == sen3)
                        {
                            stopwatch8.Stop();
                            Console.WriteLine();

                            double elapsedTimeInSeconds = stopwatch8.Elapsed.TotalSeconds;
                            Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                            Console.WriteLine("CONGRATS YOU DID IT !!!!");

                            Console.WriteLine("\n\nPress ANY key to Return...");
                            Console.ReadKey();
                            goto stage6;
                        }
                        if (ans3 != sen3)
                        {
                            Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                            Console.ReadKey();
                            goto stage6;
                        }
                    }
                    else
                    {
                        stopwatch.Stop();
                        double elapsedTimeInSeconds = stopwatch8.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("The Task wasn't completed in the given time limit. Try Again Late ");
                        Console.ReadKey();
                        goto stage6;
                    }
                }

                //Stage 4
                if (stg == 4)
                {
                    string sen4 = ("In the stillness of the night, a jarring ALARM, loud and insistent, suddenly pierced the SILENCE; its urgent DEMAND for immediate ATTENTION echoed, causing an abrupt interruption to the calm.}");

                    Console.Clear();
                    Console.Write("Welcome to Stage 4\n\nIn this stage you would type a paragraph which is alot harder then what you have encountered before.");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen4);

                    stopwatch9.Reset();
                    stopwatch9.Start();

                    string ans4 = Console.ReadLine();
                    if (stopwatch9.Elapsed.TotalSeconds < 40)
                    {
                        if (ans4 == sen4)
                        {
                            stopwatch9.Stop();
                            Console.WriteLine();

                            double elapsedTimeInSeconds = stopwatch9.Elapsed.TotalSeconds;
                            Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                            Console.WriteLine("CONGRATS YOU DID IT !!!!");

                            Console.WriteLine("\n\nPress ANY key to Return...");
                            Console.ReadKey();
                            goto stage6;
                        }
                        if (ans4 != sen4)
                        {
                            Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                            Console.ReadKey();
                            goto stage6;
                        }
                    }
                    else
                    {
                        stopwatch.Stop();
                        double elapsedTimeInSeconds = stopwatch9.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("The Task wasn't completed in the given time limit. Try Again Late ");
                        Console.ReadKey();
                        goto stage6;
                    }
                }

                //Stage 5
                if (stg == 5)
                {
                    string sen5 = ("This is the, most challenging, Typing Test ever created (In recent memory).  The amount of punctuation is absolutely INCREDIBLE!!!! {At least thats what almost everyone likes to think....}");

                    Console.Clear();
                    Console.Write("Welcome to Stage 5\n\nThis is the last stage. You would only get to look the sentence one time only but then it's gone and dont worry it's the same sentence as the last stage and you have to type it by yourself without looking. One Mistake and \n all gone. (GOOD LUCK YOU WILL NEED IT)");
                    Console.Write("\nPress Enter when ready and then your paragraph would be revealed.\n\n");
                    Console.ReadKey();
                    Console.Clear();

                    Console.WriteLine(sen5 + "\n Press ANY key when you are ready....");
                    Console.ReadKey();
                    Console.Clear();
                    
                    stopwatch10.Reset();
                    stopwatch10.Start();
                    string ans5 = Console.ReadLine();
                    if (stopwatch10.Elapsed.TotalSeconds < 40)
                    {
                        if (ans5 == sen5)
                        {
                            stopwatch5.Stop();
                            Console.WriteLine();

                            double elapsedTimeInSeconds = stopwatch10.Elapsed.TotalSeconds;
                            Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                            Console.WriteLine("CONGRATS YOU DID IT !!!!");

                            Console.WriteLine("\n\nPress ANY key to Return...");
                            Console.ReadKey();
                            goto stage6;
                        }
                        if (ans5 != sen5)
                        {
                            Console.WriteLine("\n\nMistakes were made. Press ANY key to RETURN...");
                            Console.ReadKey();
                            goto stage6;
                        }
                    }
                    else
                    {
                        stopwatch.Stop();
                        double elapsedTimeInSeconds = stopwatch6.Elapsed.TotalSeconds;
                        Console.WriteLine($"Time taken: {elapsedTimeInSeconds:F2} seconds");
                        Console.WriteLine("The Task wasn't completed in the given time limit. Try Again Late ");
                        Console.ReadKey();
                        goto stage6;
                    }
                }

                //Back
                if (stg == 6)
                {
                    goto Page2;
                }
                //Dumb Button
                if ((stg < 1) || (stg > 6))
                {
                    goto Page69;
                }

            }

            //Leaderboard
            if (opt == 3)
            {
                Console.WriteLine("-------------------------------------------------------------------------------------------------Leaderboard------------------------------------------------------------------------------------------------------\n");
                Console.Write("\t\t\t\t\t\t\t\tName\t\tGameMode\t\tStage\t\tTime\n\n\t\t\t\t\t\t\t\t" + usr + "\t\tStage Mode\t\tStage: 1\t" + stopwatch.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tStage Mode\t\tStage: 2\t" + stopwatch2.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tStage Mode\t\tStage: 3\t" + stopwatch3.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tStage Mode\t\tStage: 4\t" + stopwatch4.Elapsed.TotalSeconds);
                Console.WriteLine("\n\t\t\t\t\t\t\t\t" + usr + "\t\tStage Mode\t\tStage: 5\t" + stopwatch5.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tTime Attack\t\tStage: 1\t" + stopwatch6.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tTime Attack\t\tStage: 2\t" + stopwatch7.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tTime Attack\t\tStage: 3\t" + stopwatch8.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tTime Attack\t\tStage: 4\t" + stopwatch9.Elapsed.TotalSeconds);
                Console.Write("\n\t\t\t\t\t\t\t\t" + usr + "\t\tTime Attack\t\tStage: 5\t" + stopwatch10.Elapsed.TotalSeconds);
                Console.ReadKey();
                Console.Clear();
                goto Page2;
            }

            //Customization
            if (opt == 4)
            {
                Console.Clear();
                Console.Write("----------------------------------------------------------------------------------------------------------------Typing Tutor-----------------------------------------------------------------------------------------------------------------");
                Console.Write("\n\n\nEnter the one of the following number to perform the action:\n\n1. To change text color to Purple\n2. To change text color to GREEN\n3." +
                              " To change text color to BLUE\n4. To change text color to RED\n5. To change text color to Yellow\n6. To RESET the color\n7. Back\n\n\nYour Input: ");
                int cus = int.Parse(Console.ReadLine());
                if (cus == 1) { Console.ForegroundColor = ConsoleColor.Magenta; goto Page2; }
                if (cus == 2) { Console.ForegroundColor = ConsoleColor.Green; goto Page2; }
                if (cus == 3) { Console.ForegroundColor = ConsoleColor.Blue; goto Page2; }
                if (cus == 4) { Console.ForegroundColor = ConsoleColor.Red; goto Page2; }
                if (cus == 5) { Console.ForegroundColor = ConsoleColor.Yellow; goto Page2; }
                if (cus == 6) { Console.ResetColor(); goto Page2; }
                if (cus == 7) { goto Page2; }

            }

            //Credits
            if (opt == 5)
            {
                Console.Clear();
                Console.WriteLine("[Typing Tutor] \n\nGroup Members:\nHamza Imran (15764)\nMuzammil Shafiq (65659)\nMaria Tariq (65852)\n\nMenu Designed By:\nHamza Imran\n\n" +
                                  "Stage Mode Creator:\nHamza Imran\n\nTime Attack Creator:\nHamza Imran\n\nLeaderboard Creator:\nHamza Imran\n\nCustomization Options By:\nHamza Imran\n\n" +
                                  "Final Touches By:\nHamza Imran\n\n[Thanks To]\nMiss Mehak Riaz (For Guiding Us Through)\n\n[Special Thanks To]\n\nMaria Tariq (For Participating)\nMuzammil Shafiq (For Participating)");
                Console.ReadKey();
                goto Page2;
            }

            //Back
            if (opt == 6)
            {
                Console.Clear();
                goto Page1;
            }

            //Exit
            if (opt == 7)
            {
                return;
            }

            //Dumb Buttom
            if ((opt > 7) || (opt < 1))
            {
                Console.Clear();
                goto Page69;
            }
        Page69:
            Console.Write("   _____                            _        __     __                               _____                  _     \r\n  / ____|                          | |       \\ \\   / /              /\\              |  __ \\                | |    \r\n | |     ___  _ __   __ _ _ __ __ _| |_ ___   \\ \\_/ /__  _   _     /  \\   _ __ ___  | |  | |_   _ _ __ ___ | |__  \r\n | |    / _ \\| '_ \\ / _` | '__/ _` | __/ __|   \\   / _ \\| | | |   / /\\ \\ | '__/ _ \\ | |  | | | | | '_ ` _ \\| '_ \\ \r\n | |___| (_) | | | | (_| | | | (_| | |_\\__ \\    | | (_) | |_| |  / ____ \\| | |  __/ | |__| | |_| | | | | | | |_) |\r\n  \\_____\\___/|_| |_|\\__, |_|  \\__,_|\\__|___/    |_|\\___/ \\__,_| /_/    \\_\\_|  \\___| |_____/ \\__,_|_| |_| |_|_.__/ \r\n                     __/ |                                                                                         \r\n                    |___/                                                                                         ");
            Console.ReadKey();
            goto Page2;
        }
    }
}