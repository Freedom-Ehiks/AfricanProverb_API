using AfricanProverAPI.DataContext;
using AfricanProverAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AfricanProverAPI.Services
{
    public class ProverbServices : IAfricanProverb
    {
        private readonly ProverDbcontext _context;
        public ProverbServices(ProverDbcontext context)
        {
            _context = context;
        }

        public async Task<List<AfricanProverb>> GetAfricanProverb(bool? IsActive)
        {
            if (IsActive == null)
            {
                return await _context.ProverbTable.ToListAsync();
            } 
            return await _context.ProverbTable.Where(obj => obj.IsActive).ToListAsync();
        }

        public async Task<AfricanProverb?> GetAfricanProverbByID(int id)
        {
            var proverbID = await _context.ProverbTable.FirstOrDefaultAsync(obj => obj.Id == id);
            return proverbID;
        }
        public async Task<AfricanProverb?> GetAfricanProverdbyTitle(string title)
        {
            var proverbTitle = await _context.ProverbTable.FirstOrDefaultAsync(obj => obj.Title == title);
            return proverbTitle;
        }
        public async Task<List<AfricanProverb>> GetAfricanProverdByLanguage(string language)
        {
            return await _context.ProverbTable
                .Where(p => p.Language == language)
                .ToListAsync();
        }


        public async Task<List<AfricanProverb>> GetAfricanProverdByCountry(string country)
        {
           return await _context.ProverbTable
                .Where(x => x.Country == country)
                .ToListAsync();
        }

        public async Task<List<AfricanProverb>> GetAfricanProverbByCategory(string category)
        {
          return await _context.ProverbTable
                .Where (x => x.Category == category)
                .ToListAsync();
        }
        public async Task<List<AfricanProverb>> GetAfricanProverdByAuthor(string author) 
        {
            return await _context.ProverbTable
                 .Where(x => x.Author == author)
                 .ToListAsync();
        }
        public async Task<AfricanProverb?> AddAfricanProverb(UpdataProverb add)
        {
            var AddProverb = new AfricanProverb
            {
                Language = add.Language,
                Title = add.Title,
                Author = add.Author,
                Meaning = add.Meaning,
                Category = add.Category,
                Country = add.Country,
                DateAdded = add.DateAdded,
                Likes = add.Likes,
            };
            _context.ProverbTable.Add(AddProverb);
            var result = await _context.SaveChangesAsync();
            return result >= 0 ? AddProverb : null;
        }
        public async Task<AfricanProverb?> UpdateAfricanProverbById(UpdataProverb obj)
        {
            var UpdateProverb = await _context.ProverbTable.FirstOrDefaultAsync(obj => obj.Id == obj.Id);
            if (UpdateProverb == null)
            {
                return null;
            }
            UpdateProverb.Language = obj.Language;
            UpdateProverb.Title = obj.Title;
            UpdateProverb.Meaning = obj.Meaning;
            UpdateProverb.Author = obj.Author;
            UpdateProverb.Category = obj.Category;
            UpdateProverb.Country = obj.Country;
            UpdateProverb.DateAdded = obj.DateAdded;
            UpdateProverb.Likes = obj.Likes;

            await _context.SaveChangesAsync();
            return UpdateProverb;
        }
        //public async Task<AfricanProverb?> UpdateAfricanProverbByLanguage(UpdataProverb obj)
        //{
        //    var UpdateProverb = await _context.ProverbTable.FirstOrDefaultAsync(obj => obj.Language == obj.Language);
        //    if (UpdateProverb == null)
        //    {
        //        return null;
        //    }
        //    UpdateProverb.Language = obj.Language;
        //    UpdateProverb.Title = obj.Title;
        //    UpdateProverb.Meaning = obj.Meaning;
        //    UpdateProverb.Author = obj.Author;
        //    UpdateProverb.Category = obj.Category;
        //    UpdateProverb.Country = obj.Country;
        //    UpdateProverb.DateAdded = obj.DateAdded;
        //    UpdateProverb.Likes = obj.Likes;

        //    await _context.SaveChangesAsync();
        //    return UpdateProverb;
        //}
        //public async Task<AfricanProverb?> UpdateAfricanProverbByAuthor(UpdataProverb obj)
        //{
        //    var UpdateProverb = await _context.ProverbTable.FirstOrDefaultAsync(obj => obj.Author == obj.Author);
        //    if (UpdateProverb == null)
        //    {
        //        return null;
        //    }
        //    UpdateProverb.Language = obj.Language;
        //    UpdateProverb.Title = obj.Title;
        //    UpdateProverb.Meaning = obj.Meaning;
        //    UpdateProverb.Author = obj.Author;
        //    UpdateProverb.Category = obj.Category;
        //    UpdateProverb.Country = obj.Country;
        //    UpdateProverb.DateAdded = obj.DateAdded;
        //    UpdateProverb.Likes = obj.Likes;

        //    await _context.SaveChangesAsync();
        //    return UpdateProverb;
        //}
         public async Task<bool> DeleteAfricanProverb(int id)
        {
            var DeleteProverb = await _context.ProverbTable.FindAsync(id);
            if (DeleteProverb == null) return false;

            _context.ProverbTable.Remove(DeleteProverb);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}