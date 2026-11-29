using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Hangman
{
    public partial class MainWindow : Window
    {
        private const int NbImages = 7; // imagependu/1.png ... 7.png

        private readonly Random random = new Random();
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly HashSet<char> lettresProposees = new HashSet<char>();

        private string motSecret;
        private int viesMax;
        private int vies;
        private int secondesRestantes;
        private bool partieTerminee;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            AfficherMenu();
        }

        private static readonly string[] Mots =
        {
            "ARBRE", "AVION", "BOITE", "CHAIR", "CHIEN",
            "CHOSE", "CHUTE", "COEUR", "CRANE", "DANSE",
            "DROIT", "DOIGT", "ECOLE", "ETAGE", "EMAIL",
            "ENCRE", "FABLE", "FLEUR", "FOULE", "FRUIT",
            "GARDE", "GENOU", "GLACE", "GOUTE", "GRAND",
            "HERBE", "HIVER", "HOTEL", "IMAGE", "JARDIN",
            "JOUET", "LIVRE", "MANGE", "MAMAN", "MARIN",
            "MERCI", "MONDE", "MOTIF", "MUSES", "NEIGE",
            "NOYAU", "ORDRE", "PASSE", "PARIS", "PONTS",
            "PIANO", "PLAGE", "POIRE", "POMME", "PORTE",
            "RADIO", "ROBOT", "ROUGE", "SABLE", "SALON",
            "TABLE", "TASSE", "TERRE", "TIGRE", "TRAIN",
            "VACHE", "VERRE", "VILLE", "CHEFS", "VRAIS",
            "ROUTE", "CHAUD", "FROID", "NUAGE", "PLUIE"
        };

        private string ChoisirMot()
        {
            return Mots[random.Next(Mots.Length)];
        }

        // ---------------------------------------------------------------- Menu

        private void AfficherMenu()
        {
            timer.Stop();
            MenuDifficulte.Visibility = Visibility.Visible;
        }

        private void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            AfficherMenu();
        }

        private void Difficulte_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button))
            {
                return;
            }

            string nom;
            switch (button.Tag as string)
            {
                case "0":
                    nom = "Facile";
                    viesMax = 7;
                    secondesRestantes = 40;
                    break;
                case "1":
                    nom = "Moyen";
                    viesMax = 6;
                    secondesRestantes = 30;
                    break;
                default:
                    nom = "Difficile";
                    viesMax = 5;
                    secondesRestantes = 15;
                    break;
            }

            TextDifficulte.Text = $"Difficulté : {nom}";
            NouvellePartie();
        }

        // ---------------------------------------------------------------- Partie

        private void NouvellePartie()
        {
            timer.Stop(); // le minuteur démarrera à la première lettre
            motSecret = ChoisirMot();
            lettresProposees.Clear();
            vies = viesMax;
            partieTerminee = false;

            foreach (Button b in Clavier.Children.OfType<Button>())
            {
                b.IsEnabled = true;
            }

            TextResultat.Text = "";
            TextMot.Foreground = Brushes.Black;
            TextTentatives.Text = $"Vies restantes : {vies}";
            TextTimer.Text = $"Temps : {secondesRestantes} s";

            MettreAJourImagePendu();
            AfficherMot(false);
            MenuDifficulte.Visibility = Visibility.Collapsed;
        }

        private void BTN_Click(object sender, RoutedEventArgs e)
        {
            if (partieTerminee || !(sender is Button button) ||
                !(button.Content is string texte) || texte.Length == 0)
            {
                return;
            }

            char lettre = texte[0];

            if (!lettresProposees.Add(lettre))
            {
                return;
            }

            button.IsEnabled = false;

            // Le minuteur démarre à la première lettre jouée.
            if (!timer.IsEnabled)
            {
                timer.Start();
            }

            if (motSecret.IndexOf(lettre) >= 0)
            {
                AfficherMot(false);

                if (motSecret.All(c => lettresProposees.Contains(c)))
                {
                    TerminerPartie(true);
                }
            }
            else
            {
                vies--;
                TextTentatives.Text = $"Vies restantes : {vies}";
                MettreAJourImagePendu();

                if (vies <= 0)
                {
                    TerminerPartie(false);
                }
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            secondesRestantes--;
            TextTimer.Text = $"Temps : {Math.Max(0, secondesRestantes)} s";

            if (secondesRestantes <= 0)
            {
                TerminerPartie(false);
            }
        }

        // ---------------------------------------------------------------- Affichage

        private void MettreAJourImagePendu()
        {
            // Répartit les 7 images sur le nombre de vies de la difficulté :
            // 0 erreur -> image 1, toutes les vies perdues -> image 7.
            int erreurs = viesMax - vies;
            int numeroImage = 1 + (int)Math.Round(
                erreurs * (NbImages - 1.0) / viesMax, MidpointRounding.AwayFromZero);
            numeroImage = Math.Max(1, Math.Min(NbImages, numeroImage));

            imagependu.Source = new BitmapImage(
                new Uri($"imagependu/{numeroImage}.png", UriKind.Relative));
        }

        private void AfficherMot(bool reveler)
        {
            TextMot.Text = string.Join(" ", motSecret.Select(c =>
                reveler || lettresProposees.Contains(c) ? c.ToString() : "_"));
        }

        private void TerminerPartie(bool gagnee)
        {
            partieTerminee = true;
            timer.Stop();

            if (gagnee)
            {
                TextMot.Foreground = Brushes.Green;
                TextResultat.Text = "Gagné !";
                TextResultat.Foreground = Brushes.Green;
            }
            else
            {
                AfficherMot(true); // on révèle le mot
                TextMot.Foreground = Brushes.Red;
                TextResultat.Text = $"Perdu ! Le mot était : {motSecret}";
                TextResultat.Foreground = Brushes.Red;
            }

            foreach (Button b in Clavier.Children.OfType<Button>())
            {
                b.IsEnabled = false;
            }
        }
    }
}
