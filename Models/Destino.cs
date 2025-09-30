namespace AgenciaTurismo.Models
{
    public class Destino
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Pais { get; set; }

        public ICollection<PacoteTuristico>? Pacotes { get; set; } = new List<PacoteTuristico>();
    }
}
