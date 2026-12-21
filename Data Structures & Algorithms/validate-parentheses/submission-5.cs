public class Solution {
    public bool IsValid(string s) {
        Stack<char> brackets = new Stack<char>();

        foreach(char ch in s){
            if(ch == '(' || ch == '[' || ch == '{'  ){
                brackets.Push(ch);
                continue;
            }
            
            if(brackets.Count == 0){
                return false;
            }

            char closing = brackets.Peek();

            if((ch == ']' && closing == '[') || 
            (ch == ')' && closing == '(') || 
            (ch=='}' && closing == '{')){
                brackets.Pop();
            }else{
                return false;
            }
        }

        if(brackets.Count > 0){
            return false;
        }
        
        return true;
    }
}
