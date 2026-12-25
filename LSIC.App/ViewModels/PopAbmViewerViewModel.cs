using ATIS.Pattern;

namespace LSIC.App.ViewModels
{
    public class PopAbmViewerViewModel : ObservableValidator
    {
        private const int PageSize = 2000;
        private CancellationTokenSource _cts;
        private AbmDocument _document;
        private bool _busy;
        public bool Busy
        {
            get => _busy;
            private set => SetProperty(ref _busy, value);
        }
        private double _loadingProgress;
        public double LoadingProgress
        {
            get => _loadingProgress;
            set
            {
                SetProperty(ref _loadingProgress, value);
            }
        }
        private string _log = string.Empty;
        public string Log
        {
            get => _log;
            set => SetProperty(ref _log, value);
        }
        private List<Segment> _segments = new List<Segment>();
        public List<Segment> Segments
        {
            get => _segments;
            set => SetProperty(ref _segments, value);
        }
        private Segment _selectedSegment;
        public Segment SelectedSegment
        {
            get => _selectedSegment;
            set
            {
                SetProperty(ref _selectedSegment, value);
                _startRow = 1;
                OnPropertyChanged(nameof(StartRow));
                RefreshHeader();
                RefreshItems();
            }
        }
        private string _headerText = string.Empty;
        public string HeaderText
        {
            get => _headerText;
            set => SetProperty(ref _headerText, value);
        }
        private List<string> _items = new List<string>();
        public List<string> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }
        private int? _startRow = 1;
        [ValidationMetadata(Method = nameof(ValidateStartRow))]
        public int? StartRow
        {
            get => _startRow;
            set
            {
                SetProperty(ref _startRow, value);
                RefreshItems();
            }
        }
        private int _totalVectors;
        public int TotalVectors
        {
            get => _totalVectors;
            set => SetProperty(ref _totalVectors, value);
        }
        private string _pageInfo = string.Empty;
        public string PageInfo
        {
            get => _pageInfo;
            set => SetProperty(ref _pageInfo, value);
        }
        public bool HasVectors => SelectedSegment?.Board != null && TotalVectors > 0;
        public int CurrentPage => TotalPage == 0 ? 0 : Math.Clamp((Math.Max(1, StartRow ?? 1) - 1) / PageSize + 1, 1, TotalPage);
        public int TotalPage => TotalVectors == 0 ? 0 : (TotalVectors - 1) / PageSize + 1;
        private int LastPageStartRow => TotalVectors == 0 ? 1 : ((TotalVectors - 1) / PageSize) * PageSize + 1;
        public RelayCommand FirstPageCommand { get; }
        public RelayCommand PreviousPageCommand { get; }
        public RelayCommand NextPageCommand { get; }
        public RelayCommand LastPageCommand { get; }
        public RelayCommand CancelCommand { get; }
        public PopAbmViewerViewModel()
        {
            FirstPageCommand = new RelayCommand(() => StartRow = 1, () => HasVectors && CurrentPage > 1);
            PreviousPageCommand = new RelayCommand(() => StartRow = Math.Max(1, (StartRow ?? 1) - PageSize), () => HasVectors && CurrentPage > 1);
            NextPageCommand = new RelayCommand(() => StartRow = CurrentPage * PageSize + 1, () => HasVectors && CurrentPage < TotalPage);
            LastPageCommand = new RelayCommand(() => StartRow = LastPageStartRow, () => HasVectors && CurrentPage < TotalPage);
            CancelCommand = new RelayCommand(() => _cts?.Cancel(), () => Busy);
            ValidateAllProperties();
        }
        public void Close()
        {
            _cts?.Cancel();
            _document?.Dispose();
            _document = null;

            ResetContent();
        }
        private void ResetContent()
        {
            _selectedSegment = null;
            _startRow = 1;
            Segments = new List<Segment>();
            Items = new List<string>();
            HeaderText = string.Empty;
            TotalVectors = 0;
            PageInfo = string.Empty;
            OnPropertyChanged(nameof(SelectedSegment));
            OnPropertyChanged(nameof(StartRow));
            UpdateCommands();
        }
        private void RefreshHeader()
        {
            try
            {
                Segment segment = SelectedSegment;
                if (segment == null)
                {
                    HeaderText = string.Empty;
                    return;
                }

                StringBuilder builder = new StringBuilder();
                if (segment.Document != null)
                {
                    builder.AppendLine(segment.Document.ToString()).AppendLine();
                }

                AbmBoard board = segment.Board;
                if (board != null)
                {
                    builder.AppendLine(board.ToString()).AppendLine();
                    builder.AppendLine($"[{AbmText.Symbols}] {AbmText.SymbolOffset} {board.SymbolOffset}  {AbmText.Labels} {board.Labels.Count}");
                    foreach (AbmLabel label in board.Labels)
                    {
                        builder.AppendLine(label.ToString());
                    }
                }

                HeaderText = builder.ToString();
            }
            catch (Exception e)
            {
                HeaderText = string.Empty;
                Log += $"\r\n读取板卡信息失败: {e.Message}";
            }
        }
        private void RefreshItems()
        {
            try
            {
                AbmBoard board = SelectedSegment?.Board;
                if (board == null)
                {
                    Items = new List<string>();
                    TotalVectors = 0;
                    PageInfo = string.Empty;
                }
                else
                {
                    TotalVectors = board.Vectors.Count;
                    int start = Math.Max(0, Math.Min((StartRow ?? 1) - 1, TotalVectors));
                    int end = Math.Min(start + PageSize, TotalVectors);

                    var items = new List<string>(end - start);
                    for (int i = start; i < end; i++)
                    {
                        items.Add(board.Vectors[i].ToString());
                    }
                    Items = items;
                    PageInfo = TotalVectors == 0
                        ? LangProvider.Instance.NoVectorRecordText
                        : string.Format(LangProvider.Instance.VectorRecordRangeText, start + 1, end, TotalVectors);
                }
            }
            catch (Exception e)
            {
                _startRow = 1;
                OnPropertyChanged(nameof(StartRow));
                Items = new List<string>();
                TotalVectors = 0;
                PageInfo = string.Empty;
                Log += $"\r\n读取向量记录失败: {e.Message}";
            }

            UpdateCommands();
        }
        private void UpdateCommands()
        {
            ValidateProperty(nameof(StartRow));
            OnPropertyChanged(nameof(HasVectors));
            OnPropertyChanged(nameof(CurrentPage));
            OnPropertyChanged(nameof(TotalPage));
        }
        public async Task RunAsync(string file)
        {
            try
            {
                _document?.Dispose();
                _document = null;
                _cts = new CancellationTokenSource();
                CancellationToken token = _cts.Token;
                Busy = true;
                LoadingProgress = 0d;

                AbmDocument document = await AbmReader.LoadAsync(file, token, new Progress<double>(p => LoadingProgress = p));
                if (token.IsCancellationRequested)
                {
                    document.Dispose();
                    return;
                }
                _document = document;

                List<Segment> segments = new List<Segment>(document.Boards.Count + 1)
                {
                    new Segment(LangProvider.Instance.AbmFileText, document: document)
                };
                foreach (AbmBoard board in document.Boards)
                {
                    segments.Add(new Segment($"{LangProvider.Instance.DigitalBoardText} {board.Index}", board: board));
                }
                Segments = segments;
                SelectedSegment = segments[0];
            }
            catch (OperationCanceledException)
            {
                Log += "\r\n已取消解析";
                ResetContent();
            }
            catch
            {
                ResetContent();
                throw;
            }
            finally
            {
                _cts = null;
                Busy = false;
            }
        }

        #region validate methods
        private ValidationResult ValidateStartRow(int? arg)
        {
            int max = Math.Max(1, TotalVectors);
            if (arg is null || arg < 1 || arg > max)
            {
                return new ValidationResult(string.Format(LangProvider.Instance.MustBeInRangeMessage, $"1 ~ {max}"));
            }
            return ValidationResult.Success;
        }
        #endregion
    }
    public class Segment
    {
        public Segment(string header, AbmDocument document = null, AbmBoard board = null)
        {
            Header = header;
            Document = document;
            Board = board;
        }
        public string Header { get; }
        public AbmDocument Document { get; }
        public AbmBoard Board { get; }
    }
}
