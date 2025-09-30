using SQLite;

namespace DefTBTG.DTO
{
    //config se tiver tempo DB deve ser baseada em DTO n
    //modelo. não só teria facilitado eu ter começado assim pq ia permitir fazer uma
    //diferenciação entre o model pro validator como da db como seria mais correto 
    public class ClienteDTO
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public int Age { get; set; }
        public string? Adress { get; set; }

        public ClienteDTO() { }
    }
}
