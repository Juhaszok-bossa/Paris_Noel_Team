using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Cukraszda_WFA
{
    public partial class Form1 : Form
    {
        // Ebben a listában tárolom a fájlból beolvasott sütiket.
        private List<Sutemeny> sutemenyek = new List<Sutemeny>();
        private ArlistaForm arlistaForm;

        public Form1()
        {
            InitializeComponent();

            // Amíg nem nyitottam meg egy fájlt, nem engedem megnyitni az árlistát.
            sutemenyekToolStripMenuItem.Enabled = false;

            // Ide fogom majd betölteni a cukrászda képét.
        }

        private void megnyitasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Itt állítom be, hogy milyen fájlt tudok megnyitni.
            using (OpenFileDialog fajlAblak = new OpenFileDialog())
            {
                fajlAblak.Title = "Sütemények adatfájl megnyitása";
                fajlAblak.Filter = "Szöveges fájl (*.txt)|*.txt|Minden fájl (*.*)|*.*";

                // Ha mégsem választottam fájlt, akkor nem megyek tovább.
                if (fajlAblak.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // Először egy külön listába olvasom be az új sütiket.
                List<Sutemeny> ujSutemenyek = new List<Sutemeny>();

                try
                {
                    string[] sorok = File.ReadAllLines(fajlAblak.FileName, Encoding.UTF8);

                    foreach (string sor in sorok)
                    {
                        // Az üres sorokat kihagyom, mert azokban nincs sütemény.
                        if (!string.IsNullOrWhiteSpace(sor))
                        {
                            Sutemeny suti = Sutemeny.Feldolgoz(sor);
                            ujSutemenyek.Add(suti);
                        }
                    }
                }
                catch (Exception)
                {
                    // Ha nem tudtam beolvasni a fájlt, itt jelzem a hibát.
                    MessageBox.Show("Nem sikerült beolvasni a fájlt!", "Hiba");
                    return;
                }

                // Bezárom a régi árlistát, hogy az új fájl adatai jelenjenek meg.
                if (arlistaForm != null && !arlistaForm.IsDisposed)
                {
                    arlistaForm.Close();
                }

                sutemenyek = ujSutemenyek;
                sutemenyekToolStripMenuItem.Enabled = true;
                ArlistaMegjelenit();
            }
        }

        private void sutemenyekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ArlistaMegjelenit();
        }

        private void ArlistaMegjelenit()
        {
            // Ha még nincs megnyitva az árlista, létrehozok egy új ablakot.
            if (arlistaForm == null || arlistaForm.IsDisposed)
            {
                arlistaForm = new ArlistaForm(sutemenyek);
                arlistaForm.Show(this);
            }
            else
            {
                // Ha már nyitva van, csak előrehozom az ablakot.
                arlistaForm.Activate();
            }
        }

        private void kilepesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Itt zárom be a főablakot.
            Close();
        }

        private void nevjegyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ide fogom majd megírni a névjegyet.
        }
    }
}
