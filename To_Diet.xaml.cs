namespace Food_Miner;

using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class To_Diet : ContentPage
{
    IFirebaseConfig config = new FirebaseConfig
    {
        AuthSecret = "YOUR_FIREBASE_DATABASE_SECRET",
        BasePath = "https://YOUR-PROJECT-ID-default-rtdb.firebaseio.com/"
    };
    IFirebaseClient client;
    public To_Diet()
    {
        InitializeComponent();
        export();
    }
    private async void export()
    {
        client = new FireSharp.FirebaseClient(config);

        bool t = true;
        int i = 0;
        string result = "";
        while (t)
        {
            FirebaseResponse resp = await client.GetAsync("RefrigeratorDatabase/" + i);
            RefrigeratorClass d = resp.ResultAs<RefrigeratorClass>();

            if (d != null)
            {
                result += "요리법%" + d.Name;
                i++;

            }
            else
            {
                t = false;
                break;
            }
        }
        result += "요리법";
        List<string> list = new List<string>();
        // %로 나눠서 리스트로 변환
        string[] result_spl = result.Split('%');

        for (int j = 0; j < result_spl.Length; j++)
        {
            list.Add(result_spl[j]);
        }
        list.RemoveAt(0); // 첫번째 값은 재료 이름이 없어서 제거
        this.listview.ItemsSource = list;
    }
    private async void OnButtonClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            string item = button.ClassId;
            await Navigation.PushAsync(new To_D_01(item));
            export();
        }
    }

}