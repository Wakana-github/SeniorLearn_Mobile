using MongoDB.Bson;
using System;

namespace SeniorLearnWebApi.Data.Models;

public class Organisation
{
     public Organisation()
    {
        Name = "SeniorLearn";

    }
    public ObjectId Id { get; set; }
        public string Name { get; set; }
}
