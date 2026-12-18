using System.Data;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace Food_Miner;

public partial class MainPage : ContentPage
{
    IFirebaseConfig config = new FirebaseConfig
    {
        AuthSecret = "YOUR_FIREBASE_DATABASE_SECRET",
        BasePath = "https://YOUR-PROJECT-ID-default-rtdb.firebaseio.com/"
    };
    IFirebaseClient client;
    public MainPage()
    {
        InitializeComponent();
        CheckInternetConnectivity();

        client = new FireSharp.FirebaseClient(config);
        export();
    }

    private async void CheckInternetConnectivity()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlert("Network Error", "No internet connection available.", "OK");
        }
    }

    private void TipTip_Loaded(object sender, EventArgs e)
    {

        string[] strings = new string[30]
        {
            //음식물 쓰레기 구분 및 처리 
            "사과, 귤 등 부드러운 껍질은 음식물 쓰레기입니다. 수박이나 멜론껍질과 같이 부피가 큰 건 잘라서 넣어야 합니다.",
            "호두, 밤, 땅콩과 같은 딱딱한 껍질은 일반 쓰레기로 버려야 합니다.",
            "양파, 마늘, 생각, 옥수수 등의 껍질은 음식물 쓰레기가 아닙니다. 일반 쓰레기로 버려주세요.",
            "계란, 메추리알 등 알의 껍데기는 사료나 퇴비로 만들 수 없습니다. 일반 쓰레기로 버려주세요.",
            "닭뼈, 생선뼈 같은 경우는 반드시 일반 쓰레기로 분리해야 합니다. 살코기가 남았다면 뼈와 분리해서 음식물 쓰레기로 버려주세요.",
            "1회용 녹차나 티백 등 차 찌꺼기, 한약재 찌꺼기는 생활 폐기물로 분류됩니다. 일반 쓰레기로 버려주세요.",
            "조개, 소라 등 퍠류의 껍데기와 게, 가재 등 갑각류의 껍데기는 일반 쓰레기로 버려야 합니다.",
            "자두, 복숭아, 살구 등 과일 안에 들어있는 씨는 일반 쓰레기로 분류됩니다.",
            "양파나 옥수수의 껍질, 쪽파나 대파 등의 뿌리는 모두 일반 쓰레기입니다.",
            "고추씨, 고추대, 마늘대, 옥수수대는 일반 쓰레기입니다.",
            "고추장, 쌈장, 초장, 된장 등은 염도가 높아 일반 쓰레기에 버려야 합니다.",
            "김치는 소금기와 양념이 많아 음식물 쓰레기로 버리기 전 양념을 헹궈줘야 합니다.",
            "음식물 쓰레기를 배출할 때는 물기를 최대한 줄여주세요.",
            "통배추, 통무 등 덩어리가 크거나 길이가 긴 음식은 잘개 부수어 배출하는 것이 좋습니다.",
            "음식물 쓰레기 외의 이물질이 섞여있으면 재활용이 어렵습니다. 이물질은 최대한 제거해서 버려주세요.",

            //음식 보관 방법
            "냉장고 속 식품이 너무 많으면 냉기 순환과 유지가 어렵습니다. 식품은 냉장고의 60% 정도만 채우는 것이 가장 좋습니다.",
            "육류 등 장기간 보존해야 하는 식품은 온도가 가장 낮은 냉동실 안쪽에 보관하고, 달걀이나 상온 보관이 가능한 소스 등은 냉장실 문 족에 보관하는 것이 좋습니다.",
            "뜨거운 음식은 어느 정소 식은 다음 냉장고에 넣어주세요, 주위 식품이 상할 우려도 있고 전력의 소모도 많아집니다. ",
            "냉장고 보관 전 이물질이나 흙을 제거하고 용기에 넣어서 보관해주세요. 그대로 넣으면 다른 식품까지 오염될 수 있습니다.",
            "나물은 날씨 변화에 따라 상하기 쉽기 때문에, 한번 더 볶아서 밀폐가 잘 되는 용기에 넣어 보관하는 것이 좋습니다.",
            "육류의 경우 빨리 먹을 음식은 냉장실에 보관해도 되지만, 두고 먹을 계획이라면 냉동실에 보관해주세요.",
            "전이나 튀김 등 기름진 음식은 공기와 만나면 산화 작용이 일어납니다. 분량을 나눠 진공 팩이나 밀폐 용기에 보관해주세요.",
            "생선은 잘 손질해서 물기를 제거한 후, 1회 소비 분량으로 나누어 냉동 보관해주세요.",
            "채소를 신문지에 싸서 보관하는 건 좋은 방법이 아닙니다. 인쇄 물질이나 다른 이물질이 식품이 묻을 수 있습니다.",
            "바나나, 파인애플 등 저온에서 상하기 쉬운 식품은 장기간 보관하지 않는 것이 좋습니다.",
            "파인애플, 수박 등의 잘린 부위는 랩으로 감싸주세요.",
            "낮은 습도에서 보관해야 하는 양파, 마늘, 고구마 등의 식품은 냉장고에 보관하면 오히려 보존기간이 짧아집니다.",
            "치즈나 버터, 우유 등의 유제품은 모두 냉장보관해야 합니다.",
            "냉동보관은 식품을 오래 보관할 수 있습니다. 하지만 너무 오래 보관하면 음식 본연의 맛을 잃을 수 있으니 빨리 섭취하는 게 좋습니다.",
            "먹던 그릇 그대로 냉장고에 넣는 것보단, 남은 음식을 새 용기에 덜어 보관하는 것이 더욱 안전한 보관 방법입니다."
        };

        Random r = new Random();
        int num = r.Next(strings.Length);

        TipTip.Text = strings[num];
    }


    private async void PlusBtn_Clicked(object sender, EventArgs e)
    {
        // 메모 입력창 (최대 100자)
        string result = await DisplayPromptAsync("Memo", "어떤것을 살건가요?", "추가", "취소", "예.. 버섯",
            maxLength: 100, keyboard: Keyboard.Text);

        if (!string.IsNullOrEmpty(result))
        {
            client = new FireSharp.FirebaseClient(config);

            if (result != "")
            {
                client = new FireSharp.FirebaseClient(config);
                // Firebase에서 현재 모든 항목을 가져옴
                FirebaseResponse getResponse = await client.GetAsync("MemoDatabase");

                // 데이터를 List로 변환
                List<MemoClass> data = getResponse.ResultAs<List<MemoClass>>();

                int newId = 0;
                if (data != null && data.Count > 0)
                {
                    // ID 값을 정수 리스트로 변환
                    List<int> ids = data.Select(x => int.Parse(x.Id)).ToList();
                    ids.Sort();
                    newId = ids.Last() + 1;
                }

                MemoClass Memo = new MemoClass
                {
                    Id = newId.ToString(),
                    Memo = result,
                };

                // Firebase에 새로운 항목 저장
                SetResponse setResponse = await client.SetAsync("MemoDatabase/" + newId, Memo);

                // 텍스트 필드 초기화
                result = "";
                export();
            }

        }
    }

    private async void export()
    {
        client = new FireSharp.FirebaseClient(config);

        bool t = true;
        int i = 0;

        lbl_Memo.Text = "";

        while (t)
        {
            FirebaseResponse resp = await client.GetAsync("MemoDatabase/" + i);
            MemoClass d = resp.ResultAs<MemoClass>();

            if (d != null)
            {
                lbl_Memo.Text += "\n" + d.Memo;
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
            FirebaseResponse r = await client.DeleteAsync("MemoDatabase");
            export();
        }
    }
}