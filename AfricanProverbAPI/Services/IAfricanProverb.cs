using AfricanProverAPI.Models;

namespace AfricanProverAPI.Services
{
    public interface IAfricanProverb
    {
        Task<List<AfricanProverb>> GetAfricanProverb(bool? IsActive);
        public Task<AfricanProverb?> GetAfricanProverbByID(int id);
        public Task<AfricanProverb?> GetAfricanProverdbyTitle(string title);
        Task<List<AfricanProverb>> GetAfricanProverdByLanguage(string language);
        Task<List<AfricanProverb>> GetAfricanProverdByCountry(string country);
        Task<List<AfricanProverb>> GetAfricanProverbByCategory(string category);
        Task<List<AfricanProverb>> GetAfricanProverdByAuthor(string author);
        public Task<AfricanProverb?> AddAfricanProverb(UpdataProverb add);
        public Task<AfricanProverb?> UpdateAfricanProverbById(UpdataProverb obj);
        //public Task<AfricanProverb?> UpdateAfricanProverbByAuthor(UpdataProverb obj);
        //public Task<AfricanProverb?> UpdateAfricanProverbByLanguage(UpdataProverb obj);
        public Task<bool> DeleteAfricanProverb(int id);

    }
}
    