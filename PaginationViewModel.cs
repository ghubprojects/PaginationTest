using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace PaginationTest;

public class PaginationViewModel : INotifyPropertyChanged
{
    private ObservableCollection<Person> _pagedItems;
    private int _currentPage = 1;
    private int _itemsPerPage = 10;
    private int _totalPages;

    private readonly IPersonRepository _personRepository; // giả sử có repository

    public PaginationViewModel(IPersonRepository personRepository)
    {
        _personRepository = personRepository;

        FirstPageCommand = new RelayCommand(_ => GoToFirstPage(), _ => CurrentPage > 1);
        PrevPageCommand = new RelayCommand(_ => GoToPrevPage(), _ => CurrentPage > 1);
        NextPageCommand = new RelayCommand(_ => GoToNextPage(), _ => CurrentPage < TotalPages);
        LastPageCommand = new RelayCommand(_ => GoToLastPage(), _ => CurrentPage < TotalPages);
        GoToPageCommand = new RelayCommand(_ => GoToPage(CurrentPage));

        // load lần đầu
        LoadPage();
    }

    public ObservableCollection<Person> PagedItems
    {
        get => _pagedItems;
        set { _pagedItems = value; OnPropertyChanged(nameof(PagedItems)); }
    }

    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            if (_currentPage != value)
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
            }
        }
    }

    public int ItemsPerPage
    {
        get => _itemsPerPage;
        set
        {
            if (_itemsPerPage != value)
            {
                _itemsPerPage = value;
                OnPropertyChanged(nameof(ItemsPerPage));
                CurrentPage = 1; // reset về trang đầu khi đổi page size
                LoadPage();      // gọi lại DB/repo để lấy dữ liệu
            }
        }
    }

    public int TotalPages
    {
        get => _totalPages;
        set { _totalPages = value; OnPropertyChanged(nameof(TotalPages)); }
    }

    #region Commands
    public ICommand FirstPageCommand { get; }
    public ICommand PrevPageCommand { get; }
    public ICommand NextPageCommand { get; }
    public ICommand LastPageCommand { get; }
    public ICommand GoToPageCommand { get; }
    #endregion

    private void LoadPage()
    {
        // gọi repository / API để lấy dữ liệu trang
        PaginateData<Person> pageResult = _personRepository.GetPaged(CurrentPage, ItemsPerPage);

        // cập nhật vào ViewModel
        PagedItems = new ObservableCollection<Person>(pageResult.Items);
        CurrentPage = pageResult.CurrentPage;
        TotalPages = pageResult.TotalPages;

        RefreshCommands();
    }

    private void GoToFirstPage()
    {
        CurrentPage = 1;
        LoadPage();
    }

    private void GoToPrevPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            LoadPage();
        }
    }

    private void GoToNextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            LoadPage();
        }
    }

    private void GoToLastPage()
    {
        CurrentPage = TotalPages;
        LoadPage();
    }

    public void GoToPage(int page)
    {
        if (page < 1)
            page = 1;
        if (page > TotalPages)
            page = TotalPages;

        CurrentPage = page;
        LoadPage();
    }

    private void RefreshCommands()
    {
        (FirstPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (PrevPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (NextPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (LastPageCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}