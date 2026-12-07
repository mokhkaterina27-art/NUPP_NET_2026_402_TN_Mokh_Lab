using System.Collections.Concurrent;
using static ConsoleUi;

public static class SyncPrimitivesDemo
{
    private static readonly Lock CounterLock = new();

    public static void RunLockAndInterlocked()
    {
        const int operations = 1_000_000;

        int unsafeCounter = 0;
        Parallel.For(0, operations, _ => unsafeCounter++);

        int lockedCounter = 0;
        Parallel.For(0, operations, _ =>
        {
            lock (CounterLock)
            {
                lockedCounter++;
            }
        });

        int interlockedCounter = 0;
        Parallel.For(0, operations, _ => Interlocked.Increment(ref interlockedCounter));

        Console.WriteLine($"   Очікуване значення лічильника продажів: {operations:N0}");
        WriteColored($"   Без синхронізації (counter++):          {unsafeCounter:N0}",
            unsafeCounter == operations ? ConsoleColor.Gray : ConsoleColor.Red);
        WriteColored($"   З lock (System.Threading.Lock):         {lockedCounter:N0}", ConsoleColor.Green);
        WriteColored($"   З Interlocked.Increment:                {interlockedCounter:N0}", ConsoleColor.Green);
        Console.WriteLine("   Без синхронізації частина інкрементів губиться, бо counter++ — це читання, додавання і запис.");
    }

    public static void RunSemaphore()
    {
        const int checkoutsCount = 3;
        const int buyersCount = 8;

        using var checkouts = new Semaphore(checkoutsCount, checkoutsCount);
        int busy = 0;
        int maxBusy = 0;
        var threads = new List<Thread>();

        for (int i = 1; i <= buyersCount; i++)
        {
            int buyer = i;
            var thread = new Thread(() =>
            {
                PrintInfo($"Покупець {buyer} став у чергу");
                checkouts.WaitOne();
                try
                {
                    int now = Interlocked.Increment(ref busy);
                    UpdateMax(ref maxBusy, now);
                    PrintOk($"Покупець {buyer} біля каси (зайнято кас: {now}/{checkoutsCount})");
                    Thread.Sleep(Random.Shared.Next(150, 400));
                    Interlocked.Decrement(ref busy);
                    PrintWarning($"Покупець {buyer} розрахувався і пішов");
                }
                finally
                {
                    checkouts.Release();
                }
            });

            threads.Add(thread);
            thread.Start();
        }

        threads.ForEach(t => t.Join());
        Console.WriteLine();
        Console.WriteLine($"   Обслужено покупців: {buyersCount}. Максимум одночасно зайнятих кас: {maxBusy} (ліміт {checkoutsCount})");
    }

    public static void RunAutoResetEvent()
    {
        string[] deliveries = { "партія PlayStation 5 Slim", "партія GeForce RTX 4070 Super", "партія Elden Ring" };

        using var deliveryArrived = new AutoResetEvent(false);
        using var deliveryAccepted = new AutoResetEvent(false);
        var warehouse = new ConcurrentQueue<string>();

        var storekeeper = new Thread(() =>
        {
            for (int i = 0; i < deliveries.Length; i++)
            {
                deliveryArrived.WaitOne();
                if (warehouse.TryDequeue(out var delivery))
                {
                    PrintInfo($"Комірник: прийняв «{delivery}» на склад");
                }

                deliveryAccepted.Set();
            }
        });

        Console.WriteLine("   AutoResetEvent: постачальник і комірник по черзі передають сигнал");
        storekeeper.Start();

        foreach (var delivery in deliveries)
        {
            Thread.Sleep(200);
            warehouse.Enqueue(delivery);
            PrintWarning($"Постачальник: привіз {delivery} і подав сигнал");
            deliveryArrived.Set();
            deliveryAccepted.WaitOne();
        }

        storekeeper.Join();
        PrintOk("Усі поставки прийняті по одній, жодна не загубилась");
    }

    public static void RunManualResetEvent()
    {
        const int buyersCount = 5;

        using var storeOpened = new ManualResetEventSlim(false);
        Console.WriteLine("   ManualResetEventSlim: покупці чекають відкриття магазину на розпродаж");

        var buyers = Enumerable.Range(1, buyersCount).Select(buyer => Task.Run(() =>
        {
            PrintInfo($"Покупець {buyer} чекає біля дверей");
            storeOpened.Wait();
            PrintOk($"Покупець {buyer} зайшов у магазин");
        })).ToArray();

        Thread.Sleep(500);
        PrintWarning("Магазин відкрито! Один Set() пропускає всіх одразу");
        storeOpened.Set();

        Task.WaitAll(buyers);
    }

    private static void UpdateMax(ref int max, int value)
    {
        int current;
        do
        {
            current = Volatile.Read(ref max);
            if (value <= current)
            {
                return;
            }
        }
        while (Interlocked.CompareExchange(ref max, value, current) != current);
    }
}
