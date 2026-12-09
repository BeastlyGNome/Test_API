using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestApi.Models
{
    public class Response
    {
        public Item[] Items { get; set; }
        public double OrderTotal { get; set; }
        public double Discount { get; set; }
    }
}
