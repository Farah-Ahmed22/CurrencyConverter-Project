using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public partial class RatesForm : Form
    {
        // أرشيف أسعار العملات حسب التاريخ
        private SortedList<DateTime, RateFile> allRates =
            new SortedList<DateTime, RateFile>();

        // مجلد حفظ ملفات الأسعار
        private readonly string dataFolder =
            Path.Combine(Application.StartupPath, "RatesData");

        public RatesForm()
        {
            InitializeComponent();

            // ربط حدث تغيير التاريخ مرة واحدة
            dtpRateDate.ValueChanged -=
                dtpRateDate_ValueChanged;

            dtpRateDate.ValueChanged +=
                dtpRateDate_ValueChanged;
        }

        // تحميل الشاشة
        private void RatesForm_Load(object sender, EventArgs e)
        {
            dtpRateDate.Format = DateTimePickerFormat.Custom;
            dtpRateDate.CustomFormat = "yyyy-MM-dd";

            PrepareTable();

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            LoadAllRateFiles();

            if (allRates.Count > 0)
            {
                dtpRateDate.Value = allRates.Keys.Max();
                DisplayRates();
            }
        }

        // تجهيز جدول العملات
        private void PrepareTable()
        {
            dgvRates.Columns.Clear();

            dgvRates.Columns.Add("Code", "رمز العملة");
            dgvRates.Columns.Add("Name", "اسم العملة");
            dgvRates.Columns.Add("Rate", "سعر الصرف مقابل USD");

            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;

            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRates.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRates.MultiSelect = false;
            dgvRates.RowHeadersVisible = false;
            dgvRates.RightToLeft = RightToLeft.Yes;
            dgvRates.BackgroundColor = System.Drawing.Color.White;
            dgvRates.BorderStyle = BorderStyle.None;

            dgvRates.EnableHeadersVisualStyles = false;

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.ColorTranslator.FromHtml("#17365D");

            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;

            dgvRates.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font(
                    "Segoe UI", 11,
                    System.Drawing.FontStyle.Bold);

            dgvRates.ColumnHeadersHeight = 45;

            dgvRates.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 11);

            dgvRates.DefaultCellStyle.ForeColor =
                System.Drawing.ColorTranslator.FromHtml("#34495E");

            dgvRates.DefaultCellStyle.SelectionBackColor =
                System.Drawing.ColorTranslator.FromHtml("#DCE6F1");

            dgvRates.DefaultCellStyle.SelectionForeColor =
                System.Drawing.ColorTranslator.FromHtml("#17365D");

            dgvRates.RowTemplate.Height = 35;
        }

        // قراءة جميع ملفات الأسعار المحفوظة
        private void LoadAllRateFiles()
        {
            allRates.Clear();

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            string[] files =
                Directory.GetFiles(dataFolder, "*.json");

            foreach (string file in files)
            {
                RateFile data;
                DateTime date;
                string error;

                if (TryReadJsonFile(
                    file, out data, out date, out error))
                {
                    allRates[date] = data;
                }
            }
        }

        // قراءة ملف JSON والتحقق منه
        private bool TryReadJsonFile(
            string filePath,
            out RateFile data,
            out DateTime date,
            out string error)
        {
            data = null;
            date = DateTime.MinValue;
            error = "";

            try
            {
                string json = File.ReadAllText(filePath);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                data = serializer.Deserialize<RateFile>(json);

                if (!ValidateRateFile(data, out error))
                    return false;

                DateTime.TryParseExact(
                    data.Date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date);

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // التحقق من صحة بيانات الملف
        private bool ValidateRateFile(
            RateFile data, out string error)
        {
            error = "";

            if (data == null)
            {
                error = "الملف فارغ أو غير صالح.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(data.Date))
            {
                error = "التاريخ غير موجود.";
                return false;
            }

            DateTime parsedDate;

            if (!DateTime.TryParseExact(
                data.Date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out parsedDate))
            {
                error = "صيغة التاريخ يجب أن تكون yyyy-MM-dd.";
                return false;
            }

            if (data.Base != "USD")
            {
                error = "العملة الأساسية يجب أن تكون USD.";
                return false;
            }

            if (data.Rates == null || data.Rates.Count == 0)
            {
                error = "لا توجد أسعار عملات في الملف.";
                return false;
            }

            if (!data.Rates.ContainsKey("USD"))
            {
                error = "يجب وجود العملة USD.";
                return false;
            }

            if (data.Rates["USD"] != 1m)
            {
                error = "سعر USD يجب أن يساوي 1.";
                return false;
            }

            foreach (var item in data.Rates)
            {
                if (string.IsNullOrWhiteSpace(item.Key))
                {
                    error = "يوجد رمز عملة فارغ.";
                    return false;
                }

                if (item.Value <= 0)
                {
                    error = "سعر العملة " + item.Key +
                            " يجب أن يكون أكبر من صفر.";
                    return false;
                }
            }

            return true;
        }

        // زر استيراد ملفات JSON
        private void btnImportJson_Click(
            object sender, EventArgs e)
        {
            using (OpenFileDialog dialog =
                new OpenFileDialog())
            {
                dialog.Title = "استيراد ملفات أسعار العملات";

                dialog.Filter =
                    "JSON Files (*.json)|*.json";

                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                int success = 0;
                int failed = 0;

                StringBuilder errors = new StringBuilder();

                foreach (string file in dialog.FileNames)
                {
                    RateFile data;
                    DateTime date;
                    string error;

                    if (!TryReadJsonFile(
                        file, out data, out date, out error))
                    {
                        failed++;

                        errors.AppendLine(
                            Path.GetFileName(file) +
                            ": " + error);

                        continue;
                    }

                    try
                    {
                        string destination =
                            Path.Combine(
                                dataFolder,
                                date.ToString("yyyy-MM-dd") +
                                ".json");

                        // تجنب نسخ الملف إلى نفسه
                        if (!string.Equals(
                            Path.GetFullPath(file),
                            Path.GetFullPath(destination),
                            StringComparison.OrdinalIgnoreCase))
                        {
                            File.Copy(file, destination, true);
                        }

                        allRates[date] = data;

                        success++;
                    }
                    catch (Exception ex)
                    {
                        failed++;

                        errors.AppendLine(
                            Path.GetFileName(file) +
                            ": " + ex.Message);
                    }
                }

                if (allRates.Count > 0)
                {
                    dtpRateDate.Value = allRates.Keys.Max();
                    DisplayRates();
                }
                else
                {
                    dgvRates.Rows.Clear();
                }

                string message =
                    "الملفات المستوردة بنجاح: " + success +
                    "\nالملفات غير المستوردة: " + failed;

                if (errors.Length > 0)
                {
                    message += "\n\nتفاصيل الأخطاء:\n" +
                               errors.ToString();
                }

                MessageBox.Show(
                    message,
                    "نتيجة الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // زر عرض الأسعار
        private void btnLoadRates_Click(
            object sender, EventArgs e)
        {
            DisplayRates(true);
        }

        // عند تغيير التاريخ
        private void dtpRateDate_ValueChanged(
            object sender, EventArgs e)
        {
            DisplayRates();
        }

        // عرض أسعار العملات
        private void DisplayRates(bool showMessage = false)
        {
            dgvRates.Rows.Clear();

            DateTime selectedDate =
                dtpRateDate.Value.Date;

            if (!allRates.ContainsKey(selectedDate))
            {
                if (showMessage)
                {
                    MessageBox.Show(
                        "لا توجد أسعار متاحة لهذا التاريخ.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                return;
            }

            RateFile data = allRates[selectedDate];

            Dictionary<string, string> names =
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
                    {"TRY", "الليرة التركية"},
                    {"CAD", "الدولار الكندي"},
                    {"AUD", "الدولار الأسترالي"},
                    {"CHF", "الفرنك السويسري"},
                    {"JPY", "الين الياباني"},
                    {"CNY", "اليوان الصيني"}
                };

            foreach (var item in data.Rates)
            {
                string currencyName;

                if (!names.TryGetValue(
                    item.Key, out currencyName))
                {
                    currencyName = "عملة غير معروفة";
                }

                dgvRates.Rows.Add(
                    item.Key,
                    currencyName,
                    item.Value.ToString(
                        "0.####",
                        CultureInfo.InvariantCulture));
            }
        }

        private void dtpRateDate_ValueChanged_1(object sender, EventArgs e)
        {

        }
    }

    // كلاس بيانات أسعار العملات
    public class RateFile
    {
        public string Date { get; set; }

        public string Base { get; set; }

        public Dictionary<string, decimal> Rates
        {
            get;
            set;
        }
    }
}
