using quizCrossKRUSA.model;
using System.Diagnostics;
using System.Text.Json;

namespace quizCrossKRUSA
{
    public partial class FormQuizCross : Form
    {
        private List<Button> btnOpzioni;
        private List<Button> btnCategorie;
        private List<string> categorie;
        private List<Domanda> domande;
        private Domanda domandaCorrente;
        private int indiceCategoriaCorrente;
        private int contaGiuste;
        private string[,] matriceTris;
        public FormQuizCross()
        {
            InitializeComponent();

            matriceTris = new string[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    matriceTris[i, j] = new string("_");
                }
            }
            using StreamReader readerCategorie = new("../../../assets/categorie.json");
            var jsonCategorie = readerCategorie.ReadToEnd();
            this.categorie = JsonSerializer.Deserialize<List<string>>(jsonCategorie);

            using StreamReader readerDomande = new("../../../assets/domande.json");
            var jsonDomande = readerDomande.ReadToEnd();
            this.domande = JsonSerializer.Deserialize<List<Domanda>>(jsonDomande);

            btnOpzioni = new List<Button>();
            btnOpzioni.Add(opzione1);
            btnOpzioni.Add(opzione2);
            btnOpzioni.Add(opzione3);
            btnOpzioni.Add(opzione4);
            btnCategorie = new List<Button>();
            btnCategorie.Add(categoria1);
            btnCategorie.Add(categoria2);
            btnCategorie.Add(categoria3);
            btnCategorie.Add(categoria4);
            btnCategorie.Add(categoria5);
            btnCategorie.Add(categoria6);
            btnCategorie.Add(categoria7);
            btnCategorie.Add(categoria8);
            btnCategorie.Add(categoria9);

            disabilitaRisposte();
            InizializzaCategorie();
            
        }
        private void refreshTrisButtons()
        {
            for (int i = 0; i < matriceTris.GetLength(0); i++) {
                for (int j = 0; j < matriceTris.GetLength(1); j++)
                {
                    if (!matriceTris[i, j].Equals("_")) btnCategorie[i * 3 + j].Text=matriceTris[i, j];
                }
            }
            checkTris();
        }
        private void checkTris()
        {
            //orizzontali
            if (matriceTris[0, 0].Equals(matriceTris[0, 1]) && matriceTris[0, 1].Equals(matriceTris[0, 2])) annunciaVittoria(matriceTris[0, 0]);
            if (matriceTris[1, 0].Equals(matriceTris[1, 1]) && matriceTris[1, 1].Equals(matriceTris[1, 2])) annunciaVittoria(matriceTris[1, 0]);
            if (matriceTris[2, 0].Equals(matriceTris[2, 1]) && matriceTris[2, 1].Equals(matriceTris[2, 2])) annunciaVittoria(matriceTris[2, 0]);

            //verticali
            if (matriceTris[0, 0].Equals(matriceTris[1, 0]) && matriceTris[1, 0].Equals(matriceTris[2, 0])) annunciaVittoria(matriceTris[0, 0]);
            if (matriceTris[0, 1].Equals(matriceTris[1, 1]) && matriceTris[1, 1].Equals(matriceTris[2, 1])) annunciaVittoria(matriceTris[0, 1]);
            if (matriceTris[0, 2].Equals(matriceTris[1, 2]) && matriceTris[1, 2].Equals(matriceTris[2, 2])) annunciaVittoria(matriceTris[0, 2]);

            //diagonali
            if (matriceTris[0, 0].Equals(matriceTris[1, 1]) && matriceTris[1, 1].Equals(matriceTris[2, 2])) annunciaVittoria(matriceTris[0, 0]);
            if (matriceTris[2, 2].Equals(matriceTris[1, 1]) && matriceTris[1, 1].Equals(matriceTris[0, 2])) annunciaVittoria(matriceTris[2, 2]);
        }
        private void annunciaVittoria(string str)
        {
            if (str.Equals("_")) return ;
            MessageBox.Show("Vittoria da parte di giocatore " + str + "!");
            this.Close();
        }
        private void disabilitaRisposte()
        {
            refreshTrisButtons();
            TestoDomanda.Text = "Scegli una cella per continuare:";
            foreach (Button button in btnOpzioni)
            {

                button.Text = "";
                button.Enabled = false;
            }
            contaDomande.Text = "";
            contaGiuste = 0;
            foreach (Button button in btnCategorie)
            {
                button.Enabled = true;
            }
        }
        private void disabilitaCategorie()
        {
            foreach (Button button in btnCategorie)
            {
                button.Enabled = false;
            }
            foreach (Button button in btnOpzioni)
            {
                button.Enabled = true;
            }
        }
        private void InizializzaCategorie()
        {
            foreach (Button button in btnCategorie)
            {
                button.Text = categorie[btnCategorie.IndexOf(button)];
            }
        }

        private void ascoltaClickCategoria(object sender, EventArgs e)
        {
            SelezionaCategoria(btnCategorie.IndexOf(((Button)sender)));
            disabilitaCategorie();
        }
        private void SelezionaCategoria(int indice)
        {
            contaGiuste = 1;
            indiceCategoriaCorrente = indice;
            chiediDomanda(indice);
        }
        private void chiediDomanda(int indiceCategoria)
        {
            Domanda temp;
            Random rnd = new Random();
            while (true)
            {
                temp = domande[rnd.Next(domande.Count)];
                Debug.WriteLine(temp.Question);
                if (temp.Category.Equals(categorie[indiceCategoria])) break;
            }
            domandaCorrente = temp;
            CaricaDomanda();
            contaDomande.Text = contaGiuste + "/3";
        }
        private void ascoltaClickOpzione(object sender, EventArgs e)
        {
            if (((Button)sender).Text.Equals(domandaCorrente.Correct_answer)) {
                contaGiuste++; 
                if (contaGiuste == 4)
                {
                    matriceTris[indiceCategoriaCorrente / 3,indiceCategoriaCorrente % 3]="X";
                    disabilitaRisposte();
                }
                else
                {
                    chiediDomanda(indiceCategoriaCorrente);
                }
                
                Debug.WriteLine("risposta giusta");
            }
            else
            {

                Debug.WriteLine("risposta sbagliata");
                contaGiuste = -1;
                matriceTris[indiceCategoriaCorrente / 3,indiceCategoriaCorrente % 3] = "O";
                disabilitaRisposte();
            }
        }
        private void CaricaDomanda()
        {
            TestoDomanda.Text = domandaCorrente.Question;
            List<String> risposteMischiate = domandaCorrente.GetRisposteMischiate();
            foreach (Button opzione in btnOpzioni)
            {
                opzione.Enabled = true;
                opzione.Text = risposteMischiate[btnOpzioni.IndexOf(opzione)];
            }
        }


        private void opzione1_Click(object sender, EventArgs e)
        {

        }

        private void opzione2_Click(object sender, EventArgs e)
        {

        }

        private void opzione3_Click(object sender, EventArgs e)
        {

        }

        private void opzione4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TestoDomanda_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
