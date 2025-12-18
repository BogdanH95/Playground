namespace Problems.DP.Problems;

public class TaskScheduler
{
    
    public static int CalculateMinimumTimeUnits(List<int> tasks, int m, int k)
    {
        if(tasks.Count == 0)  return 0;
        if(tasks.Count <= m) return 1;
       
        // task type - task count
        var tDic = tasks.GroupBy(x=> x).ToDictionary(x=> x.Key, x=> x.Count());
        
        //Priority Q to hold task type
        var tq = new PriorityQueue<(int Type, int Count, int MachinesAllowed), int>();
        foreach(var pair in tDic){
            tq.Enqueue((pair.Key, pair.Value, m), 0);
        }
        
        //Store N x machines  for type y, release at time =x
        var cooldownList = new List<(int TaksType, int CountOfMachine, int ReleaseTime)>();
        
        //Keep track of time
        int time = 0; 
        while(tq.Count > 0){
            int busy = 0, taskTypes = tq.Count, counter = 0; // m machines available
            while(busy < m && tq.Count > 0 && counter < taskTypes){
                var task = tq.Dequeue();
                counter++;
                
                // Unlock where Cooldown finished
                var released = cooldownList.Where(x=> x.TaksType == task.Type &&  x.ReleaseTime <= time).Sum(x=> x.CountOfMachine);
                cooldownList.RemoveAll(x=> x.TaksType == task.Type &&  x.ReleaseTime <= time);
                task.MachinesAllowed += released;
                
                var allowed = Math.Min(m - busy, task.MachinesAllowed); 
                    allowed = Math.Min(allowed, task.Count);
            
                busy += allowed; // 3 
                task.Count -= allowed; // -3
                
                //Locked machines
                cooldownList.Add((task.Type, allowed, time+k));
                
                if(task.Count > 0)
                {
                    tq.Enqueue(task, - task.MachinesAllowed);
                }
            }
            time++;
        }
        
        return time;     
    }

}
