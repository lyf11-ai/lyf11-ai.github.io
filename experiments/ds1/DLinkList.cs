using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lybjjt
{
    public class DLinkNode       //双链表结点类
    {
        public string data;         //存放数据元素
        public DLinkNode prior;     //指向前一个结点的字段
        public DLinkNode next;      //指向下一个结点的字段
    };

    class DLinkListClass
    {
        public DLinkNode dhead = new DLinkNode();       //双链表头结点

        //---------------双链表的基本运算算法-----------------------------
       /*public void CreateListR(string[] split)         //头插法建立双链表
        {
            DLinkNode s;
            int i;
            dhead.next = null;					        //将头结点的next字段置为null
            for (i = 0; i < split.Length; i++)	        //循环建立数据结点
           // for (i=split.Length - 1;i >= 0;i--)       //倒着遍历数组，使数据顺序排正 
            {
                s = new DLinkNode();
                s.data = split[i];			            //创建数据结点s
                s.next = dhead.next;			        //将s插入到开始结点之前,头结点之后
                if (dhead.next != null)
                    dhead.next.prior = s;
                dhead.next = s;
                s.prior = dhead;
            }
        }*/

        public void CreateListR(string[] split)     //尾插法建立双链表
        {
            DLinkNode s, r;
            int i;
            r = dhead;					            //r始终指向尾结点,开始时指向头结点
            for (i = 0; i < split.Length; i++)	    //循环建立数据结点
            {
                s = new DLinkNode();
                s.data = split[i];		            //创建数据结点s
                r.next = s;			                //将s结点插入r结点之后
                s.prior = r;
                r = s;
            }
            r.next = null;			                //尾结点的next字段置为null
        }

        public string Display()                    //将双链表所有结点值构成一个字符串返回
        {
            string str = "";
            DLinkNode p = dhead.next;	            //p指向开始结点
            if (p == null) str = "空表";
            while (p != null)			            //p不为null,输出p结点的data字段
            {
                str += p.data + " ";
                p = p.next;			                //p移向下一个结点
            }
            return str;
        }

        public int Length()                     //求双链表数据结点个数
        {
            int n = 0;
            DLinkNode p = dhead;                     //p指向头结点,n置为0(即头结点的序号为0)
            while (p.next != null)
            {
                n++;
                p = p.next;
            }
            return (n);		                        //循环结束,p指向尾结点,其序号n为结点个数
        }

        public bool GetElem(int i, ref string e)    //求双链表中某个数据元素值
        {
            int j = 0;
            DLinkNode p = dhead;                    //p指向头结点,j置为0(即头结点的序号为0)
            while (j < i && p != null)	            //找第i个结点
            {
                j++;
                p = p.next;
            }
            if (p == null)			                //不存在第i个数据结点,返回false
                return false;
            else					                //存在第i个数据结点,返回true
            {
                e = p.data;
                return true;
            }
        }

        public int LocateElem(string e)            //按元素值查找
        {
            int i = 1;
            DLinkNode p = dhead.next;		        //p指向开始结点,i置为1(即开始结点的序号为1)
            while (p != null && p.data != e)	    //查找data值为e的结点,其序号为i
            {
                p = p.next;
                i++;
            }
            if (p == null)				            //不存在元素值为e的结点,返回0
                return (0);
            else						            //存在元素值为e的结点,返回其逻辑序号i
                return (i);
        }

        public bool Insert(int i, string e)    //插入数据元素
        {
            int j = 0;
            DLinkNode s, p = dhead;			        //p指向头结点,j设置为0
            while (j < i - 1 && p != null)	        //查找第i-1个结点
            {
                j++;
                p = p.next;
            }
            if (p == null)				            //未找到第i-1个结点,返回false
                return false;
            else						            //找到第i-1个结点p,在其后插入新结点s
            {
                s = new DLinkNode();
                s.data = e;				            //创建新结点s
                s.next = p.next;		            //在p之后插入s结点
                if (p.next != null)		            //若p结点存在后继结点,修改其前驱字段
                    p.next.prior = s;
                s.prior = p;
                p.next = s;
                return true;
            }
        }

        public bool Delete(int i, ref string e)
        {
            int j = 0;                              //p指向头结点,j设置为0
            DLinkNode p = dhead, q;
            while (j < i - 1 && p != null)	        //查找第i-1个结点
            {
                j++;
                p = p.next;
            }
            if (p == null)				            //未找到第i-1个结点
                return false;
            else						            //找到第i-1个结点p
            {
                q = p.next;				            //q指向第i个结点
                if (q == null)			            //当不存在第i个结点时返回false
                    return false;
                e = q.data;
                p.next = q.next;		            //从双链表中删除q结点
                if (p.next != null)		            //若p结点存在后继结点,修改其前驱字段
                    p.next.prior = p;
                q = null;				            //释放q结点
                return true;
            }
        }
    }
}
