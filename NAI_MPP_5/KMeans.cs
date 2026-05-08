namespace NAI_MPP_5;

public class KMeans
{
    private readonly int k;
    private readonly List<Iris> data;
    private List<float[]> centroids;
    private int[] assignments;

    public KMeans(int k, List<Iris> data)
    {
        this.k = k;
        this.data = data;
        this.centroids = new List<float[]>();
        this.assignments = new int[data.Count];
    }
    
    public void Run()
    {
        InitializeCentroids();
        
        bool changed = true;
        while (changed)
        {
            changed = Assign();
            double sse = CalculateSSE();
            Console.WriteLine($"SSE: {sse:F4}");
            UpdateCentroids();
        }
        
        PrintResults();
    }
    
    private void InitializeCentroids()
    {
        var rng = new Random();
        var indices = Enumerable.Range(0, data.Count)
            .OrderBy(_ => rng.Next())
            .Take(k);
    
        foreach (var i in indices)
            centroids.Add(new float[] { data[i].arg1, data[i].arg2, data[i].arg3, data[i].arg4 });
    }
    
    private bool Assign()
    {
        bool changed = false;
    
        for (int i = 0; i < data.Count; i++)
        {
            int nearest = 0;
            double minDist = double.MaxValue;
        
            for (int c = 0; c < k; c++)
            {
                double dist = Distance(data[i], centroids[c]);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = c;
                }
            }
        
            if (assignments[i] != nearest)
            {
                assignments[i] = nearest;
                changed = true;
            }
        }
    
        return changed;
    }

    private double Distance(Iris iris, float[] centroid)
    {
        double sum = 0;
        sum += (iris.arg1 - centroid[0]) * (iris.arg1 - centroid[0]);
        sum += (iris.arg2 - centroid[1]) * (iris.arg2 - centroid[1]);
        sum += (iris.arg3 - centroid[2]) * (iris.arg3 - centroid[2]);
        sum += (iris.arg4 - centroid[3]) * (iris.arg4 - centroid[3]);
        return Math.Sqrt(sum);
    }
    
    private double CalculateSSE()
    {
        double sse = 0;
    
        for (int i = 0; i < data.Count; i++)
        {
            double dist = Distance(data[i], centroids[assignments[i]]);
            sse += dist * dist;
        }
    
        return sse;
    }
    
    private void UpdateCentroids()
    {
        for (int c = 0; c < k; c++)
        {
            float[] sum = new float[4];
            int count = 0;
        
            for (int i = 0; i < data.Count; i++)
            {
                if (assignments[i] == c)
                {
                    sum[0] += data[i].arg1;
                    sum[1] += data[i].arg2;
                    sum[2] += data[i].arg3;
                    sum[3] += data[i].arg4;
                    count++;
                }
            }
        
            if (count > 0)
            {
                centroids[c][0] = sum[0] / count;
                centroids[c][1] = sum[1] / count;
                centroids[c][2] = sum[2] / count;
                centroids[c][3] = sum[3] / count;
            }
        }
    }
    
    private void PrintResults()
    {
        for (int c = 0; c < k; c++)
        {
            var labels = new List<string>();
            for (int i = 0; i < data.Count; i++)
                if (assignments[i] == c)
                    labels.Add(data[i].type);

            Console.WriteLine($"\nKlaster {c + 1} (liczebność: {labels.Count}):");

            var counts = new Dictionary<string, int>();
            foreach (var label in labels)
                counts[label] = counts.ContainsKey(label) ? counts[label] + 1 : 1;

            foreach (var pair in counts)
                Console.WriteLine($"  {pair.Key}: {pair.Value}");

            double entropy = 0;
            foreach (var pair in counts)
            {
                double p = (double)pair.Value / labels.Count;
                entropy -= p * Math.Log(p, 2);
            }

            Console.WriteLine($"  Entropia: {entropy:F4} bitów");
        }
    }
}