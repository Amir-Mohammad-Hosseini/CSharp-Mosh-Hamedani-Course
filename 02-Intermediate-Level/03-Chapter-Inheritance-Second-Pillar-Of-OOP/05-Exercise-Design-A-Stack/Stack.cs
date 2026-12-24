using System.Collections;
namespace ExerciseDesignAStack
{
    public class Stack
    {
        private readonly ArrayList _list = new ArrayList();
        public void Push(object obj)
        {
            if(obj is null)
            {
                throw new InvalidOperationException("Can't add null to the stack");
            }
            _list.Add(obj);
        }
        public object Pop()
        {
            var lastIndex = _list.Count - 1;
            if (_list.Count == 0)
            {
                throw new InvalidOperationException("Stack is empty!");
            }

            var lastElement = _list[lastIndex];
            _list.RemoveAt(lastIndex);
            return lastElement;
        }
        public void Clear()
        {
            _list.Clear();
        }
    }
}