using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace Carvixx.Helpers
{
    public static class IdGenerator
    {
        public static int GenerateId<T>(
            IEnumerable<T> items,
            Func<T, int> getId)
        {
            int maxId = 0;

            foreach (T item in items)
            {
                int currentId = getId(item);

                if (currentId > maxId)
                    maxId = currentId;
            }

            return maxId + 1;
        }
    }
}