using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Tests.Events
{

    /// <summary>Base class for classes whose objects need a unique application-wide ID.</summary>
    public abstract class GlobalyIdentifiable
    {

        private static int _nextId = 0;

        private static object _lock = new object();

        protected static int NextGlobalId {
            get
            {
                lock (_lock)
                {
                    return (++_nextId);
                }
            }
        }

        public int ObjectId { get; } = NextGlobalId;

    }








}
