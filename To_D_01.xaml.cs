namespace Food_Miner;

public partial class To_D_01 : ContentPage
{
    public To_D_01(string item)
    { 
        InitializeComponent();
        this.Title = item;
        var webView = new WebView
        {
            Source = "https://search.naver.com/search.naver?where=nexearch&sm=top_hty&fbm=0&ie=utf8&query="+item,
        };

        Content = new Grid
        {
            Children = { webView }
        };
    }
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();//돌아가는 버튼
    }
}