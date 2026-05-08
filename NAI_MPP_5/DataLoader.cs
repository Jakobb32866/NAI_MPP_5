namespace NAI_MPP_5;

public static class DataLoader
{
    public static List<Iris> LoadIris(string path)
    {
        var result = new List<Iris>();
    
        foreach (var line in File.ReadAllLines(path))
        {
            var tokens = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 5) continue;
        
            result.Add(new Iris
            {
                arg1 = float.Parse(tokens[0].Replace('.', ',')),
                arg2 = float.Parse(tokens[1].Replace('.', ',')),
                arg3 = float.Parse(tokens[2].Replace('.', ',')),
                arg4 = float.Parse(tokens[3].Replace('.', ',')),
                type = tokens[4]
            });
        }
    
        return result;
    }

}