using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lyfpjt2
{
    class SqQueueClass                          //循环队列类
    {
        const int MaxSize = 100;
        public string[] data;	                //存放队中元素
        public int front, rear;			        //队头和队尾指针

        public SqQueueClass()                   //构造函数
        {
            data = new string[MaxSize];
            front = rear = 0;
        }

        //----------顺序队基本运算算法------------------------
        public bool QueueEmpty()                //判断队列是否为空
        {
            return (front == rear);
        }

        public bool enQueue(string e)           //进队列算法
        {
            if ((rear + 1) % MaxSize == front)      //队满上溢出
                return false;

            rear = (rear + 1) % MaxSize;
            data[rear] = e;

            return true;
        }

        public bool deQueue(ref string e)       //出队列算法
        {
            if (front == rear)		            //队空下溢出
                return false;

            front = (front + 1) % MaxSize;
            e = data[front];

            return true;
        }

        //----------------------------------------------------
        //--------其他运算算法--------------------------------
        public string Display()               //将队中所有元素构成一个字符串返回
        {
            string mystr = "";

            if (front == rear)
                mystr = "空队";
            else
            {
                int i = (front + 1) % MaxSize;
                while (i != rear)
                {
                    mystr += data[i] + " ";
                    i = (i + 1) % MaxSize;
                }
                mystr += data[rear];
            }

            return mystr;
        }
        // k位置进队，k从0开始（0是队头）
        public int GetCount()              //返回队中元素个数
        {
            return ((rear - front + MaxSize) % MaxSize);
        }
        public bool EnQueueAtK(int k, string e)
        {
            int cnt = GetCount();
            if ((rear + 1) % MaxSize == front || k < 0 || k > cnt)// 队满 或者 k越界：0<=k<=cnt
                return false;

            int p = rear;// 先把rear往后挪一格（腾出最后位置）
            for (int i = cnt; i > k; i--)// 从队尾往k的位置，元素全部后移一位
            {
                p = (p - 1 + MaxSize) % MaxSize;
                int nextP = (p + 1) % MaxSize;
                data[nextP] = data[p];
            }
            int pos = (front + 1 + k) % MaxSize;// 填入新元素
            data[pos] = e;
            rear = (rear + 1) % MaxSize;
            return true;
        }

        // k位置出队，k从0开始（0是队头）
        public bool DeQueueAtK(int k, ref string e)
        {
            int cnt = GetCount();
            if (QueueEmpty() || k < 0 || k >= cnt) //队空 或者 k越界 0<=k<cnt
                return false;

            int pos = (front + 1 + k) % MaxSize;//找到要删的下标
            e = data[pos];

            int p = pos; //从k位置开始，后面元素往前挪一位
            for (int i = k; i < cnt - 1; i++)
            {
                int nextP = (p + 1) % MaxSize;
                data[p] = data[nextP];
                p = nextP;
            }
            rear = (rear - 1 + MaxSize) % MaxSize;
            return true;
        }
    }
}
