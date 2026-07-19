using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //��һ�� �ȶ���
    private Transform mainPage;//������
    private Button startGameButton;//��ʼ��Ϸ��ť
    private Button setingButton;//���ð�ť
    private Button quitButton;//�˳���Ϸ��ť
    private Button[] towerButtons;//������ť�б�,���������
    private Button lastClick;//�ϴε���İ�ť
    private Button btn_Pause;//��ͣ ������ť
    public Sprite pauseSprite;//��ͣ��ťͼƬ ��Ϊ�������ť����Ҫ�л�ͼƬ����ͼƬ �� Sliced Elements /6Main Scene1/Icon_pause��
    public Sprite continueSprite;//������ťͼƬ ͬһ��·�� Icon_Sci-fi Arrow

    private Transform battlePage;//ս������
    private Transform gameTips;//��Ϸ��ʾ������
    private Text gameTipsText;//��Ϸ��ʾ�ı���

    private Text homeHP;//ˮ��Ѫ��
    private Text killText;//��ɱ����
    private Text coinsText;//�������
    private Text enemyCountText;//ʣ���������
    private Text timeText;//ʱ���ı�

    private Transform failPage;//ʧ�ܽ���
    private Button returnButton;//���ذ�ť

    private TowerManager towerManager;//����������
    // Start is called before the first frame update
    void Start()
    {
        towerManager = GameObject.Find("TowerManager").GetComponent<TowerManager>();
        towerManager.enabled = false;

        //�ڶ��� �ٳ�ʼ�� 
        battlePage = transform.Find("BattlePage");
        mainPage = transform.Find("MainPage");
        gameTips = transform.Find("BattlePage/GameTips");
        gameTipsText = gameTips.Find("Text").GetComponent<Text>();
        homeHP = transform.Find("BattlePage/HomeHP/Text").GetComponent<Text>();
        killText = transform.Find("BattlePage/Kill/Text").GetComponent<Text>();
        coinsText = transform.Find("BattlePage/Coins/Text").GetComponent<Text>();
        enemyCountText = transform.Find("BattlePage/EnemyCount/Text").GetComponent<Text>();
        timeText = transform.Find("BattlePage/Time").GetComponent<Text>();

        startGameButton = transform.Find("MainPage/Btn_Start").GetComponent<Button>();
        setingButton = transform.Find("MainPage/Btn_Settings").GetComponent<Button>();
        quitButton = transform.Find("MainPage/Btn_Quit").GetComponent<Button>();

        startGameButton.onClick.AddListener(OnStartGameButtonClick);
        quitButton.onClick.AddListener(OnQuitButtonButtonClick);


        failPage = transform.Find("FailPage");
        returnButton = failPage.Find("ReturnButton").GetComponent<Button>();
        returnButton.onClick.AddListener(() =>
        {
            Scene scene = SceneManager.GetActiveScene();//��ȡ�� ��ǰ����ĳ���
            SceneManager.LoadScene(scene.name);//���س���
        });

        btn_Pause = transform.Find("BattlePage/Btn_Pause").GetComponent<Button>();
        //��Ϸ��ͣ
        btn_Pause.onClick.AddListener(() =>
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                btn_Pause.transform.GetComponent<Image>().sprite = continueSprite;
            }
            else
            {
                Time.timeScale = 1;
                btn_Pause.transform.GetComponent<Image>().sprite = pauseSprite;
            }
        });


        //BattlePage/towerButtons  ��ȡ5������
        Transform towerButtonsParent = transform.Find("BattlePage/TowerButtons");
        towerButtons = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            //���������� ��ȡ��ť
            towerButtons[i] = towerButtonsParent.GetChild(i).GetComponent<Button>();
        }
        //Ȼ�������������м�����
        for (int i = 0; i < towerButtons.Length; i++)
        {
            var index = i;
            var btn = towerButtons[i];
            btn.onClick.AddListener(
                () =>
                {
                    towerManager.selectIndex = index;
                    if (lastClick != null)
                    {
                        lastClick.GetComponent<Image>().color = new Color(0, 0, 0, 0.782f);
                    }
                    btn.gameObject.GetComponent<Image>().color = Color.yellow;
                    lastClick = btn;
                }
          );
        }

        towerManager.selectIndex = 0;
        towerButtons[0].gameObject.GetComponent<Image>().color = Color.yellow;
        lastClick = towerButtons[0];

        //���°�ť�µĽ��Coins
        for (int i = 0; i < towerManager.prefabs.Count; i++)
        {
            var coin = towerManager.prefabs[i].GetComponent<Tower>().expend;
            towerButtons[i].transform.Find("Coins").GetComponent<Text>().text = coin.ToString();
        }
    }
    //�˳���Ϸ
    private void OnQuitButtonButtonClick()
    {
        Debug.Log("OnQuitButtonButtonClick");
        Application.Quit();//��Ϸ������ �Ż���Ч �Զ��Ĺر��˳�APP
    }
    //��ʼ��Ϸ
    private void OnStartGameButtonClick()
    {
       mainPage.gameObject.SetActive(false);
       battlePage.gameObject.SetActive(true);
       GameData.SetLevelData(1);
       UpdateBattleData();
       timeText.text="00:00";
       StartCoroutine(CountDown());
       Camera.main.GetComponent<CameraManager>().GameStart();
       towerManager.enabled=true;
    }

    //����ս������������ʾ
    public void UpdateBattleData()
    {
       homeHP.text = GameData.homeHP.ToString();
       killText.text = GameData.killCount.ToString();
       coinsText.text = GameData.coins.ToString();
       enemyCountText.text = GameData.enemyCount.ToString();
    }
    //��Ϸ��ʼ�󣬽�����Ϸ����ʱ������ʱ�����󣬾Ϳ�ʼ��Ϸ������Э�̴���
    IEnumerator CountDown()
    {
        gameTips.gameObject.SetActive(true);
        for (int i =0; i < 5;i++)
        {
            gameTipsText.text = $"怪物即将到来 {5 - i}";
            yield return new WaitForSeconds(1);
        }


        gameTipsText.text = " ";
        gameTips.gameObject.SetActive(false);
        GameObject.Find("EnemyManager").GetComponent<EnemyManager>().enabled = true;
        //血量大于0的时候游戏继续
        while (GameData.homeHP > 0)
        {
            yield return new WaitForSeconds(1);
            GameData.time += 1;
            float second = GameData.time % 60;
            timeText.text = $"{(int)(GameData.time / 60)}:{second.ToString("00")}";
        }
    }

    //��Ϸ�������½���
    public void ShowGameResult(bool win)
    {
        //��ʾ��Ϸ���
        if (win == false)
        {
            failPage.gameObject.SetActive(true);
            Camera.main.GetComponent<CameraManager>().GameStop();
        }
        else
        {
            Debug.Log("��Ϸʤ����!");
        }
    }

    //��Ҳ�����ʾ
    public void CoinTips()
    {
        var tips = GameObject.Instantiate(gameTips.gameObject);
        tips.transform.SetParent(gameTips.transform.parent);
        var t = tips.transform.Find("Text").GetComponent<Text>();
        t.text = "金币不足";


        tips.transform.position = gameTips.transform.position;
        tips.gameObject.AddComponent<MoveTween>();
        tips.gameObject.SetActive(true);
        //GameObject.Destroy(tips, 2);
    }




    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    CoinTips();
        //}
        //else if (Input.GetKeyDown(KeyCode.A))
        //{
        //    ShowGameResult(false);
        //}
    }
}
