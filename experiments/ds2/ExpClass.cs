using System;
using System.Collections.Generic;
using System.Text;

namespace ExpValue
{
    struct OpType                                   //运算符栈类型
    {	
        public char [] data;		                //存放运算符
        public int top;				                //栈顶指针
    };

    struct ValueType                                //运算数栈类型
    {
        public double [] data;                      //存放运算数
        public int top;				                //栈顶指针
    };

    class ExpressClass
    {
        const int MaxSize = 100;
        public string exp;                          //存放中缀表达式
        public char[] postexp;                     //存放后缀表达式
        public int pnum;                            //postexp中字符个数
        public OpType op = new OpType();              //运算符栈
        public ValueType st = new ValueType();      //运算数栈

        public ExpressClass()                       //构造函数,用于栈等的初始化
        {
            postexp = new char[MaxSize];
            pnum = 0;
            op.data = new char[MaxSize];
            op.top = -1;
            st.data = new double[MaxSize];
            st.top = -1;
        }

        public void Trans()                         //将算术表达式exp转换成后缀表达式postexp
        {
            int i = 0, j = 0;					        //i、j作为exp和postexp的下标
            char ch;
            while (i < exp.Length)			        //exp表达式未扫描完时循环
            {
                ch = exp[i];
                if (ch == '(')                       //判定为左括号
                {
                    op.top++;
                    op.data[op.top] = ch;
                }
                else if (ch == ')')				    //判定为右括号
                {
                    while (op.top != -1 && op.data[op.top] != '(')
                    {	//将栈中'('前面的运算符退栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        op.top--;
                    }
                    op.top--;			            //将(退栈
                }
                else if (ch == '+' || ch == '-')	    //判定为加或减号
                {
                    while (op.top != -1 && op.data[op.top] != '(')
                    {	//将栈中'('前面的运算符退栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        op.top--;
                    }
                    op.top++; op.data[op.top] = ch;    //将'+'或'-'进栈
                }
                else if (ch == '*' || ch == '/')		//判定为'*'或'/'号
                {
                    while (op.top != -1 && op.data[op.top] != '(' && (op.data[op.top] == '*' || op.data[op.top] == '/'))
                    {	//将栈中'('前面的'*'或'/'运算符依次出栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        op.top--;
                    }
                    op.top++; op.data[op.top] = ch;    //将'*'或'/'进栈
                }
                else                                //处理数字字符
                {
                    while (ch >= '0' && ch <= '9')      //判定为数字
                    {
                        postexp[j++] = ch;
                        i++;
                        if (i < exp.Length)
                            ch = exp[i];
                        else
                            break;
                    }
                    i--;
                    postexp[j++] = '#';	            //用#标识一个数值串结束
                }
                i++;				                //继续处理其他字符
            }
            while (op.top != -1)                      //此时exp扫描完毕,栈不空时循环
            {
                postexp[j++] = op.data[op.top];
                op.top--;
            }
            pnum = j;
        }

        public bool GetValue(ref double v)	        //计算后缀表达式postexp的值
        {
            double a, b, c, d;
            int i = 0;
            char ch;
            while (i < pnum)		                    //postexp字符串未扫描完时循环
            {
                ch = postexp[i];
                switch (ch)
                {
                    case '+':				        //判定为'+'号
                        a = st.data[st.top];
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        st.top--;			        //退栈取数值b
                        c = a + b;				        //计算c
                        st.top++;
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '-':				        //判定为'-'号
                        a = st.data[st.top];
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        st.top--;			        //退栈取数值b
                        c = b - a;				        //计算c
                        st.top++;
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '*':				        //判定为'*'号
                        a = st.data[st.top];
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        st.top--;			        //退栈取数值b
                        c = a * b;				        //计算c
                        st.top++;
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '/':				        //判定为'/'号
                        a = st.data[st.top];
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        st.top--;			        //退栈取数值b
                        if (a != 0)
                        {
                            c = b / a;			    //计算c
                            st.top++;
                            st.data[st.top] = c;	//将计算结果进栈
                        }
                        else
                            return false;           //除零错误返回false
                        break;
                    default:				        //处理数字字符
                        d = 0;				        //将连续的数字符转换成数值存放到d中
                        while (ch >= '0' && ch <= '9')  //判定为数字字符
                        {
                            d = 10 * d + (ch - '0');
                            i++;
                            ch = postexp[i];
                        }
                        st.top++;
                        st.data[st.top] = d;
                        break;
                }
                i++;				                //继续处理其他字符
            }
            v = st.data[st.top];
            return true;
        }
        public string Disppostexp()
        {
            string mystr;
            mystr = "";
            int i;
            for (i = 0; i < pnum; i++)
                mystr += postexp[i].ToString();
            return mystr;
        }

        //----------显示求解过程------------------------------------------
        public string Trans1()                         //将算术表达式exp转换成后缀表达式postexp
        {
            string mystr = "";
            int i = 0, j = 0;					        //i、j作为exp和postexp的下标
            char ch;
            while (i < exp.Length)			        //exp表达式未扫描完时循环
            {
                ch = exp[i];
                if (ch == '(')                       //判定为左括号
                {
                    op.top++;
                    op.data[op.top] = ch;
                    mystr += "运算符'"+ch.ToString() + "'进栈\r\n";
                }
                else if (ch == ')')				    //判定为右括号
                {
                    while (op.top != -1 && op.data[op.top] != '(')
                    {	//将栈中'('前面的运算符退栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        mystr += "运算符'" + op.data[op.top].ToString() + "'退栈→postexp\r\n";
                        op.top--;
                    }
                    op.top--;			            //将(退栈
                    mystr += "运算符')'退栈\r\n";
                }
                else if (ch == '+' || ch == '-')	    //判定为加或减号
                {
                    while (op.top != -1 && op.data[op.top] != '(')
                    {	//将栈中'('前面的运算符退栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        mystr += "运算符'" + op.data[op.top].ToString() + "'退栈→postexp\r\n";
                        op.top--;
                    }
                    op.top++; op.data[op.top] = ch;    //将'+'或'-'进栈
                    mystr += "运算符'" + ch.ToString() + "'进栈\r\n";
                }
                else if (ch == '*' || ch == '/')		//判定为'*'或'/'号
                {
                    while (op.top != -1 && op.data[op.top] != '(' && (op.data[op.top] == '*' || op.data[op.top] == '/'))
                    {	//将栈中'('前面的'*'或'/'运算符依次出栈并存放到postexp中
                        postexp[j++] = op.data[op.top];
                        mystr += "运算符'" + op.data[op.top].ToString() + "'退栈→postexp\r\n";
                        op.top--;
                    }
                    op.top++; op.data[op.top] = ch;    //将'*'或'/'进栈
                    mystr += "运算符'" + ch.ToString() + "'进栈\r\n";
                }
                else                                //处理数字字符
                {
                    while (ch >= '0' && ch <= '9')      //判定为数字
                    {
                        postexp[j++] = ch;
                        mystr += ch.ToString() + "→postexp\t";
                        i++;
                        if (i < exp.Length)
                            ch = exp[i];
                        else
                            break;
                    }
                    i--;
                    postexp[j++] = '#';	            //用#标识一个数值串结束
                    mystr += "postexp加#\r\n";
                }
                i++;				                //继续处理其他字符
            }
            while (op.top != -1)                      //此时exp扫描完毕,栈不空时循环
            {
                postexp[j++] = op.data[op.top];
                mystr += "运算符'" + op.data[op.top].ToString() + "'退栈→postexp\r\n";
                op.top--;
            }
            pnum = j;
            return mystr;
        }

        public bool GetValue1(ref double v,ref string mystr)	        //计算后缀表达式postexp的值
        {
            double a, b, c, d;
            int i = 0;
            char ch;
            mystr = "";
            while (i < pnum)		                    //postexp字符串未扫描完时循环
            {
                ch = postexp[i];
                switch (ch)
                {
                    case '+':				        //判定为'+'号
                        a = st.data[st.top];
                        mystr+="运算数"+a.ToString() + "退栈\r\n";
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        mystr += "运算数" + b.ToString() + "退栈\r\n";
                        st.top--;			        //退栈取数值b
                        c = a + b;				        //计算c
                        st.top++;
                        mystr += "运算数" + c.ToString() + "进栈\r\n"; 
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '-':				        //判定为'-'号
                        a = st.data[st.top];
                        mystr += "运算数" + a.ToString() + "退栈\r\n"; 
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        mystr += "运算数" + b.ToString() + "退栈\r\n";
                        st.top--;			        //退栈取数值b
                        c = b - a;				        //计算c
                        st.top++;
                        mystr += "运算数" + c.ToString() + "进栈\r\n";
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '*':				        //判定为'*'号
                        a = st.data[st.top];
                        mystr += "运算数" + a.ToString() + "退栈\r\n";
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        mystr += "运算数" + b.ToString() + "退栈\r\n"; 
                        st.top--;			        //退栈取数值b
                        c = a * b;				        //计算c
                        st.top++;
                        mystr += "运算数" + c.ToString() + "进栈\r\n"; 
                        st.data[st.top] = c;	        //将计算结果进栈
                        break;
                    case '/':				        //判定为'/'号
                        a = st.data[st.top];
                        mystr += "运算数" + a.ToString() + "退栈\r\n"; 
                        st.top--;			        //退栈取数值a
                        b = st.data[st.top];
                        mystr += "运算数" + b.ToString() + "退栈\r\n"; 
                        st.top--;			        //退栈取数值b
                        if (a != 0)
                        {
                            c = b / a;			    //计算c
                            st.top++;
                            mystr += "运算数" + c.ToString() + "进栈\r\n";
                            st.data[st.top] = c;	//将计算结果进栈
                        }
                        else
                            return false;           //除零错误返回false
                        break;
                    default:				        //处理数字字符
                        d = 0;				        //将连续的数字符转换成数值存放到d中
                        while (ch >= '0' && ch <= '9')  //判定为数字字符
                        {
                            d = 10 * d + (ch - '0');
                            i++;
                            ch = postexp[i];
                        }
                        st.top++;
                        st.data[st.top] = d;
                        break;
                }
                i++;				                //继续处理其他字符
            }
            v = st.data[st.top];
            return true;
        }
        //----------------------------------------------------------------
    }
}
