using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCI312_FinalProject
{
    public class PriorityQueue<T> where T: IComparable<T>
    {
        private List<T> list = new List<T>();

        //Custom queue class to enable sorting of list when enqueing new elements
        public void Enqueue(T node)
        {
            list.Add(node);
            list.Sort();
        }

        public T Dequeue()
        {
            if (list.Count == 0)
            {
                throw new InvalidOperationException("Empty queue");
            }

            T node = list[0];
            list.RemoveAt(0);

            return node;
        }

        public int Count()
        {
            return list.Count;
        }
    }
}
