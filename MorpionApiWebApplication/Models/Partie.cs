namespace MorpionApi.Models
{
    public class Partie
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string?[] Plateau { get; set; } = new string?[9];
        public string Tour { get; set; } = "X";
        public string? Gagnant { get; set; } = null;
        public bool Terminee { get; set; } = false;
        public string? UserId { get; set; } // 👈 Ajout
    }
}