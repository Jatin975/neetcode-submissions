public class MinStack {
    Stack<int> s;
    Stack<int> min;

    public MinStack() {
        s = new Stack<int>();
        min = new Stack<int>();
    }
    
    public void Push(int val) {
        s.Push(val);
        if(min.Count == 0){
            min.Push(val);
        }else{
            int res = Math.Min(min.Peek(), val);
            min.Push(res);
        }
    }
    
    public void Pop() {
        if(s.Count == 0){
            return;
        }
        s.Pop();
        min.Pop();
    }
    
    public int Top() {
        return s.Peek();
    }
    
    public int GetMin() {
        return min.Peek();
    }
}
