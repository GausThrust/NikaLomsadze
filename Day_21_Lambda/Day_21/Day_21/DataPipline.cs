using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_21
{
    internal class DataPipeline<T, K>
    {
        public FilterDelegate? FilterDelegates { get; set; }

        public TransformDelegate? TransformDelegates { get; set; }


        public IEnumerable<K> Process(IEnumerable<T> input)
        {
            return TransformDelegates!(FilterDelegates!(input));
        }


        public delegate IEnumerable<T> FilterDelegate(IEnumerable<T> booksList);

        public delegate IEnumerable<K> TransformDelegate(IEnumerable<T> booksList);
    }
}
