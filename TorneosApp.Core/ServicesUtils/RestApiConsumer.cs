
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace ServicesUtils;

public class RestApiConsumer
{
    private readonly IHttpClientFactory _clientFactory;

    public RestApiConsumer(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<O?> ConsumeGet<O>(string url, Dictionary<string,string?>? parameters = null, Dictionary<string,string?>? headers = null)
    {
        try
        {
            var client = _clientFactory.CreateClient();

            if(parameters is not null)
            {
                url = QueryHelpers.AddQueryString(url, parameters);
            }

            var request = new HttpRequestMessage(HttpMethod.Get,url);

            if(headers is not null)
            {
                foreach(KeyValuePair<string, string?> header in headers)
                {
                    request.Headers.Add(header.Key,header.Value);
                }
            }

            HttpResponseMessage responseMessage = await client.SendAsync(request);


            responseMessage.EnsureSuccessStatusCode();
            return await responseMessage.Content.ReadFromJsonAsync<O>();
        } catch (HttpRequestException e)
        {
            Console.WriteLine($"Request error: {e.Message}");
            return default(O);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unexpected error: {e.Message}");
            return default(O);
        }
    }
}