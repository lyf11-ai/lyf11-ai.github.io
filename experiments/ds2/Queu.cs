using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lyfpjt2
{
    public partial class 队 : Form
    {
        SqQueueClass q;
        public 队()
        {
            InitializeComponent();
            if (q == null)  // 判断：队列还没有创建
            {
                q = new SqQueueClass();  // 创建循环队列
                                         // 建好之后放入初始数据 1 2 3 4 5
                q.enQueue("1");
                q.enQueue("2");
                q.enQueue("3");
                q.enQueue("4");
                q.enQueue("5");

                txtShow.Text = q.Display();
                txtLog.AppendText($"循环队列初始化完成 | 最大容量：99 | 当前元素数：{q.GetCount()}\n");
                txtLog.AppendText("队列创建成功，初始元素：1 2 3 4 5\n");
            }
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            q = new SqQueueClass();
            txtShow.Text = q.Display();
            txtLog.AppendText($"循环队列初始化完成 | 最大容量：99 | 当前元素数：{q.GetCount()}\n");
        }

        private void btnDeQueue_Click(object sender, EventArgs e)
        {
            if (q == null)
            {
                txtLog.AppendText("请先点击创队！\n");
                return;
            }
            string res = "";
            bool ok = q.deQueue(ref res);
            if (ok)
            {
                txtShow.Text = q.Display();
                txtLog.AppendText($"出队成功，取出元素：{res} | 当前元素数：{q.GetCount()}\n");
            }
            else
            {
                txtLog.AppendText(" 队列为空，无法出队\n");
            }
        }

        private void btnEnQueue_Click(object sender, EventArgs e)
        {
            if (q == null)
            {
                txtLog.AppendText("请先初始化队列！\n");
                return;
            }
            string val = txtElem.Text.Trim();
            if (val == "")
            {
                txtLog.AppendText("请输入进队元素！\n");
                return;
            }

            if (q.enQueue(val))
            {
                txtLog.AppendText($"元素 {val} 尾部进队\n");
                txtShow.Text = q.Display();
            }
            else
            {
                txtLog.AppendText("进队失败，队列已满\n");
            }
            txtElem.Clear();
            txtLog.AppendText($"【当前队列】：{q.Display()}\n");
        }

        private void btnDeAtk_Click(object sender, EventArgs e)
        {
            if (q == null)// 判断队列有没有初始化
            {
                txtLog.AppendText("请先初始化队列！\n");
                return;
            }
            if (!int.TryParse(txtK.Text.Trim(), out int k))// 读取位置k，转数字
            {
                txtLog.AppendText("位置k必须是数字！\n");
                return;
            }

            string outVal = "";
            if (q.DeQueueAtK(k, ref outVal)) //调用类里面K位置出队方法
            {
                txtLog.AppendText($"k={k}位置元素 {outVal} 出队\n");
                txtShow.Text = q.Display();
            }
            else
            {
                txtLog.AppendText("K位置出队失败，下标越界或队空\n");
            }
            txtK.Clear();
            txtLog.AppendText($"【当前队列】：{q.Display()}\n");
        }

        private void btnEnAtk_Click(object sender, EventArgs e)
        {
            if (q == null)// 判断队列有没有初始化
            {
                txtLog.AppendText("请先初始化队列！\n");
                return;
            }
            string val = txtElem.Text.Trim(); // 读取元素
            if (val == "")
            {
                txtLog.AppendText("请填写要插入的元素！\n");
                return;
            }

            if (!int.TryParse(txtK.Text.Trim(), out int k))// 读取位置k，转数字
            {
                txtLog.AppendText("位置格式错误！请输入数字\n");
                return;
            }


            if (q.EnQueueAtK(k, val)) //调用类里面K位置入队方法
            {
                txtLog.AppendText($"在k={k}位置插入元素：{val}\n");
                txtShow.Text = q.Display();
            }
            else
            {
                txtLog.AppendText(" K位置进队失败，下标越界或者队满\n");
            }
            txtElem.Clear();
            txtK.Clear();
            txtLog.AppendText($"【当前队列】：{q.Display()}\n");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            if (q == null)
            {
                txtLog.AppendText("请先点击创队！\n");
                return;
            }
            bool empty = q.QueueEmpty();
            if (empty)
                txtLog.AppendText($"队列为空 | 当前元素数：{q.GetCount()}\n");
            else
                txtLog.AppendText($"队列不为空 | 当前元素数：{q.GetCount()}\n");
        }
    }
}
