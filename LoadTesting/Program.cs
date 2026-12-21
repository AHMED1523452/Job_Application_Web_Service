using NBomber.CSharp;
using NBomber.Contracts;

var client = new HttpClient();

var scenario = Scenario.Create(
      "get_home", async ctx =>
      {
          var result = await client.GetAsync("https://localhost:7272/api/candidates?page=1&pageSize=10&orderBy=CreatedAt&orderDesc=true");
          return result.IsSuccessStatusCode
                     ? Response.Ok();
      });