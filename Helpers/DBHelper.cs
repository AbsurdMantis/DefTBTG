using DefTBTG.DTO;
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
            _connectAsync.CreateTableAsync<ClienteDTO>().Wait();
        }

        public Task<int> Create(ClienteDTO client)
        {
            return _connectAsync.InsertAsync(client);
        }

        public Task<List<ClienteDTO>> GetAll()
        {
            return _connectAsync.Table<ClienteDTO>().ToListAsync();
        }

        public Task<ClienteDTO> GetById(int id)
        {
            return _connectAsync.FindAsync<ClienteDTO>(id);
        }

        public Task<int> Update(ClienteDTO clientUpdate)
        {
            return _connectAsync.UpdateAsync(clientUpdate);
        }

        public Task<int> Delete(int id)
        {
            return _connectAsync.DeleteAsync<ClienteDTO>(id);
        }


        public async Task CloseConnectionAsync()
        {
            await _connectAsync.CloseAsync();
        }
    }
}