using ATIS.Pattern;

namespace LSIC.App.Views
{
    public partial class PopAbmViewerView
    {
        public PopAbmViewerViewModel ViewModel { get; }
        public PopAbmViewerView(string title, string file)
        {
            InitializeComponent();

            if (GlobalLanguageManager.CurrentLanguage == UiLanguage.English)
            {
                PatternLanguage.Notify(PatternLanguage.English);
            }
            else
            {
                PatternLanguage.Notify(PatternLanguage.Chinese);
            }

            Title = title;
            ViewModel = new PopAbmViewerViewModel();
            DataContext = ViewModel;
            _ = InitializeAsync(file);
        }
        private async Task InitializeAsync(string file)
        {
            try
            {
                await ViewModel.RunAsync(file);
            }
            catch (Exception ex)
            {
                Growl.Show(new GrowlInfo { Message = ex.Message, Type = MessageType.Error });
            }
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            ViewModel?.Close();
            base.OnClosing(e);
        }
    }
}