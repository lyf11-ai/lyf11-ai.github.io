using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lyfpjt3
{
    public class BTNode                             //二叉树的结点类型类
    {
        public string data;			                //数据元素（支持多字符，如10、20）
        public BTNode lchild;                       //指向左孩子结点
        public BTNode rchild;	                    //指向右孩子结点
    };

    class BTreeClass                               //二叉树类
    {
        const int MaxSize = 1000;
        BTNode root;                                //二叉树的根结点
        public string btstr;                        //用于递归算法中建立返回字符串

        public BTreeClass()                        //构造函数
        {
            root = null;
        }

        //----------二叉树的基本运算算法-------------------------------
        public void CreateBTNode(string str)        //由正确的二叉树括号表示str创建二叉链的算法
        {
            root = null;						    //二叉树初始时为空

            BTNode[] St = new BTNode[MaxSize];      //创建一个顺序栈
            BTNode p = null;
            int top = -1, k = 0, j = 0;             //j字符串的下标；k标记新节点是左孩子还是右孩子
            char ch;

            while (j < str.Length)			        //循环扫描str中每个字符
            {
                ch = str[j];
                if (ch == '(')						//开始处理左孩子结点
                {
                    top++; St[top] = p; k = 1; j++;
                }
                else if (ch == ')')
                {
                    top--; j++;
                }
                else if (ch == ',')					//开始处理右孩子结点
                {
                    k = 2; j++;
                }
                else
                {
                    //读取一个结点值，遇到左括号、右括号或逗号结束，支持多字符结点值
                    int start = j;
                    while (j < str.Length && str[j] != '(' && str[j] != ')' && str[j] != ',')
                        j++;
                    string token = str.Substring(start, j - start).Trim();
                    if (token == "")
                        continue;

                    p = new BTNode();
                    p.lchild = p.rchild = null;
                    p.data = token;
                    if (root == null)						//若尚未建立根结点
                        root = p;							//*p为二叉树的根结点
                    else								//已建立二叉树根结点
                    {
                        switch (k)
                        {
                            case 1: St[top].lchild = p; break;
                            case 2: St[top].rchild = p; break;
                        }
                    }
                }
            }
        }

        public BTNode FindNode(string x)                  //查找值为x的结点算法
        {
            return FindNode(root, x);
        }
        private BTNode FindNode(BTNode t, string x)        //被FindNode方法调用
        {
            BTNode p;
            if (t == null)
                return null;
            else if (t.data == x)
                return t;
            else
            {
                p = FindNode(t.lchild, x);
                if (p != null)
                    return p;
                else
                    return FindNode(t.rchild, x);
            }
        }

        public int BTNodeHeight()                       //求二叉树高度的算法
        {
            return BTNodeHeight(root);
        }
        private int BTNodeHeight(BTNode t)             //被BTNodeHeight方法调用
        {
            int lchildh, rchildh;
            if (t == null)
                return 0;					            //空树的高度为0
            else
            {
                lchildh = BTNodeHeight(t.lchild);	    //求左子树的高度为lchildh
                rchildh = BTNodeHeight(t.rchild);	    //求右子树的高度为rchildh
                return (lchildh > rchildh) ? (lchildh + 1) : (rchildh + 1);
            }
        }

        public string DispBTNode()                      //将二叉链转换成括号表示法
        {
            btstr = "";
            DispBTNode(root);
            return btstr;
        }
        private void DispBTNode(BTNode t)              //被DispBTNode方法调用
        {
            if (t != null)
            {
                btstr += t.data.ToString();
                if (t.lchild != null || t.rchild != null)
                {
                    btstr += "(";                    //有孩子结点时才输出(
                    DispBTNode(t.lchild);		        //递归处理左子树
                    if (t.rchild != null)
                        btstr += ",";	            //有右孩子结点时才输出,
                    DispBTNode(t.rchild);		        //递归处理右子树
                    btstr += ")";			        //有孩子结点时才输出)
                }
            }
        }

        //------------二叉树的遍历算法--------------------------------------
        public string PreOrder()		                //先序遍历的递归算法
        {
            btstr = "";
            PreOrder(root);
            return btstr;
        }
        private void PreOrder(BTNode t)		        //被PreOrder方法调用
        {
            if (t != null)
            {
                btstr += t.data.ToString() + " ";	    //访问根结点
                PreOrder(t.lchild);	                //先序遍历左子树
                PreOrder(t.rchild);	                //先序遍历右子树
            }
        }

        public string InOrder()		                    //中序遍历的递归算法
        {
            btstr = "";
            InOrder(root);
            return btstr;
        }
        private void InOrder(BTNode t)		            //被InOrder方法调用
        {
            if (t != null)
            {
                InOrder(t.lchild);	                    //中序遍历左子树
                btstr += t.data.ToString() + " ";    //访问根结点
                InOrder(t.rchild);	                    //中序遍历右子树
            }
        }

        public string PostOrder()		                //后序遍历的递归算法
        {
            btstr = "";
            PostOrder(root);
            return btstr;
        }
        private void PostOrder(BTNode t)		        //被PostOrder方法调用
        {
            if (t != null)
            {
                PostOrder(t.lchild);	                //后序遍历左子树
                PostOrder(t.rchild);	                //后序遍历右子树
                btstr += t.data.ToString() + " ";    //访问根结点
            }
        }

        public string LevelOrder()                      //层次遍历的算法
        {
            string mystr = "";
            BTNode p;
            BTNode[] qu = new BTNode[MaxSize];	        //定义环形队列,存放结点指针
            int front, rear;					            //定义队头和队尾指针
            front = rear = -1;					        //置队列为空队列
            rear++;
            qu[rear] = root;					            //根结点指针进入队列
            while (front != rear)				            //队列不为空
            {
                front = (front + 1) % MaxSize;
                p = qu[front];				            //队头出队列
                mystr += p.data.ToString() + " ";	    //访问结点
                if (p.lchild != null)		            //有左孩子时将其进队
                {
                    rear = (rear + 1) % MaxSize;
                    qu[rear] = p.lchild;
                }
                if (p.rchild != null)		            //有右孩子时将其进队
                {
                    rear = (rear + 1) % MaxSize;
                    qu[rear] = p.rchild;
                }
            }
            return mystr;
        }

        //------------------------------------------------------------------
        //------------求二叉树中结点个数的算法------------------------------
        public int Count()                              //求总的结点个数
        {
            return Count(root);
        }
        private int Count(BTNode t)                    //被Count方法调用
        {
            int n1, n2;
            if (t == null)
                return 0;
            else
            {
                n1 = Count(t.lchild);
                n2 = Count(t.rchild);
                return n1 + n2 + 1;
            }
        }

        public int LeafCount()                          //求叶子结点个数
        {
            return LeafCount(root);
        }
        private int LeafCount(BTNode t)                //被LeafCount方法调用
        {
            int n1, n2;
            if (t == null)
                return 0;
            else
            {
                if (t.lchild == null && t.rchild == null)   //t为叶子结点
                    return 1;
                else                                        //t不为叶子结点
                {
                    n1 = LeafCount(t.lchild);
                    n2 = LeafCount(t.rchild);
                    return n1 + n2;
                }
            }
        }

        public int SingleCount()                        //求单分支结点个数
        {
            return SingleCount(root);
        }
        private int SingleCount(BTNode t)              //被SingleCount方法调用
        {
            int n1, n2;
            if (t == null)
                return 0;
            else
            {
                if ((t.lchild != null && t.rchild == null) ||
                    (t.lchild == null && t.rchild != null))   //t为单分支结点
                {
                    n1 = SingleCount(t.lchild);
                    n2 = SingleCount(t.rchild);
                    return n1 + n2 + 1;
                }
                else                                    //t不为单分支结点
                {
                    n1 = SingleCount(t.lchild);
                    n2 = SingleCount(t.rchild);
                    return n1 + n2;
                }
            }
        }
        //----查询节点信息-----
        // 辅助：查找结点的父结点
        private BTNode GetParent(BTNode t, BTNode child, out BTNode parent)
        {
            parent = null;
            if (t == null) return null;
            if (t.lchild == child || t.rchild == child)
            {
                parent = t;
                return t;
            }
            GetParent(t.lchild, child, out parent);
            if (parent != null) return parent;
            GetParent(t.rchild, child, out parent);
            return parent;
        }

        //1.求结点所在层次
        public int GetNodeLevel(string x)
        {
            BTNode p = FindNode(x);
            if (p == null) return -1;
            return GetNodeLevel(root, p, 1);
        }
        private int GetNodeLevel(BTNode t, BTNode target, int level)
        {
            if (t == null) return 0;
            if (t == target) return level;
            int l = GetNodeLevel(t.lchild, target, level + 1);
            if (l != 0) return l;
            return GetNodeLevel(t.rchild, target, level + 1);
        }

        //2.获取结点类型字符串
        public string GetNodeType(string x)
        {
            BTNode p = FindNode(x);
            if (p == null) return "不存在该结点";
            if (p == root)
            {
                if (p.lchild == null && p.rchild == null)
                    return "根结点(叶子)";
                else if (p.lchild != null && p.rchild != null)
                    return "根结点(双分支)";
                else
                    return "根结点(单分支)";
            }
            if (p.lchild == null && p.rchild == null)
                return "叶子结点";
            else if ((p.lchild != null && p.rchild == null) || (p.lchild == null && p.rchild != null))
                return "单分支结点";
            else
                return "双分支结点";
        }

        //3.获取父结点值，无返回#
        public string GetParentData(string x)
        {
            BTNode p = FindNode(x);
            if (p == null || p == root) return "#";
            BTNode par;
            GetParent(root, p, out par);
            if (par == null) return "#";
            return par.data;
        }

        //4.获取孩子：左、右孩子
        public string GetChildren(string x)
        {
            BTNode p = FindNode(x);
            if (p == null) return "";
            StringBuilder sb = new StringBuilder();
            if (p.lchild != null) sb.Append(p.lchild.data + " ");
            else sb.Append("# ");
            if (p.rchild != null) sb.Append(p.rchild.data);
            else sb.Append("#");
            return sb.ToString();
        }

        //5.获取祖先（父、祖父直到根）
        public string GetAncestor(string x)
        {
            BTNode p = FindNode(x);
            if (p == null || p == root) return "#";
            StringBuilder sb = new StringBuilder();
            BTNode cur = p;
            while (true)
            {
                BTNode par;
                GetParent(root, cur, out par);
                if (par == null) break;
                sb.Append(par.data + " ");
                cur = par;
            }
            return sb.ToString().Trim();
        }

        //6.获取全部子孙（递归遍历该结点子树）
        public string GetDescendant(string x)
        {
            BTNode p = FindNode(x);
            if (p == null) return "";
            StringBuilder sb = new StringBuilder();
            GetDesc(p, sb);
            return sb.ToString().Trim();
        }
        private void GetDesc(BTNode t, StringBuilder sb)
        {
            if (t == null) return;
            if (t != null)
            {
                if (t != FindNode(t.data)) //不要把自己算进子孙
                    sb.Append(t.data + " ");
                GetDesc(t.lchild, sb);
                GetDesc(t.rchild, sb);
            }
        }

        //7.获取兄弟结点，没有返回#
        public string GetBrother(string x)
        {
            BTNode p = FindNode(x);
            if (p == null || p == root) return "#";
            BTNode par;
            GetParent(root, p, out par);
            if (par.lchild == p)
            {
                if (par.rchild != null) return par.rchild.data;
                else return "#";
            }
            else
            {
                if (par.lchild != null) return par.lchild.data;
                else return "#";
            }
        }
        //---------------------------------------------------------
        // 获取总分支数 = 总结点‑1
        public int GetTotalBranch()
        {
            int n = Count();
            if (n <= 0) return 0;
            return n - 1;
        }

        // 获取度为x的结点集合， x=0叶子；x=1单分支；x=2双分支。 返回：(数量,拼接好的结点字符串序列)
        public (int count, string seq) GetNodeByDegree(int x)
        {
            StringBuilder sb = new StringBuilder();
            int num = 0;
            DegreeTravel(root, x, sb, ref num);
            return (num, sb.ToString().Trim());
        }

        private void DegreeTravel(BTNode t, int targetDegree, StringBuilder sb, ref int cnt)
        {
            if (t == null) return;
            //计算当前结点的度
            int d = 0;
            if (t.lchild != null) d++;
            if (t.rchild != null) d++;

            if (d == targetDegree)
            {
                sb.Append(t.data + " ");
                cnt++;
            }
            DegreeTravel(t.lchild, targetDegree, sb, ref cnt);
            DegreeTravel(t.rchild, targetDegree, sb, ref cnt);
        }

    }
}
