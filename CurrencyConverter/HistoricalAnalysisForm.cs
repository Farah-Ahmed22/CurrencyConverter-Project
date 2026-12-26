using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class HistoricalAnalysisForm : Form
    {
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

        private List<DateTime> availableDates =
            new List<DateTime>();

        public HistoricalAnalysisForm()
        {
            CultureInfo culture =
                (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();

            culture.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            InitializeComponent();

            this.Load -= HistoricalAnalysisForm_Load;
            this.Load += HistoricalAnalysisForm_Load;

            btnAnalyze.Click -= btnAnalyze_Click;
            btnAnalyze.Click += btnAnalyze_Click;
        }

        private void HistoricalAnalysisForm_Load(object sender, EventArgs e)
        {
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.CustomFormat = "yyyy-MM-dd";

            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.CustomFormat = "yyyy-MM-dd";

            SetupGrid();
            SetupChart();
            LoadAvailableDates();
            LoadCurrencies();
        }

        // إعداد جدول النتائج
        private void SetupGrid()
        {
            dgvHistory.DataSource = null;
            dgvHistory.Columns.Clear();
            dgvHistory.Rows.Clear();

            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;

            dgvHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistory.MultiSelect = false;
            dgvHistory.RightToLeft = RightToLeft.Yes;

            dgvHistory.Columns.Add("colDate", "التاريخ");
            dgvHistory.Columns.Add("colCode", "رمز العملة");
            dgvHistory.Columns.Add("colRate", "سعر العملة");
            dgvHistory.Columns.Add("colChange", "التغير");
            dgvHistory.Columns.Add("colPercent", "نسبة التغير");
        }

        // إعداد الرسم البياني
        private void SetupChart()
        {
            chartHistory.Series.Clear();
            chartHistory.ChartAreas.Clear();
            chartHistory.Titles.Clear();
            chartHistory.Legends.Clear();

            ChartArea area = new ChartArea("MainArea");

            area.BackColor = System.Drawing.Color.White;

            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "سعر العملة";

            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;

            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor =
                System.Drawing.Color.LightGray;

            area.AxisY.LabelStyle.Format = "N4";

            chartHistory.ChartAreas.Add(area);

            Series series = new Series("سعر العملة");

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = System.Drawing.Color.FromArgb(23, 54, 93);

            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.MarkerColor =
                System.Drawing.Color.FromArgb(52, 152, 219);

            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Double;

            chartHistory.Series.Add(series);

            chartHistory.BackColor = System.Drawing.Color.White;
            chartHistory.ChartAreas[0].AxisX.IsMarginVisible = true;
        }

        private void LoadAvailableDates()
        {
            availableDates.Clear();

            if (!Directory.Exists(dataFolder))
            {
                MessageBox.Show("مجلد أسعار العملات غير موجود.");
                return;
            }

            foreach (string file in Directory.GetFiles(dataFolder, "*.json"))
            {
                string fileName =
                    Path.GetFileNameWithoutExtension(file);

                DateTime date;

                if (DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
                {
                    availableDates.Add(date.Date);
                }
            }

            availableDates = availableDates
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            if (availableDates.Count == 0)
            {
                MessageBox.Show("لا توجد ملفات أسعار محفوظة.");
                return;
            }

            DateTime firstDate = availableDates.First();
            DateTime lastDate = availableDates.Last();

            if (firstDate >= dtpFromDate.MinDate &&
                firstDate <= dtpFromDate.MaxDate)
            {
                dtpFromDate.Value = firstDate;
            }

            if (lastDate >= dtpToDate.MinDate &&
                lastDate <= dtpToDate.MaxDate)
            {
                dtpToDate.Value = lastDate;
            }
        }

        private void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();

            if (!Directory.Exists(dataFolder))
                return;

            HashSet<string> codes = new HashSet<string>();

            foreach (string file in Directory.GetFiles(dataFolder, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);

                    JavaScriptSerializer serializer =
                        new JavaScriptSerializer();

                    HistoricalRateFile data =
                        serializer.Deserialize<HistoricalRateFile>(json);

                    if (data != null && data.Rates != null)
                    {
                        foreach (string code in data.Rates.Keys)
                        {
                            codes.Add(code);
                        }
                    }
                }
                catch
                {
                    // تجاهل الملف غير الصالح
                }
            }

            foreach (string code in codes.OrderBy(x => x))
            {
                string name;

                if (!currencyNames.TryGetValue(code, out name))
                    name = code;

                cmbCurrency.Items.Add(code + " - " + name);
            }

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;
        }

        private HistoricalRateFile ReadRateFile(DateTime date)
        {
            string fileName = date.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture) + ".json";

            string filePath = Path.Combine(dataFolder, fileName);

            if (!File.Exists(filePath))
                return null;

            string json = File.ReadAllText(filePath);

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            return serializer.Deserialize<HistoricalRateFile>(json);
        }

        // تنفيذ التحليل والرسم وحساب الإحصائيات
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            dgvHistory.Rows.Clear();

            chartHistory.Series.Clear();
            SetupChart();

            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملة أولاً.");
                return;
            }

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }

            string selected =
                cmbCurrency.SelectedItem.ToString();

            string code = selected.Split('-')[0].Trim();

            var dates = availableDates
                .Where(d => d >= fromDate && d <= toDate)
                .OrderBy(d => d)
                .ToList();

            if (dates.Count == 0)
            {
                MessageBox.Show(
                    "لا توجد أسعار محفوظة خلال هذه الفترة.");
                return;
            }

            decimal? previousRate = null;

            List<decimal> analyzedRates = new List<decimal>();

            Series series = chartHistory.Series["سعر العملة"];

            foreach (DateTime date in dates)
            {
                try
                {
                    HistoricalRateFile data = ReadRateFile(date);

                    if (data == null || data.Rates == null)
                        continue;

                    decimal rate;

                    if (!data.Rates.TryGetValue(code, out rate))
                        continue;

                    string changeText = "-";
                    string percentText = "-";

                    if (previousRate.HasValue)
                    {
                        decimal change = rate - previousRate.Value;

                        changeText = change.ToString("N4");

                        if (previousRate.Value != 0)
                        {
                            decimal percentage =
                                (change / previousRate.Value) * 100;

                            percentText =
                                percentage.ToString("N2") + "%";
                        }
                    }

                    dgvHistory.Rows.Add(
                        date.ToString("yyyy-MM-dd"),
                        code,
                        rate.ToString("N4"),
                        changeText,
                        percentText
                    );

                    // إضافة السعر إلى قائمة الإحصائيات
                    analyzedRates.Add(rate);

                    // إضافة نقطة إلى الرسم البياني
                    series.Points.AddXY(
                        date.ToString("yyyy-MM-dd"),
                        Convert.ToDouble(rate)
                    );

                    previousRate = rate;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "تعذر قراءة بيانات التاريخ " +
                        date.ToString("yyyy-MM-dd") +
                        ": " + ex.Message);
                }
            }

            if (analyzedRates.Count == 0)
            {
                MessageBox.Show(
                    "لم يتم العثور على أسعار لهذه العملة.");
                return;
            }

            // حساب الإحصائيات
            decimal highestRate = analyzedRates.Max();
            decimal lowestRate = analyzedRates.Min();
            decimal averageRate = analyzedRates.Average();

            // عرض الإحصائيات داخل عنوان الرسم
            chartHistory.Titles.Clear();

            chartHistory.Titles.Add(
                "تحليل أسعار " + code +
                " | أعلى سعر: " + highestRate.ToString("N4") +
                " | أقل سعر: " + lowestRate.ToString("N4") +
                " | المتوسط: " + averageRate.ToString("N4")
            );

            MessageBox.Show(
                "تم تحليل الأسعار بنجاح.\n\n" +
                "عدد النتائج: " + analyzedRates.Count + "\n" +
                "أعلى سعر: " + highestRate.ToString("N4") + "\n" +
                "أقل سعر: " + lowestRate.ToString("N4") + "\n" +
                "متوسط السعر: " + averageRate.ToString("N4"),
                "نتائج التحليل",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void pnlAnalysis_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
        }

        private void chartHistory_Click(object sender, EventArgs e)
        {
        }
    }

    public class HistoricalRateFile
    {
        public string Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}