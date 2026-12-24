using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lyfpjt2
{
    class SqStackClass
    {
        const int MaxSize = 100;
        public string[] m_aData;           //存放栈中元素
        public int m_nTop;				    //栈顶指针

        public SqStackClass()           //构造函数
        {
            m_aData = new string[MaxSize];
            m_nTop = -1;
        }

        //------ 顺序栈的基本运算算法-------------------------
        public bool IsEmpty()        //判断栈是否为空
        {
            return (m_nTop == -1);      //if(m_nTop == -1)  return true; else return false;
        }

        public bool Push(string e)      //进栈算法
        {
            if (m_nTop == MaxSize - 1)
                return false;

            m_nTop++;
            m_aData[m_nTop] = e;
            return true;
        }

        public string Pop()   //出栈算法
        {
            string e = GetTop();         //取栈顶指针元素
            m_nTop--;			            //栈顶指针减1
            return e;
        }

        public string GetTop() //取栈顶元素算法
        {
            if (IsEmpty())		    //栈为空的情况，即栈下溢出
                return "";

            return m_aData[m_nTop];	            //取栈顶指针位置的元素
        }

        public string Display()       //将栈中元素构成一个字符串返回
        {
            if (m_nTop == -1)
                return "栈空";
            string str = "";
            // 从栈底遍历到栈顶
            for (int i = 0; i <= m_nTop; i++)
            {
                str += m_aData[i];
            }
            return str.Trim();
        }

        public int GetStackTopNum()
        {
            return m_nTop;
        }

        public void Clear()
        {
            if (IsEmpty())		    //栈为空的情况
                return;

            m_nTop = -1;
            m_aData.Initialize();
        }

        public bool Match(string str)      //判断表达式str中圆括号是否配对
        {
            Clear();

            int i = 0;
            string x = "";

            while (i < str.Length)          //遍历表达式中所有字符
            {
                if (str[i] == '(')          // 遇 (   进栈
                    Push("(");
                else if (str[i] == ')')     //  遇 )  时
                {
                    if (IsEmpty())          //栈空时返回false
                        return false;
                    x = Pop();              //栈不空时退栈一次
                }
                i++;
            }
            if (IsEmpty())                  //表达式遍历结束时栈空返回true
                return true;

            return false;                   //解释
        }

        public bool Palindrome(string str)      //判断表达式str是否为回文
        {
            if (str.Length == 0)
                return false;

            Clear();

            int i;
            string x = "";

            for (i = 0; i < str.Length; i++)  //遍历表达式,将所有字符转换成字符串后进栈
            {
                x = str[i].ToString();
                Push(x);
            }
            for (i = 0; i < str.Length; i++)
            {
                x = Pop();
                if (str[i].ToString() != x)
                    return false;
            }
            return true;
        }

        public string isSerial(string a, string b)
        {
            int n = b.Length;
            if (n == 0 || n != a.Length)
                return "输入的序列不正确,请重新输入";

            Clear();

            int i, j = 0;
            string mystr = "";
            i = 0;
            while (i < n && j < n)
            {
                if (m_nTop == -1 || GetTop() != b[j].ToString())
                {
                    Push(a[i].ToString());
                    mystr += "元素" + a[i].ToString() + "进栈\r\n";
                    i++;
                }
                else
                {
                    mystr += "元素" + Pop() + "出栈\r\n";
                    j++;
                }
            }
            while (m_nTop != -1 && GetTop() == b[j].ToString())
            {
                mystr += "元素" + Pop() + "出栈\r\n";
                j++;
            }
            if (j == n)
                return "输入序列是出栈序列\r\n" + mystr;

            return "输入序列不是出栈序列\r\n" + mystr;
        }
        //反转
        public void Reverse()
        {
            if (IsEmpty())                          // 判断栈是否为空，空栈无需反转，直接退出
            {
                return;
            }
            for (int i = 0; i <= m_nTop / 2; i++)  // 从两头往中间，一对一对交换元素
            {
                string temp = m_aData[i];
                m_aData[i] = m_aData[m_nTop - i];  // 把右边的放到左边位置
                m_aData[m_nTop - i] = temp;        // 刚才拿出来的左边的，放到右边
            }
        }
        
        public bool IsValidOutSeq(string outSeq)    //出栈序列
        {
            string[] inArr = Display().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] outArr = outSeq.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // 长度不一样直接非法
            if (inArr.Length != outArr.Length)
                return false;

            Stack<string> tempSt = new Stack<string>();
            int j = 0;
            foreach (var item in inArr)
            {
                tempSt.Push(item);
                while (tempSt.Count > 0 && tempSt.Peek() == outArr[j])
                {
                    tempSt.Pop();
                    j++;
                }
            }
            return tempSt.Count == 0;
        }
        
        public string InfixToPostfix(string infix)     //后缀表达式
        {
            Stack<char> opStack = new Stack<char>();
            string postfix = "";

            // 运算符优先级
            int GetPriority(char c)
            {
                if (c == '(') return 0;
                if (c == '+' || c == '-') return 1;
                if (c == '*' || c == '/') return 2;
                return -1;
            }

            foreach (char ch in infix)
            {
                // 数字直接加到后缀结果
                if (char.IsDigit(ch))
                {
                    postfix += ch;
                }
                else if (ch == '(')
                {
                    opStack.Push(ch);
                }
                else if (ch == ')')
                {
                    // 遇到右括号，弹出直到左括号
                    while (opStack.Peek() != '(')
                    {
                        postfix += opStack.Pop();
                    }
                    opStack.Pop(); // 丢掉左括号
                }
                else // + - * / 运算符
                {
                    while (opStack.Count > 0 && GetPriority(opStack.Peek()) >= GetPriority(ch))
                    {
                        postfix += opStack.Pop();
                    }
                    opStack.Push(ch);
                }
            }
            // 剩下栈里运算符全部拿出来
            while (opStack.Count > 0)
            {
                postfix += opStack.Pop();
            }
            return postfix;
        }
       
        public bool CheckIsPostfix(string postfix)     // 判断字符串是不是合法后缀表达式
        {
            int count = 0;
            foreach (char ch in postfix)
            {
                if (char.IsDigit(ch))
                {
                    count++;
                }
                else if (ch == '+' || ch == '-' || ch == '*' || ch == '/')
                {
                    // 运算符出现时，至少要有2个数
                    if (count < 2)
                    {
                        return false;
                    }
                    count--;
                }
                else
                {
                    // 出现其他非法字符
                    return false;
                }
            }
            // 遍历完，最后只能剩下1个（最终结果）
            return count == 1;
        }
        
        public double CalcPostfix(string postfix)      // 计算后缀结果
        {
            Stack<double> numStack = new Stack<double>();
            foreach (char ch in postfix)
            {
                if (char.IsDigit(ch))
                {
                    numStack.Push(ch - '0');
                }
                else
                {
                    double b = numStack.Pop();
                    double a = numStack.Pop();
                    double res = 0;
                    if (ch == '+') res = a + b;
                    else if (ch == '-') res = a - b;
                    else if (ch == '*') res = a * b;
                    else if (ch == '/') res = a / b;
                    numStack.Push(res);
                }
            }
            return numStack.Pop();
        }
       
        public string DecToAnyBase(int num, int baseNum, out string errMsg) //转进制
        {
            errMsg = "";
            if (baseNum < 2 || baseNum > 9)// 判断进制范围
            {
                errMsg = "进制必须在2~9之间！";
                return "";
            }
            if (num == 0) // 处理数字为0的特殊情况
            {
                return "0";
            }

            Stack<int> stk = new Stack<int>();

            while (num > 0)// 除基取余
            {
                int rem = num % baseNum;
                stk.Push(rem);
                num = num / baseNum;
            }

            string res = "";// 出栈拼接结果
            while (stk.Count > 0)
            {
                res += stk.Pop();
            }
            return res;
        }
    }
}
