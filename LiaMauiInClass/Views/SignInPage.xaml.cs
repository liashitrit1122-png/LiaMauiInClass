using LiaMauiInClass.ViewModels;

namespace LiaMauiInClass.Views;

public partial class SignInPage : ContentPage
{
	public SignInPage()
	{
		InitializeComponent();
        BindingContext = new SignInPageViewModel();
    }
}