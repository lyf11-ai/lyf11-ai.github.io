using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lyfpjt3
{
    public class HuffNode
    {
        public char data;         //字符
        public int weight;        //权值
        public HuffNode lchild;   //左孩子 0
        public HuffNode rchild;   //右孩子 1

        public HuffNode(char ch, int w)
        {
            data = ch;
            weight = w;
            lchild = null;
            rchild = null;
        }
    }

    class HuffmanTree
    {
        private HuffNode root;

        public HuffmanTree()
        {
            root = null;
        }

      //链式构建哈夫曼树
        public void CreateHuffman(List<HuffNode> nodeList)
        {
            List<HuffNode> list = new List<HuffNode>(nodeList);

            while (list.Count > 1)
            {
                //①选出权值最小的两个结点 s1 s2
                HuffNode s1 = GetMinNode(list);
                list.Remove(s1);
                HuffNode s2 = GetMinNode(list);
                list.Remove(s2);

                //②生成新父结点，权值相加，无有效字符
                HuffNode parent = new HuffNode('#', s1.weight + s2.weight);
                parent.lchild = s1;
                parent.rchild = s2;

                list.Add(parent);
            }
            root = list[0];
        }

        //选出集合中权值最小结点
        private HuffNode GetMinNode(List<HuffNode> lst)
        {
            HuffNode min = lst[0];
            foreach (var n in lst)
            {
                if (n.weight < min.weight)
                    min = n;
            }
            return min;
        }
       

        //递归生成哈夫曼编码
        public Dictionary<char, string> GetHuffCode()
        {
            Dictionary<char, string> codeDic = new Dictionary<char, string>();
            StringBuilder path = new StringBuilder();
            RecGetCode(root, path, codeDic);
            return codeDic;
        }

        // 递归获取编码：左走追加'0'，右走追加'1'；叶子保存编码
        private void RecGetCode(HuffNode p, StringBuilder path, Dictionary<char, string> dic)
        {
            if (p == null) return;
            //叶子结点，保存编码
            if (p.lchild == null && p.rchild == null)
            {
                dic.Add(p.data, path.ToString());
                return;
            }
            //左子树 0
            path.Append('0');
            RecGetCode(p.lchild, path, dic);
            path.Remove(path.Length - 1, 1); //回溯

            //右子树 1
            path.Append('1');
            RecGetCode(p.rchild, path, dic);
            path.Remove(path.Length - 1, 1); //回溯
        }

        //递归打印哈夫曼树（控制台/文本输出，树形文本）
        public string ShowHuffTree()
        {
            StringBuilder sb = new StringBuilder();
            RecShow(root, 0, sb);
            return sb.ToString();
        }
        private void RecShow(HuffNode p, int level, StringBuilder sb)
        {
            if (p == null) return;
            //缩进
            sb.Append(' ', level * 4);
            if (p.data == '#')
                sb.Append($"[内部结点,w={p.weight}]\r\n");
            else
                sb.Append($"叶子:{p.data},w={p.weight}\r\n");

            RecShow(p.lchild, level + 1, sb);
            RecShow(p.rchild, level + 1, sb);
        }

        // 获取WPL 带权路径长度
        public int GetWPL()
        {
            return RecWPL(root, 0);
        }
        private int RecWPL(HuffNode p, int depth)
        {
            if (p == null) return 0;
            if (p.lchild == null && p.rchild == null)
            {
                return p.weight * depth;
            }
            return RecWPL(p.lchild, depth + 1) + RecWPL(p.rchild, depth + 1);
        }
    }
}