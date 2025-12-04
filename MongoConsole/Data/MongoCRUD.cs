
using MongoConsole.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoConsole.Data
{
    public class MongoCRUD
    {
        private IMongoDatabase db;


        public MongoCRUD(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }



        // FULL CRUD


        //C
        public async Task<UserModel> AddUserById(string table, UserModel user)
        {
            var collection = db.GetCollection<UserModel>(table);
            await collection.InsertOneAsync(user);
            return user;
        }

        //R
        public async Task<List<UserModel>> GetAllUsers(string table)
        {
            var collection = db.GetCollection<UserModel>(table);
            var users = await collection.AsQueryable().ToListAsync();
            return users;
        }

        public async Task<UserModel> GetUser(string table, string id)
        {
            var collection = db.GetCollection<UserModel>(table);
            var result = await collection.Find(u => u.Id == id).FirstOrDefaultAsync();
            return result;
        }


        //U

        public async Task<UserModel> UpdateUser(string table, string id, UserModel updatedUser)
        {
            var collection = db.GetCollection<UserModel>(table);
            updatedUser.Id = id;

            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedUser);

            return updatedUser;
        }
        //public async Task<UserModel> UpdateUser(string table, string id, UserModel updatedUser)
        //{
        //    var collection = db.GetCollection<UserModel>(table);
        //    var filter = Builders<UserModel>.Filter.Eq("Id", id);

        //    var update = Builders<UserModel>.Update.Set("Name", updatedUser.Name);
        //    update.Set("Age", updatedUser.Age);
        //    update.Set("Adress", updatedUser.UserAdress);
        //    await collection.UpdateOneAsync(filter, update);

        //    return updatedUser;
        //}




        //D
        public async Task<String> DeleteUser(string table, string id)
        {
            var collection = db.GetCollection<UserModel>(table);

            await collection.DeleteOneAsync(x => x.Id == id);
            return "User was deleted";
        }

        public async Task<string> DeleteAllUsers(string table)
        {
            var collection = db.GetCollection<UserModel>(table);
            await collection.DeleteManyAsync(_ => true);
            return "deleting all";
        }


    }
}
