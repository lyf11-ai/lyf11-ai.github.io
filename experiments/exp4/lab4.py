# -*- coding: utf-8 -*-
"""实验四：统计运动记录与政策文本的词频，并绘制词云。"""

from text_tools import read_words, show_result

# 第 2 题：指定要统计的文本文件名，读取后得到分词列表
# 第 2、3 题先用 "sports.txt" 运行；第 4 题把文件名改成 "policy.txt" 后重跑
name = "policy.txt"
words = read_words(name)

# 输出总词数和不同词的个数，用来检查分词结果是否合理
print("文件：", name)
print("总词数：", len(words))
print("不同词数：", len(set(words)))

# 第 3 题：先用空字典保存每个词出现的次数
counts = {}
for word in words:            # 遍历的是原列表，每个词出现一次就记一次
    if word in counts:        # 字典里已经有这个词，说明不是第一次出现
        counts[word] = counts[word] + 1
    else:                     # 第一次出现，次数记为 1
        counts[word] = 1

# 打印词频表并生成词云图（按提示选中文字体，回车用微软雅黑）
show_result(counts, name)
