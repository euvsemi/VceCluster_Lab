namespace WhichThreadDoesAwaitExecuteOn
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            //#3
            Console.WriteLine($"#3 {Thread.CurrentThread.ManagedThreadId}");
            _ = SaveAsync();
        }

        private static async Task SaveAsync()
        {
            //#2
            Console.WriteLine($"#2 {Thread.CurrentThread.ManagedThreadId}");
            await Task.Run(() =>
             {
                 Thread.Sleep(200);
                 //#1
                 Console.WriteLine($"#1 {Thread.CurrentThread.ManagedThreadId}");
             }).ConfigureAwait(false);
            //#4
            Thread.Sleep(200);
            Console.WriteLine($"#4 {Thread.CurrentThread.ManagedThreadId}");
        }
    }
}