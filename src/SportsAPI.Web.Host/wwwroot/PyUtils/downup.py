import math
import time
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont
# from detect_mediapipe import getAngle
import mediapipe as mp
import sys, getopt


# 获取三点连线所成角度
def getAngle(point_1, point_2, point_3):
    """
    根据三点坐标计算夹角
    :param point_1: 点1坐标 格式：(x, y)
    :param point_2: 点2坐标
    :param point_3: 点3坐标
    :return: 返回任意角的夹角值，这里只是返回点2的夹角
    """
    a = math.sqrt(
        (point_2[0] - point_3[0]) * (point_2[0] - point_3[0]) + (point_2[1] - point_3[1]) * (point_2[1] - point_3[1]))
    b = math.sqrt(
        (point_1[0] - point_3[0]) * (point_1[0] - point_3[0]) + (point_1[1] - point_3[1]) * (point_1[1] - point_3[1]))
    c = math.sqrt(
        (point_1[0] - point_2[0]) * (point_1[0] - point_2[0]) + (point_1[1] - point_2[1]) * (point_1[1] - point_2[1]))
    # A = math.degrees(math.acos((a * a - b * b - c * c) / (-2 * b * c)))
    if (-2 * a * c) != 0:
        B = math.degrees(math.acos((b * b - a * a - c * c) / (-2 * a * c)))
    else:
        B = math.degrees(math.acos((b * b - a * a - c * c) / (-2 * a * c + 1)))
    # C = math.degrees(math.acos((c * c - a * a - b * b) / (-2 * a * b)))
    return B


# 判断点是否在画面范围内（Point in Screen）
def Judge_PIS(list_judge, size):
    for i in range(0, len(list_judge)):
        if list_judge[i][0] < 0 or list_judge[i][0] > size[0] or list_judge[i][1] < 0 or list_judge[i][1] > size[1]:
            return False
    return True


# python camera_IP_downup.py
def run(input_file_path,output_file_path):
    # 摄像头类型，0为rtsp摄像头，1为USB摄像头
    type_camera = 1
    # rtsp格式的网络摄像头
    # url = 'rtsp://192.168.1.80:18650/h264_ulaw.sdp'
    # videoname_result = "cameratest.mp4"
    # 获取到一个摄像头对象
    # if type_camera == 0:
    #     cap = cv2.VideoCapture(url)
    # else:
    #     # cap = cv2.VideoCapture("E:\Projects/fuwochengproject\Material\source/fuwocheng_4.mp4")
    #     cap = cv2.VideoCapture("D:\AppData\PythonProjects\CvTest\a9e9618dd711e3443e6abc24739fcb5e.mp4")
    cap = cv2.VideoCapture(input_file_path)
    videoname_result = output_file_path
    width = int(cap.get(3))
    height = int(cap.get(4))
    fps = cap.get(5)  # 获取视频帧数
    size = (width, height)
    print(size, fps)  # 打印视频 像素尺寸 与 帧数
    # 设置字体
    ft = ImageFont.truetype('C:\Windows\Fonts\simfang.ttf', 70, encoding="unic")
    fourcc = cv2.VideoWriter_fourcc(*'mp4v')  # 编码器
    videoWrite = cv2.VideoWriter(videoname_result, fourcc, 30, size, isColor=True)
    # flag_cal是状态标志，flag=0表示不可计数状态，flag=1表示可计数状态
    flag_cal, score = 0, 0
    # list_judge是点的列表，将这些点传入Judge_PIS函数，判断其是否在画面内
    list_judge = []
    # mp.solutions.pose，是人的骨架
    mp_pose = mp.solutions.pose
    # 参数：1、是否检测静态图片，2、姿态模型的复杂度，3、结果看起来平滑（用于video有效），4、检测阈值，5、跟踪阈值
    pose_mode = mp_pose.Pose(min_detection_confidence=0.8, min_tracking_confidence=0.5)
    while cap.isOpened():
        # Capture frame-by-frame
        ret, frame = cap.read()
        if frame is None:
            break;
        # flag_detect是mediapipe的检测标志，表示是否舍弃这一帧
        # flag_line表示这一帧是否需要画线提示用户姿态有问题
        flag_detect, flag_line = 0, 0
        # Display the resulting frame
        # cv2.imshow('frame', frame)
        # Mediapipe先处理
        cv2.rectangle(frame, (0, height - 100), (450, height), (85, 221, 255), -1)
        image1 = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
        size = image1.shape
        results = pose_mode.process(image1)
        # 识别出人体后，先判断是否在画面内
        if not results.pose_landmarks:
            flag_detect = 1
        else:
            for i in range(0, 33):
                if results.pose_landmarks.landmark[i].x >= 1 or results.pose_landmarks.landmark[i].x >= 1:
                    flag_detect = 1
                    break
        # 人体在画面范围内才开始检测
        if flag_detect != 1:
            point_head = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.NOSE].x * size[1]),
                          int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.NOSE].y * size[0]))
            # 第一种情况：头-裆-脚且左脚不为0，用左脚
            if results.pose_landmarks.landmark[mp_pose.PoseLandmark.NOSE].x <= results.pose_landmarks.landmark[
                mp_pose.PoseLandmark.LEFT_SHOULDER].x:
                # 肩膀
                point_shoulder = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].x * size[1]),
                                  int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].y * size[0]))
                # 胯部
                point_crotch = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].x * size[1]),
                                int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].y * size[0]))
                # 肘部
                point_elbow = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ELBOW].x * size[1]),
                               int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ELBOW].y * size[0]))
                # 脚踝
                point_foot = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ANKLE].x * size[1]),
                              int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ANKLE].y * size[0]))
                # 手腕
                point_wrist = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_WRIST].x * size[1]),
                               int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_WRIST].y * size[0]))
            # 第二种情况：脚-裆-头且右脚不为0，用右脚
            else:
                # 肩膀
                point_shoulder = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].x * size[1]),
                                  int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].y * size[0]))
                # 胯部
                point_crotch = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].x * size[1]),
                                int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].y * size[0]))
                # 肘部
                point_elbow = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_ELBOW].x * size[1]),
                               int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_ELBOW].y * size[0]))
                # 脚踝
                point_foot = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_ANKLE].x * size[1]),
                              int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_ANKLE].y * size[0]))
                # 手腕
                point_wrist = (int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_WRIST].x * size[1]),
                               int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_WRIST].y * size[0]))
            frame = Image.fromarray(frame)
            draw = ImageDraw.Draw(frame)

            # 拿到点以后开始判断角度
            angle1 = getAngle(point_shoulder, point_crotch, point_foot);
            # 姿势错误
            if angle1 < 160:
                # 1、塌腰
                if abs(point_crotch[1] - point_shoulder[1]) > abs(point_crotch[1] - point_foot[1]):
                    draw.text((width / 2 - 240, 50), "请勿塌腰", font=ft, fill=(0, 0, 255))
                # 2、臀部太高
                elif abs(point_crotch[1] - point_shoulder[1]) < abs(point_crotch[1] - point_foot[1]):
                    draw.text((width / 2 - 240, 50), "请收紧臀部", font=ft, fill=(0, 0, 255))
                else:
                    draw.text((width / 2 - 240, 50), "请保持正确姿势", font=ft, fill=(0, 0, 255))
                flag_line = 1
            else:
                angle2 = getAngle(point_shoulder, point_foot, (point_shoulder[0], point_foot[1]))
                angle3 = getAngle(point_shoulder, point_elbow, point_wrist)
                # 可以计数状态
                # print(angle3)
                if flag_cal == 1:
                    if angle2 < 10 and angle3 < 120:
                        score += 1
                        # print("俯卧撑个数" + str(score))
                        # 计数+1，进入不可计数状态
                        flag_cal = 0
                    # 不可计数状态
                if flag_cal == 0:
                    if angle2 > 15 and angle3 > 150:
                        # 进入可计数状态
                        flag_cal = 1
            draw.text((0, height - 100), "俯卧撑个数" + str(score), font=ft, fill=(255, 0, 0))
            # print(score)
            frame = np.asarray(frame)
            # 画线提示动作不标准
            if flag_detect == 0 and flag_line == 1:
                cv2.line(frame, (int(point_shoulder[0]), int(point_shoulder[1])),
                         (int(point_crotch[0]), int(point_crotch[1])),
                         (0, 0, 255), 5, cv2.LINE_AA)
                cv2.line(frame, (int(point_foot[0]), int(point_foot[1])),
                         (int(point_crotch[0]), int(point_crotch[1])),
                         (0, 0, 255), 5, cv2.LINE_AA)
        videoWrite.write(frame)  # 写入视频
        # cv2.imshow("capture", frame)
        # 按1退出
        if cv2.waitKey(1) & 0xFF == ord('1'):
            break
        # 按2清零
        if cv2.waitKey(1) & 0xFF == ord('2'):
            score = 0
    print("$"+str(score)+"$")
    # When everything done, release the capture
    videoWrite.release()
    cap.release()
    cv2.destroyAllWindows()


def get_parameters(argv):
    input_file_path = 'D:\AppData\PythonProjects\CvTest\a9e9618dd711e3443e6abc24739fcb5e.mp4'
    # output_file_path = 'D:\AppData\PythonProjects\CvTest\cameratest.mp4'
    output_file_path = 'cameratest.mp4'
    try:
        opts, args = getopt.getopt(argv, "hi:o:", ["ifile=", "ofile="])
    except getopt.GetoptError:
        print('camera_IP_downup.py -i <input_video_path> -o <output_video_path>')
        sys.exit(2)
    for opt, arg in opts:
        if opt == '-h':
            print('camera_IP_downup.py -i <input_video_path> -o <output_video_path>')
            sys.exit()
        elif opt in ("-i", "--input_file_path"):
            input_file_path = arg
        elif opt in ("-o", "--output_file_path"):
            output_file_path = arg
    print('输入的文件为：' + input_file_path)
    print('输出的文件为：' + output_file_path)
    return input_file_path, output_file_path


if __name__ == '__main__':
    # 获取从一开始的参数
    input_file_path, output_file_path = get_parameters(sys.argv[1:])
    run(input_file_path,output_file_path)
