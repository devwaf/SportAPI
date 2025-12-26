import math

import cv2 as cv
import mediapipe as mp
import numpy
from PIL import ImageFont, ImageDraw, Image

from GetKeypoint import calAngle


def read_video(origin_path,
               save_path,
               font_size=40,
               body_err_angle=20,
               text_col=(255, 0, 0),
               line_col=(0, 255, 255),
               info_col=(255, 0, 255),
               warn_col=(255, 0, 0),
               write_num=30,
               min_angle=20,
               err_pix=20,
               ):
    cap = cv.VideoCapture(origin_path)  # 指定路径的视频流

    fps = cap.get(cv.CAP_PROP_FPS)  # 获取视频的帧率
    size = (int(cap.get(cv.CAP_PROP_FRAME_WIDTH)), int(cap.get(cv.CAP_PROP_FRAME_HEIGHT)))  # 获取视频的大小
    output_video = cv.VideoWriter()
    output_video.open(save_path, cv.VideoWriter.fourcc(*"mp4v"), fps, size, True)

    mp_draw = mp.solutions.drawing_utils
    point_draw = mp_draw.DrawingSpec(mp_draw.RED_COLOR, 0, 5)
    line_draw = mp_draw.DrawingSpec((0, 255, 0), 2, 1)
    mp_pose = mp.solutions.pose
    pose = mp_pose.Pose(min_tracking_confidence=0.75, min_detection_confidence=0.5)

    font = ImageFont.truetype('C:\Windows\Fonts\simkai.ttf', size=font_size, encoding='utf-8')

    count = 0
    write_times = warn_times = prev_knee = prev_hip = prev_shoulder = now_knee = now_hip = now_shoulder = -1
    stand = True
    hands_down = False
    debug_txt = ''

    while cap.isOpened():
        ret, img = cap.read()  # 读取帧
        if ret:
            img_temp = cv.cvtColor(img, cv.COLOR_BGR2RGB)
            results = pose.process(img_temp)
            if results.pose_landmarks:
                img_temp = Image.fromarray(cv.cvtColor(img_temp, cv.COLOR_RGB2RGBA))
                draw = ImageDraw.Draw(img_temp)
                left_side = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ANKLE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_ANKLE].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_FOOT_INDEX].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_FOOT_INDEX].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_WRIST].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_WRIST].y * size[1]]
                left_side = [int(x) for x in left_side]
                left_body_angle = calAngle(left_side[2], left_side[3], left_side[0], left_side[1], left_side[4],
                                           left_side[5])
                left_leg_angle = calAngle(left_side[4], left_side[5], left_side[2], left_side[3], left_side[6],
                                          left_side[7])
                left_floor_angle = calAngle(left_side[6], left_side[7], left_side[0], left_side[1], size[0], size[1])
                # 脚踝 膝盖 地板的夹角   脚踝 腰部 地板的夹角
                if left_floor_angle > 90:
                    left_floor_angle = 180 - left_floor_angle
                # err_lst = [int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_WRIST].y * size[1]),
                #            int(results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_FOOT_INDEX].y * size[1])]
                now_hip = left_side[3]
                now_knee = left_side[5]
                if -err_pix < now_knee - prev_knee < err_pix:
                    now_knee = prev_knee

                if -err_pix < now_hip - prev_hip < err_pix:
                    now_hip = prev_hip

                if not stand and 90 - min_angle < left_floor_angle < 90 + min_angle and left_body_angle > 180 - min_angle:
                    # 从没有站起来到站起来，完成1次，次数＋1
                    # 站立时的地面夹角一般70°<θ<80°
                    hands_down = False
                    stand = True
                    count += 1
                    debug_txt='站起来'
                    write_times = 0
                    warn_times = -1
                elif hands_down or -err_pix < left_side[9] - left_side[11] < err_pix:
                    # 当手腕和脚尖在同一水平线时
                    hands_down = True
                    if stand and left_floor_angle < min_angle:
                        # 腿与地面夹角<20°，腿伸直的时候，从站起来到趴下，此时认为趴下了
                        stand = False
                        debug_txt='趴下了'
                        write_times = 0
                        warn_times = -1
                    elif stand:
                        debug_txt = '没有完全趴下'
                        warn_times = 0

                prev_hip = now_hip
                prev_knee = now_knee
                draw.text((0, 0), '动作完成次数:' + str(count), text_col, font)
                # draw.text((0, 90), str(str(stand)+'\n'+str(left_floor_angle)+'\n'+str(left_leg_angle)+'\n\n\n'), text_col, font)
                if -1 < write_times < write_num:
                    write_times += 1
                    draw.text((0, 30), debug_txt, line_col, font)
                    # draw.text((0, 2 * font_size), '身体与地板夹角:' + str(angle_lst[0]), info_col, font)
                    # draw.text((0, 3 * font_size), '上下半身夹角:' + str(angle_lst[1]), info_col, font)
                    # draw.text((0, 4 * font_size), '大小腿部夹角:' + str(angle_lst[2]), info_col, font)
                    draw.line((left_side[0], left_side[1], left_side[2], left_side[3]), line_col, 3)
                    draw.line((left_side[2], left_side[3], left_side[4], left_side[5]), line_col, 3)
                    draw.line((left_side[4], left_side[5], left_side[6], left_side[7]), line_col, 3)
                    # draw.line((left_side[8] - 200, left_side[9], left_side[8] + 200, left_side[9]), line_col, 3)
                elif -1 < warn_times < write_num:
                    warn_times += 1
                    draw.text((0, 30), debug_txt, warn_col, font)
                    draw.line((left_side[0], left_side[1], left_side[2], left_side[3]), warn_col, 3)
                    draw.line((left_side[2], left_side[3], left_side[4], left_side[5]), warn_col, 3)
                    draw.line((left_side[4], left_side[5], left_side[6], left_side[7]), warn_col, 3)
                    # draw.text((0, 2 * font_size), '身体与地板夹角太大:' + str(left_floor_angle), warn_col, font)
                else:
                    write_times = -1
                img_temp = cv.cvtColor(numpy.array(img_temp), cv.COLOR_RGB2BGR)
                # mp_draw.draw_landmarks(img_temp, results.pose_landmarks, mp_pose.POSE_CONNECTIONS, point_draw, line_draw)
                cv.imshow('frame', img_temp)
                output_video.write(img_temp)
                key = cv.waitKey(1) & 0xff
                if key == ord('1'):
                    cv.waitKey(0)
                if key == 27:  # 按ESC退出
                    break
        else:
            break
    # 释放资源并关闭窗口
    cap.release()
    cv.destroyAllWindows()
    output_video.release()


if __name__ == '__main__':
    idx = '2'
    read_video(origin_path=0,
               save_path='E:/video/mediapipe_spot/debug/bp/bp' + idx + '.mp4', min_angle=20,err_pix=10)
