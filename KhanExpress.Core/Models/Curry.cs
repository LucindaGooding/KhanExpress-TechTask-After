using KhanExpress.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KhanExpress.Core.Models
{
    public class Curry : FoodItem
    {
        public SpiceLevel SpiceLevel { get; set; }
    }
}
