using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Globalization;


namespace Taschenrechner_Oberfläche
{
    public partial class MainWindow : Window
    {
        double ersteZahl = 0;
        double zweiteZahl = 0;
        string aktuellerEingabewert = "";
        bool istZweiteZahl = false;
        bool zahlenEingabeLäuft = true;
        char letzteRechenoperation = '=';
        string ausdruckText = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void TextEingabe(string eingabe)
        {
            if (!zahlenEingabeLäuft)
            {
                zahlenEingabeLäuft = true;
                aktuellerEingabewert = "";
            }

            if (eingabe == "," && aktuellerEingabewert.Contains(",")) return;

            aktuellerEingabewert += eingabe;

            AktualisiereZahlenUndAnzeige();
        }

        private void AktualisiereZahlenUndAnzeige()
        {
            try
            {
                if (!istZweiteZahl)
                {
                    ersteZahl = Convert.ToDouble(aktuellerEingabewert);
                    ausdruckText = aktuellerEingabewert;
                }
                else
                {
                    zweiteZahl = Convert.ToDouble(aktuellerEingabewert);
                    ausdruckText = ersteZahl.ToString() + " " + letzteRechenoperation + " " + aktuellerEingabewert;
                }

                Ausgabe.Text = ausdruckText;
            }
            catch
            {

// bei Eingabefehlern ( nur Minus oder leeres Feld) wird er einfach nichts tun :)
            }
        }


// Nachkommastellen runden
        private string FormatErgebnis(double zahl)
        {
            if (zahl % 1 == 0)
                return zahl.ToString("0");
            else
                return zahl.ToString("F2");
        }

        private void Berechne()
        {
            double ergebnis = 0;

            switch (letzteRechenoperation)
            {
                case '+':
                    ergebnis = ersteZahl + zweiteZahl;
                    break;
                case '-':
                    ergebnis = ersteZahl - zweiteZahl;
                    break;
                case '*':
                    ergebnis = ersteZahl * zweiteZahl;
                    break;
                case '/':
                    if (zweiteZahl != 0)
                        ergebnis = ersteZahl / zweiteZahl;
                    else
                    {
                        Ausgabe.Text = "Fehler: Division durch 0";
                        return;
                    }
                    break;
                default:
                    ergebnis = ersteZahl;
                    break;
            }

            ausdruckText = ersteZahl.ToString() + " " +
                           letzteRechenoperation + " " +
                           zweiteZahl.ToString() + " = " +
                           FormatErgebnis(ergebnis);

            Ausgabe.Text = ausdruckText;


// CE Teste

            ersteZahl = ergebnis;
            zweiteZahl = 0;
            aktuellerEingabewert = "";
            istZweiteZahl = false;
            zahlenEingabeLäuft = false;
            letzteRechenoperation = '=';
        }

        private void EingabeTaste(string wert) => TextEingabe(wert);

// Zahlentasten
        private void button0_Click(object sender, RoutedEventArgs e) => EingabeTaste("0");
        private void button1_Click(object sender, RoutedEventArgs e) => EingabeTaste("1");
        private void button2_Click(object sender, RoutedEventArgs e) => EingabeTaste("2");
        private void button3_Click(object sender, RoutedEventArgs e) => EingabeTaste("3");
        private void button4_Click(object sender, RoutedEventArgs e) => EingabeTaste("4");
        private void button5_Click(object sender, RoutedEventArgs e) => EingabeTaste("5");
        private void button6_Click(object sender, RoutedEventArgs e) => EingabeTaste("6");
        private void button7_Click(object sender, RoutedEventArgs e) => EingabeTaste("7");
        private void button8_Click(object sender, RoutedEventArgs e) => EingabeTaste("8");
        private void button9_Click(object sender, RoutedEventArgs e) => EingabeTaste("9");
        private void buttonKomma_Click(object sender, RoutedEventArgs e) => EingabeTaste(",");

        private void Rechenoperation(char operation)
        {
            if (!string.IsNullOrEmpty(aktuellerEingabewert))
            {
                try
                {
                    ersteZahl = Convert.ToDouble(aktuellerEingabewert);
                }
                catch
                {
                    return;
                }
            }

            letzteRechenoperation = operation;
            istZweiteZahl = true;
            aktuellerEingabewert = "";
            zahlenEingabeLäuft = false;

            ausdruckText = ersteZahl.ToString() + " " + operation + " ";
            Ausgabe.Text = ausdruckText;
        }

//Rechentasten

        private void buttonPlus_Click(object sender, RoutedEventArgs e) => Rechenoperation('+');
        private void buttonMinus_Click(object sender, RoutedEventArgs e) => Rechenoperation('-');
        private void buttonMal_Click(object sender, RoutedEventArgs e) => Rechenoperation('*');
        private void buttonDurch_Click(object sender, RoutedEventArgs e) => Rechenoperation('/');

        private void buttonGleich_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(aktuellerEingabewert))
            {
                try
                {
                    zweiteZahl = Convert.ToDouble(aktuellerEingabewert);
                }
                catch
                {
                    return;
                }
            }

            Berechne();
        }

        private void buttonCE_Click(object sender, RoutedEventArgs e)
        {
            ersteZahl = 0;
            zweiteZahl = 0;
            aktuellerEingabewert = "";
            istZweiteZahl = false;
            letzteRechenoperation = '=';
            zahlenEingabeLäuft = true;
            ausdruckText = "";
            Ausgabe.Text = "0";
        }

        public static string RandomCompliment()
        {
            string[] compliment = new string[20];
            compliment[0] = "Du siehst heute toll aus";
            compliment[1] = "Dein Gesicht ist okay";
            compliment[2] = "Du bist wahrscheinlich schlauer als ein Pinguin";
            compliment[3] = "Als Gott dich schuf, wollte er echt angeben";
            compliment[4] = "Wenn Schönheit Zeit wäre, wärst du die Ewigkeit";
            compliment[5] = "Du bist nicht nur der Hammer, du bist der ganze Werkzeugkasten";
            compliment[6] = "Du bist talentiert … vielleicht in etwas";
            compliment[7] = "Liegt es an dir oder ist es heiß hier drin?";
            compliment[8] = "Du hast immer Recht, außer wenn du es nicht hast";
            compliment[9] = "Ist dein Name Google? Denn du hast alles, wonach ich gesucht habe";
            compliment[10] = "Ist dein Name Google? Denn du hast alles, wonach ich gesucht habe";
            compliment[11] = "Wenn du eine Kartoffel wärst, wärst du eine Süßkartoffel";
            compliment[12] = "Spotify sollte dich zum heißesten Single der Woche ernennen";
            compliment[13] = "Hat es weh getan, als du vom Himmel gefallen bist? Du siehst aus, als wärst du ein Engel";
            compliment[14] = "Kein Wunder, dass der Himmel grau ist. Die ganze Farbe ist in deinen Augen";
            compliment[15] = "Du bist wie ein perfekt gebrautes deutsches Bier, einfach unwiderstehlich";
            compliment[16] = "Wenn du ein deutsches Auto wärst, wärst du ein Mercedes – gebaut, um Perfektion zu verkörpern";
            compliment[17] = "Wenn du ein Schloss wärst, wärst du Neuschwanstein, weil du einfach märchenhaft bist";
            compliment[18] = "Hast du Zucker gefrühstückt oder warum bist du so süß?";
            compliment[19] = "Du bist wie eine gute Pizza, weil du alle glücklich machst";

            Random number = new Random();
            int rng = number.Next(0, compliment.Length);

            return compliment[rng];
        }
        private void ComplimentGenerieren()
        {
            string result = RandomCompliment();
            Ausgabe.Text = result;
        }
        private void buttonCompliment_Click(object sender, RoutedEventArgs e)
        {
            ComplimentGenerieren();
        }
    }
}