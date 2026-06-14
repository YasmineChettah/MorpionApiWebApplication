using MorpionApi.Models;

namespace MorpionApi.Services
{
    public class MorpionService
    {
        private static Dictionary<Guid, Partie> _parties = new();

        public Partie CreerPartie(string userId)
        {
            var partie = new Partie { UserId = userId };
            _parties[partie.Id] = partie;
            return partie;
        }

        public Partie? ObtenirPartie(Guid id, string userId)
        {
            _parties.TryGetValue(id, out var partie);
            if (partie == null || partie.UserId != userId) return null;
            return partie;
        }

        public (Partie? partie, string? erreur) JouerCoup(Guid id, int case_, string userId)
        {
            if (!_parties.TryGetValue(id, out var partie))
                return (null, "Partie introuvable");

            if (partie.UserId != userId)
                return (null, "Accès interdit");

            if (partie.Terminee)
                return (partie, "La partie est déjà terminée");

            if (case_ < 0 || case_ > 8)
                return (partie, "Case invalide (0-8)");

            if (partie.Plateau[case_] != null)
                return (partie, "Case déjà occupée");

            // Coup du joueur
            partie.Plateau[case_] = "X";

            if (VerifierGagnant(partie.Plateau, "X"))
            {
                partie.Gagnant = "X";
                partie.Terminee = true;
                return (partie, null);
            }

            if (PlatonPlein(partie.Plateau))
            {
                partie.Gagnant = "Match nul";
                partie.Terminee = true;
                return (partie, null);
            }

            // Coup du bot
            JouerBot(partie);

            if (VerifierGagnant(partie.Plateau, "O"))
            {
                partie.Gagnant = "O";
                partie.Terminee = true;
            }
            else if (PlatonPlein(partie.Plateau))
            {
                partie.Gagnant = "Match nul";
                partie.Terminee = true;
            }

            return (partie, null);
        }

        private void JouerBot(Partie partie)
        {
            var casesLibres = partie.Plateau
                .Select((val, idx) => new { val, idx })
                .Where(x => x.val == null)
                .Select(x => x.idx)
                .ToList();

            if (casesLibres.Count == 0) return;

            var random = new Random();
            int choix = casesLibres[random.Next(casesLibres.Count)];
            partie.Plateau[choix] = "O";
        }

        private bool VerifierGagnant(string?[] p, string joueur)
        {
            int[][] combos = {
                new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, // lignes
                new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8}, // colonnes
                new[]{0,4,8}, new[]{2,4,6}                // diagonales
            };
            return combos.Any(c => c.All(i => p[i] == joueur));
        }

        private bool PlatonPlein(string?[] plateau)
            => plateau.All(c => c != null);
    }
}