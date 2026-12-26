using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        private LoginForm loginScreen;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(LoginForm login)
        {
            InitializeComponent();
            loginScreen = login;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblAppName_Click(object sender, EventArgs e)
        {
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            ConvertForm convert = new ConvertForm();
            convert.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            RatesForm rates = new RatesForm();
            rates.ShowDialog();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm favorites = new FavoritesForm();
            favorites.ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoricalAnalysisForm history =
                new HistoricalAnalysisForm();

            history.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من تسجيل الخروج؟",
                "تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (loginScreen != null)
                {
                    loginScreen.Show();
                    loginScreen.Activate();
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "تعذر الرجوع إلى شاشة تسجيل الدخول."
                    );
                }
            }
        }
    }
}
