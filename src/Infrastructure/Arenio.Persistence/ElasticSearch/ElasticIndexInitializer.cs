using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.ElasticSearch
{
    public static class ElasticIndexInitializer
    {


       
            public static async Task InitializeAsync(IServiceProvider serviceProvider)
            {
                using var scope = serviceProvider.CreateScope();

                var client = scope.ServiceProvider.GetRequiredService<ElasticsearchClient>();
            var ping = await client.PingAsync();

            Console.WriteLine($"Ping success: {ping.IsSuccess()}");
            Console.WriteLine(ping.DebugInformation);
            var exists = await client.Indices.ExistsAsync("stadiums");

                Console.WriteLine($"Exists: {exists.Exists}");

                if (!exists.Exists)
                {
                
                var response = await client.Indices.CreateAsync("stadiums");

                    Console.WriteLine($"Success: {response.IsSuccess()}");

                    if (!response.IsSuccess())
                    {
                        throw new Exception(response.DebugInformation);
                    }
                }
            
        }

    }
}
