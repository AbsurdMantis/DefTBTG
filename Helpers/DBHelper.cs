using DefTBTG.Models;
using SQLite;

namespace DefTBTG.Helpers
{
    public class DBHelper
    {
        //como a gente não vai implementar um search ou um filtro agora não precisa usar nenhum conceito de EF ou LINQ, busca direto da tabela no id

        private readonly SQLiteAsyncConnection _connectAsync;

        public DBHelper(string path)
        {
            _connectAsync = new SQLiteAsyncConnection(path);
            _connectAsync.CreateTableAsync<Cliente>().Wait();
        }

        public Task<int> Create(Cliente client)
        {
            return _connectAsync.InsertAsync(client);
        }

        public Task<List<Cliente>> GetAll()
        {
            return _connectAsync.Table<Cliente>().ToListAsync();
        }

        public Task<Cliente> GetById(int id)
        {
            return _connectAsync.FindAsync<Cliente>(id);
        }

        public Task<int> Update(Cliente clientUpdate)
        {
            return _connectAsync.UpdateAsync(clientUpdate);
        }

        public Task<int> Delete(int id)
        {
            return _connectAsync.DeleteAsync<Cliente>(id);
        }


        public async Task CloseConnectionAsync()
        {
            await _connectAsync.CloseAsync();
        }
    }
}