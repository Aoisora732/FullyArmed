using System.Collections.Generic;
using UnityEngine;

namespace FullyArmed
{
    internal class Repeatedly
    {
        private double cooldown;
        private double interval;
        private int times;

        private double cooldown_until;
        Queue<double> tsq;

        public Repeatedly(double _cooldown = 10, double _interval = 1, int _times = 1)
        {
            cooldown = _cooldown;
            interval = _interval;
            times = _times;
            cooldown_until = 0;

            tsq = new Queue<double>();
        }

        public bool Trigger(bool force = false)
        {
            double cur = Time.realtimeSinceStartupAsDouble;

            if (force){
                tsq.Clear();
                cooldown_until = cur + cooldown;
                return true;
            }

            while (tsq.Count > 0 && tsq.Peek() < cur - interval)
                tsq.Dequeue();

            if (cur < cooldown_until)
                return false;

            if (times <= 1)
            {
                cooldown_until = cur + cooldown;
                return true;
            }

            tsq.Enqueue(cur);

            if (tsq.Count >= times)
            {
                tsq.Clear();
                cooldown_until = cur + cooldown;
                return true;
            }

            return false;
        }
    }

    internal class LazyTrigger
    {
        private double delay;
        private double dueTime;
        private bool waiting;

        public LazyTrigger(double delaySeconds)
        {
            delay = delaySeconds;
            dueTime = 0;
            waiting = false;
        }
        public void Trigger()
        {
            double cur = Time.fixedTimeAsDouble;

            waiting = true;
            dueTime = cur + delay;
        }
        public void Reset()
        {
            waiting = false;
        }

        public bool Check()
        {
            if (!waiting)
                return false;

            double cur = Time.fixedTimeAsDouble;
            if (cur < dueTime)
                return false;

            waiting = false;
            return true;
        }
    }
}