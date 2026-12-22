public class Solution {
    public bool IsValid(string s) {
        Stack<char> brackets = new Stack<char>();

        foreach(char ch in s){
            if(ch == '(' || ch=='[' || ch == '{'){
                brackets.Push(ch);
            }else{

                if(brackets.Count == 0){
                    return false;
                }

                if((ch == ']' && brackets.Peek() == '[') ||
                (ch == '}' && brackets.Peek() == '{') ||
                (ch == ')' && brackets.Peek() == '(') ){
                    brackets.Pop();
                }else{
                    return false;
                }
            }
        }

        if(brackets.Count > 0){
            return false;
        }

        return true;
    }
}
