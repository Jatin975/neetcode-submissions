class Solution {
public:
    int lengthOfLongestSubstring(string s) {
        int l=0;
        int count = 0;
        unordered_set<char> charSet;
        for(int r=0; r<s.size(); r++){
            while(charSet.find(s[r]) != charSet.end()){
                charSet.erase(s[l]);
                l++;
            }
            charSet.insert(s[r]);
            count = max(count, r-l+1);
        }

        return count;
    }
};
