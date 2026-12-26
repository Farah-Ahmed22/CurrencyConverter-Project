using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public partial class FavoritesForm : Form
    {
        private List<Tuple<string, string>> favorites =
            new List<Tuple<string, string>>();

        private readonly string favoritesFile =
            Path.Combine(Application.StartupPath, "Favorites.json");

        private readonly string dataFolder =
            Path.Combine(Application.StartupPath, "RatesData");

        private Dictionary<string, string> currencyNames =
            new Dictionary<string, string>()
            {
                {"USD", "الدولار الأمريكي"},
                {"EUR", "اليورو"},
                {"GBP", "الجنيه الإسترليني"},
                {"ILS", "الشيكل"},
                {"JOD", "الدينار الأردني"},
                {"EGP", "الجنيه المصري"},
                {"SAR", "الريال السعودي"},
                {"AED", "الدرهم الإماراتي"},
                {"KWD", "الدينار الكويتي"},
                {"QAR", "الريال القطري"},
                {"BHD", "الدينار البحريني"},
                {"OMR", "الريال العماني"},
                {"TRY", "الليرة التركية"}
            };

        public FavoritesForm()
        {
            InitializeComponent();

            btnAddFavorite.Click += btnAddFavorite_Click;
            btnRemoveFavorite.Click += btnRemoveFavorite_Click;
            this.Load += FavoritesForm_Load;
        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadCurrencies();
            LoadFavorites();
        }

        private void SetupGrid()
        {
            dgvFavorites.DataSource = null;
            dgvFavorites.Columns.Clear();
            dgvFavorites.Rows.Clear();

            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.RightToLeft = RightToLeft.Yes;

            dgvFavorites.Columns.Add("colNumber", "الرقم");
            dgvFavorites.Columns.Add("colCode", "رمز العملة");
            dgvFavorites.Columns.Add("colName", "اسم العملة");
        }

        private void LoadCurrencies()
        {
            comboBox1.Items.Clear();

            Dictionary<string, decimal> rates =
                new Dictionary<string, decimal>();

            if (Directory.Exists(dataFolder))
            {
                var files = Directory.GetFiles(dataFolder, "*.json")
                    .OrderByDescending(f =>
                        Path.GetFileNameWithoutExtension(f))
                    .ToList();

                foreach (string file in files)
                {
                    try
                    {
                        string json = File.ReadAllText(file);

                        JavaScriptSerializer serializer =
                            new JavaScriptSerializer();

                        RateFile data =
                            serializer.Deserialize<RateFile>(json);

                        if (data != null && data.Rates != null)
                        {
                            rates = data.Rates;
                            break;
                        }
                    }
                    catch
                    {
                        // تجربة الملف التالي
                    }
                }
            }

            if (rates.Count == 0)
            {
                foreach (var item in currencyNames)
                {
                    comboBox1.Items.Add(
                        item.Key + " - " + item.Value);
                }
            }
            else
            {
                foreach (string code in rates.Keys.OrderBy(x => x))
                {
                    string name;

                    if (!currencyNames.TryGetValue(code, out name))
                        name = code;

                    comboBox1.Items.Add(
                        code + " - " + name);
                }
            }

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملة أولاً.");
                return;
            }

            string selected = comboBox1.SelectedItem.ToString();

            string[] parts = selected.Split('-');

            string code = parts[0].Trim();

            string name = parts.Length > 1
                ? parts[1].Trim()
                : code;

            bool exists = favorites.Any(x => x.Item1 == code);

            if (exists)
            {
                MessageBox.Show("هذه العملة موجودة بالفعل في المفضلة.");
                return;
            }

            favorites.Add(Tuple.Create(code, name));

            SaveFavorites();
            DisplayFavorites();

            MessageBox.Show("تمت إضافة العملة إلى المفضلة بنجاح.");
        }

        private void btnRemoveFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري العملة التي تريدين حذفها من الجدول.");
                return;
            }

            int rowIndex = dgvFavorites.SelectedRows[0].Index;

            if (rowIndex >= 0 && rowIndex < favorites.Count)
            {
                favorites.RemoveAt(rowIndex);

                SaveFavorites();
                DisplayFavorites();

                MessageBox.Show("تم حذف العملة من المفضلة.");
            }
        }

        private void DisplayFavorites()
        {
            dgvFavorites.Rows.Clear();

            for (int i = 0; i < favorites.Count; i++)
            {
                dgvFavorites.Rows.Add(
                    i + 1,
                    favorites[i].Item1,
                    favorites[i].Item2);
            }
        }

        private void SaveFavorites()
        {
            try
            {
                List<FavoriteFileItem> savedItems =
                    favorites.Select(x => new FavoriteFileItem
                    {
                        Code = x.Item1,
                        Name = x.Item2
                    }).ToList();

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                string json = serializer.Serialize(savedItems);

                File.WriteAllText(favoritesFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر حفظ المفضلة: " + ex.Message);
            }
        }

        private void LoadFavorites()
        {
            favorites.Clear();

            if (!File.Exists(favoritesFile))
            {
                DisplayFavorites();
                return;
            }

            try
            {
                string json = File.ReadAllText(favoritesFile);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                List<FavoriteFileItem> savedItems =
                    serializer.Deserialize<List<FavoriteFileItem>>(json);

                if (savedItems != null)
                {
                    foreach (var item in savedItems)
                    {
                        if (item != null &&
                            !string.IsNullOrWhiteSpace(item.Code))
                        {
                            favorites.Add(
                                Tuple.Create(item.Code, item.Name));
                        }
                    }
                }

                DisplayFavorites();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل العملات المفضلة: " + ex.Message);
            }
        }
    }

    public class FavoriteFileItem
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}