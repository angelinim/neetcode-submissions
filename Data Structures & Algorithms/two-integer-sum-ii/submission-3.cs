public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        var s = 0;
        var e = numbers.Length -1;

        while(s < numbers.Length && e >= 0){
            var sum = numbers[s] + numbers[e];
            if(sum > target){
                e--;
            } else if (sum < target){
                s++;
            } else {
                return [s+1,e+1];
            }
        }
        return [0,0];
    }
}
