/* Author: Inzy
 * Date: 2025-09-23
 * Purpose: To create a practice framework for each class
 * 
 * 1) Give program class I want to study ->
 * 2) Program should go to *database* ( we don't have this yet, so just a bank or function ) ->
 * 3) Function should cycle through stored questions, banking answers ->
 * 4) After cycle is done, program should show answered questions with:
 *      Question
 *      User Answer
 *      Correct Answer
 *
 *  NEED TO DO:
 *  CREATE AN ARRAY OF STRINGS AS TEMP DATA BASE ROLL FOR QUESTIONS AND STORE 
 */
using System;
using System.Diagnostics;
using static System.Console;

namespace PracticeThing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Available Classes to study
            //class2270 = "2270",
            //    class2260 = "2260",
            //    class1175 = "1175",
            //    class1280 = "1280";

            // Opening Phrase and study options
            WriteLine("Please choose which program to study:\n" +
                       "CSIS - 2270 - Networking (2270)\n" +
                       "CSIS - 2260 - Operating Systems (2260)\n" +
                       "CSIS - 1175 - Intro To Programming (1175)\n" +
                       "CSIS - 1280 - MultiMedia Web Design (1280)\n");
            string choice = ReadLine();

            // Check for bools / Displaying The users choice / Run Study Function
            // Make call to function or database

            // Networking Switch
            if (choice == "2270")
            {
                StudyNetworking();
            }

            // Operating Systems Switch
            else if (choice == "2260")
            {
                StudyOS();
            }

            // Intro To Programming Switch
            else if (choice == "1175")
            {
                StudyProgramming();
            }

            // Multimedia Web Design Switch
            else if (choice == "1280")
            {
                StudyWebDesign();
            }

            // You fucked up switch
            else
            {
                WriteLine("No Selection Made");
            }


        }

        // Each Study topic should have its own function that runs. 
        // Networking  Study Point
        static void StudyNetworking()
        {
            // Opening Phrase and loop initiation
            WriteLine("You chose to study networking, welcome to hell.");
            bool run = true;
            int practiceCount = 0;
            while (run)
            {
                if (practiceCount == 10)
                {
                    break;
                }
                // Add Count before Readout to Display proper Question #
                WriteLine($"Question {++practiceCount}:");
                // For each question in bank Display Question
            }
        }

        // Operating Systems Study Point
        static void StudyOS()
        {
            // Opening Phrase and loop initiation
            WriteLine("You chose to study Operating Systems. Buckle up and grab a pad." +
                      "Don't forget to do some fetch/exec cycles by hannd too. Page 69.");
            bool run = true;
            int practiceCount = 0;
            while (run)
            {
                if (practiceCount == 10)
                {
                    break;
                }
                // Add Count before Readout to Display proper Question #
                WriteLine($"Question {++practiceCount}:");
                // For each question in bank Display Question
            }
        }

        // Intro To Programming Study Point
        static void StudyProgramming()
        {
            // Opening Phrase and loop initiation
            WriteLine("You chose to study Intro To Programming. Ice them wrists.");
            bool run = true;
            int practiceCount = 0;
            while (run)
            {
                if (practiceCount == 10)
                {
                    break;
                }
                // Add Count before Readout to Display proper Question #
                WriteLine($"Question {++practiceCount}:");
                // For each question in bank Display Question
            }
        }

        // Multimedia Web Design Study Point
        static void StudyWebDesign()
        {
            // Opening Phrase and loop initiation
            WriteLine("You chose to study Multimedia Web Design. Get Funky.");
            bool run = true;
            int practiceCount = 0;
            while (run)
            {
                if (practiceCount == 10)
                {
                    break;
                }
                // Add Count before Readout to Display proper Question # (+1)
                WriteLine($"Question {++practiceCount}:");
                // For each question in bank Display Question
                int x = 3;
                int num;
                num = --x;
                WriteLine(num);
            }
        }

    }
}
