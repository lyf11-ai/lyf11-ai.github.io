using Lybjjt;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; //文件读写必须的命名空间


namespace Lyfpjt
{
    public partial class LybjtForm : Form
    {// 五选一，注释切换，同一个界面测试不同线性表
         SqListClass cirList = new SqListClass();        //顺序表
        //LinkListClass cirList = new  LinkListClass ();  //普通单链表
       //CLinkListClass cirList = new CLinkListClass(); //循环单链表
       // DLinkListClass cirList = new DLinkListClass();   //普通双链表
       //CDLinkListClass cirList = new CDLinkListClass();//循环双链表

        public LybjtForm()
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
            cirList.CreateListR(strArr);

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
                string elemResult = "";
                bool findOk = cirList.GetElem(index, ref elemResult);//调用表中的算法，根据序号找元素
                richTextBox1.Text = cirList.Display();               //加载链表
                richTextBox1.AppendText($"\r\n链表长度：{cirList.Length()}");//加载链表长度
                if (findOk)
                {
                    textBoxElem.Text = elemResult;       //将查到的元素填入元素输入框中
                    richTextBox1.AppendText($"\r\n【查询】序号{index}，元素 = {elemResult}");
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

            bool ok = cirList.Insert(pos, StrElem);//调用表格算法插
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

            bool ok = cirList.Insert(pos, StrElem);//调用表格算法插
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
            string delVal = "";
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
                cirList.CreateListR(arr); // 根据数组元素，重建循环链表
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
            cirList.CreateListR(arr);//用反转后的数组，重新构建表
            richTextBox1.Text = cirList.Display();
            int listLen = cirList.Length();
            richTextBox1.AppendText($"\r\n链表长度：{listLen}");
            richTextBox1.AppendText($"\r\n【反转成功】表中元素顺序已颠倒");

        }

        private void LybjjtForm_Load(object sender, EventArgs e)
        {
            textBoxInput.Text = "a b c d e f h i"; //窗体加载完成，自动填充默认样例
        }
    }
}
