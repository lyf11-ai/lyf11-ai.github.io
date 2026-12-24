using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lyfpjt3
{

    public partial class FormBinaryTree : Form
    {
        //实例化二叉树对象
        private BTreeClass bTree;

        public FormBinaryTree()
        {
            InitializeComponent();
            bTree = new BTreeClass();
            // 窗口打开，自动填充测试数据
            txtInput.Text = "A(B(D,E),C(F))";
            txtDecision.Text = "1 3 5 6 8 9 12";
        }

        //括号法创建二叉树
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string inputStr = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(inputStr))
            {
                MessageBox.Show("请输入二叉树括号表达式！示例：A(B(D,E),C(F))");
                return;
            }
            try
            {
                bTree.CreateBTNode(inputStr);
                string showStr = bTree.DispBTNode();
                rtbLog.AppendText($"二叉树创建成功，括号表示：{showStr}\r\n");
                rtbLog.ScrollToCaret();
            }
            catch
            {
                rtbLog.AppendText($"创建失败，请检查括号表达式格式！\r\n");
                rtbLog.ScrollToCaret();
            }
        }

        //先序遍历
        private void btnPre_Click(object sender, EventArgs e)
        {
            string res = bTree.PreOrder();
            rtbLog.AppendText($"先序遍历：{res}\r\n");
            rtbLog.ScrollToCaret();
        }

        //中序遍历
        private void btnIn_Click(object sender, EventArgs e)
        {
            string res = bTree.InOrder();
            rtbLog.AppendText($"中序遍历：{res}\r\n");
            rtbLog.ScrollToCaret();
        }

        //后序遍历
        private void btnPost_Click(object sender, EventArgs e)
        {
            string res = bTree.PostOrder();
            rtbLog.AppendText($"后序遍历：{res}\r\n");
            rtbLog.ScrollToCaret();
        }

        //层次遍历
        private void btnLevel_Click(object sender, EventArgs e)
        {
            string res = bTree.LevelOrder();
            rtbLog.AppendText($"层次遍历：{res}\r\n");
            rtbLog.ScrollToCaret();
        }

        //统计信息：树高、总结点、叶子、单分支结点
        private void btnStat_Click(object sender, EventArgs e)
        {
            int height = bTree.BTNodeHeight();
            int total = bTree.Count();
            int leaf = bTree.LeafCount();
            int single = bTree.SingleCount();

            rtbLog.AppendText("----------二叉树统计信息----------\r\n");
            rtbLog.AppendText($"树的高度：{height}\r\n");
            rtbLog.AppendText($"总结点数量：{total}\r\n");
            rtbLog.AppendText($"叶子结点数量：{leaf}\r\n");
            rtbLog.AppendText($"单分支结点数量：{single}\r\n");
            rtbLog.AppendText("--------------------------------\r\n");
            rtbLog.ScrollToCaret();
        }

        //清空日志
        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
        }
        //分析指定节点
        private void btnQueryNode_Click(object sender, EventArgs e)
        {
            string s = txtFindNode.Text.Trim();
            if (string.IsNullOrEmpty(s))
            {
                MessageBox.Show("请输入待查询结点，例如B或10");
                return;
            }
            string x = s;
            BTNode node = bTree.FindNode(x);
            if (node == null)
            {
                rtbLog.AppendText($"❌ 结点 {x} 不存在！\r\n");
                rtbLog.ScrollToCaret();
                return;
            }

            int level = bTree.GetNodeLevel(x);
            string type = bTree.GetNodeType(x);
            string parent = bTree.GetParentData(x);
            string children = bTree.GetChildren(x);
            string ancestor = bTree.GetAncestor(x);
            string desc = bTree.GetDescendant(x);
            string brother = bTree.GetBrother(x);

            rtbLog.AppendText($"\n========结点【{x}】信息========\r\n");
            rtbLog.AppendText($"结点层次：{level}\r\n");
            rtbLog.AppendText($"结点类型：{type}\r\n");
            rtbLog.AppendText($"父结点：{(parent == "#" ? "无" : parent)}\r\n");
            rtbLog.AppendText($"左、右孩子：{children}\r\n");
            rtbLog.AppendText($"全部祖先：{(ancestor == "#" ? "无" : ancestor)}\r\n");
            rtbLog.AppendText($"全部子孙：{(string.IsNullOrEmpty(desc) ? "无" : desc)}\r\n");
            rtbLog.AppendText($"兄弟结点：{(brother == "#" ? "无" : brother)}\r\n");
            rtbLog.AppendText("================================\r\n");
            rtbLog.ScrollToCaret();
        }
        //分析树的结构：高度；总结点数；总分支数；分支为x的结点序列及数量
        private void btnAnalyseTree_Click(object sender, EventArgs e)
        {
            string dxStr = txtDegreeX.Text.Trim();
            if (!int.TryParse(dxStr, out int x))
            {
                MessageBox.Show("请输入数字，二叉树只能输入0、1、2");
                return;
            }
            if (x < 0 || x > 2)
            {
                MessageBox.Show("二叉树结点度只能是0、1、2");
                return;
            }

            int height = bTree.BTNodeHeight();
            int totalNode = bTree.Count();
            int totalBranch = bTree.GetTotalBranch();
            var res = bTree.GetNodeByDegree(x);

            rtbLog.AppendText("\r\n==========树整体结构分析==========\r\n");
            rtbLog.AppendText($"树高度：{height}\r\n");
            rtbLog.AppendText($"总结点数：{totalNode}\r\n");
            rtbLog.AppendText($"总分支数：{totalBranch}\r\n");
            rtbLog.AppendText($"度为{x}的结点数量：{res.count}\r\n");
            rtbLog.AppendText($"度为{x}的结点序列：{(res.count > 0 ? res.seq : "无")}\r\n");
            rtbLog.AppendText("==================================\r\n");
            rtbLog.ScrollToCaret();
        }

        //由实验4的顺序表生成折半查找判定树，并载入当前二叉树
        private void btnDecisionTree_Click(object sender, EventArgs e)
        {
            string input = txtDecision.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("请输入关键字序列，用空格或逗号隔开，如：10 20 30 40");
                return;
            }
            string[] parts = input.Split(new char[] { ' ', ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
            //判定树要求关键字有序：全是数字时按数值升序，否则按字符升序
            int tmp;
            if (parts.All(t => int.TryParse(t, out tmp)))
                parts = parts.OrderBy(t => int.Parse(t)).ToArray();
            else
                Array.Sort(parts, StringComparer.Ordinal);

            //调用实验4的顺序表类建立判定树
            Lybjt4.Record[] recs = new Lybjt4.Record[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                recs[i] = new Lybjt4.Record(parts[i], "");
            Lybjt4.SqListClass sq = new Lybjt4.SqListClass();
            sq.CreateListR(recs);
            sq.CreateBTNode();
            string bracket = sq.DispBTNode();

            //把判定树的括号表示载入当前二叉树，遍历、统计、查询等功能都能直接使用
            bTree.CreateBTNode(bracket);
            txtInput.Text = bracket;

            rtbLog.AppendText($"折半查找判定树创建成功，括号表示：{bracket}\r\n");
            rtbLog.AppendText($"先序遍历：{bTree.PreOrder()}\r\n");
            rtbLog.AppendText($"中序遍历：{bTree.InOrder()}\r\n");
            rtbLog.AppendText($"树的高度：{bTree.BTNodeHeight()}\r\n");
            rtbLog.ScrollToCaret();
        }

        private void 哈夫曼树ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHuffman f = new FormHuffman();
            f.Show();
        }
    }
}