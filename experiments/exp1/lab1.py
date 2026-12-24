# 用 turtle 绘制五星红旗：旗面宽 30u、高 20u，u 为每格像素数
# 运行前把 stars.py 放在同一文件夹，执行 python lab1.py

import turtle as t

from stars import draw_stars  # 配套模块，提供画五颗五角星的 draw_stars(u)


def read_u():
    """读取每格像素数 u，取值 10~20 的整数。"""
    while True:  # 输入不合法就重新输入，直到读入合格的 u
        text = input("请输入每格的像素数 u（10~20 的整数）：")
        try:
            u = int(text)  # 把输入的字符串转换成整数
        except ValueError:  # 输入的内容不是整数
            print("输入的不是整数，请重新输入。")
            continue
        if 10 <= u <= 20:  # 在允许范围内才返回
            return u
        print("u 需要在 10 到 20 之间，请重新输入。")


def draw_flag(u):
    """画红色旗面：宽 30u、高 20u，中心在画布原点。"""
    t.setup(720, 520)  # 设置绘图窗口大小
    t.title("五星红旗 u = {}".format(u))  # 窗口标题写明本次的 u
    t.speed(0)  # 绘图速度调到最快
    t.color("red", "red")  # 画笔和填充色都设为红色
    t.penup()
    t.goto(-15 * u, 10 * u)  # 抬笔移到旗面左上角，避免留下连线
    t.pendown()
    t.begin_fill()  # 开始填充，下面的四条边围成的矩形会被填色
    for _ in range(2):  # 宽、高交替，共四条边，相邻边之间右转 90°
        t.forward(30 * u)
        t.right(90)
        t.forward(20 * u)
        t.right(90)
    t.end_fill()  # 结束填充，旗面变成红色
    t.penup()  # 抬笔，为后面画五颗星做准备


def main():
    u = read_u()  # 先读入并校验每格像素数

    # 由 u 算出旗面的宽、高和面积
    width = 30 * u  # 旗面宽 = 30u
    height = 20 * u  # 旗面高 = 20u
    area = width * height  # 旗面面积 = 宽 × 高

    # 按含义输出计算结果，便于和手算核对
    print("每格像素数 u = {}".format(u))
    print("旗面宽 = 30 × {} = {} 像素".format(u, width))
    print("旗面高 = 20 × {} = {} 像素".format(u, height))
    print("旗面面积 = {} × {} = {} 平方像素".format(width, height, area))

    draw_flag(u)  # 画红色旗面
    draw_stars(u)  # 调用配套模块画五颗五角星
    t.hideturtle()  # 隐藏画笔箭头
    t.done()  # 结束绘图并保持窗口不关闭


if __name__ == "__main__":
    main()
