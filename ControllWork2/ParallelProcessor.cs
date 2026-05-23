using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ControllWork2
{
    public class ParallelProcessor
    {
        private readonly DataTransformer _transformer;
        
        public ParallelProcessor() => _transformer = new DataTransformer();

        public void Process(List<object> items)
        {
            var options = new ParallelOptions { MaxDegreeOfParallelism = 4 };

            Parallel.ForEach(items, options, obj =>
            {
                _transformer.Transform(obj);
                
                Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Тип: {obj.GetType().Name}");
            });
        }
    }
}