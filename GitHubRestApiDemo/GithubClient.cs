namespace GitHubRestApiDemo
{
    public class GithubClient(HttpClient httpClient)
    {

        public async Task<object?> GetUserAsync(string apiKey)
        {


            if (string.IsNullOrEmpty(apiKey))
            {
                throw new ArgumentException("API key is required", nameof(apiKey));
            }

            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            try
            {
                var response = await httpClient.GetAsync($"users");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadFromJsonAsync<object>();
                return content;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public async Task<object?> GetRepositoriesAsync(string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new ArgumentException("API key is required", nameof(apiKey));
            }

            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            try
            {
                var response = await httpClient.GetAsync("user/repos?sort=updated&per_page=10&direction=desc");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadFromJsonAsync<object>();
                return content;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
