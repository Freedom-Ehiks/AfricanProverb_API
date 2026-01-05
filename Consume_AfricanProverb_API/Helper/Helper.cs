namespace Consume_AfricanProverb_API.Helper
{
    public class AfricanProverbAPI
    {
        public HttpClient Initial()
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7140");
            return client;
        }
    }
}
