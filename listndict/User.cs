using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace listndict
{
    public class User
    {
        public string Username { get; set; }
        public List<string> Friends { get; private set; }

        public User(string username) {
            Username = username;
            Friends = new List<string>();
        }

        public bool AddFriend(string friendName)
        {
            if (friendName == null)
                return false;
            foreach (string x in Friends) 
                if (x == friendName) return false;
            Friends.Add(friendName);
            Console.WriteLine($"{friendName} has been added successfully!");
            return true;       
        }
        public bool RemoveFriend(string friendName)
        {
            if (friendName == null)
                return false;
            foreach (string x in Friends)
                if (x == friendName)
                {
                    Friends.Remove(friendName);
                    Console.WriteLine($"{friendName} has been removed!");
                    return true;
                }
            return false;
        }
        public void PrintFriends()
        {
            Console.WriteLine($"{Username}'s friends: ");
            foreach (string x in Friends)
            {
                Console.WriteLine($"- {x}");
            }   
        }
        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> friendsSquared = new Dictionary<string, List<string>>();
            User currentFriend = this;
            foreach (string x in Friends)
            {
                foreach (var y in network)
                {
                    if (x == y.Key)
                        currentFriend = y.Value;
                }
                if (currentFriend != this)
                {
                    friendsSquared.Add(currentFriend.Username, currentFriend.Friends);
                    currentFriend = this;
                }
            }
                if (friendsSquared == null)
                    return null;

                return friendsSquared;

        }
    }
}
