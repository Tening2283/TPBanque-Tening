using System;

namespace Banque
{
    public class CompteBancaire
    {
        private readonly string? _nomClient;
        private bool _bloqué = false;

        private CompteBancaire() { }

        public CompteBancaire(string nomClient, double solde)
        {
            _nomClient = nomClient;
            Solde = solde;
        }

        public double Solde { get; private set; }

        public void Débiter(double montant)
        {
            if (_bloqué)
            {
                throw new Exception("Compte Bloqué");
            }

            ArgumentOutOfRangeException.ThrowIfGreaterThan(montant, Solde);

            if (montant < 0)
            {
                throw new ApplicationException("Le montant retiré doit être Positif");
            }

            Solde -= montant;
        }

        public void Créditer(double montant)
        {
            if (_bloqué)
            {
                throw new Exception("Compte Bloqué");
            }

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(montant);
            Solde += montant;
        }

        private void BloquerCompte() { _bloqué = true; }

        private void DébloquerCompte() { _bloqué = false; }

        public void Virement(double montant, CompteBancaire? compteDestination)
        {
            if (compteDestination == null)
            {
                throw new ArgumentNullException(nameof(compteDestination), "Le compte destination ne peut pas être null");
            }

            if (montant <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(montant), "Le montant du virement doit être positif");
            }

            if (montant > Solde)
            {
                throw new ArgumentOutOfRangeException(nameof(montant), "Solde insuffisant pour effectuer le virement");
            }

            // Débiter le compte source et créditer le compte destination
            Solde -= montant;
            compteDestination.Solde += montant;
        }

        public static void Main()
        {
            var cb = new CompteBancaire(nomClient: "Pr Mamadou Samba Camara", solde: 500000);
            cb.Créditer(montant: 1000000);
            cb.Débiter(montant: 500000);
            Console.WriteLine($"Solde disponible : {cb.Solde}");
        }
    }
}