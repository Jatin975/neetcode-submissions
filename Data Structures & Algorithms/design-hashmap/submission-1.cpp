class MyHashMap {
public:
    vector<list<pair<int, int>>> v1;
    int m = 10000;
    MyHashMap() {
        v1 = vector<list<pair<int, int>>> (m);
    }
    
    void put(int key, int value) {
        int idx = key%m;
        auto& bucket = v1[idx];
        
        for (auto& p : bucket) {
            if(p.first == key){
               p.second = value;
               return; 
            }
        }
        
        bucket.push_back({key, value});    
    }
    
    int get(int key) {
        int idx = key%m;
        auto& bucket = v1[idx];
        
        if(bucket.empty()){
            return -1;
        }

        for (auto& p : bucket) {
            if(p.first == key){
               return p.second;
            }
        }
        return -1;
    }
    
    void remove(int key) {
        int idx = key%m;
        auto& bucket = v1[idx];
        for(auto itr=bucket.begin(); itr != bucket.end(); itr++){
            if(itr->first == key){
                bucket.erase(itr);
               break; 
            }
        }
    }
};

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap* obj = new MyHashMap();
 * obj->put(key,value);
 * int param_2 = obj->get(key);
 * obj->remove(key);
 */