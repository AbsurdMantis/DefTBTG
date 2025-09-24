
using SQLite;

namespace DefTBTG.Models
{
    //inb4: retornar esses props pra required dps de config DTO pra db
    public class Cliente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }

        public string Age { get; set; }
        public string Adress { get; set; }
    }
}
