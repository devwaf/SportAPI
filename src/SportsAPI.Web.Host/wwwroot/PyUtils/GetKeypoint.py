import json
import math
import os


jsonFile_path = "E:\\\\video\\\\JSON\\\\legup1\\\\legup1_000000000000_keypoints.json"  # json文件路径
footinfo = (34, 35, 43, 44, 58, 59, 61, 62, 64, 65, 67, 68, 70, 71, 73, 74)  # 表示脚的坐标点索引，记得-1
footinfo_coco = (39, 40, 30, 31)
knee_index = (39, 40, 30, 31)  # 左膝盖和右膝盖的横纵坐标
lap_index = (36, 37, 27, 28)  # 左大腿根，右大腿根的横纵坐标
body_index = (3, 4, 24, 25)  # 躯干上部和裆部横纵坐标


# 34、35为左脚脚踝，43、44为右脚脚踝
# 58、59为左脚小拇指，61、62为左脚大拇指，64、65为左脚脚后跟
# 67、68为右脚小拇指，70、71为右脚大拇指，73、74为右脚脚后跟
# 1、小拇指或大拇指碰球，判定为脚尖碰球
# 2、脚后跟碰球，判定为脚跟碰球
# 3、脚踝和大拇指连线碰球，判定为脚背碰球，细分外脚背和内脚背

# 获取所有人的关键点信息
def getAllInfo(file_path, dict_index='people'):
    f = open(file_path)
    dic = json.load(f)
    return dic[dict_index]


# 遍历所有人的关键点坐标
def getAllPoint(dic, dict_index='pose_keypoints_2d'):
    lists = []
    for list_temp in dic:
        lists.append(list_temp[dict_index])  # 每个人的关键点坐标原始信息，共75个
    return lists


# 获取脚的关键点坐标，每个人共16个点，每个列表共32个数据
def getAllPoint_foot(origin_lists, flag=0):
    lists = []
    for origin_list in origin_lists:  # 遍历所有列表
        list_temp = []
        if flag == 0:
            for i in footinfo:  # 将每个列表中的脚的坐标增加到空表中
                list_temp.append(origin_list[i - 1])
        elif flag == 1:
            for i in footinfo_coco:  # 将每个列表中的脚的坐标增加到空表中
                list_temp.append(origin_list[i])
        lists.append(list_temp)  # 新列表加入仅含有脚的坐标数据
    return lists


# 获取膝盖的关键点坐标
def getAllKnee(origin_lists):
    lists = []
    for origin_list in origin_lists:
        list_temp = []
        for i in knee_index:
            list_temp.append(origin_list[i])
        lists.append(list_temp)
    return lists


# 获取大腿根的关键点坐标
def getAllLap(origin_lists):
    lists = []
    for origin_list in origin_lists:
        list_temp = []
        for i in lap_index:
            list_temp.append(origin_list[i])
        lists.append(list_temp)
    return lists


# 获取躯干的关键点坐标
def getAllBody(origin_lists):
    lists = []
    for origin_list in origin_lists:
        list_temp = []
        for i in body_index:
            list_temp.append(origin_list[i])
        lists.append(list_temp)
    return lists


def footInfo(path, flag=0):
    return getAllPoint_foot(getAllPoint(getAllInfo(path)), flag)


def kneeInfo(path):
    return getAllKnee(getAllPoint(getAllInfo(path)))


def lapInfo(path):
    return getAllLap(getAllPoint(getAllInfo(path)))


def bodyInfo(path):
    return getAllBody(getAllPoint(getAllInfo(path)))


def getDist(x1, y1, x2, y2):
    return math.sqrt((x1 - x2) ** 2 + (y1 - y2) ** 2)


def isSpotInRec(x0, y0, x1, y1, x2, y2, length):
    # (x0,y0)是待测点的横纵坐标，比如脚尖的坐标位置
    # (x1,y1)是矩形的左上角坐标位置
    # (x2,y2)是矩形的右下角坐标位置
    # len是像素点需要扩大的半径长度
    # 用于判断点是否在矩形范围内
    r = (x2 - x1) / 2
    x3 = (x2 + x1) / 2
    y3 = (y2 + y1) / 2
    return getDist(x0, y0, x3, y3) <= length + r


def isLineInCir(x0, y0, x1, y1, x2, y2, x3, y3):
    # 判断线段是否与圆形有重叠
    # (x0,y0)是线段第1个点的横纵坐标
    # (x1,y1)是线段第2个点的横纵坐标
    # (x2,y2)是矩形的左上角坐标位置
    # (x3,y3)是矩形的右下角坐标位置

    # x,y是圆心的横纵坐标
    x = (x3 + x2) / 2
    y = (y3 + y2) / 2

    # 圆半径
    r = (x3 - x2) / 2
    if getDist(x0, y0, x, y) <= r or getDist(x1, y1, x, y) <= r:
        return True
    else:
        # 计算三边长,其中c是线段的长度
        c = float(getDist(x0, y0, x1, y1))
        a = float(getDist(x, y, x0, y0))
        b = float(getDist(x, y, x1, y1))
        p = float((a + b + c) / 2)
        # 海伦-秦九韶公式计算三角形的面积并乘以2
        S = 2 * math.sqrt(math.fabs(p * (p - a) * (p - b) * (p - c)))
        if math.fabs(S) <= 1e-8:  # S为0，三点共线
            return (x0 <= x + 1e-8 <= x1 or x0 <= x - 1e-8 <= x1 or x0 <= x <= x1) and (
                    y0 <= y + 1e-8 <= y1 or y0 <= y - 1e-8 <= y1 or y0 <= y <= y1)
        if math.fabs(r - float(S / c)) <= 1e-8:  # r==d
            return True
        elif r - float(S / c) >= 1e-8:  # r>d
            # 求垂足坐标
            u = float(((x0 - x1) * (x - x0) + (y0 - y1) * (y - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2))
            x4 = x0 + u * (x0 - x1)
            y4 = y0 + u * (y0 - y1)
            return (x0 <= x4 + 1e-8 <= x1 or x0 <= x4 - 1e-8 <= x1 or x0 <= x4 <= x1) and (
                    y0 <= y4 + 1e-8 <= y1 or y0 <= y4 - 1e-8 <= y1 or y0 <= y4 <= y1)
        else:
            return False

def calAngle(x0, y0, x1, y1, x2, y2):
    # 计算以x0,y0为顶点的角度
    adj_side1, adj_side2, oppo_side = getDist(x0, y0, x1, y1), getDist(x0, y0, x2, y2), getDist(x1, y1, x2, y2)
    angleCos = (adj_side1 ** 2 + adj_side2 ** 2 - oppo_side ** 2) / (2 * adj_side1 * adj_side2)
    return math.degrees(math.acos(angleCos))

if __name__ == '__main__':
    # print(getAllPoint(jsonFile_path))
    # print(getAllPoint_foot(getAllPoint(getAllInfo(jsonFile_path))))
    # print(getAllPoint_foot(getAllPoint(getAllInfo(jsonFile_path))))
    # dir_name = 'legup1'
    # # index = 0
    # json_path = 'E:/video/JSON/' + dir_name + '/'
    # for json_file in os.listdir(json_path):
    #     print(kneeInfo(json_path + json_file))
    print(calAngle(689,230,746,360,753,591))
