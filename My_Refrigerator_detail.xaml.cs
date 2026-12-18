using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace Food_Miner;

public partial class My_Refrigerator_detail : ContentPage
{

    IFirebaseConfig config = new FirebaseConfig
    {
        AuthSecret = "YOUR_FIREBASE_DATABASE_SECRET",
        BasePath = "https://YOUR-PROJECT-ID-default-rtdb.firebaseio.com/"
    };
    IFirebaseClient client;

    public My_Refrigerator_detail()
    {
        InitializeComponent();
        client = new FireSharp.FirebaseClient(config);
        export();
    }

    private async void plus_button_Click(object sender, EventArgs e)
    {
        DateTime deadline = deadline_Picker.Date;
        string deadline_S = deadline.ToString("yyyy-MM-dd");

        client = new FireSharp.FirebaseClient(config);

        if (line.Text != "" && deadline_S != "")
        {
            // Firebase에서 현재 모든 항목을 가져옴
            FirebaseResponse getResponse = await client.GetAsync("RefrigeratorDatabase");

            // 데이터를 List로 변환
            List<RefrigeratorClass> data = getResponse.ResultAs<List<RefrigeratorClass>>();

            int newId = 0;
            if (data != null && data.Count > 0)
            {
                // ID 값을 정수 리스트로 변환
                List<int> ids = data.Select(x => int.Parse(x.Id)).ToList();
                ids.Sort();
                newId = ids.Last() + 1;
            }

            RefrigeratorClass Refrigerator = new RefrigeratorClass
            {
                Id = newId.ToString(),
                Name = line.Text,
                deadLine = deadline_S
            };

            // Firebase에 새로운 항목 저장
            SetResponse setResponse = await client.SetAsync("RefrigeratorDatabase/" + newId, Refrigerator);

            // 텍스트 필드 초기화
            line.Text = "";
            deadline_S = "";
            export();
        }
    }

    private async void export()
    {
        client = new FireSharp.FirebaseClient(config);

        bool t = true;
        int i = 0;

        lbl_ID.Text = "";
        lbl_NAME.Text = "";
        lbl_DEADLINE.Text = "";

        while (t)
        {
            FirebaseResponse resp = await client.GetAsync("RefrigeratorDatabase/" + i);
            RefrigeratorClass d = resp.ResultAs<RefrigeratorClass>();

            if (d != null)
            {
                lbl_ID.Text += "\n" + d.Id;
                lbl_NAME.Text += "\n" + d.Name;
                lbl_DEADLINE.Text += "\n" + d.deadLine;
                i++;
            }
            else
            {
                t = false;
                break;
            }
        }
    }
    private async void Delete_button_click(object sender, EventArgs e)
    {
        bool result = await DisplayAlert("삭제 확인", "모두 삭제하겠습니까?", "예", "아니오");

        if (result)
        {
            FirebaseResponse r = await client.DeleteAsync("RefrigeratorDatabase");
            export();
        }
    }
}