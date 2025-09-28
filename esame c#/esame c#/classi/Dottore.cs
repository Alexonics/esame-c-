namespace esame_c_.classi
{
    public class Dottore
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public string Specializzazione { get; set; } = null!;
        public List<Paziente> Pazienti { get; set; } = new List<Paziente>();
    }

}
