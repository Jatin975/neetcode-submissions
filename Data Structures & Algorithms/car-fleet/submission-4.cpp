class Solution {
public:
    int carFleet(int target, vector<int>& position, vector<int>& speed) {
        vector<pair<int, int>> v;
        stack<double> time;
        for(int i=0; i<position.size(); i++ ){
            v.push_back({position[i], speed[i]});
        }

        sort(v.rbegin(), v.rend());

        for(int i=0; i<position.size(); i++){
            double hrs = (double)(target- v[i].first)/v[i].second;
            if(time.empty() || hrs > time.top()){
                time.push(hrs);
            }
        }

        return time.size();
    }
};
