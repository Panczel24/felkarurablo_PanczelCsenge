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

namespace félkarúrabló_PánczélCsenge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random random = new Random();

        //itt állítom be a gyümölcsök számát
        const int GYUMOLCS_DB = 3;

        string[] osszesKep =
        {
            "Images/apple.png",
            "Images/apricot.png",
            "Images/banana.png",
            "Images/cherry.png",
            "Images/figs.png",
            "Images/grape.png",
            "Images/lemon.png",
            "Images/orange.png",
            "Images/pear.png",
            "Images/pineapple.png",
            "Images/strawberry.png",
            "Images/watermelon.png"
        };

        List<string> kepek = new List<string>();

        int egyenleg = 100;
        int porgetesAr = 10;
        int kozep1;
        int kozep2;
        int kozep3;

        public MainWindow()
        {
            InitializeComponent();
            VeletlenGyumolcsok();
            EgyenlegFrissit();
            KezdoKepek();
        }

        void VeletlenGyumolcsok()
        {
            while (kepek.Count < GYUMOLCS_DB)
            {
                string ujKep = osszesKep[random.Next(osszesKep.Length)];

                if (!kepek.Contains(ujKep))
                {
                    kepek.Add(ujKep);
                }
            }
        }

        void KezdoKepek()
        {
            Porget(r11, r12, r13);
            Porget(r21, r22, r23);
            Porget(r31, r32, r33);
        }

        void EgyenlegFrissit()
        {
            egyenlegTextblock.Text = "Egyenleg: " + egyenleg;
        }

        BitmapImage KepBetolt(string utvonal)
        {
            return new BitmapImage(
                new Uri($"pack://application:,,,/{utvonal}")
            );
        }

        void Porget(Image felso, Image kozepso, Image also)
        {
            int a = random.Next(kepek.Count);
            int b = random.Next(kepek.Count);
            int c = random.Next(kepek.Count);

            felso.Source = KepBetolt(kepek[a]);
            kozepso.Source = KepBetolt(kepek[b]);
            also.Source = KepBetolt(kepek[c]);
        }

        //nem működik thread.sleeppel, mert az egész leáll, ezért a task
        async Task TarcsaAnimacio(
            Image felso,
            Image kozepso,
            Image also,
            int tarcsaSzam)
        {
            for (int i = 0; i < 15; i++)
            {
                int a = random.Next(kepek.Count);
                int b = random.Next(kepek.Count);
                int c = random.Next(kepek.Count);

                felso.Source = KepBetolt(kepek[a]);
                kozepso.Source = KepBetolt(kepek[b]);
                also.Source = KepBetolt(kepek[c]);

                if (tarcsaSzam == 1)
                    kozep1 = b;

                if (tarcsaSzam == 2)
                    kozep2 = b;

                if (tarcsaSzam == 3)
                    kozep3 = b;

                //minhta lassulna, egyre többet vár 
                await Task.Delay(50 + i * 10);
            }
        }

        private async void SpinButton_Click(object sender, RoutedEventArgs e)
        {
            eredmenyTextblock.Text = "";

            if (egyenleg < porgetesAr)
            {
                eredmenyTextblock.Text = "Nincs elég kredit!";
                return;
            }

            egyenleg -= porgetesAr;
            EgyenlegFrissit();

            Task t1 = TarcsaAnimacio(r11, r12, r13, 1);
            await Task.Delay(300);

            Task t2 = TarcsaAnimacio(r21, r22, r23, 2);
            await Task.Delay(300);

            Task t3 = TarcsaAnimacio(r31, r32, r33, 3);

            await t1;
            await t2;
            await t3;

            NyeresVizsgalat();

            EgyenlegFrissit();
        }

        void NyeresVizsgalat()
        {
            if (kozep1 == kozep2 && kozep2 == kozep3)
            {
                eredmenyTextblock.Text = "Nagy nyeremény!";
                egyenleg += 50;
            }

            else if (kozep1 == kozep2 ||
                     kozep1 == kozep3 ||
                     kozep2 == kozep3)
            {
                eredmenyTextblock.Text = "Kis nyeremény!";
                egyenleg += 20;
            }

            else
            {
                eredmenyTextblock.Text = "Vesztettél!";
            }
        }
    }
}