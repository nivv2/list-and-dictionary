using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Threading; // נדרש עבור משימה 3

public class Program
{
    // =============================================
    // ========== תוכנית ראשית - לא לגעת! ==========
    // =============================================
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Mission 1: SocialApp (User Class Test) ---");
        RunMission1();

        Console.WriteLine("\n--- Mission 2: High Scores ---");
        RunMission2();

        Console.WriteLine("\n--- Mission 3: Console Piano ---");
        RunMission3();

        Console.WriteLine("\n--- Challenge Mission: Spam Filter ---");
        RunChallengeMission();
    }

    // =============================================
    // ========== משימה 1 - בודק אוטומטי ==========
    // =============================================
    public static void RunMission1()
    {
        // קוד זה בודק את מחלקת User שיצרתם בקובץ User.cs
        // 1. יצירת משתמשים ומילון
        var allUsers = new Dictionary<string, listndict.User>();

        listndict.User alice = new listndict.User("Alice");
        listndict.User bob = new listndict.User("Bob");
        listndict.User charlie = new listndict.User("Charlie");

        allUsers.Add(alice.Username, alice);
        allUsers.Add(bob.Username, bob);
        allUsers.Add(charlie.Username, charlie);

        // 2. בדיקת הוספה
        Console.WriteLine("Testing AddFriend:");
        alice.AddFriend("Bob");
        alice.AddFriend("Charlie");
        bob.AddFriend("Alice");

        // 3. בדיקת כפילות
        Console.WriteLine("\nTesting duplicate AddFriend (should fail silently or return false):");
        bool result = alice.AddFriend("Bob");
        Console.WriteLine($"Adding Bob again returned: {result}");

        // 4. בדיקת הדפסה
        Console.WriteLine("\nTesting PrintFriends:");
        alice.PrintFriends();
        bob.PrintFriends();

        // 5. בדיקת מחיקה
        Console.WriteLine("\nTesting RemoveFriend:");
        alice.RemoveFriend("Charlie");
        alice.PrintFriends();
    }


    // =============================================
    // ========== משימה 2 - מקום למילוי ==========
    // =============================================
    public static void RunMission2()
    {
        Dictionary<string, int> highScores = new Dictionary<string, int>();
        highScores.Add("Ninjaman", 9500);
        highScores.Add("CodeQueen", 12000);
        highScores.Add("PixelPal", 7200);

        highScores.Remove("Ninjaman");
        highScores.Add("Ninjaman", 9900);

        bool flag = false;
        foreach (var x in highScores)
        {
            if (x.Key == "Shadow")
            {
                Console.WriteLine($"{x.Key}: {x.Value} pts");
                flag = true;
            }
        }
        if (!flag)
            Console.WriteLine("player 'Shadow' has no score yet");

        Dictionary<string, int> highestScorers = new Dictionary<string, int>();
        Dictionary<string, int> temp = highScores;
        int highest = int.MinValue;
        string highestname = "";
        foreach (var x in highestScorers) {
            foreach (var y in temp)
            {
                if (y.Value > highest)
                {
                    highest = y.Value;
                    highestname = y.Key;
                }
            }
            highestScorers.Add(highestname, highest);
            highest = int.MinValue;
            temp.Remove(highestname);
        }
        foreach (var x in highestScorers)
            Console.WriteLine($"{x.Key}: {x.Value}");

        highScores.Remove("PixelPal");
        

    }

    // =============================================
    // ========== משימה 3 - מקום למילוי ==========
    // =============================================


    public static void RunMission3()
    {
        Dictionary<string, int> noteFrequencies = new Dictionary<string, int>();
        noteFrequencies.Add("B3", 247);
        noteFrequencies.Add("C4", 262);
        noteFrequencies.Add("C4S", 277);
        noteFrequencies.Add("D4", 294);
        noteFrequencies.Add("D4S", 311);
        noteFrequencies.Add("E4", 330);
        noteFrequencies.Add("F4",  349);
        noteFrequencies.Add("F4S", 370);
        noteFrequencies.Add("G4", 392);
        noteFrequencies.Add("G4S", 415);
        noteFrequencies.Add("A4", 440);
        noteFrequencies.Add("A4S", 466);
        noteFrequencies.Add("B4", 494);
        noteFrequencies.Add("R", 400);

        List<string> song = new List<string>(){
    "E", "E", "G", "E", "R", "D", "C", "B", "R",
    "E", "E", "G", "E", "R", "D", "C", "B", "D", "C", "B",
            "R", "E", "E", "G", "E", "R", "D", "C", "B" };
        foreach (string s in song)
        {
            foreach (var x in noteFrequencies)
            {
                if (s == x.Key)
                    Console.Beep(x.Value, 300);
            }
        }


    }
    public static void Play(Dictionary<string, int> notes, List<string> song)
    {
        //רמז: השתמשו ב-Console.Beep(frequency, duration);

        int noteDuration = 300;//משך של כל צליל
                               // דוגמה לשימוש בצליל (אפשר למחוק):
                               // Console.Beep(440, noteDuration); // מנגן את התו "A" לשנייה 
                               //למשך 300 מילישניות

        //על מנת לייצר הפסקה (REST) בנגינה :
        //if (התו == "R")
        //{
        //				Thread.Sleep(restDuration);
        //Thread.Sleep(int  duration)- פעולה הגורמת לתוכנית להכנס למצב המתנה למספר המילישניות שהתקבלו בפרמטר

        //}

    }
    // =============================================
    // ========== משימת אתגר - מקום למילוי ==========
    // =============================================

    public static void RunChallengeMission()
    {
        // TODO: כתבו כאן את הקוד שלכם למשימת האתגר
        // צרו רשימת תגובות, סרקו אותה (מהסוף להתחלה!)
        // ומחקו פריטי ספאם

        Console.WriteLine("RunChallengeMission() is not implemented yet.");
    }
}
