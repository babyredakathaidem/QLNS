using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.Common
{
    public class District
    {
        public string Name { get; set; }
        public int Code { get; set; }
    }

    public class Province
    {
        public string Name { get; set; }
        public int Code { get; set; }
        public List<District> Districts { get; set; }
    }
}
