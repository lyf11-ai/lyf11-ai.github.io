using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lybjjt
{
    public class CirDLinkList                            //循环双链表节点类
    {
        public string data;                         //存放数据元素
        public CirDLinkList   prior;                     //指向前一个节点的字段
        public CirDLinkList   next;                      //指向下一个节点的字段
        public int freq;                            //查找频度
    };

    class CDLinkListClass                           //循环循环双链表类
    {
        public CirDLinkList   dhead = new CirDLinkList  ();   //循环双链表头节点

        //---------------循环双链表的基本运算算法-----------------------------
        public void CreateListR(string[] split)     //尾插法建立循环双链表
        {
            CirDLinkList   s, r;
            int i;
            r = dhead;					            //r始终指向尾节点,开始时指向头节点
            for (i = 0; i < split.Length; i++)	    //循环建立数据节点
            {
                s = new CirDLinkList  ();
                s.freq = 0;
                s.data = split[i];		            //创建数据节点s
                r.next = s;			                //将s节点插入r节点之后
                s.prior = r;
                r = s;
            }
            r.next = dhead;			                //尾节点的next字段置为dhead
            dhead.prior = r;                         //头节点的prior字段置为r
        }

        public string Display()                    //输出循环双链表所有节点值
        {
            string str = "";
            CirDLinkList   p = dhead.next;	            //p指向开始节点
            if (p == dhead) str = "空表";
            while (p != dhead)			            //p不为null,输出p节点的data字段
            {
                str += p.data + " ";
                p = p.next;			                //p移向下一个节点
            }
            return str;
        }

        public int Length()                    //求循环双链表数据节点个数
        {
            int n = 0;
            CirDLinkList   p = dhead;                     //p指向头节点,n置为0(即头节点的序号为0)
            while (p.next != dhead)
            {
                n++;
                p = p.next;
            }
            return (n);		                        //循环结束,p指向尾节点,其序号n为节点个数
        }

        public bool GetElem(int i, ref string e)    //求循环双链表中某个数据元素值
        {
            int j = 1;
            CirDLinkList   p = dhead.next;                //p指向首节点,j置为1
            while (j < i && p != dhead)	            //找第i个节点
            {
                j++;
                p = p.next;
            }
            if (p == dhead)			                //不存在第i个数据节点,返回false
                return false;
            else					                //存在第i个数据节点,返回true
            {
                e = p.data;
                return true;
            }
        }

        public int LocateElem(string e)            //按元素值查找
        {
            int i = 1;
            CirDLinkList   p = dhead.next;		        //p指向首节点,i置为1
            while (p != dhead && p.data != e)	    //查找data值为e的节点,其序号为i
            {
                p = p.next;
                i++;
            }
            if (p == dhead)				            //不存在元素值为e的节点,返回0
                return 0;
            else						            //存在元素值为e的节点,返回其逻辑序号i
                return i;
        }

        public bool Insert(int i, string e)    //插入数据元素
        {
            int j = 1;
            CirDLinkList   s, p;
            if (i < 1)                              //i<1时i错误,返回false
                return false;
            if (i == 1)                             //插入首节点的情况
            {
                s = new CirDLinkList  ();
                s.data = e;
                s.next = dhead.next;
                if (dhead.next != null)
                    dhead.next.prior = s;
                dhead.next = s;
                s.prior = dhead;
                return true;
            }
            else
            {
                p = dhead.next;		                //p指向首节点,j置为1
                while (j < i - 1 && p != dhead)	    //查找第i-1个节点
                {
                    j++;
                    p = p.next;
                }
                if (p == dhead)				        //未找到第i-1个节点,返回false
                    return false;
                else						        //找到第i-1个节点p,在其后插入新节点s
                {
                    s = new CirDLinkList  ();
                    s.data = e;				        //创建新节点s
                    s.next = p.next;		        //在p之后插入s节点
                    p.next.prior = s;
                    s.prior = p;
                    p.next = s;
                    return true;
                }
            }
        }

        public bool Delete(int i, ref string e) //删除数据元素
        {
            int j = 1;                              //p指向头节点,j设置为0
            CirDLinkList   p, q;
            if (i < 1)                              //i<1时i错误,返回false
                return false;
            if (i == 1)                             //删除首节点的情况
            {
                p = dhead.next;
                dhead.next = p.next;
                if (p.next != null)
                    p.next.prior = dhead;
                p = null;
                return true;
            }
            else
            {
                p = dhead.next;		                //p指向首节点,j置为1
                while (j < i - 1 && p != dhead)	    //查找第i-1个节点
                {
                    j++;
                    p = p.next;
                }
                if (p == dhead)				        //未找到第i-1个节点
                    return false;
                else						        //找到第i-1个节点p
                {
                    q = p.next;				        //q指向第i个节点
                    if (q == dhead)			        //当不存在第i个节点时返回false
                        return false;
                    e = q.data;
                    p.next = q.next;		        //从循环双链表中删除q节点
                    p.next.prior = p;
                    q = null;				        //释放q节点
                    return true;
                }
            }
        }
    }   
}
