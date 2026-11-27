using LiaMauiInClass.Helpers;
using System.Windows.Input;

namespace LiaMauiInClass.Views;

public partial class SignUpPage : ContentPage
{
    private string? _firstName;
    private string? _lastName;
    private string? _email;
    private string? _password;
    private string? _mobile;
    private bool _entryAsPassword;
    private string? _passwordIconCode;

    public string? FirstName
    {
        get => _firstName;
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }
    }

    public string? LastName
    {
        get => _lastName;
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }
    }

    public string? UserEmail
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }
    }

    public string? UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }
    }

    public string? Mobile
    {
        get => _mobile;
        set
        {
            if (_mobile != value)
            {
                _mobile = value;
                OnPropertyChanged();
                ((Command)SignUpCommand).ChangeCanExecute();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string? PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ShowPasswordCommand { get; }
    public ICommand SignUpCommand { get; }

    public SignUpPage()
    {
        InitializeComponent();

        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;

        ShowPasswordCommand = new Command(TogglePasswordButton);
        SignUpCommand = new Command(SignUp, Validate);

        BindingContext = this;
    }

    private void TogglePasswordButton()
    {
        EntryAsPassword = !EntryAsPassword;
        PasswordIconCode = EntryAsPassword
            ? FontHelper.CLOSED_EYE_ICON
            : FontHelper.OPEN_EYE_ICON;
    }

    private bool Validate()
    {
        return !string.IsNullOrEmpty(FirstName) &&
               !string.IsNullOrEmpty(LastName) &&
               !string.IsNullOrEmpty(UserEmail) &&
               !string.IsNullOrEmpty(UserPassword) &&
               !string.IsNullOrEmpty(Mobile);
    }

    private async void SignUp()
    {
        //await DisplayAlert("הצלחה", "המשתמש נרשם בהצלחה!", "אישור");
    }
}