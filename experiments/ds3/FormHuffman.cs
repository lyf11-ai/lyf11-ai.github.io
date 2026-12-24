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
    public partial class FormHuffman : Form
    {
        private HuffmanTree huffTree;
        private List<HuffNode> nodeList; //当前叶子结点集合

        public FormHuffman()
        {
            InitializeComponent();
            huffTree = new HuffmanTree();
            nodeList = new List<HuffNode>();

            //预先放几个历史样例到下拉框
            cboInputSample.Items.Add("A‑7,B‑5,C‑2,D‑4");
            cboInputSample.Items.Add("a‑15,b‑3,c‑5,d‑8,e‑2");
            cboInputSample.Items.Add("x‑1,y‑2,z‑4");
        }

        //手动添加结点按钮
        private void btnAddManual_Click(object sender, EventArgs e)
        {
            string chStr = txtChar.Text.Trim();
            string wStr = txtWeight.Text.Trim();

            if (chStr.Length != 1)
            {
                MessageBox.Show("请输入单个字符！");
                return;
            }
            if (!int.TryParse(wStr, out int w) || w <= 0)
            {
                MessageBox.Show("权值必须是大于0整数");
                return;
            }

            char c = chStr[0];
            nodeList.Add(new HuffNode(c, w));
            rtbHuffLog.AppendText($"✅手动添加：字符 {c} 权值 {w}\r\n");
            rtbHuffLog.ScrollToCaret();

            txtChar.Clear();
            txtWeight.Clear();
            txtChar.Focus();
        }

        //清空结点列表
        private void btnClearList_Click(object sender, EventArgs e)
        {
            nodeList.Clear();
            rtbHuffLog.Clear();
            rtbHuffLog.AppendText("已清空结点列表\r\n");
        }

        //【解析ComboBox输入的样例字符串】格式 
        private List<HuffNode> ParseSampleString(string input)
        {
            List<HuffNode> temp = new List<HuffNode>();
            //先把所有空格删掉
            input = input.Replace(" ", "");
            string[] parts = input.Split(',');
            foreach (var item in parts)
            {
                string s = item.Trim();
                if (string.IsNullOrEmpty(s)) continue;
                //同时兼容两种横杠：- 和 ‑
                string[] kv = s.Split(new char[] { '-', '‑' });
                if (kv.Length < 2) continue;

                char ch = kv[0][0];
                if (int.TryParse(kv[1], out int w) && w > 0)
                {
                    temp.Add(new HuffNode(ch, w));
                }
            }
            return temp;
        }

        //构建哈夫曼树
        private void btnBuildHuff_Click(object sender, EventArgs e)
        {
            //优先：如果下拉框有输入文本，解析，覆盖nodeList
            string sampleText = cboInputSample.Text.Trim();
            if (!string.IsNullOrEmpty(sampleText))
            {
                var parseList = ParseSampleString(sampleText);
                if (parseList.Count >= 2)
                {
                    nodeList = parseList;
                    //把本次输入加入下拉历史
                    if (!cboInputSample.Items.Contains(sampleText))
                    {
                        cboInputSample.Items.Add(sampleText);
                    }
                }
            }

            if (nodeList.Count < 2)
            {
                MessageBox.Show("结点数量至少2个！可以手动添加或者在下拉框输入样例，格式：A‑7,B‑5,C‑2");
                return;
            }

            rtbHuffLog.Clear();
            rtbHuffLog.AppendText("====开始构建哈夫曼树====\r\n");
            rtbHuffLog.AppendText("参与结点：");
            foreach (var n in nodeList)
            {
                rtbHuffLog.AppendText($"{n.data}({n.weight}) ");
            }
            rtbHuffLog.AppendText("\r\n规则：每次选权值最小两个结点合并\r\n\r\n");

            huffTree.CreateHuffman(new List<HuffNode>(nodeList));

            rtbHuffLog.AppendText("【哈夫曼树文本树形展示】\r\n");
            rtbHuffLog.AppendText(huffTree.ShowHuffTree());
            rtbHuffLog.AppendText($"\r\n✅WPL带权路径长度 = {huffTree.GetWPL()}\r\n");
            rtbHuffLog.ScrollToCaret();
        }

        //输出编码
        private void btnOutputCode_Click(object sender, EventArgs e)
        {
            var codeDict = huffTree.GetHuffCode();
            rtbHuffLog.AppendText("\r\n========哈夫曼编码结果========\r\n");
            foreach (var kv in codeDict)
            {
                rtbHuffLog.AppendText($"字符 {kv.Key}  → 编码：{kv.Value}\r\n");
            }
            rtbHuffLog.AppendText("==============================\r\n");
            rtbHuffLog.ScrollToCaret();
        }
    }
}