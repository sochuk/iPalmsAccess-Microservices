using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Shared.Base
{
    public class BaseUploadParam<Entity> where Entity : class
    {
        public string DeviceId { get; set; } = string.Empty;
        public List<Entity> Data { get; set; } = new List<Entity>();

    }
}
