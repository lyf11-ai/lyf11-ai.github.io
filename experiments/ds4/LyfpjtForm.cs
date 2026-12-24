using Lybjt4;
using Lyfpjt3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //文件读写必须的命名空间
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lyfpjt4
{
    public partial class LyfpjtForm : Form
    {
        SqListClass cirList = new SqListClass();        //顺序表
       public LyfpjtForm()
        {
            InitializeComponent();
        }

        private void CreateBtn_Click(object sender, EventArgs e)
        {
            string inputStr = textBoxInput.Text.Trim();
            if (string.IsNullOrEmpty(inputStr))
            {
                MessageBox.Show("请输入元素，用英文逗号或空格隔开，如：1,2,3,4或1 2 3 4");
                return;
            }
            //按逗号和空格分割得到字符串数组，直接传给CreateList建表
            string[] strArr = inputStr.Split(',', ' ');
            Record[] recArr = strArr.Where(s => s.Trim() != "").Select(s => new Record(s.Trim(), "")).ToArray();
            cirList.CreateListR(recArr);

            //调用Display拿到链表内容，显示到文本框
            richTextBox1.Text = cirList.Display();
            int len = cirList.Length();
            richTextBox1.Text += $"\r\n链表长度：{len}";

        }

        private void GetBtn_Click(object sender, EventArgs e)
        {
            string strIdx = textBoxIndex.Text.Trim();   //序号输入框
            string strElem = textBoxElem.Text.Trim();   //元素输入框

            if (strIdx != "" && strElem != "")          //判断两个输入框都不为空或都为空
            {
                MessageBox.Show("只填写序号 或者 只填写元素值，不要两个都填！");
                return;
            }

            // 序号框有内容：按序号查元素
            if (strIdx != "")
            {
                if (!int.TryParse(strIdx, out int index))//将字符串strIdx转换为整数
                {
                    MessageBox.Show("序号必须是数字！");
                    return;
                }
                Record elemResult = default;
                bool findOk = cirList.GetElem(index, ref elemResult);//调用表中的算法，根据序号找元素
                richTextBox1.Text = cirList.Display();               //加载链表
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                if (findOk)
                {
                    textBoxElem.Text = elemResult.Key;       //将查到的元素填入元素输入框中
                    richTextBox1.AppendText($"\r\n【查询】序号{index}，元素 = {elemResult.Key}");
                }
                else
                {
                    richTextBox1.AppendText($"\r\n【查询】序号{index}不存在！");
                    textBoxElem.Text = "";
                }
            }
            // 元素框有内容：按元素查序号
            else if (strElem != "")
            {
                int idx = cirList.LocateElem(strElem);  //调用表中算法找元素序号
                richTextBox1.Text = cirList.Display();//加载链表
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                if (idx > 0)
                {
                    richTextBox1.AppendText($"\r\n【查询】找到元素 {strElem}，位于第{idx}位");
                }
                else
                {
                    richTextBox1.AppendText($"\r\n【查询】未找到元素 {strElem}");
                }
            }
            else
            {
                richTextBox1.Text = cirList.Display();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");
                richTextBox1.AppendText($"\r\n【提示】请输入序号 或者 输入待查找元素");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {  //序号框校验：插入位置必须是数字
            if (!int.TryParse(textBoxIndex.Text.Trim(), out int pos))//将字符串strIdx转换为整数
            {
                MessageBox.Show("序号框请输入数字！");
                return;
            }

            string StrElem = textBoxElem.Text.Trim();
            if (string.IsNullOrEmpty(StrElem))
            {
                MessageBox.Show("请输入要插入的元素");
                return;
            }

            Record rec = new Record(StrElem, "");
            bool ok = cirList.Insert(pos, rec);//调用表格算法插
            if (ok)
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【插入成功】在位置{pos}插入元素：{StrElem}");
            }
            else
            {

                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【插入失败】序号超出链表范围！");
            }

        }

        private void btnInsert_Click_1(object sender, EventArgs e)
        {
            //序号框校验：插入位置必须是数字
            if (!int.TryParse(textBoxIndex.Text.Trim(), out int pos))//将字符串strIdx转换为整数
            {
                MessageBox.Show("序号框请输入数字！");
                return;
            }

            string StrElem = textBoxElem.Text.Trim();
            if (string.IsNullOrEmpty(StrElem))
            {
                MessageBox.Show("请输入要插入的元素");
                return;
            }

            Record rec = new Record(StrElem, "");
            bool ok = cirList.Insert(pos, rec);//调用表格算法插
            if (ok)
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【插入成功】在位置{pos}插入元素：{StrElem}");
            }
            else
            {

                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【插入失败】序号超出链表范围！");
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxIndex.Text.Trim(), out int pos))//将字符串strIdx转换为整数
            {
                MessageBox.Show("位置请输入数字");
                return;
            }
            Record delVal = default;
            bool ok = cirList.Delete(pos, ref delVal);//调用算法
            if (ok)
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【删除成功】删除位置{pos}元素！");
            }
            else
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                richTextBox1.AppendText($"\r\n【删除失败】序号不在！");
            }

        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            // 文件筛选：只显示txt文本文件
            sfd.Filter = "文本文件(*.txt)|*.txt|所有文件(*.*)|*.*";
            // 对话框标题
            sfd.Title = "保存链表数据";
            // 默认文件名
            sfd.FileName = "data.txt";
            // 判断用户是否点击对话框的【确定】保存按钮
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                // 获取当前链表的字符串内容
                string content = cirList.Display();
                // 将链表内容写入用户选中的文件路径
                File.WriteAllText(sfd.FileName, content);
                // 更新富文本框，先加载链表内容
                richTextBox1.Text = cirList.Display();
                // 获取当前链表长度
                int len = cirList.Length();
                // 追加链表长度信息
                richTextBox1.AppendText($"\r\n链表长度：{len}");
                // 追加本次操作提示：保存成功，显示保存路径
                richTextBox1.AppendText($"\r\n【保存成功】已保存到：{sfd.FileName}");
            }

        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();// 新建【打开文件对话框】
            // 文件筛选，仅显示txt文件
            ofd.Filter = "文本文件(*.txt)|*.txt|所有文件(*.*)|*.*";
            ofd.Title = "读取链表文件";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(ofd.FileName).Trim();// 读取选中txt文件全部文本，去除首尾空格
                string[] arr = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); // 按空格分割字符串，自动移除空元素，得到元素数组
                Record[] recArr = arr.Select(t => new Record(t.Trim(), "")).ToArray();
                cirList.CreateListR(recArr); // 根据数组元素，重建循环链表
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{len}");
                richTextBox1.AppendText($"\r\n【读取成功】读取文件：{ofd.FileName}"); // 追加读取成功提示，显示读取的文件路径
            }

        }

        private void btnReverse_Click(object sender, EventArgs e)
        {
            string strAll = cirList.Display();//获取当前链表/顺序表所有元素字符串
            string text = strAll.Trim();
            if (string.IsNullOrEmpty(text))//判断是否为空表
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{len}");
                richTextBox1.AppendText($"\r\n【反转提示】当前为空表，无需反转");
                return;
            }
            string[] arr = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);//把字符串按空格分割成元素数组
            if (arr.Length <= 1) //只有1个元素不用反转
            {
                richTextBox1.Text = cirList.Display();
                int len = cirList.Length();
                richTextBox1.AppendText($"\r\n链表长度：{len}");
                richTextBox1.AppendText($"\r\n【反转提示】只有1个元素，无需反转");
                return;
            }
            Array.Reverse(arr);//反转数组
            cirList.Display();//清空原来的表
            Record[] recArr = arr.Select(t => new Record(t.Trim(), "")).ToArray();
            cirList.CreateListR(recArr);//用反转后的数组，重新构建表
            richTextBox1.Text = cirList.Display();
            int listLen = cirList.Length();
            richTextBox1.AppendText($"\r\n链表长度：{listLen}");
            richTextBox1.AppendText($"\r\n【反转成功】表中元素顺序已颠倒");

        }

        private void LyfpjtForm_Load(object sender, EventArgs e)
        {
            textBoxInput.Text = "5 2 9 1 3"; //窗体加载完成，自动填充默认样例
            textBoxInput.Text = "5 2 9 1 3"; //窗体加载完成，自动填充默认样例

            //排序下拉框选项
            cboSort.Items.AddRange(new object[] {
        "直接插入", "折半插入", "希尔", "冒泡", "快速",
        "选择", "堆排序", "二路归并", "三路归并",
        "基数排序(高位优先)", "基数排序(低位优先)"
    });
            //查找下拉框选项
            cboSearch.Items.AddRange(new object[] {
        "顺序查找", "折半查找", "折半递归"
    });
            cboSort.SelectedIndex = 0;
            cboSearch.SelectedIndex = 0;
        }

        private void btnSortRun_Click(object sender, EventArgs e)
        {
            if (cboSort.SelectedItem == null)
            {
                MessageBox.Show("请先选择排序算法");
                return;
            }
            string alg = cboSort.SelectedItem.ToString();
            richTextBox1.Text = cirList.Display();
            string result = "";
            switch (alg)
            {
                case "直接插入": result = cirList.InsertSort(); break;
                case "折半插入": result = cirList.BinInsertSort(); break;
                case "希尔": result = cirList.ShellSort(); break;
                case "冒泡": result = cirList.BubbleSort(); break;
                case "快速": result = cirList.QuickSort(); break;
                case "选择": result = cirList.SelectSort(); break;
                case "堆排序": result = cirList.HeapSort(); break;
                case "二路归并": result = cirList.MergeSort2(); break;
                case "三路归并": result = cirList.MergeSort3(); break;
                case "基数排序(高位优先)": result = RunRadixSort(true); break;
                case "基数排序(低位优先)": result = RunRadixSort(false); break;
            }
            richTextBox1.AppendText($"\r\n【{alg}排序】\r\n" + result);
            richTextBox1.AppendText($"\r\n排序后：{cirList.Display()}");
        }

        //基数排序（使用 SqList.cs 中的 LinkSortClass，按关键字位数分配-收集）
        //highFirst为true表示最高位优先，否则为最低位优先
        private string RunRadixSort(bool highFirst)
        {
            string text = cirList.Display().Trim();
            if (text == "" || text == "空串")
                return "当前为空表，无法排序";

            string[] arr = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string s in arr)                       //基数排序要求非负整数，且位数不超过10
            {
                int v;
                if (!int.TryParse(s, out v) || v < 0)
                    return "基数排序要求元素均为非负整数！";
                if (s.Length > 10)
                    return "关键字位数不能超过10位！";
            }

            LinkSortClass ls = new LinkSortClass();         //排序在临时单链表上进行
            //教材中的建表只给除首结点外的元素补0，这里统一补成相同位数，避免首元素位数较少时下标越界
            int maxLen = arr.Max(s => s.Length);
            string[] padded = arr.Select(s => s.PadLeft(maxLen, '0')).ToArray();
            ls.CreateList1(padded);
            string steps = highFirst ? ls.RadixSort1() : ls.RadixSort2();

            //把排序结果写回当前顺序表/循环表，方便继续做其他操作
            //排序时按最大位数补了前导0，写回时还原为原数值
            string[] sorted = ls.DispList1().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] plain = sorted.Select(t => int.Parse(t).ToString()).ToArray();
            cirList.CreateListR(plain.Select(t => new Record(t, "")).ToArray());

            return steps + "\r\n" + (highFirst ? "高位优先" : "低位优先") + "排序结果：" + string.Join(" ", plain);
        }

        private void btnSearchRun_Click(object sender, EventArgs e)
        {
            string k = textBoxElem.Text.Trim();
            if (k == "")
            {
                MessageBox.Show("请输入待查找元素");
                return;
            }
            if (cboSearch.SelectedItem == null)
            {
                MessageBox.Show("请先选择查找算法");
                return;
            }
            string alg = cboSearch.SelectedItem.ToString();
            int cn = 0, idx = 0;
            switch (alg)
            {
                case "顺序查找": idx = cirList.SeqSearch(k, ref cn); break;
                case "折半查找": idx = cirList.BinSearch(k, ref cn); break;
                case "折半递归": idx = cirList.BinSearchRec(k, ref cn); break;
            }
            richTextBox1.Text = cirList.Display();
            richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");
            if (idx > 0)
                richTextBox1.AppendText($"\r\n【{alg}】找到 {k}，位于第{idx}位，比较{cn}次");
            else
                richTextBox1.AppendText($"\r\n【{alg}】未找到 {k}，比较{cn}次");
        }

        private void btnShowTree_Click(object sender, EventArgs e)
        {
            cirList.CreateBTNode();
            richTextBox1.Text = cirList.Display();
            richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");
            richTextBox1.AppendText("\r\n【折半查找判定树】" + cirList.DispBTNode());
        }

        private void 二叉树ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBinaryTree f = new FormBinaryTree();
            f.Show();
        }
    }
}