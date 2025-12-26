using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsAPI.LocalTools.Dto
{
    public class SelectDto<T>
    {
        public T Value;
        public string Label;

        public SelectDto()
        {
        }
        public SelectDto(T label)
        {
            Value = label;
            Label = label.ToString();
        }
        public SelectDto(T value, string label)
        {
            Value = value;
            Label = label;
        }
    }
}
