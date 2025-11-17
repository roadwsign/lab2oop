using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;

namespace lab2
{
    public partial class MainPage : ContentPage
    {
        private readonly AnalysisManager _analysisManager = new();
        private readonly Transformer _transformer = new();
        private string _currentXmlPath;
        private string _currentXslPath;
        private ObservableCollection<string> _faculties = new();
        private ObservableCollection<string> _departments = new();
        public MainPage()
        {
            InitializeComponent();

            PickerFaculty.ItemsSource = _faculties;
            PickerDepartment.ItemsSource = _departments;
        }
        private async Task<FileResult> PickFileAsync(string title, params string[] extensions)
        {
            return await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = title,
                FileTypes = new FilePickerFileType(
                    new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.WinUI, extensions },
                    })
            });
        }
        private async Task<bool> EnsureFileLoaded(string path, string message)
        {
            if (string.IsNullOrEmpty(path))
            {
                await DisplayAlert("Помилка", message, "OK");
                return false;
            }
            return true;
        }
        private SearchParams CollectSearchParams()
        {
            int? year = int.TryParse(EntryYear.Text, out int y) ? y : null;
            return new SearchParams
            {
                Name = EntryName.Text,
                Keyword = EntryKeyword.Text,
                Year = year,
                Faculty = PickerFaculty.SelectedIndex > 0 ? PickerFaculty.SelectedItem.ToString() : null,
                Department = PickerDepartment.SelectedIndex > 0 ? PickerDepartment.SelectedItem.ToString() : null
            };
        }
        private async void OnBtnLoadXmlClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await PickFileAsync("Оберіть XML-файл", ".xml", "text/xml");

                if (result != null)
                {
                    _currentXmlPath = result.FullPath;
                    LblLoadedFile.Text = $"XML: {result.FileName}";
                    PreloadData();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", ex.Message, "OK");
            }
        }
        private async void OnBtnLoadXslClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await PickFileAsync("Оберіть XSL-файл", ".xsl", "text/xsl");
                if (result != null)
                {
                    _currentXslPath = result.FullPath;
                    LblLoadedXslFile.Text = $"XSL: {result.FileName}";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", ex.Message, "OK");
            }
        }
        private void PreloadData()
        {
            if (string.IsNullOrEmpty(_currentXmlPath)) return;
            _faculties.Clear();
            _departments.Clear();
            _faculties.Add("Всі факультети");
            _departments.Add("Всі кафедри");
            _departments.Add("Без кафедри");
            _analysisManager.PreloadFaculties(_currentXmlPath).ForEach(_faculties.Add);
            _analysisManager.PreloadDepartments(_currentXmlPath).ForEach(_departments.Add);
            PickerFaculty.SelectedIndex = 0;
            PickerDepartment.SelectedIndex = 0;
        }
        private async void OnBtnSearchClicked(object sender, EventArgs e)
        {
            if (!await EnsureFileLoaded(_currentXmlPath, "Спочатку завантажте XML-файл"))
                return;
            try
            {
                _analysisManager.setStrategy(PickerStrategy.SelectedIndex switch
                {
                    1 => new DOMStrategy(),
                    2 => new SAXStrategy(),
                    _ => new LINQStrategy(),
                });
                var par = CollectSearchParams();
                var results = _analysisManager.ExecuteAnalysis(_currentXmlPath, par);
                ResultsListView.ItemsSource = results;
                if (results.Count == 0)
                    await DisplayAlert("Результат", "Нічого не знайдено", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка аналізу", ex.Message, "OK");
            }
        }
        private async void OnBtnTransformClicked(object sender, EventArgs e)
        {
            if (!await EnsureFileLoaded(_currentXmlPath, "Спочатку завантажте XML-файл")) return;
            if (!await EnsureFileLoaded(_currentXslPath, "Спочатку завантажте XSL-файл")) return;
            try
            {
                string outputPath = Path.Combine(FileSystem.CacheDirectory, "transform_result.html");

                _transformer.TransformToHtml(_currentXmlPath, _currentXslPath, outputPath);
                HtmlWebView.Source = outputPath;

                await DisplayAlert("Успіх", "Трансформація завершена", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка трансформації", ex.Message, "OK");
            }
        }
        private void ClearUI()
        {
            EntryName.Text = "";
            EntryYear.Text = "";
            EntryKeyword.Text = "";
            PickerFaculty.SelectedIndex = -1;
            PickerDepartment.SelectedIndex = -1;
            PickerStrategy.SelectedIndex = 0;
            ResultsListView.ItemsSource = null;
            HtmlWebView.Source = null;
            LblLoadedFile.Text = "XML-файл не завантажено";
            LblLoadedXslFile.Text = "XSL-файл не завантажено";
            _currentXmlPath = null;
            _currentXslPath = null;
            _faculties.Clear();
            _departments.Clear();
        }
        private void OnBtnClearClicked(object sender, EventArgs e) => ClearUI();
        private async void OnBtnExitClicked(object sender, EventArgs e)
        {
            bool exit = await DisplayAlert("Вихід", "Завершити роботу?", "Так", "Ні");
            if (exit) Application.Current.Quit();
        }
    }
}