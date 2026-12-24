using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lybjt4
{
    class BTNode                                        //拆半查找判定树类
    {
        public string key;
        public BTNode lchild;
        public BTNode rchild;
    }
    // 自定义结构类型：Key 供查找和排序使用
    public struct Record
    {
        public string Key;      // 查找和排序用的关键字
        public string Name;     // 表中附带信息

        public Record(string key, string name)
        {
            Key = key;
            Name = name;
        }

        public override string ToString()
        {
            return Name == "" ? Key : Key + " " + Name;
        }
    }

    class SqListClass                   //顺序表类
    {
        const int MaxSize = 10000;
        public Record[] data;           //存放顺序表中元素
        public int length;              //存放顺序表的长度
        string m_sstr;                  //用于返回排序时的每趟结果
        BTNode m_Root;                 //拆半查找判定树根结点

        public SqListClass()
        {
            data = new Record[MaxSize];
            length = 0;
        }

        //-----------------顺序表的基本运算算法--------------------------------
        public void CreateListR(Record[] split)  //由split中的元素建立顺序表
        {
            int i;
            for (i = 0; i < split.Length; i++)
                data[i] = split[i];
            length = i;
        }

        public string Display()                //将顺序表L中的所有元素构成一个字符串返回
        {
            int i;
            if (length > 0)
            {
                string mystr = data[0].ToString();
                for (i = 1; i < length; i++)    //扫描顺序表中各元素值
                    mystr += " " + data[i].ToString();
                return mystr;
            }
            else return "空串";
        }

        public int Length()                    //求顺序表的长度
        {
            return length;
        }

        public bool GetElem(int i, ref Record e)  //求线性表中某序号的元素值
        {
            if (i < 1 || i > length)
                return false;                   //参数错误时返回false
            e = data[i - 1];                      //取元素值
            return true;                          //成功找到元素时返回true
        }

        public int LocateElem(string e)        //按元素值查找其序号
        {
            int i = 0;
            while (i < length && string.Compare(data[i].Key, e) != 0)
                i++;                            //查找元素e
            if (i >= length)                    //未找到时返回0
                return 0;
            else
                return i + 1;                   //找到后返回其逻辑序号
        }

        public bool Insert(int i, Record e)   //插入数据元素
        {
            int j;
            if (i < 1 || i > length + 1)
                return false;                   //参数错误时返回false

            for (j = length; j >= i; j--)       //将data[i-1]及后面元素后移一个位置
                data[j] = data[j - 1];

            data[i - 1] = e;                        //插入元素e
            length++;                           //顺序表长度增1
            return true;                       //成功插入返回true
        }

        public bool Delete(int i, ref Record e)   //删除数据元素
        {
            int j;
            if (i < 1 || i > length)            //参数错误时返回false
                return false;
            e = data[i];
            for (j = i - 1; j < length - 1; j++)    //将data[i]之后的元素前移一个位置
                data[j] = data[j + 1];
            length--;                           //顺序表长度减1
            return true;                        //成功删除返回true
        }

        //---------------各种排序算法--------------------------------------------------
        public string InsertSort()                      //对R[0..n-1]按递增有序进行直接插入排序
        {
            int i, j;
            string mystr = "";
            Record tmp;
            for (i = 1; i < length; i++)
            {
                mystr += "i=" + i.ToString() + ": ";
                tmp = data[i];
                j = i - 1;				                //从右向左在有序区R[0..i-1]中找R[i]的插入位置
                while (j >= 0 && string.Compare(data[j].Key, tmp.Key) > 0)
                {
                    data[j + 1] = data[j];	                //将关键字大于R[i]的元素后移
                    j--;
                }
                data[j + 1] = tmp;			                //在j+1处插入R[i]
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        public string BinInsertSort()                   //对R[0..n-1]按递增有序进行折半插入排序
        {
            int i, j, low, high, mid;
            string mystr = "";
            Record tmp;
            for (i = 1; i < length; i++)
            {
                mystr += "i=" + i.ToString() + ": ";
                tmp = data[i];					            //将R[i]保存到tmp中
                low = 0; high = i - 1;
                while (low <= high)			            //在R[low..high]中折半查找有序插入的位置
                {
                    mid = (low + high) / 2;		            //取中间位置
                    if (string.Compare(tmp.Key, data[mid].Key) < 0)
                        high = mid - 1;			        //插入点在左半区
                    else
                        low = mid + 1;			        //插入点在右半区
                }
                for (j = i - 1; j >= high + 1; j--)	        //元素后移
                    data[j + 1] = data[j];
                data[high + 1] = tmp;				        //插入原来的R[i]
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        public string ShellSort()	                    //对R[0..n-1]按递增有序进行希尔排序
        {
            int i, j, d;
            string mystr = "";
            Record tmp;
            d = length / 2;				            //增量置初值
            while (d > 0)
            {
                mystr += "d=" + d.ToString() + ": ";
                for (i = d; i < length; i++)          //对所有相隔d位置的所有元素组采用直接插入排序
                {
                    tmp = data[i];
                    j = i - d;
                    while (j >= 0 && string.Compare(tmp.Key, data[j].Key) < 0)//对相隔d位置的元素组进行排序
                    {
                        data[j + d] = data[j];
                        j = j - d;
                    }
                    data[j + d] = tmp;
                }
                d = d / 2;	                        //减小增量
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        public string BubbleSort()                      //对R[0..n-1]按递增有序进行冒泡排序
        {
            int i, j;
            string mystr = "";
            bool exchange;
            Record tmp;
            for (i = 0; i < length - 1; i++)
            {
                mystr += "i=" + i.ToString() + ": ";
                exchange = false;
                for (j = length - 1; j > i; j--)	    //比较,找出最小关键字的元素
                    if (string.Compare(data[j].Key, data[j - 1].Key) < 0)
                    {
                        tmp = data[j];	                    //R[j]与R[j-1]进行交换,将最小关键字元素前移
                        data[j] = data[j - 1];
                        data[j - 1] = tmp;
                        exchange = true;
                    }
                if (!exchange)		                    //本趟没有发生交换，中途结束算法
                    return mystr;
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        public string QuickSort()                       //对R[0..n-1]的元素按递增进行快速排序
        {
            m_sstr = "";
            QuickSort1(0, length - 1);
            return m_sstr;
        }

        private void QuickSort1(int s, int t)            //对R[s..t]的元素进行快速排序
        {
            int i = s, j = t;
            Record tmp;
            if (s < t) 				                    //区间内至少存在两个元素的情况
            {
                m_sstr += "R[" + s.ToString() + ".." + t.ToString() + "]区间排序: ";
                tmp = data[s];			                    //用区间的第1个元素作为基准
                while (i != j)		                    //从区间两端交替向中间扫描,直至i=j为止
                {
                    while (j > i && string.Compare(data[j].Key, tmp.Key) >= 0)
                        j--;		                    //从右向左扫描,找第1个小于tmp的R[j]
                    data[i] = data[j];		                //找到这样的R[j],R[i]R[j]交换
                    while (i < j && string.Compare(data[i].Key, tmp.Key) <= 0)
                        i++;		                    //从左向右扫描,找第1个大于tmp的元素R[i]
                    data[j] = data[i];		                //找到这样的R[i],R[i]R[j]交换
                }
                data[i] = tmp;
                for (int k = 0; k < length; k++)
                    m_sstr += data[k].ToString() + " ";
                m_sstr += "\r\n";
                QuickSort1(s, i - 1);	                    //对左区间递归排序
                QuickSort1(i + 1, t);	                    //对右区间递归排序
            }
        }

        public string SelectSort()                      //直接选择排序
        {
            int i, j, min;
            string mystr = "";
            Record tmp;
            for (i = 0; i < length - 1; i++)			//做第i趟排序
            {
                mystr += "i=" + i.ToString() + ": ";
                min = i;
                for (j = i + 1; j < length; j++)		//在当前无序区R[i..n-1]中选key最小的R[min]
                    if (string.Compare(data[j].Key, data[min].Key) < 0)
                        min = j;			            //min记下目前找到的最小关键字所在的位置
                if (min != i)				            //交换R[i]和R[min]
                {
                    tmp = data[i];
                    data[i] = data[min];
                    data[min] = tmp;
                }
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        private void sift(int low, int high)             //用作堆筛选
        {
            int i = low, j = 2 * i;						//R[j]是R[i]的左孩子
            Record tmp = data[i];
            while (j <= high)
            {
                if (j < high && string.Compare(data[j].Key, data[j + 1].Key) < 0) 	//若右孩子较大,把j指向右孩子
                    j++;
                if (string.Compare(tmp.Key, data[j].Key) < 0)
                {
                    data[i] = data[j];						//将R[j]调整到双亲结点位置上
                    i = j;							    //修改i和j值,以便继续向下筛选
                    j = 2 * i;
                }
                else break;							    //筛选结束
            }
            data[i] = tmp;								    //被筛选结点的值放入最终位置
        }

        public string HeapSort()                        //对R[1..n]的元素按递增进行堆排序
        {
            int i;
            string mystr = "";
            Record tmp;
            for (i = length; i >= 1; i--)                 //将所有元素后移一个位置
                data[i] = data[i - 1];
            for (i = length / 2; i >= 1; i--)	        //循环建立初始堆
                sift(i, length);
            mystr += "初始堆: ";
            for (int k = 1; k <= length; k++)
                mystr += data[k].ToString() + " ";
            mystr += "\r\n";
            for (i = length; i >= 2; i--)		        //进行n-1趟完成推排序,每一趟堆排序的元素个数减1
            {
                mystr += "交换R[1](" + data[1].ToString() + ")和R[" +
                    i.ToString() + "](" + data[i].ToString() + ")\r\n";
                tmp = data[1];			                    //将区间中最后一个元素与R[1]对换
                data[1] = data[i];
                data[i] = tmp;
                sift(1, i - 1);		                    //筛选R[1]结点,得到i-1个结点的堆
                mystr += "R[1.." + (i - 1).ToString() + "]调整为堆: ";
                for (int k = 1; k <= length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        private void Merge2(int low, int mid, int high)   //将R[low..mid]和R[mid+1..high]两个有序段二路归并为一个有序段
        {
            Record[] R1 = new Record[high - low + 1];
            int i = low, j = mid + 1, k = 0;              //k是R1的下标,i、j分别为第1、2段的下标
            while (i <= mid && j <= high)		        //在第1段和第2段均未扫描完时循环
                if (string.Compare(data[i].Key, data[j].Key) <= 0)		        //将第1段中的元素放入R1中
                {
                    R1[k] = data[i];
                    i++;
                    k++;
                }
                else						            //将第2段中的元素放入R1中
                {
                    R1[k] = data[j];
                    j++;
                    k++;
                }
            while (i <= mid)					        //将第1段余下部分复制到R1
            {
                R1[k] = data[i];
                i++;
                k++;
            }
            while (j <= high)					        //将第2段余下部分复制到R1
            {
                R1[k] = data[j];
                j++; k++;
            }
            for (k = 0, i = low; i <= high; k++, i++)      //将R1复制回R中
                data[i] = R1[k];
            R1 = null;
        }

        private void MergePass2(int len)	            //对整个数序进行一趟归并
        {
            int i;
            for (i = 0; i + 2 * len - 1 < length; i = i + 2 * len)	//归并len长的两相邻子表
                Merge2(i, i + len - 1, i + 2 * len - 1);
            if (i + len - 1 < length)					    //余下两个子表,后者长度小于len
                Merge2(i, i + len - 1, length - 1);        //归并这两个子表
        }

        public string MergeSort2()	                    //对R[0..n-1]按递增进行二路归并算法
        {
            int len;
            string mystr = "";
            for (len = 1; len < length; len = 2 * len)  //进行log2n趟归并
            {
                MergePass2(len);
                mystr += "区间长度=" + len.ToString() + ": ";
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }

        private void Merge3(int low, int mid1, int mid2, int high)
        //将R[low..mid1]、R[mid1+1..mid2]和R[mid2+1..high]3个有序段3路归并为一个有序段R[low..high]
        {
            Record[] R1 = new Record[high - low + 1];
            int i = low, j = mid1 + 1, k = mid2 + 1, s = 0;
            while (s < R1.Length)
            {
                int pick = 0;
                Record best = default;
                if (i <= mid1)
                {
                    best = data[i];
                    pick = 1;
                }
                if (j <= mid2 && (pick == 0 || string.Compare(data[j].Key, best.Key) < 0))
                {
                    best = data[j];
                    pick = 2;
                }
                if (k <= high && (pick == 0 || string.Compare(data[k].Key, best.Key) < 0))
                {
                    best = data[k];
                    pick = 3;
                }
                if (pick == 0) break;
                R1[s] = best;
                s++;
                if (pick == 1) i++;
                else if (pick == 2) j++;
                else k++;
            }
            for (int t = low; t <= high; t++)
                data[t] = R1[t - low];
            R1 = null;
        }

        private void MergePass3(int len)	                //对整个数序进行一趟归并
        {
            int i;
            for (i = 0; i + 3 * len - 1 < length; i = i + 3 * len)	//归并len长的3个相邻子表
                Merge3(i, i + len - 1, i + 2 * len - 1, i + 3 * len - 1);
        }

        public string MergeSort3()	                        //对R[0..n-1]按递增进行3路归并算法
        {
            int len;
            string mystr = "";
            for (len = 1; len < length; len = 3 * len)      //进行log3n趟归并
            {
                MergePass3(len);
                mystr += "区间长度=" + len.ToString() + ": ";
                for (int k = 0; k < length; k++)
                    mystr += data[k].ToString() + " ";
                mystr += "\r\n";
            }
            return mystr;
        }
        //--------------------各种查找算法---------------------------------------
        public int SeqSearch(string k, ref int cn)           //顺序查找算法
        {
            int i = 0;
            cn = 0;                                      //统计关键字比较次数
            while (i < length && string.Compare(data[i].Key, k) != 0) //从表头往后找
            {
                cn++;
                i++;
            }
            if (i >= length)                            //未找到返回0
                return 0;
            else
            {
                cn++;
                return i + 1;                           //找到返回逻辑序号i+1
            }
        }

        public int BinSearch(string k, ref int cn)           //折半查找算法（非递归）
        {
            int low = 0, high = length - 1, mid;
            cn = 0;
            while (low <= high)                         //当前区间存在元素时循环
            {
                cn++;
                mid = (low + high) / 2;
                if (string.Compare(data[mid].Key, k) == 0) //查找成功返回其逻辑序号mid+1
                    return mid + 1;
                if (string.Compare(data[mid].Key, k) > 0) //继续在R[low..mid-1]中查找
                    high = mid - 1;
                else                                    //R[mid]<k
                    low = mid + 1;                      //继续在R[mid+1..high]中查找
            }
            return 0;
        }

        public int BinSearchRec(string k, ref int cn)       //折半查找递归算法（对外入口）
        {
            cn = 0;
            return BinSearchRec1(0, length - 1, k, ref cn);
        }

        private int BinSearchRec1(int low, int high, string k, ref int cn)  //递归折半查找
        {
            if (low > high)
                return 0;                                   //区间为空，未找到
            cn++;
            int mid = (low + high) / 2;
            if (string.Compare(data[mid].Key, k) == 0)
                return mid + 1;                             //查找成功返回逻辑序号
            if (string.Compare(data[mid].Key, k) > 0)
                return BinSearchRec1(low, mid - 1, k, ref cn);  //在左半区递归
            else
                return BinSearchRec1(mid + 1, high, k, ref cn); //在右半区递归
        }

        //-----------------------------------------------------------------------
        //----------------折半查找判定树的各种算法-------------------------------
        public void CreateBTNode()                      //创建拆半查找判定树
        {
            CreateBTNode1(ref m_Root, 0, length - 1);
        }

        private void CreateBTNode1(ref BTNode b, int low, int high)
        {
            int mid;
            if (low <= high)
            {
                mid = (low + high) / 2;
                b = new BTNode();
                b.key = data[mid].Key;
                CreateBTNode1(ref b.lchild, low, mid - 1);
                CreateBTNode1(ref b.rchild, mid + 1, high);
            }
            else
                b = null;
        }

        public string DispBTNode()                      //将二叉链转换成括号表示法
        {
            m_sstr = "";
            DispBTNode1(m_Root);
            return m_sstr;
        }

        private void DispBTNode1(BTNode t)              //被DispBTNode方法调用
        {
            if (t != null)
            {
                m_sstr += t.key;
                if (t.lchild != null || t.rchild != null)
                {
                    m_sstr += "(";                    //有孩子结点时才输出(
                    DispBTNode1(t.lchild);          //递归处理左子树
                    if (t.rchild != null)
                        m_sstr += ",";              //有右孩子结点时才输出,
                    DispBTNode1(t.rchild);          //递归处理右子树
                    m_sstr += ")";              //有孩子结点时才输出)
                }
            }
        }
    }

    class LinkNode                                     //单链表结点类型类
    {
        public string key;                              //存放关键字
        public LinkNode next;
    };

    class LinkSortClass                              //链表排序类（基数排序）
    {
        LinkNode m_Head;                                    //用于基数排序的单链表头指针
        const int MAXR = 32;                            //关键字的最大进制
        const int MAXD = 10;                            //关键字最大位数
        int m_ID;                                          //关键字的位数
        public int m_nRadix;                                   //关键字的进制

        public LinkSortClass()
        {
            m_Head = new LinkNode();
            m_nRadix = MAXD;
        }

        //------------------单链表的基本运算算法-------------------------------
        public void CreateList1(string[] split)	        //由split构造一个不带头结点的单链表
        {
            int i;
            LinkNode r, s;
            r = m_Head;
            m_ID = 0;
            for (i = 0; i < split.Length; i++)          //求最大的位数
                if (split[i].Length > m_ID)
                    m_ID = split[i].Length;
            m_Head.key = Reverse(split[0]);
            for (i = 1; i < split.Length; i++)
            {
                s = new LinkNode();
                s.key = addZero(Reverse(split[i]));
                r.next = s;
                r = s;
            }
            r.next = null;
        }
        private string addZero(string str)
        {
            int i;
            if (str.Length < m_ID)
                for (i = str.Length; i < m_ID; i++)
                    str += "0";
            return str;
        }
        public string DispList1()                        //输出单链表
        {
            int i;
            string mystr = "";
            LinkNode p = m_Head;
            while (p != null)
            {
                for (i = m_ID - 1; i >= 0; i--)
                    mystr += p.key[i].ToString();
                mystr += "  ";
                p = p.next;
            }
            return mystr;
        }
        private string Reverse(string original)         //返回逆置后的字符串
        {
            char[] arr = original.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        public string RadixSort1()                              //最高位优先基数排序
        //实现基数排序:*p为待排序数列单链表指针,r为基数,d为关键字位数
        {
            string mystr = "";
            LinkNode[] head = new LinkNode[MAXR];
            LinkNode[] tail = new LinkNode[MAXR];             //定义各链队的首尾指针
            LinkNode p, t = null;
            int i, j, k;
            for (i = m_ID - 1; i >= 0; i--)				        //从高位到低位循环
            {
                for (j = 0; j < m_nRadix; j++) 			            //初始化各链队首、尾指针
                    head[j] = tail[j] = null;
                p = m_Head;
                while (p != null)					            //分配：对于原链表中每个结点循环
                {
                    k = p.key[i] - '0';			                //找第k个链队
                    if (head[k] == null)			            //第k个链队空时，队头队尾均指向p结点
                    {
                        head[k] = p;
                        tail[k] = p;
                    }
                    else
                    {
                        tail[k].next = p;		                //第k个链队非空时，p结点入队
                        tail[k] = p;
                    }
                    p = p.next;				                    //取下一个待排序的元素	
                }
                m_Head = null;							            //重新用h来收集所有结点
                for (j = 0; j < m_nRadix; j++)				            //收集：对于每一个链队循环
                    if (head[j] != null)			            //若第j个链队是第一个非空链队
                    {
                        if (m_Head == null)
                        {
                            m_Head = head[j];
                            t = tail[j];
                        }
                        else				                    //若第j个链队是其他非空链队
                        {
                            t.next = head[j];
                            t = tail[j];
                        }
                    }
                t.next = null;				                    //最后一个结点的next域置NULL
                mystr += "按" + i.ToString() + "位排序:\r\n  ";
                mystr += DispList1() + "\r\n";                  //调用DispList1方法显示数列
            }
            return mystr;
        }

        public string RadixSort2()                          //最低位优先基数排序
        //实现基数排序:*p为待排序数列单链表指针,r为基数,ID为关键字位数
        {
            string mystr = "";
            LinkNode[] head = new LinkNode[MAXR];
            LinkNode[] tail = new LinkNode[MAXR];             //定义各链队的首尾指针
            LinkNode p, t = null;
            int i, j, k;
            for (i = 0; i <= m_ID - 1; i++)				        //从低位到高位循环
            {
                for (j = 0; j < m_nRadix; j++) 			            //初始化各链队首、尾指针
                    head[j] = tail[j] = null;
                p = m_Head;
                while (p != null)					            //分配：对于原链表中每个结点循环
                {
                    k = p.key[i] - '0';			                //找第k个链队
                    if (head[k] == null)			            //第k个链队空时，队头队尾均指向p结点
                    {
                        head[k] = p;
                        tail[k] = p;
                    }
                    else
                    {
                        tail[k].next = p;		                //第k个链队非空时，p结点入队
                        tail[k] = p;
                    }
                    p = p.next;				                    //取下一个待排序的元素	
                }
                m_Head = null;							            //重新用h来收集所有结点
                for (j = 0; j < m_nRadix; j++)				            //收集：对于每一个链队循环
                    if (head[j] != null)			            //若第j个链队是第一个非空链队
                    {
                        if (m_Head == null)
                        {
                            m_Head = head[j];
                            t = tail[j];
                        }
                        else				                    //若第j个链队是其他非空链队
                        {
                            t.next = head[j];
                            t = tail[j];
                        }
                    }
                t.next = null;				                    //最后一个结点的next域置NULL
                mystr += "按" + i.ToString() + "位排序:\r\n  ";
                mystr += DispList1() + "\r\n";                  //调用DispList1方法显示数列
            }
            return mystr;
        }
    }
}