namespace ExerciseStopwatchProject
{
    partial class Program
    {
        public class Stopwatch
        {
            private DateTime _start;
            private DateTime _end;

            private bool _isStarted = false;
            private bool _isStopwatchCycleFinished = false;

            public TimeSpan Duration
            {
                get
                {
                    if (_isStopwatchCycleFinished)
                    {
                        var durationTimeSpan = _end - _start;
                        return durationTimeSpan;
                    }
                    throw new InvalidOperationException("Stopwatch cycle has not completed");
                }
            }
            public void Start()
            {
                if (_isStarted)
                {
                    throw new InvalidOperationException("Cannot start stopwatch two times");
                }
                _start = DateTime.Now;
                _isStarted = true;
                _isStopwatchCycleFinished = false;
            }
            public void Stop()
            {
                if (_isStarted)
                {
                    _end = DateTime.Now;
                    _isStarted = false;
                    _isStopwatchCycleFinished = true;
                }
                else
                {
                    throw new InvalidOperationException("Cannot stop stopwatch two times");
                }
            }

        }
    }
}