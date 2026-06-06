using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5_Desktop.models
{
    public partial class ItemConflict
    {
        public int PromotionId { get; set; }

        public string PromotionName { get; set; }

        public string Product { get; set; }

        public DateOnly ExistingStart { get; set; }

        public DateOnly ExistingEnd { get; set; }

        public DateOnly NewStart { get; set; }

        public DateOnly NewEnd { get; set; }

        public int Priority { get; set; }
    }
}
