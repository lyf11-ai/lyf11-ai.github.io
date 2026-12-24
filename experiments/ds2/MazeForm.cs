using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lyfpjt2
{

    public partial class MazeForm : Form
    {
        const int M = 10;               //迷宫行数
        const int N = 10;               //迷宫列数
        const int MaxShowPaths = 200;   //最多列出并绘制的最短路径条数(路径过多时只取前若干条)

        //默认迷宫：1表示墙壁，0表示通道
        static readonly int[,] DefaultMaze = new int[,] {
            {1,1,1,1,1,1,1,1,1,1},{1,0,0,1,0,0,0,1,0,1},{1,0,0,1,0,0,0,1,0,1},
            {1,0,0,0,0,1,1,0,0,1},{1,0,1,1,1,0,0,0,0,1},{1,0,0,0,1,0,0,0,0,1},
            {1,0,1,0,0,0,1,0,0,1},{1,0,1,1,1,0,1,1,0,1},{1,1,0,0,0,0,0,0,0,1},
            {1,1,1,1,1,1,1,1,1,1} };

        int[,] a = (int[,])DefaultMaze.Clone();   //当前迷宫(1墙壁,0通道)，初值为默认迷宫
        Button[,] mg = new Button[M, N];          //迷宫网格上对应的按钮
        int si = 1, sj = 1;                       //起点坐标(行,列)
        int ei = 8, ej = 8;                       //终点坐标(行,列)

        int[,] dist;                              //起点到各格的最短步数(-1表示不可达)
        int[,] distEnd;                           //终点到各格的最短步数(用于标记公共路径格子)
        int shortest = -1;                        //最短路径的步数(此题中即 dist[ei,ej])
        long pathCount = 0;                       //最短路径的总条数(可能超过int范围,故用long)
        bool hasResult = false;                   //是否已求出结果(决定是否绘制路径)
        List<List<Point>> paths = new List<List<Point>>();  //已列出的最短路径集合,Point.X为行,Point.Y为列
        int showIndex = 0;                        //当前在网格上显示的那一条路径在paths中的下标

        public MazeForm()
        {
            InitializeComponent();
        }

        // 窗体加载时创建 10×10 的迷宫按钮网格，并绘制初始迷宫 
        private void MazeForm_Load(object sender, EventArgs e)
        {
            Size s = new Size(30, 30);
            for (int i = 0; i < M; i++)
                for (int j = 0; j < N; j++)
                {
                    mg[i, j] = new Button();
                    mg[i, j].Left = 40 + j * 30;      //(40,40)为左上角坐标，每格宽高各30
                    mg[i, j].Top = 40 + i * 30;
                    mg[i, j].Size = s;
                    mg[i, j].Font = new Font("宋体", 9F);
                    mg[i, j].Tag = i * N + j;         //用一维下标记录该按钮对应的行列,便于点击时反算
                    mg[i, j].Click += new EventHandler(Cell_Click);
                    this.Controls.Add(mg[i, j]);
                }
            RefreshGrid();
        }

        // 点击格子：按“操作模式”下拉框当前选项，执行切换墙壁、设置起点或设置终点
        private void Cell_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            int idx = (int)b.Tag;
            int i = idx / N, j = idx % N;                   //由一维下标反算行列

            if (cboMode.SelectedIndex == 0)                 //模式0：编辑墙壁
            {
                if ((i == si && j == sj) || (i == ei && j == ej))
                {
                    lblResult.Text = "起点或终点不能设为墙壁";
                    return;
                }
                a[i, j] = (a[i, j] == 1) ? 0 : 1;           //墙壁与通道互换
            }
            else if (cboMode.SelectedIndex == 1)            //模式1：设置起点
            {
                if (a[i, j] == 1)
                {
                    lblResult.Text = "墙壁处不能设为起点";
                    return;
                }
                if (i == ei && j == ej)
                {
                    lblResult.Text = "起点与终点不能重合";
                    return;
                }
                si = i; sj = j;
            }
            else                                            //模式2：设置终点
            {
                if (a[i, j] == 1)
                {
                    lblResult.Text = "墙壁处不能设为终点";
                    return;
                }
                if (i == si && j == sj)
                {
                    lblResult.Text = "起点与终点不能重合";
                    return;
                }
                ei = i; ej = j;
            }
            ClearResult();                                  //迷宫或起终点变了，旧结果失效
            RefreshGrid();
        }

        // 求解：BFS求最短步数 → 统计最短路径条数 → 回溯枚举各条最短路径 → 显示
        private void btnFindPath_Click(object sender, EventArgs e)
        {
            ClearResult();

            dist = Bfs(si, sj);                             //①从起点求各格最短步数
            if (dist[ei, ej] < 0)                           //终点不可达，直接提示
            {
                lblResult.Text = "起点与终点之间不存在通路";
                RefreshGrid();
                return;
            }
            distEnd = Bfs(ei, ej);                          //②从终点再求一次步数,用于判断格子是否在最短路径上
            shortest = dist[ei, ej];                        //起点到终点的最短步数
            pathCount = CountPaths();                       //③统计最短路径总条数
            CollectPaths();                                 //④列出最短路径(每条连续的格子序列)
            hasResult = true;
            showIndex = 0;                                  //默认显示第1条
            RefreshGrid();
            ShowPaths();
        }

        // 切换到上一条最短路径(循环切换)
        private void btnPrevPath_Click(object sender, EventArgs e)
        {
            if (!hasResult || paths.Count == 0) return;
            showIndex = (showIndex - 1 + paths.Count) % paths.Count;   //加Count防止下标为负
            RefreshGrid();
        }

        // 切换到下一条最短路径(循环切换)
        private void btnNextPath_Click(object sender, EventArgs e)
        {
            if (!hasResult || paths.Count == 0) return;
            showIndex = (showIndex + 1) % paths.Count;
            RefreshGrid();
        }

        // 重置为默认迷宫、默认起点(1,1)和终点(8,8)
        private void btnResetMaze_Click(object sender, EventArgs e)
        {
            a = (int[,])DefaultMaze.Clone();                //重新拷贝默认迷宫
            si = 1; sj = 1;
            ei = 8; ej = 8;
            ClearResult();
            RefreshGrid();
            lblResult.Text = "已恢复默认迷宫";
        }

        // 用队列做广度优先搜索(BFS)，返回(x0,y0)到各格的最短步数，-1表示不可达; BFS按层扩展，第一次到达某格时的步数就是最少步数
        private int[,] Bfs(int x0, int y0)
        {
            int[,] d = new int[M, N];
            for (int i = 0; i < M; i++)
                for (int j = 0; j < N; j++)
                    d[i, j] = -1;                           //-1表示尚未访问

            int[] dx = { -1, 0, 1, 0 };                     //上、右、下、左四个方向的行走量
            int[] dy = { 0, 1, 0, -1 };
            Queue<Point> q = new Queue<Point>();
            d[x0, y0] = 0;                                  //起点步数为0
            q.Enqueue(new Point(x0, y0));
            while (q.Count > 0)                             //队列不空时循环
            {
                Point p = q.Dequeue();                      //取出队头格子
                for (int k = 0; k < 4; k++)                 //依次检查四个相邻方向
                {
                    int nx = p.X + dx[k], ny = p.Y + dy[k];
                    if (nx >= 0 && nx < M && ny >= 0 && ny < N && a[nx, ny] == 0 && d[nx, ny] == -1)
                    {
                        d[nx, ny] = d[p.X, p.Y] + 1;        //步数等于上一格加1
                        q.Enqueue(new Point(nx, ny));       //可走且未访问的格子入队
                    }
                }
            }
            return d;
        }

        // 统计最短路径总条数：; 先把所有可行的格子按“起点步数”从小到大排序，再依次向后继格子(步数+1)累加方案数，
        private long CountPaths()
        {
            long[,] ways = new long[M, N];                  //ways[i,j]表示起点到(i,j)的最短路径条数
            ways[si, sj] = 1;                               //起点自身算1条
            List<Point> list = new List<Point>();
            for (int i = 0; i < M; i++)
                for (int j = 0; j < N; j++)
                    if (dist[i, j] >= 0 && dist[i, j] < shortest)   //只取步数小于最短步数的格子
                        list.Add(new Point(i, j));
            //按步数升序排序，保证累加时前驱格子的方案数已经算好
            list.Sort(delegate (Point p1, Point p2) { return dist[p1.X, p1.Y] - dist[p2.X, p2.Y]; });

            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, 1, 0, -1 };
            foreach (Point p in list)
            {
                for (int k = 0; k < 4; k++)
                {
                    int nx = p.X + dx[k], ny = p.Y + dy[k];
                    if (nx >= 0 && nx < M && ny >= 0 && ny < N && dist[nx, ny] == dist[p.X, p.Y] + 1)
                        ways[nx, ny] += ways[p.X, p.Y]; //后继格子(步数正好多1)继承方案数
                }
            }
            return ways[ei, ej];                            //到达终点的方案数即最短路径条数
        }

        // 从终点开始回溯，列出所有最短路径(起点加入路径后开始DFS)
        private void CollectPaths()
        {
            List<Point> cur = new List<Point>();
            cur.Add(new Point(ei, ej));                     //路径先存放终点
            DfsPath(ei, ej, cur);
        }

        // 深度优先回溯：(x,y)处只走向“步数正好少1”的相邻格子; 走到起点即得到一条最短路径，把路径反转成从起点到终点的顺序后存入paths
        private void DfsPath(int x, int y, List<Point> cur)
        {
            if (paths.Count >= MaxShowPaths) return;        //条目过多时不再继续收集
            if (x == si && y == sj)                         //已经回到起点,找到一条完整路径
            {
                List<Point> p = new List<Point>(cur);       //复制当前路径(倒序)
                p.Reverse();                                //反转为起点→终点
                paths.Add(p);
                return;
            }
            int[] dx = { -1, 0, 1, 0 };
            int[] dy = { 0, 1, 0, -1 };
            for (int k = 0; k < 4; k++)
            {
                int nx = x + dx[k], ny = y + dy[k];
                //只有可走且步数正好少1的相邻格子才在最短路路径上
                if (nx >= 0 && nx < M && ny >= 0 && ny < N && a[nx, ny] == 0 && dist[nx, ny] == dist[x, y] - 1)
                {
                    cur.Add(new Point(nx, ny));             //加入路径
                    DfsPath(nx, ny, cur);                   //继续往前回溯
                    cur.RemoveAt(cur.Count - 1);            //回溯，撤销本次选择
                }
            }
        }

        // 清空上一次的求解结果(改动迷宫或起终点时调用)
        private void ClearResult()
        {
            hasResult = false;
            shortest = -1;
            pathCount = 0;
            paths.Clear();
            showIndex = 0;
            dist = null;
            distEnd = null;
            rtbPaths.Clear();
            lblResult.Text = "";
            lblPathIndex.Text = "";
        }

        // 刷新网格显示：墙壁/通道底色 + 最短路径公共格(浅绿) + 当前路径(卡其色及箭头) + 起点终点标记
        private void RefreshGrid()
        {
            //先按迷宫本身着色：墙壁蓝色、通道白色
            for (int i = 0; i < M; i++)
                for (int j = 0; j < N; j++)
                {
                    mg[i, j].Text = "";
                    mg[i, j].ForeColor = Color.Black;
                    mg[i, j].BackColor = (a[i, j] == 1) ? Color.Blue : Color.White;
                }

            if (hasResult)
            {
                //标出所有最短路径经过的格子：起点到该格的步数 + 该格到终点的步数 == 最短步数
                for (int i = 0; i < M; i++)
                    for (int j = 0; j < N; j++)
                        if (a[i, j] == 0 && dist[i, j] >= 0 && distEnd[i, j] >= 0
                            && dist[i, j] + distEnd[i, j] == shortest)
                            mg[i, j].BackColor = Color.LightGreen;

                //标出当前显示的那一条最短路径，并按行进方向写箭头
                if (paths.Count > 0)
                {
                    List<Point> p = paths[showIndex];
                    for (int k = 0; k < p.Count; k++)
                        mg[p[k].X, p[k].Y].BackColor = Color.Khaki;
                    for (int k = 0; k < p.Count - 1; k++)
                    {
                        int dx = p[k + 1].X - p[k].X;       //下一格相对当前格的行变化
                        int dy = p[k + 1].Y - p[k].Y;       //下一格相对当前格的列变化
                        string arrow = "→";
                        if (dx == -1) arrow = "↑";
                        else if (dx == 1) arrow = "↓";
                        else if (dy == -1) arrow = "←";
                        mg[p[k].X, p[k].Y].Text = arrow;
                    }
                    lblPathIndex.Text = "当前显示：第 " + (showIndex + 1).ToString() + "/" + paths.Count.ToString() + " 条";
                }
            }

            //起点与终点标记(放在最后，保证覆盖路径箭头)
            mg[si, sj].Text = "☻";
            mg[si, sj].BackColor = Color.Orange;
            mg[ei, ej].Text = "☺";
            mg[ei, ej].BackColor = Color.Gold;
            lblStart.Text = "起点:(" + si.ToString() + "," + sj.ToString() + ")";
            lblEnd.Text = "终点:(" + ei.ToString() + "," + ej.ToString() + ")";
        }

        // 在列表框中显示最短路径条数统计，并逐条输出路径的坐标序列
        private void ShowPaths()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("最短路径共 " + shortest.ToString() + " 步，共计 " + pathCount.ToString() + " 条");
            for (int k = 0; k < paths.Count; k++)
            {
                sb.Append("第" + (k + 1).ToString() + "条：");
                for (int t = 0; t < paths[k].Count; t++)
                {
                    if (t > 0) sb.Append("→");              //格子之间用箭头连接
                    sb.Append("(" + paths[k][t].X.ToString() + "," + paths[k][t].Y.ToString() + ")");
                }
                sb.AppendLine();
            }
            if (pathCount > paths.Count)                    //条数超过列出上限时的说明
                sb.AppendLine("（路径过多，仅列出前 " + paths.Count.ToString() + " 条，网格按第 1 条绘制）");
            rtbPaths.Text = sb.ToString();
            lblResult.Text = "最短路径：" + shortest.ToString() + " 步，共 " + pathCount.ToString() + " 条";
        }
    }
}
