using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal interface IBasicRepository<T>
    {
        T GetById(int id);
        List<T> GetAll();
        void Add(T item);

    }
    internal interface IAdvancedRepository<T> : IBasicRepository<T>
    {
        void Update(T item);
        void Delete(int id);

    }
    
    internal class UserRepository : IAdvancedRepository<User>
    {
        private List<User> users = new List<User>();
        public User GetById(int id)
        {
            User user = users.Find(u => u.Id == id);
            return user;
        }
        public List<User> GetAll()
        {
            return users;
        }
        public void Add(User item)
        {
            users.Add(item);
        }
        public void Update(User item)
        {
            User user = GetById(item.Id);

            user.Name = item.Name;
            user.Email = item.Email;
        }
        public void Delete(int id)
        {
            User user = GetById(id);

            users.Remove(user);
        }
    }
    internal class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
    }
}
