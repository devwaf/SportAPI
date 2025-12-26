using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.MyUtils
{
    /// <summary>
    /// 工具类
    /// </summary>
    public class MyUtil
    {
        #region 时间戳
        /// <summary>
        /// 时间戳
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static long GetTimeStamp(DateTime dt)
        {
            DateTime dateStart = new(1970, 1, 1, 0, 0, 0);
            double timeStamp = Convert.ToDouble((dt - dateStart).TotalSeconds) * 1000;
            return (long)timeStamp;
        }
        #endregion
        #region 时间转换
        /// <summary>
        /// 是否等同于今天
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static bool EqualToday(DateTime time)
        {
            return time.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd");
        }
        /// <summary>
        /// 是否为同年同月
        /// </summary>
        /// <param name="time"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public static bool ToEqualMonth(DateTime time,int month)
        {
            return time.Year == DateTime.Now.Year && time.Month == month;
        }
        /// <summary>
        /// 判断两个时间是否为同一天
        /// </summary>
        /// <returns></returns>
        public static bool IsOneDay(DateTime one, DateTime two)
        {
            return one.ToString("yyyy-MM-dd") == two.ToString("yyyy-MM-dd");
        }
        #endregion
        /// <summary>
        /// 分页入参
        /// </summary>
        public class PageInputDto
        {
            /// <summary>
            /// 关键字
            /// </summary>
            public string Keyword { get; set; }
            /// <summary>
            /// 第几页
            /// </summary>
            public int PageNum { get; set; }
            /// <summary>
            /// 页面总数
            /// </summary>
            public int PageSize { get; set; }
            /// <summary>
            /// 分割数组
            /// </summary>
            /// <param name="list"></param>
            /// <param name="pageNum"></param>
            /// <param name="pageSize"></param>
            /// <returns></returns>
            public static List<T> CutPage<T>(List<T> list, int pageNum, int pageSize)
            {
                //设一个默认值
                int size = 5;
                List<T> res;
                //第0页返回所有内容
                if (list == null || list.Count == 0 || pageNum == 0)
                {
                    res = list;
                }
                else
                {
                    if (pageSize == 0)
                    {
                        pageSize = size;
                    }
                    res = list.Skip((pageNum - 1) * pageSize).Take(pageSize).ToList();
                }
                return res;
            }
            /// <summary>
            /// 分割数组
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <param name="list"></param>
            /// <returns></returns>
            public PageOutput<T> CutPage<T>(List<T> list)
            {
                return new PageOutput<T>(list, PageNum, PageSize);
            }
        }
        /// <summary>
        /// 分页输出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public class PageOutput<T>
        {
            /// <summary>
            /// 数组
            /// </summary>
            public List<T> List { get; set; }
            /// <summary>
            /// 总数
            /// </summary>
            public int Count { get; set; }
            public PageOutput()
            {
                List = new List<T>();
            }
            public PageOutput(List<T> list, int count)
            {
                //List = list ?? throw new ArgumentNullException(nameof(list));
                List = list ?? new List<T>();
                Count = count;
            }
            public PageOutput(List<T> list, int pageNum, int pageSize)
            {
                Count = list.Count;
                List = PageInputDto.CutPage(list, pageNum, pageSize);
            }
        }
    }
    /// <summary>
    /// 对象去重
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class LambdaComparer<T> : IEqualityComparer<T>
    {
        //对象去重使用
        //.Distinct(new LambdaComparer<MuchSelect>((a, b) => a.Value == b.Value, obj => obj.ToString().GetHashCode())).ToList();
        private readonly Func<T, T, bool> _lambdaComparer;
        private readonly Func<T, int> _lambdaHash;
        /// <summary>
        /// Lambda表达式拓展
        /// </summary>
        /// <param name="lambdaComparer"></param>
        public LambdaComparer(Func<T, T, bool> lambdaComparer)
        : this(lambdaComparer, EqualityComparer<T>.Default.GetHashCode)
        {
        }
        /// <summary>
        /// Lambda表达式拓展
        /// </summary>
        /// <param name="lambdaComparer"></param>
        /// <param name="lambdaHash"></param>
        public LambdaComparer(Func<T, T, bool> lambdaComparer, Func<T, int> lambdaHash)
        {
            //if (lambdaComparer == null)
            //    throw new ArgumentNullException("lambdaComparer");
            //if (lambdaHash == null)
            //    throw new ArgumentNullException("lambdaHash");
            //_lambdaComparer = lambdaComparer;
            //_lambdaHash = lambdaHash;
            //与上方效果等同
            _lambdaComparer = lambdaComparer ?? throw new ArgumentNullException(nameof(lambdaComparer));
            _lambdaHash = lambdaHash ?? throw new ArgumentNullException(nameof(lambdaHash));
        }
        /// <summary>
        /// 实现接口
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool Equals(T x, T y)
        {
            return _lambdaComparer(x, y);
        }
        /// <summary>
        /// 实现接口
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int GetHashCode(T obj)
        {
            return _lambdaHash(obj);
        }
    }
    //序列化与反序列化
    //List<FileDto> list1 = (略);
    //string list2 = JsonConvert.SerializeObject(list1);//序列化
    //List<FileDto> list3 = JsonConvert.DeserializeObject<List<FileDto>>(list2);//反序列化

    /// <summary>
    /// 复制对象通用类（高效率） https://www.cnblogs.com/lsgsanxiao/p/8205096.html
    /// </summary>
    /// <typeparam name="TIn"></typeparam>
    /// <typeparam name="TOut"></typeparam>
    public static class TransExpV2<TIn, TOut>
    {
        //使用方法 Test test = TransExpV2<Test, Test>.Trans(s);
        private static readonly Func<TIn, TOut> cache = GetFunc();
        private static Func<TIn, TOut> GetFunc()
        {
            ParameterExpression parameterExpression = Expression.Parameter(typeof(TIn), "p");
            List<MemberBinding> memberBindingList = new();

            foreach (var item in typeof(TOut).GetProperties())
            {
                if (!item.CanWrite)
                    continue;

                MemberExpression property = Expression.Property(parameterExpression, typeof(TIn).GetProperty(item.Name));
                MemberBinding memberBinding = Expression.Bind(item, property);
                memberBindingList.Add(memberBinding);
            }

            MemberInitExpression memberInitExpression = Expression.MemberInit(Expression.New(typeof(TOut)), memberBindingList.ToArray());
            Expression<Func<TIn, TOut>> lambda = Expression.Lambda<Func<TIn, TOut>>(memberInitExpression, new ParameterExpression[] { parameterExpression });
            return lambda.Compile();
        }
        /// <summary>
        /// 单个对象复制
        /// </summary>
        /// <param name="tIn"></param>
        /// <returns></returns>
        public static TOut Trans(TIn tIn)
        {
            return cache(tIn);
        }
        /// <summary>
        /// 多个对象复制
        /// </summary>
        /// <param name="tIns"></param>
        /// <returns></returns>
        public static List<TOut> TransList(List<TIn> tIns)
        {
            List<TOut> res = new();
            if (tIns == null)
                return res;
            foreach (var tIn in tIns)
                res.Add(cache(tIn));
            return res;
        }
    }
}
