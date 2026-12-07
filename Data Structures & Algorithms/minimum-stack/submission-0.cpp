class MinStack {
public:
    vector<int> v;
    int minEle;

    MinStack() {
        v = {};
        minEle = INT_MAX;    
    }
    
    void push(int val) {
        v.push_back(val);
    }
    
    void pop() {
        v.pop_back();
    }
    
    int top() {
        return v[v.size()-1];
    }
    
    int getMin() {
        minEle = INT_MAX;  
        for(int i=0; i<v.size(); i++){
            minEle = min(v[i], minEle);
        }
        return minEle;
    }
};
