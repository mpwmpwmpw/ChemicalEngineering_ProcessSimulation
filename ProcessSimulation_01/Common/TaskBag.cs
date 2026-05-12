using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 封装Task的处理
    /// </summary>
    public class TaskBag
    {
        public Task MyTask { get; private set; }

        public CancellationTokenSource MyCancellationTokenSource { get; private set; }

        public TaskBag(Task task, CancellationTokenSource cancellationToken)
        {
            MyTask = task;
            MyCancellationTokenSource = cancellationToken;
        }

        public void CancelTask()
        {
            MyCancellationTokenSource.Cancel();
        }

        public void StartTask()
        {
            try
            {
                MyTask.Start();
            }
            catch
            {
                Log.LogHelper.Warnning("Repeat Start Signals!");
            }
        }

        public bool GetTakState()
        {
            if (MyCancellationTokenSource.IsCancellationRequested)
            {
                return false;
            }
            return true;
        }
    }
}
