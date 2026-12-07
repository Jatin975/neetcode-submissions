class MyHashSet {
public:
    vector<int> v1;
    MyHashSet() {
    }
    
    void add(int key) {
        if(!contains(key)){
            v1.push_back(key);
        }
    }
    
    void remove(int key) {
        int i=0;
        int eleFound = false;
        for (int i = 0; i < v1.size(); i++) {
            if (v1[i] == key) {
                v1[i] = v1.back(); // replace with last element
                v1.pop_back();     // remove last element
                break;
            }
        }
    }
    
    bool contains(int key) {
        for(int i=0; i<v1.size(); i++){
            if(v1[i] == key){
                return true;
            }
        }
        return false;
    }
};

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet* obj = new MyHashSet();
 * obj->add(key);
 * obj->remove(key);
 * bool param_3 = obj->contains(key);
 */