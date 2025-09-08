using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace github_activity
{
    public class GithubEventDto
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public UserDto Actor { get; set; }

        [JsonPropertyName("repo")]
        public RepositoryDto Repo { get; set; }
    }
}
