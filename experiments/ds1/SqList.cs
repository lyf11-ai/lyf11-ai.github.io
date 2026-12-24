using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lybjjt  
{
    class SqListClass                   //顺序表类
{
    const int MaxSize = 100;
    public string[] data;           //存放顺序表中元素
    public int length;              //存放顺序表的长度

    public SqListClass()
    {
        data = new string[MaxSize];
        length = 0;
    }
    //-----------------顺序表的基本运算算法--------------------------------
    public void CreateListR(string[] split)  //由split中的元素建立顺序表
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
            string mystr = data[0];
            for (i = 1; i < length; i++)    //扫描顺序表中各元素值
                mystr += " " + data[i];
            return mystr;
        }
        else return "空串";
    }

    public int Length()                 //求顺序表的长度
    {
        return length;
    }

    public bool GetElem(int i, ref string e)  //求线性表中某序号的元素值
    {
        if (i < 1 || i > length)
            return false;                   //参数错误时返回false
        e = data[i - 1];                    //取元素值
        return true;                        //成功找到元素时返回true
    }

    public int LocateElem(string e)         //按元素值查找其序号
    {
        int i = 0;
        while (i < length && string.Compare(data[i], e) != 0)
            i++;                            //查找元素e
        if (i >= length)                    //未找到时返回0
            return 0;
        else
            return i + 1;                   //找到后返回其逻辑序号
    }

    public bool Insert(int i, string e)  //插入数据元素
    {
        int j;
        if (i < 1 || i > length + 1)
            return false;                   //参数错误时返回false

        for (j = length; j >= i; j--)       //将data[i-1]及后面元素后移一个位置
            data[j] = data[j - 1];

        data[i - 1] = e;                        //插入元素e
        length++;                           //顺序表长度增1

        return true;                        //成功插入返回true
    }

    public bool Delete(int i, ref string e)   //删除数据元素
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
}
}
