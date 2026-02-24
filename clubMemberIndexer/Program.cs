using System;
using System.Drawing;

namespace clubMemberIndexer
{

    class ClubMembers
    {
        public const int Size = 15;  // global variable
        private string[] Members = new string[Size];
        public string ClubType { get; set; }
        public string ClubLocation { get; set; }
        public string MeetingDate { get; set; }

        // constructor
        public ClubMembers(string type, string location, string date)
        {
            ClubType = type;
            ClubLocation = location;
            MeetingDate = date;
        }
        //indexer get and set methods
        // Indexer
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < Size)
                    return Members[index];
                else
                    throw new IndexOutOfRangeException("Invalid member index.");
            }
            set
            {
                if (index >= 0 && index < Size)
                    Members[index] = value;
                else
                    throw new IndexOutOfRangeException("Invalid member index.");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ClubMembers racerClub = new ClubMembers("Racing Club", "Local Raceway", "Friday Evenings, 12a to 4p");
            racerClub[0] = "Dale";
            racerClub[1] = "Richard";
            racerClub[2] = "Kurt";
            racerClub[3] = "Kyle";
            Console.WriteLine($"We are the {racerClub.ClubType}. We meet at the {racerClub.ClubLocation} on {racerClub.MeetingDate}");
            Console.WriteLine("Meet our members!");
            Console.WriteLine();
            for (int i = 0; i < ClubMembers.Size; i++)
            {
                if (racerClub[i] != string.Empty)
                    Console.WriteLine(racerClub[i]);
            }

        }
    }
}