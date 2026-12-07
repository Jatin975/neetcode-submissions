class MyHashMap {
public:
    vector<pair<int, int>> v1;
    MyHashMap() {
    }
    
    void put(int key, int value) {
        int found = false;
        for(int i=0; i<v1.size(); i++){
            if(v1[i].first == key){
                v1[i].second = value;
                found = true;
                break;
            }
        }
        if(!found){
            v1.push_back({key, value});
        }
    }
    
    int get(int key) {
        for(int i=0; i<v1.size(); i++){
            if(v1[i].first == key){
                return v1[i].second;
            }
        }
        return -1;
    }
    
    void remove(int key) {
        int n = v1.size();
        for(int i=0; i<v1.size(); i++){
            if(v1[i].first == key){
                v1[i] = v1[n-1];
                v1.pop_back();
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