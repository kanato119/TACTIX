using UnityEngine;
//ネットの非同期処理に必用

public class SystemManager : MonoBehaviour
{
    public static ServerActionData serverAction {  get; private set; }

    public static SystemManager instance { private set; get; }

    //初期化
    private async void Awake()
    {

        if (SceneSelectManager.instance == null) return;

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        //Manager関連の初期化
        await SessionManager.instance.Initalize();

        //Server側でアクションデータを管理する
        serverAction = new ServerActionData();

        Debug.Log("ServerActionDataの初期化完了");
    }
}
