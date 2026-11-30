using UnityEngine;
//ネットの非同期処理に必用
using System.Threading.Tasks;


public class SystemManager : MonoBehaviour
{
    public static ServerActionData serverAction {  get; private set; }

    //初期化
    private async void Awake()
    {
        //Manager関連の初期化
        await SessionManager.instance.Initalize();

        //Server側でアクションデータを管理する
        serverAction = new ServerActionData();

        if (SceneSelectManager.instance == null) return;

    }
}
