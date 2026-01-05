using AfricanProverAPI.Models;
using Consume_AfricanProverb_API.Helper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Consume_AfricanProverb_API.Controllers
{
    public class ClientController : Controller
    {
        private readonly AfricanProverbAPI _api = new AfricanProverbAPI(); // Use the helper class

        public async Task<IActionResult> Index()
        {
            List<AfricanProverb> _africanProverb = new List<AfricanProverb>();
            HttpClient client = _api.Initial();

            HttpResponseMessage res = await client.GetAsync("/api/Proverb");
            if (res.IsSuccessStatusCode)
            {
                var result = await res.Content.ReadAsStringAsync(); // Await the response correctly
                _africanProverb = JsonConvert.DeserializeObject<List<AfricanProverb>>(result) ?? new List<AfricanProverb>(); // Ensure it's never null
            }
            return View(_africanProverb);
        }
    }
}
