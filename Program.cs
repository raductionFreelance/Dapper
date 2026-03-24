using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Text.Json;

namespace ConsoleApp1
{
    public class Buyer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string BirthDate { get; set; } = null!;
        public string Sex { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        
        public string? Interests { get; set; } 
        public List<string> InterestsList => string.IsNullOrEmpty(Interests) 
            ? new List<string>() 
            : JsonSerializer.Deserialize<List<string>>(Interests) ?? new List<string>();
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    class Program
    {
        private const string ConnectionString = @"Server=RaductionPc\Test;Database=Clients&Sales;Trusted_Connection=True;TrustServerCertificate=True";

        static async Task Main(string[] args)
        {
            while (true)
            {
                using (IDbConnection db = new SqlConnection(ConnectionString))
                {
                    string sql1 = @"select Interests from Buyers where Interests in not null";
                    var result1 = db.Query<string>(sql1).ToString();
                    var allInterests = result1
                        .SelectMany(json => JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>())
                        .ToList();
                    var topInterests = allInterests
                        .GroupBy(name => name)
                        .Select(group => new { 
                            Name = group.Key, 
                            Count = group.Count() 
                        })
                        .OrderByDescending(x => x.Count)
                        .Take(3)
                        .ToList();

                    var topProduct = topInterests.FirstOrDefault();
                    
                    string sql2 = @"select Interests from Buyers where Interests in not null";
                    var result2 = db.Query<string>(sql1).ToString();
                    var interests = result2
                        .SelectMany(json => JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>())
                        .ToList();
                    var resInterests = interests
                        .GroupBy(name => name)
                        .Select(group => new { 
                            Name = group.Key, 
                            Count = group.Count() 
                        })
                        .OrderBy(x => x.Count)
                        .Take(3)
                        .ToList();

                    var product = topInterests.FirstOrDefault();


                    string sql3 = @"
                                  select top 3 Section.Name as SectionName, count(p.Id) as ProductCount
                                  from Buyers b 
                                  cross apply openjson(b.Interests) as Section
                                  left join Products p on p.Name like '%' + Section.value + '%'
                                  group by Section.value
                                  order by ProductCount DESC
                                  ";
                    var results3 = db.Query(sql3).ToList();

                    string sql4 = @"
                                  select top 1 Section.Name as SectionName, count(p.Id) as ProductCount
                                  from Buyers b 
                                  cross apply openjson(b.Interests) as Section
                                  left join Products p on p.Name like '%' + Section.value + '%'
                                  group by Section.value
                                  order by ProductCount DESC
                                  ";
                    var results4 = db.Query(sql4).ToList();
                    
                    string sql5 = @"
                                  select top 3 Section.Name as SectionName, count(p.Id) as ProductCount
                                  from Buyers b 
                                  cross apply openjson(b.Interests) as Section
                                  left join Products p on p.Name like '%' + Section.value + '%'
                                  group by Section.value
                                  order by ProductCount ASC
                                  ";
                    var results5 = db.Query(sql5).ToList();

                    string sql6 = @"
                                  select *
                                  from Products p
                                  where datediff(day, getdate(), [End]) <= 3 and [End] > = getdate()
                                  ";
                    var results6 = db.Query(sql6).ToList();

                    string sql7 = @"
                                  select *
                                  from Products p
                                  where [End] < getdate()
                                  ";
                    var results7 = db.Query(sql7).ToList();
                    
                    
                }

                
            }
        }
    }
}