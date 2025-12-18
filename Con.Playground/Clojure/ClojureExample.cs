namespace Con.Playground.Clojure;

public class ClojureExample
{
    public void ClojureTrap()
    {
        Func<int>[] funcs = new Func<int>[5];
        for (int i = 0; i < 5; i++)
        {
            //We are warned that the variable used in clojure is being modified in the outer scope
            funcs[i] = () => i;
        }

        foreach (var func in funcs)
        {
            Console.WriteLine(func());
        }
    }
    
    public void ClojureGood1()
    {
        Func<int>[] funcs = new Func<int>[5];
        for (int i = 0; i < 5; i++)
        {
            var copy = i; // capture a separate copy
            funcs[i] = () => copy;
        }

        foreach (var func in funcs)
        {
            Console.WriteLine(func());
        }
    }
    
    public void ClojureGood2()
    {
        List<Func<int>> funcs = new List<Func<int>>();
        var items = Enumerable.Range(1, 5).ToArray();
        
        foreach (var item in items)
        {
            funcs.Add(()=>item);
        }
        
        foreach (var func in funcs)
        {
            Console.WriteLine(func());    
        }
    }
    
    public void ClojureGood3()
    {
        Func<int>[] funcs = new Func<int>[5];
        for (int i = 0; i < 5; i++)
        {
            funcs[i] = CreateFunc(i);
        }

        foreach (var func in funcs)
        {
            Console.WriteLine(func());
        }
    }

    private Func<int> CreateFunc(int i)
    {
        return () => i;
    }
}