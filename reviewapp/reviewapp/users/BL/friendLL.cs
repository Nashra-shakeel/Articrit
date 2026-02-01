using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace reviewapp.users.BL
{
    public class friendLL
    {
        private friendNodeBL head;

        public void AddFollow(int followerId, int followingId)
        {
            friendNodeBL newNode = new friendNodeBL(followerId, followingId);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                friendNodeBL current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }
        public void LoadFromDatabase()
        {
            string query = "SELECT userID1, userID2 FROM friends";
            var reader = DatabaseHelper.Instance.getData(query);

            while (reader.Read())
            {
                int userId1 = reader.GetInt32(0);
                int userId2 = reader.GetInt32(1);
                AddFollow(userId1, userId2);
            }
            reader.Close();
        }
        public bool IsFollowing(int followerId, int followingId)
        {
            friendNodeBL current = head;
            while (current != null)
            {
                if (current.FollowerId == followerId && current.FollowingId == followingId)
                {
                    return true;

                }
                current = current.Next;
            }
            return false;
        }
        public List<int> GetFollowingIds(int userId)
        {
            List<int> followingIds = new List<int>();
            friendNodeBL current = head;

            while (current != null)
            {
                if (current.FollowerId == userId)
                {
                    followingIds.Add(current.FollowingId);

                }
                current = current.Next;
            }
            return followingIds;
        }
        public List<int> GetFollowers(int userId)
        {
            List<int> followers = new List<int>();
            friendNodeBL current = head;

            while (current != null)
            {
                if (current.FollowingId == userId) // userID2 is the person being followed
                {
                    followers.Add(current.FollowerId); // userID1 is the follower
                }
                current = current.Next;
            }

            return followers;
        }
        public List<string> GetFollowerUsernames(int userId)
        {
            List<string> followerUsernames = new List<string>();
            List<int> followerIds = GetFollowers(userId);

            foreach (int followerId in followerIds)
            {
                userBL user = userBL.UserList.FindUserById(followerId);
                if (user != null)
                {
                    followerUsernames.Add(user.Username);
                }
            }

            return followerUsernames;
        }

        public List<string> GetFollowingUsernames(int userId)
        {
            List<string> followingUsernames = new List<string>();
            List<int> followingIds = GetFollowingIds(userId);

            foreach (int followingId in followingIds)
            {
                userBL user = userBL.UserList.FindUserById(followingId);
                if (user != null)
                {
                    followingUsernames.Add(user.Username);
                }
            }

            return followingUsernames;
        }
        public List<userBL> GetFriendsSortedByUsername(int userId)
        {
            List<string> friendUsernames = GetMutualFriendsUsernames(userId);
            List<userBL> friends = new List<userBL>();
            foreach (string username in friendUsernames)
            {
                userBL user = userBL.UserList.FindUserByUsername(username);
                if (user != null)
                {
                    friends.Add(user);

                }
            }
            for (int i = 0; i < friends.Count - 1; i++)
            {
                for (int j = 0; j < friends.Count - i - 1; j++)
                {
                    if (string.Compare(friends[j].Username, friends[j + 1].Username) > 0)
                    {
                        userBL temp = friends[j];
                        friends[j] = friends[j + 1];
                        friends[j + 1] = temp;
                    }
                }
            }

            return friends;
        }
        public List<string> GetMutualFriendsUsernames(int userId)
        {
            List<string> mutualFriends = new List<string>();
            List<int> following = GetFollowingIds(userId);

            foreach (int followedId in following)
            {
                if (IsFollowing(followedId, userId)) 
                {
                    userBL user = userBL.UserList.FindUserById(followedId);
                    if (user != null)
                    {
                        mutualFriends.Add(user.Username);

                    }
                }
            }
            return mutualFriends;
        }
        public int GetFollowerCount(int userId)
        {
            int count = 0;
            friendNodeBL current = head;
            while (current != null)
            {
                if (current.FollowingId == userId)
                {
                    count++;

                }
                current = current.Next;
            }
            return count;
        }

        public int GetFollowingCount(int userId)
        {
            int count = 0;
            friendNodeBL current = head;
            while (current != null)
            {
                if (current.FollowerId == userId)
                {
                    count++;
                }
                current = current.Next;
            }
            return count;
        }
    }
}
