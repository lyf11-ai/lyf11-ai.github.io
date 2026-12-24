using Lyfpjt2.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExpValue;

namespace Lyfpjt2
{
    public partial class StackForm : Form
    {
        public StackForm()
        {
            InitializeComponent();
            st = new SqStackClass();
            txtInSeq.Text = "1 2 3 4 5";
        }

        SqStackClass stackObj = new SqStackClass();
        SqStackClass st;
        //进栈
        private void btnPush_Click(object sender, EventArgs e)
        {
            if (txtElem.Text.Length == 0) return;
            string c = txtElem.Text.Trim();
            if (st.Push(c))
            {
                rtbLog.AppendText($"元素 {c} 进栈\n");
                lblStackTop.Text = st.GetTop();
                txtOutSeq.Text = st.Display(); //调用Display刷新栈显示
            }
            else
            {
                rtbLog.AppendText("栈满，无法进栈\n");
                txtOutSeq.Text = "栈满";
            }
            string result = st.Display();
            txtElem.Clear();
            rtbLog.AppendText($"【当前栈】：{st.Display()}\n");
        }
        //出栈
        private void btnPop_Click(object sender, EventArgs e)
        {
            string elem = st.Pop();
            if (elem != null)
            {
                rtbLog.AppendText($"元素 {elem} 出栈\n");
                lblStackTop.Text = st.m_nTop.ToString();
                txtOutSeq.Text = st.Display(); //调用Display刷新栈显示
            }
            else
            {
                rtbLog.AppendText("栈空，不能出栈\n");
            }
            string result = st.Display();
            txtElem.Clear();
            rtbLog.AppendText($"【当前栈】：{st.Display()}\n");
        }

        //取栈顶按钮
        private void btnGetTop_Click(object sender, EventArgs e)
        {
            string elem = st.GetTop();
            if (elem != "") // 判断不是空字符串，说明栈里有元素
            {
                rtbLog.AppendText($"栈顶元素：{elem}\n");
            }
            else
            {
                rtbLog.AppendText("栈为空\n");
            }
            // 刷新显示当前栈
            string result = st.Display();
            txtOutSeq.Text = result;
            lblStackTop.Text = elem;
            rtbLog.AppendText($"【当前栈】：{result}\n");
        }
        //创栈
        private void btnCreateStack_Click(object sender, EventArgs e)
        {
            st = new SqStackClass();// 先新建一个空栈，重置
            string str = txtInSeq.Text.Trim();
            if (str == "")
            {
                rtbLog.AppendText("输入序列不能为空！\n");
                txtOutSeq.Text = "栈空";
                return;
            }
            string[] arr = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);// 按空格分割初始序列
            bool ok = true;
            foreach (var item in arr)
            {
                if (!st.Push(item))
                {
                    rtbLog.AppendText("栈容量不足，部分元素入栈失败！\n");
                    ok = false;
                    break;
                }
            }
            if (ok)
            {
                rtbLog.AppendText($"创栈成功，初始序列：{str}\n");
            }
            string result = st.Display();
            lblStackTop.Text = st.GetTop();
        }
        //反转
        private void btnReverse_Click(object sender, EventArgs e)
        {
            if (st.IsEmpty())    // 判断栈是否为空，空栈无需反转，直接退出
            {
                rtbLog.AppendText("栈空，不能反转\n");
                return;
            }
            st.Reverse();
            string result = st.Display();
            txtOutSeq.Text = result;
            lblStackTop.Text = st.GetTop();
            rtbLog.AppendText("栈已反转\n");
            rtbLog.AppendText($"【当前栈】：{result}\n");
        }
        //出栈序列
        private void btnCheckOutSeq_Click(object sender, EventArgs e)
        {
            string outSeq = txtOutSeq.Text.Trim();// 获取输入的待检测出栈序列
            if (outSeq == "")
            {
                rtbLog.AppendText("请输入要检测的出栈序列！\n");
                return;
            }
            bool result = st.IsValidOutSeq(outSeq); // 调用栈类里面的判断方法

            if (result)
            {
                rtbLog.AppendText($"【{outSeq}】是合法出栈序列\n");
            }
            else
            {
                rtbLog.AppendText($"【{outSeq}】不是合法出栈序列\n");
            }

            string show = st.Display();
            txtOutSeq.Text = show;
            lblStackTop.Text = st.GetTop();
            rtbLog.AppendText($"【当前栈】：{show}\n");
            txtOutSeq.Clear();
        }
        //括号匹配
        private void btnBracketMatch_Click(object sender, EventArgs e)
        {
            string s = txtOutSeq.Text.Trim(); // 读取框里内容，去除首尾空格
            if (s == "")// 判断输入是否为空
            {
                rtbLog.AppendText("请输入括号字符串！\n");
                return;
            }
            bool res = st.Match(s); // 调用栈类中的Match方法，判断括号是否匹配，接收返回结果
            if (res)
            {
                rtbLog.AppendText($"【{s}】\n括号匹配正确\n");
            }
            else
            {
                rtbLog.AppendText($"【{s}】\n括号匹配错误\n");
            }
            string show = st.Display();
            lblStackTop.Text = st.GetTop();
        }
        //回文
        private void btnPalindrome_Click(object sender, EventArgs e)
        {
            string s = txtOutSeq.Text.Trim(); // 读取内容，去除首尾空格
            if (s == "")// 判断输入是否为空
            {
                rtbLog.AppendText("请输入字符串！\n");
                return;
            }
            bool res = st.Palindrome(s);// 调用栈类Palindrome方法，判断是否是回文
            if (res)
            {
                rtbLog.AppendText($"【{s}】\n是回文字符串\n");
            }
            else
            {
                rtbLog.AppendText($"【{s}】\n不是回文字符串\n");
            }
            string show = st.Display();
            lblStackTop.Text = st.GetTop();
        }
        //后缀表达式
        private void btnInfixToPostfix_Click(object sender, EventArgs e)
        {
            TextBox txtInfix = txtOutSeq;
            if (string.IsNullOrWhiteSpace(txtInfix.Text)) // 判断输入框是空
            {
                rtbLog.AppendText("请输入中缀表达式！\n");
                return;
            }
            string zhongZhui = txtInfix.Text.Trim();
            string houZhui = stackObj.InfixToPostfix(zhongZhui);// 调用栈类里面的转换方法

            rtbLog.AppendText($"中缀表达式：{zhongZhui}\r\n");
            rtbLog.AppendText($"后缀表达式：{houZhui}\r\n");
            txtOutSeq.Text = houZhui;
        }
        //后缀表达式求值
        private void btnCalcPostfix_Click(object sender, EventArgs e)
        {
            TextBox txtInput = txtOutSeq;
            if (string.IsNullOrWhiteSpace(txtInput.Text)) // 输入为空，自动给后缀式子
            {
                rtbLog.AppendText("请输入后缀表达式！\n");
                return;
            }
            string houZhui = txtInput.Text.Trim();
            bool isRightPostfix = stackObj.CheckIsPostfix(houZhui);// 调用类里面的校验方法，判断是不是合法后缀
            if (!isRightPostfix)
            {
                rtbLog.AppendText($"【{houZhui}】不是合法后缀表达式！\r\n");

                return;
            }
            double ans = stackObj.CalcPostfix(houZhui);
            rtbLog.AppendText($"后缀表达式：{houZhui}\r\n");
            rtbLog.AppendText($"计算结果：{ans}\r\n");

        }
        //进制转换
        private void btnDecToBase_Click(object sender, EventArgs e)
        {
            TextBox txtNum = txtOutSeq;    // 输入十进制数字
            TextBox txtBase = textBox1; // 输入目标进制

            // 空的时候自动填充样例
            if (string.IsNullOrWhiteSpace(txtNum.Text) && string.IsNullOrWhiteSpace(txtBase.Text))
            {
                txtNum.Text = "10";
                txtBase.Text = "2";
            }

            // 校验是不是数字
            if (!int.TryParse(txtNum.Text.Trim(), out int decNum) || decNum < 0)
            {
                rtbLog.AppendText("输入的十进制数非法，请输入非负整数！\r\n");
                return;
            }
            if (!int.TryParse(txtBase.Text.Trim(), out int b))
            {
                rtbLog.AppendText("进制输入非法！\r\n");
                return;
            }

            string err;
            string result = stackObj.DecToAnyBase(decNum, b, out err);
            if (err != "")
            {
                rtbLog.AppendText(err + "\r\n");
            }
            else
            {
                rtbLog.AppendText($"十进制：{decNum} → {b}进制：{result}\r\n");
            }
        }

        private void 队ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            队 f = new 队();
            f.Show();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            string sel = comboBox1.SelectedItem.ToString();
            string testStr = "";
            string logType = "";

            if (sel == "括号匹配")
            {
                testStr = "2*(3+4)";
                logType = "括号匹配";
            }
            else if (sel == "回文")
            {
                testStr = "12321";
                logType = "回文";
            }
            else if (sel == "中缀表达式")
            {
                testStr = "3+5*(2-1)";
                logType = "中缀表达式";
            }
            else if (sel == "后缀表达式")
            {
                testStr = "3521-*+";
                logType = "中缀表达式";
            }
            txtOutSeq.Text = testStr;
            rtbLog.AppendText("【" + logType + "】已生成测试式子：" + testStr + "\n");
            rtbLog.ScrollToCaret(); 
        }

        private void 后缀ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExpForm f = new ExpForm();
            f.Show();
        }

        private void 迷宫ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MazeForm f = new MazeForm();    //打开迷宫窗体(可编辑迷宫、多条最短路径)
            f.Show();
        }
    }
}
