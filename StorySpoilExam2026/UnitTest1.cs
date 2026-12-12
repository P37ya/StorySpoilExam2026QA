using StorySpoilExam2026.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace StorySpoilExam2026
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";
        private const string Username = "pety_97";
        private const string Password = "Petya1997";
        private static RestClient client = null;
        public static string? StoryId;

        [OneTimeSetUp]

        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                username = Username,
                password = Password,
            });
            RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(loginResponse.Data.AccessToken, Is.Not.Null.And.Not.Empty, "Authentication response data is null or empty");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateStory()
        {
            var story = new StoryDTO
            {
                Title = "My Beautiful Story",
                Description = "This is a wonderful story",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(story);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(result!.StoryId, Is.Not.Null);
            Assert.That(result!.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(result.Msg, Is.EqualTo("Successfully created!"));

            StoryId = result.StoryId;
        }

        [Test, Order(2)]
        public async Task EditStory()
        {
            var story = new StoryDTO
            {
                Title = "Edited Beautiful Story",
                Description = "This is an edited wonderful story",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{StoryId}", Method.Put);
            request.AddJsonBody(story);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(result!.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllStories()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var result = JsonSerializer.Deserialize<List<StoryDTO>>(response.Content!);

            Assert.That(result, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(5)]
        public async Task DeleteStory()
        {
            var request = new RestRequest($"/api/Story/Delete/{StoryId}", Method.Delete);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(result!.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(6)]
        public async Task CreateStoryWithoutRequiredFields()
        {
            var story = new StoryDTO
            {
                Title = "",
                Description = "",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(story);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(7)]
        public async Task EditNonExistingStory()
        {
            var story = new StoryDTO
            {
                Title = "Test Story",
                Description = "Test Description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Edit/999999", Method.Put);
            request.AddJsonBody(story);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(result!.Msg, Does.Contain("No spoilers"));
        }

        [Test, Order(8)]
        public async Task DeleteNonExistingStory()
        {
            var request = new RestRequest("/api/Story/Delete/999999", Method.Delete);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);

            Assert.That(result!.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }
    }
}
