class Solution {
public:
    int calPoints(vector<string>& operations) {
        stack<int> s;

        for(int i=0; i<operations.size(); i++){
            if(operations[i] == "C"){
                s.pop();
            }else if(operations[i] == "D"){
                int val = s.top();
                s.push(val*2);
            }else if(operations[i] == "+"){
                int num1 = s.top();
                s.pop();
                int num2 = s.top();
                s.push(num1);
                s.push(num1+num2);
            }
            else{
                s.push(stoi(operations[i]));
            }

        }

        int result = 0;
        while(!s.empty()){
            result += s.top();
            s.pop();
        }
        return result;
    }
};