using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.Settings
{
    public class ElasticSearchSettings
    {
        public string Url { get; set; } = default!;
        public string Index { get; set; } = default!;
    }
}
