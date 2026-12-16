/**
 * Definition of Interval:
 * public class Interval {
 *     public int start, end;
 *     public Interval(int start, int end) {
 *         this.start = start;
 *         this.end = end;
 *     }
 * }
 */

public class Solution {
    public bool CanAttendMeetings(List<Interval> intervals) {
        var sortedIntervals = intervals.OrderBy(m => m.start).ToList();
        
        if (sortedIntervals.Count <= 1) {
            return true;
        }
        var currMeeting = sortedIntervals[0];
        var nextMeeting = sortedIntervals[1];

        if (currMeeting.end <= nextMeeting.start) {
            sortedIntervals.RemoveAt(0);
            return CanAttendMeetings(sortedIntervals);
        }
        return false;
    }
}
