/****************************************************
    文件：generate.cs
	作者：Ws
    邮箱: 1841657140@qq.com
    日期：#CreateTime#
	功能：Nothing
*****************************************************/

using UnityEngine;

 public class generate : MonoBehaviour 
{
    public Transform whiteSon;
    public Transform blackSon;
    public Transform det;
    public son[,] sons = new son[15, 15];
    public static generate Instance;
    public int isBlack = 0;
    public GameObject blackText;
    public GameObject WhiteText;
    public enum GameState{ Play, Pause, End };
    public GameState state;
    public Transform dets;
    public Transform[,] whiteSons = new Transform[15, 15];
    public Transform[,] blackSons = new Transform[15, 15];
    public GameObject WinPanel;
    public GameObject BlackTip;
    public GameObject WhiteTip;
    public GameObject PausePanel;
    private void Start()
    {
        Instance = this;
        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                Generate(i, j, -1);
            }  
        }
     
    }
    public bool Generate(int x, int y,int color)
    {
        if (sons[x, y] == null)
        {
            if (color == -1)//生成检测器
            {
                Transform temp = Instantiate(det, new Vector3(x - 7, y - 7, 0), Quaternion.identity);
                temp.SetParent(dets);
                temp.GetComponent<pos>().posx = x;
                temp.GetComponent<pos>().posy = y;
                return true;
            }
            else if (color == 0)//生成黑子
            {
                Transform temp;
                if (blackSons[x, y] == null)
                {
                    temp = Instantiate(blackSon, new Vector3(x - 7, y - 7, 0), Quaternion.identity);
                    blackSons[x, y] = temp;
                }
                else
                {
                    blackSons[x, y].gameObject.SetActive(true);
                    temp = blackSons[x, y];
                }
                sons[x, y] = temp.GetComponent<son>();
                return true;
            }
            else if (color == 1)//生成白子
            {
                Transform temp;
                if (whiteSons[x, y] == null)
                {
                    temp = Instantiate(whiteSon, new Vector3(x - 7, y - 7, 0), Quaternion.identity);
                    whiteSons[x, y] = temp;
                }
                else
                {
                    whiteSons[x, y].gameObject.SetActive(true);
                    temp = whiteSons[x, y];
                }
                sons[x, y] = temp.GetComponent<son>();
                return true;
            }
            else
            {
                print("生成错误");
                return false;
            }

        }
        else return false;
        
    }
    public void setBWactive()
    {
        if (isBlack == 0)
        {
            WhiteText.SetActive(false);
            blackText.SetActive(true);

        }
        if (isBlack == 1)
        {
            WhiteText.SetActive(true);
            blackText.SetActive(false);
        }
    }
    public bool check(int col)
    {
        //print("颜色是" + col);
        int[] dx = new int[4] { 1, 1, 0, -1 };
        int[] dy = new int[4] { 0, 1, 1, 1 };
        bool flag = false;
        void dfs(int x,int y,int floor,int color,int dir)
        {
            //print("最多连子数"+floor);
            if (floor >= 5)
            {
                flag = true;
                return;
            }
            else
            { 
                int nx = x + dx[dir];
                int ny = y + dy[dir];
                if (nx >= 0 && nx < 15 && ny >= 0 && ny < 15)
                {
                    if (sons[nx, ny] != null && sons[nx, ny].color == color)
                        dfs(nx, ny, floor + 1, color,dir);
                    else return;
                }
                else return;
           
            }
        }
        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (sons[i, j] != null&&sons[i,j].color == col)
                {
                    for(int k = 0;k<4;k++)
                    { 
                        flag = false;
                        dfs(i, j, 1, col,k);
                        if(flag) return true;
                    }
                }
            }
        }
        return false;

    }
    public void reLoad()
    {
        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if(blackSons[i,j] != null)
                    blackSons[i, j].gameObject.SetActive(false);
                if (whiteSons[i, j] != null)
                    whiteSons[i, j].gameObject.SetActive(false);
                sons[i, j] = null;
            }
        }
    }
    public void endup()
    {
        PausePanel.SetActive(false);
        state = GameState.End;
        WinPanel.SetActive(true);
        if (isBlack == 0)
        {
            BlackTip.SetActive(true);
            WhiteTip.SetActive(false);
        }
        if (isBlack == 1)
        {
            BlackTip.SetActive(false);
            WhiteTip.SetActive(true);
        }
    }

}