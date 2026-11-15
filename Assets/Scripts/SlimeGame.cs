using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlimeGame : MonoBehaviour
{
    private const int Size = 6;
    private const int MaxMoves = 20;
    private readonly string[] faces = { "🟢", "🔵", "🟣", "🟡", "🩷" };
    private readonly Color[] colors = {
        new Color(0.30f, 0.88f, 0.48f),
        new Color(0.28f, 0.72f, 0.96f),
        new Color(0.68f, 0.43f, 0.91f),
        new Color(1.00f, 0.82f, 0.25f),
        new Color(1.00f, 0.48f, 0.70f)
    };

    private int[,] board = new int[Size, Size];
    private Button[,] tileButtons = new Button[Size, Size];
    private int score;
    private int moves;
    private int selectedRow = -1, selectedCol = -1;

    private Canvas canvas;
    private Font font;
    private Text infoText, messageText;
    private GameObject menuPanel, gamePanel, overPanel;
    private Text finalScoreText;

    private void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildInterface();
        ShowMenu();
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject bg = MakePanel("Background", canvas.transform, Color.white, Vector2.zero, Vector2.one);

        Image bgImage = bg.GetComponent<Image>();
        Sprite bgSprite = Resources.Load<Sprite>("fundo_slime");

        if (bgSprite != null)
        {
            bgImage.sprite = bgSprite;
            bgImage.color = Color.white;
        }
        else
        {
            Debug.LogError("Imagem fundo_slime não encontrada!");
        }

        // Menu Principal
        menuPanel = MakePanel("MenuPanel", canvas.transform, new Color(0.17f, 0.12f, 0.27f, 0f), new Vector2(.20f,.25f), new Vector2(.92f,.78f));
        AddButton(menuPanel.transform, "JOGAR", 38,
            new Vector2(0.20f, -0.15f),
            new Vector2(0.60f, 0.05f),
            new Color(0.22f, 0.25f, 0.85f),
            StartGame);
        
        gamePanel = MakePanel("GamePanel", canvas.transform, new Color(1f, 1f, 1f, 0f), new Vector2(0f, 0f), new Vector2(1f, 1f));
        
        // Textos superiores BEM MAIORES e destacados no topo
        infoText = AddText(gamePanel.transform, "", 44, new Vector2(0.05f, 0.83f), new Vector2(0.95f, 0.92f), Color.white);
        messageText = AddText(gamePanel.transform, "Toque em dois slimes vizinhos para trocar", 35,
    new Vector2(0.1f, 0.75f),
    new Vector2(0.9f, 0.81f),
    Color.white);

        // TABULEIRO NO TAMANHO ORIGINAL (células 78x78, que estavam perfeitas)
        GameObject gridObject = new GameObject("SlimeBoard", typeof(RectTransform), typeof(GridLayoutGroup));
        gridObject.transform.SetParent(gamePanel.transform, false);
        RectTransform gridRect = gridObject.GetComponent<RectTransform>();
        
        gridRect.anchorMin = new Vector2(0.5f, 0.5f);
        gridRect.anchorMax = new Vector2(0.5f, 0.5f);
        gridRect.pivot = new Vector2(0.5f, 0.5f);
        gridRect.anchoredPosition = new Vector2(0f, 0f);
        gridRect.sizeDelta = new Vector2(520, 520);

        GridLayoutGroup grid = gridObject.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Size;
        grid.spacing = new Vector2(8, 8);
        grid.cellSize = new Vector2(78, 78);
        grid.childAlignment = TextAnchor.MiddleCenter;

        for (int r=0; r<Size; r++)
        for (int c=0; c<Size; c++)
        {
            int rr=r, cc=c;
            Button b = AddButton(gridObject.transform, "●", 32, Vector2.zero, Vector2.one, colors[0], () => SelectTile(rr,cc));
            tileButtons[r,c] = b;
        }

        // Botão MENU na parte inferior
        AddButton(gamePanel.transform, "MENU", 28, new Vector2(0.30f, 0.08f), new Vector2(0.70f, 0.15f), new Color(.40f,.30f,.58f), ShowMenu);

        // Painel de Game Over
        overPanel = MakePanel("GameOverPanel", canvas.transform, new Color(0.17f, 0.12f, 0.27f), new Vector2(.08f,.25f), new Vector2(.92f,.78f));
        AddText(overPanel.transform, "FIM DE JOGO!", 52, new Vector2(.05f,.65f), new Vector2(.95f,.88f), new Color(1f,.72f,.82f));
        finalScoreText = AddText(overPanel.transform, "Pontuação: 0", 34, new Vector2(.05f,.45f), new Vector2(.95f,.62f), Color.white);
        AddButton(overPanel.transform, "JOGAR NOVAMENTE", 28, new Vector2(.10f,.18f), new Vector2(.90f,.38f), new Color(.24f,.68f,.43f), StartGame);
    }

    private GameObject MakePanel(string name, Transform parent, Color color, Vector2 min, Vector2 max)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        go.GetComponent<Image>().color=color;
        return go;
    }

    private Text AddText(Transform parent, string value, int size, Vector2 min, Vector2 max, Color color)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        Text t=go.GetComponent<Text>();
        t.font=font; t.text=value; t.fontSize=size; t.color=color;
        t.alignment=TextAnchor.MiddleCenter; t.horizontalOverflow=HorizontalWrapMode.Wrap;
        t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }

    private Button AddButton(Transform parent, string label, int size, Vector2 min, Vector2 max, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject go=new GameObject("Button_"+label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        Image img=go.GetComponent<Image>(); img.color=color;
        Button button=go.GetComponent<Button>();
        button.onClick.AddListener(action);
        Text text=AddText(go.transform,label,size,Vector2.zero,Vector2.one,Color.white);
        text.fontStyle=FontStyle.Bold;
        return button;
    }

    private void ShowMenu()
    {
        menuPanel.SetActive(true); gamePanel.SetActive(false); overPanel.SetActive(false);
    }

    private void StartGame()
    {
        score=0; moves=MaxMoves; selectedRow=-1; selectedCol=-1;
        for(int r=0;r<Size;r++)
        for(int c=0;c<Size;c++)
        {
            int value;
            do { value=Random.Range(0,faces.Length); }
            while ((c>=2 && board[r,c-1]==value && board[r,c-2]==value) ||
                   (r>=2 && board[r-1,c]==value && board[r-2,c]==value));
            board[r,c]=value;
        }
        menuPanel.SetActive(false); overPanel.SetActive(false); gamePanel.SetActive(true);
        RefreshBoard();
    }

    private void SelectTile(int row, int col)
    {
        if(selectedRow<0) { selectedRow=row; selectedCol=col; messageText.text="Agora escolha um slime vizinho."; RefreshBoard(); return; }
        if(Mathf.Abs(selectedRow-row)+Mathf.Abs(selectedCol-col)!=1)
        {
            selectedRow=row; selectedCol=col; messageText.text="Escolha um slime ao lado."; RefreshBoard(); return;
        }
        int firstRow=selectedRow, firstCol=selectedCol;
        int old=board[firstRow,firstCol];
        board[firstRow,firstCol]=board[row,col];
        board[row,col]=old;
        selectedRow=-1; selectedCol=-1;
        moves--;
        bool matched=ResolveMatches();
        if(!matched) messageText.text="Troca realizada! Continue combinando slimes.";
        RefreshBoard();
        if(moves<=0) EndGame();
    }

    private bool ResolveMatches()
    {
        bool any=false;
        bool[,] matched=new bool[Size,Size];
        for(int r=0;r<Size;r++)
        for(int c=0;c<Size;c++)
        {
            if(c<=Size-3 && board[r,c]==board[r,c+1] && board[r,c]==board[r,c+2])
                for(int k=c;k<Size && board[r,k]==board[r,c];k++) matched[r,k]=true;
            if(r<=Size-3 && board[r,c]==board[r+1,c] && board[r,c]==board[r+2,c])
                for(int k=r;k<Size && board[k,c]==board[r,c];k++) matched[k,c]=true;
        }
        for(int r=0;r<Size;r++)
        for(int c=0;c<Size;c++)
            if(matched[r,c]) { any=true; score+=100; board[r,c]=Random.Range(0,faces.Length); }
        return any;
    }

    private void RefreshBoard()
    {
        infoText.text="Pontos: "+score+"    Movimentos: "+moves;
        infoText.color = Color.white;
infoText.fontSize = 90;
infoText.fontStyle = FontStyle.Bold;
        for(int r=0;r<Size;r++)
        for(int c=0;c<Size;c++)
        {
            Text t=tileButtons[r,c].GetComponentInChildren<Text>();
            t.text=faces[board[r,c]];
            tileButtons[r,c].GetComponent<Image>().color=colors[board[r,c]];
            tileButtons[r,c].transform.localScale=(r==selectedRow && c==selectedCol)?new Vector3(.88f,.88f,1):Vector3.one;
        }
    }

    private void EndGame()
    {
        gamePanel.SetActive(false); overPanel.SetActive(true);
        finalScoreText.text="Sua pontuação: "+score;
    }
}