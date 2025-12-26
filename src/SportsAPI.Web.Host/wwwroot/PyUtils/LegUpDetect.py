import cv2 as cv
import numpy
from PIL import ImageFont, ImageDraw, Image
import mediapipe as mp

import GetKeypoint as gk


def getInfo(isUp_prev, finished, dist_prev, dist, min_dist, err_pix):
    # 返回值表示:这一帧是否上升,是否完成过1次,这一帧的纵坐标距离差,状态
    if abs(dist - dist_prev) < err_pix:  # 距离变化范围过小不做考虑,返回上一帧的状态
        return isUp_prev, finished, dist_prev, 0
    isUp = (dist <= dist_prev)
    finished = (finished or dist <= min_dist)
    if (isUp_prev and isUp) or (not isUp_prev and finished and not isUp):  # 正在上升或者正常下降,不管
        return isUp, finished, dist, 0
    elif isUp_prev and finished and not isUp:  # 上一帧上升,且已经完成过1次,这一帧下降,进行计数
        return False, True, dist, 1
    elif not finished and not isUp:  # 没有完成抬腿动作且下降,输出提示
        return False, False, dist, -1
    elif not isUp_prev and isUp:  # 上一帧下降,不管是否完成过1次,这一帧上升,重新开始进行计数,所以新一轮开始不计完成的那次清零
        return True, False, dist, 2
    else:  # 理论上不会到这里
        return None


def getStatus(knee_points, lap_points, leftUp, left_finished, left_prev_dist, rightUp, right_finished, right_prev_dist,
              left_min_dist, right_min_dist, left_err_pix, right_err_pix):
    # 左膝盖纵坐标减左大腿根纵坐标是否<=阈值,右膝盖纵坐标减右大腿根纵坐标是否<=阈值
    # 左膝盖纵坐标左大腿根纵坐标是否<=上一帧的距离,右膝盖纵坐标右大腿根纵坐标是否<=上一帧的距离
    left_dist, right_dist = knee_points[1] - lap_points[1], knee_points[3] - lap_points[3]
    left_info = getInfo(leftUp, left_finished, left_prev_dist, left_dist, left_min_dist, left_err_pix)
    right_info = getInfo(rightUp, right_finished, right_prev_dist, right_dist, right_min_dist, right_err_pix)
    # 左腿成功抬起，右腿成功抬起，左腿在上升，右腿在上升，左距离差，右距离差
    return left_info, right_info


def run_video(font_size=40,
              reduce=0.5,
              color1=(255, 255, 255),
              color2=(255, 255, 255),
              warn_col1=(0, 51, 153),
              warn_col2=(0, 153, 102),
              origin_path='E:/video/count_video/origin/legup1_count.mp4',
              save_path='E:/video/count_video/debug/legup1_count.mp4',
              rect_len=300,
              warn_write_num=30,
              err_mul=0.1  # 补偿值，如果连续两帧检测的膝盖位置坐标相差<30则不计算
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

    left_info = [False, True, 0, 0]
    right_info = [False, True, 0, 0]

    left_warn = right_warn = -1  # 未抬高时,接下来的连续若干帧写入警告
    leftCount = rightCount = 0  # 左右腿抬高次数
    left_leg_len = right_leg_len = 0
    # knee_list_note = [0xff, 0xff, 0xff, 0xff]
    # hip_list_note = [0xff, 0xff, 0xff, 0xff]
    # shoulder_list_note = [0xff, 0xff, 0xff, 0xff]
    font = ImageFont.truetype('C:\Windows\Fonts\STKAITI.TTF', size=font_size, encoding='utf-8')

    while cap.isOpened():  # 遍历json文件时循环读帧
        ret, img = cap.read()  # 读取帧
        if ret:  # 读帧成功
            img1 = cv.cvtColor(img, cv.COLOR_BGR2RGB)
            results = pose.process(img1)
            if results.pose_landmarks:
                img1 = Image.fromarray(cv.cvtColor(img1, cv.COLOR_RGB2RGBA))
                draw = ImageDraw.Draw(img1)
                knee_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_KNEE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_KNEE].y * size[1]]  # 膝盖坐标
                hip_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].x * size[0],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].y * size[1],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].x * size[0],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].y * size[1]]  # 大腿根部坐标
                # shoulder_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].x * size[0],
                #                  results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].y * size[1],
                #                  results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].x * size[0],
                #                  results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].y * size[
                #                      1]]  # 肩膀坐标
                # if not knee_list and not hip_list:  # 两组坐标都为空列表
                #     cap.read()  # 读下一帧并重新循环
                #     continue
                # # knee_list = knee_list[0]  # 检测到的第一个人的膝盖的坐标，更改之后只有1个列表
                # knee_list = [int(x) for x in knee_list]
                # if knee_list.__contains__(0):  # 膝盖坐标包含0值
                #     knee_list = list(knee_list_note)  # 用上一帧备份的膝盖坐标
                # else:
                #     knee_list_note = list(knee_list)  # 否则用本帧的膝盖坐标作备份
                #
                # # hip_list = hip_list[0]  # 检测到的第一个人的大腿根的坐标
                # hip_list = [int(x) for x in hip_list]
                # if hip_list.__contains__(0):  # 大腿根坐标包含0值
                #     hip_list = list(hip_list_note)  # 用上一帧备份的大腿根坐标
                # else:
                #     hip_list_note = list(hip_list)  # 否则用本帧的大腿根坐标作备份
                #
                # # shoulder_list = shoulder_list[0]  # 检测到的第一个人的躯干的坐标
                # shoulder_list = [int(x) for x in shoulder_list]
                # if shoulder_list.__contains__(0):  # 膝盖坐标包含0值
                #     shoulder_list = list(shoulder_list_note)  # 用上一帧备份的躯干坐标
                # else:
                #     shoulder_list_note = list(shoulder_list)  # 否则用本帧的躯干坐标作备份
                # if left_leg_len == 0:
                #     left_leg_len = gk.getDist(knee_list[0], knee_list[1], hip_list[0], hip_list[1])
                # if right_leg_len == 0:
                #     right_leg_len = gk.getDist(knee_list[2], knee_list[3], hip_list[2], hip_list[3])
                left_info, right_info = getStatus(knee_list, hip_list, left_info[0], left_info[1], left_info[2],
                                                  right_info[0], right_info[1], right_info[2], left_leg_len * reduce,
                                                  right_leg_len * reduce, left_leg_len * err_mul, right_leg_len * err_mul)
                if left_info[3] == 1:
                    leftCount += 1
                elif left_info[3] == -1:
                    if left_warn < warn_write_num:
                        left_warn += 1
                elif left_info[3] == 2:
                    left_leg_len = gk.getDist(knee_list[0], knee_list[1], hip_list[0], hip_list[1])
                if left_warn == warn_write_num:
                    left_warn = -1

                if right_info[3] == 1:
                    rightCount += 1
                elif right_info[3] == -1:
                    if right_warn < warn_write_num:
                        right_warn += 1
                elif right_info[3] == 2:
                    right_leg_len = gk.getDist(knee_list[2], knee_list[3], hip_list[2], hip_list[3])
                if right_warn == warn_write_num:
                    right_warn = -1
                draw.rectangle((0, 0, rect_len, 2 * font_size), fill=(255, 255, 255))
                draw.text((0, 0), '左腿抬高次数:' + str(leftCount), color1, font)
                draw.text((0, font_size), '右腿抬高次数:' + str(rightCount), color2, font)
                if -1 < left_warn < warn_write_num:
                    left_warn += 1
                    draw.line((0, knee_list[1], 1920, knee_list[1]), warn_col1, 3)
                    draw.rectangle((0, 4 * font_size, rect_len, 5 * font_size), fill=(255, 255, 255))
                    draw.text((0, 4 * font_size), '请将左腿抬高', warn_col1, font)
                if -1 < right_warn < warn_write_num:
                    right_warn += 1
                    draw.line((0, knee_list[3], 1920, knee_list[3]), warn_col2, 3)
                    draw.rectangle((0, 5 * font_size, rect_len, 6 * font_size), fill=(255, 255, 255))
                    draw.text((0, 5 * font_size), '请将右腿抬高', warn_col2, font)
                img1 = cv.cvtColor(numpy.array(img1), cv.COLOR_RGB2BGR)
                mp_draw.draw_landmarks(img1, results.pose_landmarks, mp_pose.POSE_CONNECTIONS, point_draw, line_draw)
                cv.imshow('img1', img1)
                output_video.write(img1)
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


def run(font_size=40,
        reduce=0.4,
        color1=(255, 255, 255),
        color2=(255, 255, 255),
        warn_col1=(0, 51, 153),
        warn_col2=(0, 153, 102),
        origin_path=0,
        save_path='E:/video/count_video/debug/legup1_count.mp4',
        rect_len=300,
        warn_write_num=30,
        err_pix=30  # 补偿值，如果连续两帧检测的膝盖位置坐标相差<10则不计算
        ):
    # 根据openpose身体位置的标点示意图，将躯干的长度作为600，将大腿的平均长度作为444来看
    # 以膝盖抬升高度为大腿长度的一半(222)为标准，222/600=0.37，所以默认以躯干乘以0.4(稍大于0.37)作为阈值
    cap = cv.VideoCapture(origin_path)  # 指定路径的视频流

    # fps = cap.get(cv.CAP_PROP_FPS)  # 获取视频的帧率
    size = (int(cap.get(cv.CAP_PROP_FRAME_WIDTH)), int(cap.get(cv.CAP_PROP_FRAME_HEIGHT)))  # 获取视频的大小
    output_video = cv.VideoWriter()
    output_video.open(save_path, cv.VideoWriter.fourcc(*"mp4v"), 30, size, True)

    mp_draw = mp.solutions.drawing_utils
    point_draw = mp_draw.DrawingSpec(mp_draw.RED_COLOR, 0, 5)
    line_draw = mp_draw.DrawingSpec((0, 255, 0), 2, 1)

    mp_pose = mp.solutions.pose
    pose = mp_pose.Pose(min_tracking_confidence=0.75, min_detection_confidence=0.5)

    left_info = [False, True, 0, 0]
    right_info = [False, True, 0, 0]

    left_warn = right_warn = -1  # 未抬高时,接下来的连续若干帧写入警告
    leftCount = rightCount = 0  # 左右腿抬高次数
    font = ImageFont.truetype('C:\Windows\Fonts\STKAITI.TTF', size=font_size, encoding='utf-8')

    while cap.isOpened():  #
        ret, img = cap.read()  # 读取帧
        if ret:  # 读帧成功
            img1 = cv.cvtColor(img, cv.COLOR_BGR2RGB)
            img1 = cv.flip(img1, 1)
            results = pose.process(img1)
            if results.pose_landmarks:
                img1 = Image.fromarray(cv.cvtColor(img1, cv.COLOR_RGB2RGBA))
                draw = ImageDraw.Draw(img1)
                knee_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_KNEE].y * size[1],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_KNEE].x * size[0],
                             results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_KNEE].y * size[1]]  # 膝盖坐标
                hip_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].x * size[0],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_HIP].y * size[1],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].x * size[0],
                            results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_HIP].y * size[1]]  # 大腿根部坐标
                shoulder_list = [results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].x * size[0],
                                 results.pose_landmarks.landmark[mp_pose.PoseLandmark.LEFT_SHOULDER].y * size[1],
                                 results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].x * size[0],
                                 results.pose_landmarks.landmark[mp_pose.PoseLandmark.RIGHT_SHOULDER].y * size[
                                     1]]  # 肩膀坐标
                body_len = (gk.getDist(shoulder_list[0], shoulder_list[1], hip_list[0], hip_list[1]) + \
                            gk.getDist(shoulder_list[2], shoulder_list[3], hip_list[2], hip_list[3])) / 2  # 计算躯干长度
                left_info, right_info = getStatus(knee_list, hip_list, left_info[0], left_info[1], left_info[2],
                                                  right_info[0], right_info[1], right_info[2], body_len * reduce,
                                                  err_pix)
                if left_info[3] == 1:
                    leftCount += 1
                elif left_info[3] == -1:
                    left_warn += 1
                elif left_warn == warn_write_num:
                    left_warn = -1
                if right_info[3] == 1:
                    rightCount += 1
                elif right_info[3] == -1:
                    if right_warn < warn_write_num:
                        right_warn += 1
                elif right_warn == warn_write_num:
                    right_warn = -1
                draw.rectangle((0, 0, rect_len, 2 * font_size), fill=(255, 255, 255))
                draw.text((0, 0), '左腿抬高次数:' + str(leftCount), color1, font)
                draw.text((0, font_size), '右腿抬高次数:' + str(rightCount), color2, font)
                if -1 < left_warn < warn_write_num:
                    left_warn += 1
                    draw.line((0, knee_list[1], 1920, knee_list[1]), warn_col1, 3)
                    draw.rectangle((0, 4 * font_size, rect_len, 5 * font_size), fill=(255, 255, 255))
                    draw.text((0, 4 * font_size), '请将左腿抬高', warn_col1, font)
                if -1 < right_warn < warn_write_num:
                    right_warn += 1
                    draw.line((0, knee_list[3], 1920, knee_list[3]), warn_col2, 3)
                    draw.rectangle((0, 5 * font_size, rect_len, 6 * font_size), fill=(255, 255, 255))
                    draw.text((0, 5 * font_size), '请将右腿抬高', warn_col2, font)
                img1 = cv.cvtColor(numpy.array(img1), cv.COLOR_RGB2BGR)
                mp_draw.draw_landmarks(img1, results.pose_landmarks, mp_pose.POSE_CONNECTIONS, point_draw, line_draw)
                cv.imshow('img1', img1)
                output_video.write(img1)
                key = cv.waitKey(1) & 0xff
                if key == ord('1'):
                    left_warn = right_warn = -1
                    leftCount = rightCount = 0
                if key == 27:  # 按ESC退出
                    break
        else:
            break
    # 释放资源并关闭窗口

    cap.release()
    cv.destroyAllWindows()
    output_video.release()


if __name__ == '__main__':
    idx = '1'  # 'E:/video/origin/legup' + idx + '.mp4'
    # run(origin_path='rtsp://192.168.1.80:18650/h264_ulaw.sdp',
    #     save_path='E:/video/mediapipe_spot/debug' + idx + '.mp4',
    #     color1=(255, 0, 0), color2=(255, 0, 0), reduce=2)
    run_video(origin_path='E:/video/origin/legup' + idx + '.mp4',
              save_path='E:/video/mediapipe_spot/debug/legup_count' + idx + '.mp4',
              color1=(255, 0, 0), color2=(255, 0, 0), reduce=0.6, err_mul=0.2)
    # run(origin_path='E:/video/origin/legup' + idx + '.mp4', save_path='E:/video/count_video/legup/release/legup_count' + idx + '.mp4',
    #     color1=(255, 0, 0),color2=(255, 0, 0), reduce=0.45)
