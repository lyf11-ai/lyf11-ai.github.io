# lab2.py
# 连续输入 5 名学生的成绩，判断每人的等级，并统计总分、平均分和及格人数

total = 0        # 总分，循环前先置 0
pass_count = 0   # 及格人数，循环前先置 0

for i in range(1, 6):  # i 依次取 1、2、3、4、5，对应五名学生
    score = int(input("请输入第%d名学生的成绩（0~100）：" % i))  # 读入成绩并转换成整数

    # 按分数区间判断等级，elif 只在前一个条件不成立时才判断
    if score >= 90:
        level = "优秀"      # 90~100 分
    elif score >= 60:
        level = "及格"      # 60~89 分
    else:
        level = "不及格"    # 0~59 分
    print("第%d名学生：%d 分，等级为%s" % (i, score, level))  # 每输入一个成绩立即显示等级

    total = total + score  # 把本轮成绩累加到总分
    if score >= 60:        # 成绩达到 60 分即为及格
        pass_count = pass_count + 1  # 及格人数加 1

average = total / 5  # 平均分 = 总分 / 5
print("总分：%d" % total)
print("平均分：%.1f" % average)  # %.1f 表示只保留一位小数
print("及格人数：%d" % pass_count)
