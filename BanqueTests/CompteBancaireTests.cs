using Microsoft.VisualStudio.TestTools.UnitTesting;
using Banque;
using System;

namespace BanqueTests
{
    [TestClass]
    public class CompteBancaireTests
    {
        // ========== TESTS POUR LA MÉTHODE DÉBITER ==========

        [TestMethod]
        public void VérifierDébitCompteCorrect()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDébit = 400000;
            const double soldeAttendu = 100000;
            var cb = new CompteBancaire(nomClient: "Pr Ibrahima Fall", soldeInitial);

            // Act
            cb.Débiter(montantDébit);

            // Assert
            Assert.AreEqual(soldeAttendu, cb.Solde, delta: 0.001, message: "Compte débité incorrectement");
        }

        [TestMethod]
        public void DébiterMontantNégatifSoulèveApplicationException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDébit = -400000;
            var cb = new CompteBancaire(nomClient: "Pr Ibrahima NGom", soldeInitial);

            // Act
            var ex = Assert.ThrowsException<ApplicationException>(() => cb.Débiter(montantDébit));

            // Assert
            Assert.AreEqual("Le montant retiré doit être Positif", ex.Message);
        }

        [TestMethod]
        public void DébiterMontantSupérieurAuSoldeSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantDébit = 600000;
            var cb = new CompteBancaire(nomClient: "Pr Ibrahima Sarr", soldeInitial);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => cb.Débiter(montantDébit));
        }

        [TestMethod]
        public void DébiterMontantZéro()
        {
            // Arrange
            const double soldeInitial = 11.99;
            const double montantDébit = 0.00;
            var cb = new CompteBancaire("M. Sene", soldeInitial);

            // Act
            cb.Débiter(montantDébit);

            // Assert
            Assert.AreEqual(soldeInitial, cb.Solde, 0.001, "Le solde ne devrait pas changer");
        }

        [TestMethod]
        public void DébiterToutLeSolde()
        {
            // Arrange
            const double soldeInitial = 50000;
            const double montantDébit = 50000;
            var cb = new CompteBancaire("M. Diop", soldeInitial);

            // Act
            cb.Débiter(montantDébit);

            // Assert - Le solde devrait être à zéro après avoir tout débité
            Assert.AreEqual(0, cb.Solde, 0.001, "Le compte devrait être à zéro");
        }

        // ========== TESTS POUR LA MÉTHODE CRÉDITER ==========

        [TestMethod]
        public void VérifierCréditCompteCorrect()
        {
            // Arrange
            const double soldeInitial = 100000;
            const double montantCrédit = 50000;
            const double soldeAttendu = 150000;
            var cb = new CompteBancaire("Mme Ndiaye", soldeInitial);

            // Act
            cb.Créditer(montantCrédit);

            // Assert
            Assert.AreEqual(soldeAttendu, cb.Solde, delta: 0.001, message: "Compte crédité incorrectement");
        }

        [TestMethod]
        public void CréditerMontantNégatifSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 100000;
            const double montantCrédit = -10000;
            var cb = new CompteBancaire("Mme Diop", soldeInitial);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => cb.Créditer(montantCrédit));
        }

        [TestMethod]
        public void CréditerMontantZéroSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitial = 100000;
            const double montantCrédit = 0.00;
            var cb = new CompteBancaire("M. Sow", soldeInitial);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => cb.Créditer(montantCrédit));
        }

        [TestMethod]
        public void CréditerPlusieursFois()
        {
            // Arrange
            const double soldeInitial = 100000;
            var cb = new CompteBancaire("M. Ba", soldeInitial);

            // Act
            cb.Créditer(25000);
            cb.Créditer(30000);
            cb.Créditer(45000);

            // Assert
            const double soldeAttendu = 200000;
            Assert.AreEqual(soldeAttendu, cb.Solde, 0.001, "Les crédits multiples incorrects");
        }

        [TestMethod]
        public void CréditerGrandMontant()
        {
            // Arrange
            const double soldeInitial = 500000;
            const double montantCrédit = 1000000;
            var cb = new CompteBancaire("Pr Mamadou Samba Camara", soldeInitial);

            // Act
            cb.Créditer(montantCrédit);

            // Assert
            Assert.AreEqual(1500000, cb.Solde, 0.001, "Crédit de grand montant incorrect");
        }

        // ========== TESTS POUR LA MÉTHODE VIREMENT ==========

        [TestMethod]
        public void VirementEntreDeuxComptesCorrect()
        {
            // Arrange
            const double soldeInitialSource = 200000;
            const double soldeInitialDestination = 50000;
            const double montantVirement = 75000;

            var compteSource = new CompteBancaire("M. Diallo", soldeInitialSource);
            var compteDestination = new CompteBancaire("Mme Ndiaye", soldeInitialDestination);

            // Act
            compteSource.Virement(montantVirement, compteDestination);

            // Assert
            Assert.AreEqual(125000, compteSource.Solde, 0.001, "Compte source débité incorrectement");
            Assert.AreEqual(125000, compteDestination.Solde, 0.001, "Compte destination crédité incorrectement");
        }

        [TestMethod]
        public void VirementMontantSupérieurAuSoldeSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            const double soldeInitialSource = 100000;
            const double montantVirement = 150000;
            var compteSource = new CompteBancaire("M. Diallo", soldeInitialSource);
            var compteDestination = new CompteBancaire("Mme Ndiaye", 50000);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => compteSource.Virement(montantVirement, compteDestination));
        }

        [TestMethod]
        public void VirementMontantNégatifSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            var compteSource = new CompteBancaire("M. Diallo", 100000);
            var compteDestination = new CompteBancaire("Mme Ndiaye", 50000);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => compteSource.Virement(-25000, compteDestination));
        }

        [TestMethod]
        public void VirementMontantZéroSoulèveArgumentOutOfRangeException()
        {
            // Arrange
            var compteSource = new CompteBancaire("M. Diallo", 100000);
            var compteDestination = new CompteBancaire("Mme Ndiaye", 50000);

            // Act & Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => compteSource.Virement(0, compteDestination));
        }

        [TestMethod]
        public void VirementVersCompteNullSoulèveArgumentNullException()
        {
            // Arrange
            var compteSource = new CompteBancaire("M. Diallo", 100000);

            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => compteSource.Virement(50000, null));
        }

        [TestMethod]
        public void VirementTotalDuSolde()
        {
            // Arrange
            const double soldeInitialSource = 100000;
            const double soldeInitialDestination = 50000;
            var compteSource = new CompteBancaire("M. Fall", soldeInitialSource);
            var compteDestination = new CompteBancaire("Mme Ba", soldeInitialDestination);

            // Act
            compteSource.Virement(100000, compteDestination);

            // Assert
            Assert.AreEqual(0.00, compteSource.Solde, 0.001, "Le compte source devrait être à zéro");
            Assert.AreEqual(150000, compteDestination.Solde, 0.001, "Le compte destination incorrect");
        }

        [TestMethod]
        public void VirementMultiples()
        {
            // Arrange
            var compte1 = new CompteBancaire("M. Seck", 500000);
            var compte2 = new CompteBancaire("M. Sy", 200000);
            var compte3 = new CompteBancaire("M. Kane", 100000);

            // Act
            compte1.Virement(100000, compte2);
            compte2.Virement(50000, compte3);

            // Assert
            Assert.AreEqual(400000, compte1.Solde, 0.001, "Solde compte1 incorrect");
            Assert.AreEqual(250000, compte2.Solde, 0.001, "Solde compte2 incorrect");
            Assert.AreEqual(150000, compte3.Solde, 0.001, "Solde compte3 incorrect");
        }
    }
}