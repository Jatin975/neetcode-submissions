class MinStack {
public:
    vector<int> v;
    vector<int> minV;

    MinStack() {
        v = {};
        minV = {};   
    }
    
    void push(int val) {
        v.push_back(val);
        if(minV.size() == 0){
            minV.push_back(val);
        }
        else{
            int topEle = minV[minV.size() - 1];
            minV.push_back(min(topEle, val));
        }
    }
    
    void pop() {
        v.pop_back();
        minV.pop_back();
    }
    
    int top() {
        return v[v.size()-1];
    }
    
    int getMin() {
        return minV[minV.size() -1];
    }
};
