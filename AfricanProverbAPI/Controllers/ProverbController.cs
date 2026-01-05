using AfricanProverAPI.Models;
using AfricanProverAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfricanProverAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProverbController : ControllerBase
    {
        private readonly IAfricanProverb _africanProverb;
        public ProverbController(IAfricanProverb africanProverb)
        {
            _africanProverb = africanProverb;
        }

        [HttpGet]
        public async Task<IActionResult> GetAfricanProverb([FromQuery] bool? IsActive = null)
        {
            var getProverb = await _africanProverb.GetAfricanProverb(IsActive);
            return Ok(getProverb);
        }
        [HttpGet("id/{id:int}")]
        public async Task<IActionResult> GetAfricanProverbByID(int id)
        {
            var getProverbID = await _africanProverb.GetAfricanProverbByID(id);
            if (getProverbID == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbID);
        }
        [HttpGet("title/{title}")]
        public async Task<IActionResult> GetAfricanProverdbyTitle(string title)
        {
            var getProverbTitle = await _africanProverb.GetAfricanProverdbyTitle(title);
            if (getProverbTitle == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbTitle);
        }
        [HttpGet("language/{language}")]
        public async Task<IActionResult> GetAfricanProverdByLanguage(string language)
        {
            var getProverbLanguage = await _africanProverb.GetAfricanProverdByLanguage(language);
            if (getProverbLanguage == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbLanguage);
        }
        [HttpGet("country/{country}")]
        public async Task<IActionResult> GetAfricanProverdByCountry(string country)
        {
            var getProverbCountry = await _africanProverb.GetAfricanProverdByCountry(country);
            if (getProverbCountry == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbCountry);
        }
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetAfricanProverbByCategory(string category)
        {
            var getProverbCategory = await _africanProverb.GetAfricanProverbByCategory(category);
            if (getProverbCategory == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbCategory);
        }
        [HttpGet("author/{author}")]
        public async Task<IActionResult> GetAfricanProverdByAuthor(string author)
        {
            var getProverbAuthor = await _africanProverb.GetAfricanProverbByCategory(author);
            if (getProverbAuthor == null)
            {
                return NotFound(new { message = "News not found" });
            }
            return Ok(getProverbAuthor);
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddAfricanProverb([FromBody] UpdataProverb add)
        {
            var proverbDetails = await _africanProverb.AddAfricanProverb(add);
            if (proverbDetails == null)
            {
                return BadRequest();
            }
            return Ok(new
            {
                id = proverbDetails.Id,
                title = proverbDetails.Title,
                author = proverbDetails.Author,
                language = proverbDetails.Language,
                dateAdded = proverbDetails.DateAdded,
                meaning = proverbDetails.Meaning,
                category = proverbDetails.Category,
                country = proverbDetails.Country,
                likes = proverbDetails.Likes,

            });
        }
        [HttpPut("id/{id:int}")]
        public async Task<IActionResult> UpdateAfricanProverbById([FromBody] UpdataProverb obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            var updateProverb = await _africanProverb.UpdateAfricanProverbById(obj);
            if (updateProverb == null)
            {
                return NotFound("News not found.");
            }
            return Ok(updateProverb);
        }

        //[HttpPut("title/{title}")]
        //public async Task<IActionResult> UpdateAfricanProverbByAuthor([FromBody] UpdataProverb obj)
        //{
        //    if (obj == null)
        //    {
        //        return BadRequest();
        //    }
        //    var updateTitle = await _africanProverb.UpdateAfricanProverbByAuthor(obj);
        //    if (updateTitle == null)
        //    {
        //        return NotFound("News not found.");
        //    }
        //    return Ok(updateTitle);
        //}
        //[HttpPut("language/{language}")]
        //public async Task<IActionResult> UpdateAfricanProverbByLanguage([FromBody] UpdataProverb obj)
        //{
        //    if (obj == null)
        //    {
        //        return BadRequest();
        //    }
        //    var updateLanguage = await _africanProverb.UpdateAfricanProverbByLanguage(obj);
        //    if (updateLanguage == null)
        //    {
        //        return NotFound("News not found.");
        //    }
        //    return Ok(updateLanguage);
        //}

       

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAfricanProverb(int id)
        {
            var isDeleted = await _africanProverb.DeleteAfricanProverb(id);

            if (!isDeleted)
                return NotFound(new { message = "Proverb Not Found" });

            return Ok(new { message = "Proverb deleted successfully." });
        }

    }
}
