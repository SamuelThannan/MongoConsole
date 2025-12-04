using DnsClient;
using MongoConsole.Data;
using MongoConsole.Models;
using MongoDB.Driver;

namespace MongoConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            UserModel user = new UserModel
            {
                Name = "Robin Kamo",
                Age = 34,
                UserAdress = new Adress
                {
                    Street = "Potatostreet",
                    City = "Gotham",
                    State = "Angered",
                    ZipCode = "42440"
                }
            };
            await AddUser();
            await GetAllUsers();
            await GetUserById("123123123");
            await DeleteUser("123412312");
            await UpdateUser(user);
            await WipeDatabase();

        }
        static async Task<string> AddUser()
        {
            MongoCRUD service = new MongoCRUD("UserModel");
            
            UserModel user = new UserModel
            {
                Name = "Robin Kamo",
                Age = 34,
                UserAdress = new Adress
                {
                    Street = "Potatostreet",
                    City = "Gotham",
                    State = "Angered",
                    ZipCode = "42440"
                }
            };
            await service.AddUserById("Users", user);

            return "User was added succesfully";
        }

        //CREATE User

        //SHOW all users
        static async Task GetAllUsers()
        {
            MongoCRUD service = new MongoCRUD("UserModel");

            Console.WriteLine("All users: ");
            var users = await service.GetAllUsers("Users");
            foreach(var user in users)
            {
                Console.WriteLine(user.Name);
            }
        }

        // UPDATE
        static async Task<UserModel> UpdateUser(UserModel user)
        {
            MongoCRUD service = new MongoCRUD("UserModel");
            return await service.UpdateUser("Users", user.Id, user);
        }

        //DELETE ALL
        static async Task<string> WipeDatabase()
        {
            MongoCRUD service = new MongoCRUD("UserModel");

            return await service.DeleteAllUsers("Users");
        }
        //DELETE
        static async Task<string> DeleteUser(string id)
        {
            MongoCRUD service = new MongoCRUD("UserModel");
            var userToDelete = await service.DeleteUser("Users", id);
            return "User was deleted";
        }

        //GET BY ID
        static async Task<UserModel> GetUserById(string id)
        {
            MongoCRUD service = new MongoCRUD("UserModel");
            var userToFind = await service.GetUser("Users", id);
            Console.WriteLine($"User was found: {userToFind.Id} {userToFind.Name}");
            return userToFind;
        }

    }
}
