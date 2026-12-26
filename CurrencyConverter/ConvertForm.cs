using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public partial class ConvertForm : Form
    {
        private Dictionary<string, decimal> currentRates =
            new Dictionary<string, decimal>();

        private readonly string dataFolder =
            Path.Combine(Application.StartupPath, "RatesData");

        private Dictionary<string, string> currencyNames =
            new Dictionary<string, string>()
            {
                {"USD", "الدولار الأمريكي"},
                {"EUR", "اليورو"},
                {"GBP", "الجنيه الإسترليني"},
                {"ILS", "الشيكل الإسرائيلي"},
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

        public ConvertForm()
        {
            // استخدام التقويم الميلادي
            CultureInfo culture =
                (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();

            culture.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();

            // ربط الأحداث
            btnSwap.Click -= btnSwap_Click;
            btnSwap.Click += btnSwap_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            dtpConvertDate.ValueChanged -= dtpConvertDate_ValueChanged;
            dtpConvertDate.ValueChanged += dtpConvertDate_ValueChanged;

            this.Load -= ConvertForm_Load;
            this.Load += ConvertForm_Load;
        }

        private void ConvertForm_Load(object sender, EventArgs e)
        {

            // ضبط التقويم الميلادي وحدود التاريخ
            dtpConvertDate.MinDate = new DateTime(1900, 1, 1);
            dtpConvertDate.MaxDate = new DateTime(2077, 12, 31);

            dtpConvertDate.Format = DateTimePickerFormat.Custom;
            dtpConvertDate.CustomFormat = "yyyy-MM-dd";

            // تحديد أحدث ملف أسعار موجود
            if (Directory.Exists(dataFolder))
            {
                var dates = Directory.GetFiles(dataFolder, "*.json")
                    .Select(f => Path.GetFileNameWithoutExtension(f))
                    .Select(s =>
                    {
                        DateTime d;

                        return DateTime.TryParseExact(
                            s,
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out d)
                            ? (DateTime?)d : null;
                    })
                    .Where(d => d.HasValue)
                    .Select(d => d.Value)
                    .ToList();

                if (dates.Count > 0)
                {
                    DateTime latestDate = dates.Max();

                    if (latestDate >= dtpConvertDate.MinDate &&
                        latestDate <= dtpConvertDate.MaxDate)
                    {
                        dtpConvertDate.Value = latestDate;
                    }
                }
            }

            LoadRatesForSelectedDate(false);
        }

        private void dtpConvertDate_ValueChanged(
            object sender, EventArgs e)
        {
            LoadRatesForSelectedDate(false);
        }

        private bool LoadRatesForSelectedDate(bool showMessage)
        {
            string date = dtpConvertDate.Value.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            string filePath = Path.Combine(
                dataFolder,
                date + ".json");

            currentRates.Clear();

            cmbFromCurrency.Items.Clear();
            cmbToCurrency.Items.Clear();

            lblResult.Text = "";
            lblResultCurrency.Text = "";

            if (!File.Exists(filePath))
            {
                if (showMessage)
                {
                    MessageBox.Show(
                        "لا توجد أسعار مستوردة لهذا التاريخ.",
                        "تنبيه");
                }

                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                RateFile data =
                    serializer.Deserialize<RateFile>(json);

                if (data == null ||
                    data.Rates == null ||
                    data.Base != "USD" ||
                    !data.Rates.ContainsKey("USD") ||
                    data.Rates["USD"] != 1m)
                {
                    throw new Exception("ملف الأسعار غير صالح.");
                }

                foreach (var item in data.Rates)
                {
                    if (item.Value <= 0)
                    {
                        throw new Exception(
                            "يوجد سعر عملة غير صالح.");
                    }

                    currentRates[item.Key] = item.Value;
                }

                foreach (string code in
                    currentRates.Keys.OrderBy(x => x))
                {
                    string name;

                    if (!currencyNames.TryGetValue(code, out name))
                    {
                        name = code;
                    }

                    string display = code + " - " + name;

                    cmbFromCurrency.Items.Add(display);
                    cmbToCurrency.Items.Add(display);
                }

                if (cmbFromCurrency.Items.Count > 0)
                {
                    cmbFromCurrency.SelectedIndex = 0;
                }

                if (cmbToCurrency.Items.Count > 1)
                {
                    cmbToCurrency.SelectedIndex = 1;
                }
                else if (cmbToCurrency.Items.Count == 1)
                {
                    cmbToCurrency.SelectedIndex = 0;
                }

                return true;
            }
            catch (Exception ex)
            {
                currentRates.Clear();

                if (showMessage)
                {
                    MessageBox.Show(
                        "تعذر قراءة ملف الأسعار: " + ex.Message,
                        "خطأ");
                }

                return false;
            }
        }

        private string GetCurrencyCode(ComboBox combo)
        {
            if (combo.SelectedItem == null)
            {
                return "";
            }

            return combo.SelectedItem.ToString()
                .Split('-')[0].Trim();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(
                txtAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount))
            {
                MessageBox.Show("أدخلي مبلغاً صحيحاً.");
                txtAmount.Focus();
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show(
                    "يجب أن يكون المبلغ أكبر من صفر.");
                return;
            }

            if (currentRates.Count == 0)
            {
                if (!LoadRatesForSelectedDate(true))
                    return;
            }

            string fromCode =
                GetCurrencyCode(cmbFromCurrency);

            string toCode =
                GetCurrencyCode(cmbToCurrency);

            if (fromCode == "" || toCode == "")
            {
                MessageBox.Show("اختاري العملتين أولاً.");
                return;
            }

            if (!currentRates.ContainsKey(fromCode) ||
                !currentRates.ContainsKey(toCode))
            {
                MessageBox.Show("أسعار العملات غير متوفرة.");
                return;
            }

            decimal result =
                amount * currentRates[toCode] /
                currentRates[fromCode];

            lblResult.Text = result.ToString(
                "N2",
                CultureInfo.CurrentCulture);

            lblResultCurrency.Text = toCode;
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            int fromIndex = cmbFromCurrency.SelectedIndex;
            int toIndex = cmbToCurrency.SelectedIndex;

            if (fromIndex < 0 || toIndex < 0)
                return;

            cmbFromCurrency.SelectedIndex = toIndex;
            cmbToCurrency.SelectedIndex = fromIndex;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAmount.Clear();

            if (cmbFromCurrency.Items.Count > 0)
                cmbFromCurrency.SelectedIndex = 0;

            if (cmbToCurrency.Items.Count > 1)
                cmbToCurrency.SelectedIndex = 1;
            else if (cmbToCurrency.Items.Count == 1)
                cmbToCurrency.SelectedIndex = 0;

            lblResult.Text = "";
            lblResultCurrency.Text = "";

            txtAmount.Focus();
        }

        private void lblDescription_Click(object sender, EventArgs e)
        {
        }

        private void lblToCurrency_Click(object sender, EventArgs e)
        {
        }

        private void pnlResult_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
