using apidoga;
using System.Net;
using System.Net.Http.Json;

namespace apitest
{
    public class Tests
    {
        [ClassDataSource<WebApplicationFactory>(Shared = SharedType.PerTestSession)]
        public required WebApplicationFactory WebApplicationFactory { get; init; }

        [Test]
        public async Task GetAllTest()
        {
            var client = WebApplicationFactory.CreateClient();

            var response = await client.GetFromJsonAsync<List<Order>>("http://localhost:5248/getall");

            await Assert.That(response.Count).IsGreaterThan(0);
        }

        [Test]
        public async Task GetOneTest()
        {
            var client = WebApplicationFactory.CreateClient();

            var response = await client.GetFromJsonAsync<Order>("http://localhost:5248/getone/2");

            await Assert.That(response.Id).IsEqualTo(2);
            await Assert.That(response.ProductName).IsEqualTo("Fehér liliom");
            await Assert.That(response.Quantity).IsEqualTo(3);

        }
        [Test]
        public async Task PostOneTest()
        {
            var client = WebApplicationFactory.CreateClient();
            var body = new Order
            {
                ProductName = "a",
                Quantity = 1,
                Price = 2,
                Created = DateTime.Now,
                ProductType = 0
            };
            var response = await client.PostAsJsonAsync("http://localhost:5248/new-order", body);
            await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);

        }
        [Test]
        public async Task PutOneTest()
        {
            var client = WebApplicationFactory.CreateClient();
            var body = new Order
            {
                ProductName = "aa",
                Quantity = 12,
                Price = 32,
                Created = DateTime.Now,
                ProductType = 0
            };
            var response = await client.PutAsJsonAsync("http://localhost:5248/edit-order/103", body);

            await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);

        }
        [Test]
        public async Task DeleteOneTest()
        {
            var client = WebApplicationFactory.CreateClient();

            var response = await client.DeleteAsync("http://localhost:5248/delete/103");
            Assert.That(response.StatusCode.Equals(200));

        }
    }
}
