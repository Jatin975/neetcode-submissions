class MyHashSet {
public:
    vector<list<int>> v1;
    int m;
    MyHashSet() {
        m = 10000;
        v1 = vector<list<int>> (m, list<int>{});
    }
    
    void add(int key) {
        int idx=key%m;
        if(!contains(key)){
            v1[idx].push_back(key);
        }
    }
    
    void remove(int key) {
         int idx = key%m;
        auto& bucket = v1[idx];

         for(auto itr = bucket.begin(); itr != bucket.end(); itr++){
            if(*itr == key){
                bucket.erase(itr);
                break;
            }
        }
    }
    
    bool contains(int key) {
        int idx = key%m;
         for(auto num: v1[idx]){
            if(num == key){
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