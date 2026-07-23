using Arenio.Application.Abstracts.Services;
using Arenio.Application.Settings;
using Arenio.Domain.Entities;
using Arenio.Domain.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Services
{
    public class ElasticSearchService : IElasticSearchService
    {
        private readonly ElasticsearchClient _client;
        private readonly ElasticSearchSettings _settings;

        public ElasticSearchService(
            ElasticsearchClient client,
            IOptions<ElasticSearchSettings> options)
        {
            _client = client;
            _settings = options.Value;
        }

        public async Task IndexStadiumAsync(Stadium stadium)
        {
            var document = new StadiumDocument
            {
                Id = stadium.Id,
                Name = stadium.Name,
                City = stadium.City,
                Description = stadium.Description,
                PricePerHour = stadium.PricePerHour
            };

            await _client.IndexAsync(
                document,
                idx => idx
                    .Index(_settings.Index)
                    .Id(document.Id));
        }

        public async Task UpdateStadiumAsync(Stadium stadium)
        {
            var document = new StadiumDocument
            {
                Id = stadium.Id,
                Name = stadium.Name,
                City = stadium.City,
                Description = stadium.Description,
                PricePerHour = stadium.PricePerHour
            };

            await _client.UpdateAsync<StadiumDocument, StadiumDocument>(
                _settings.Index,
                document.Id,
                u => u.Doc(document));
        }

        public async Task DeleteStadiumAsync(Guid id)
        {
            await _client.DeleteAsync<StadiumDocument>(
    id,
    d => d.Index(_settings.Index));
        }

        public async Task<List<StadiumDocument>> SearchAsync(string text)
        {
            var response = await _client.SearchAsync<StadiumDocument>(s => s
                .Index(_settings.Index)
                .Query(q => q
                    .MultiMatch(mm => mm
                        .Query(text)
                        .Fields(new[]
                        {
                        "name",
                        "city",
                        "description"
                        }))));

            return response.Documents.ToList();
        }
    }
}
