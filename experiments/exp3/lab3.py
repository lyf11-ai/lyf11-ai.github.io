# lab3.py
# 用两个函数计算文具店购物小票：两种商品的小计、原价和满减后的实付金额

PEN_PRICE = 2    # 笔每支 2 元
BOOK_PRICE = 5   # 本子每本 5 元


def subtotal(price, quantity):
    """返回单价与数量的乘积，即一种商品的小计。"""
    return price * quantity


def pay(total):
    """满 20 元减 2 元，只减一次；不满 20 元按原价支付。"""
    if total >= 20:
        return total - 2
    return total


def main():
    print("subtotal(2, 3) = %d" % subtotal(2, 3))  # 检查返回值是否为 6

    pens = int(input("请输入笔的数量（支）："))    # 笔的数量，非负整数
    books = int(input("请输入本子的数量（本）："))  # 本子的数量，非负整数

    pen_total = subtotal(PEN_PRICE, pens)    # 笔的小计
    book_total = subtotal(BOOK_PRICE, books)  # 本子的小计
    total = pen_total + book_total           # 原价
    paid = pay(total)                        # 满减后的实付金额

    print("------ 购物小票 ------")
    print("笔：%d 支 × %d 元 = %d 元" % (pens, PEN_PRICE, pen_total))
    print("本子：%d 本 × %d 元 = %d 元" % (books, BOOK_PRICE, book_total))
    print("原价：%d 元" % total)
    print("实付：%d 元" % paid)
    print("----------------------")


if __name__ == "__main__":
    main()
