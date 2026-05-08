using NAI_MPP_5;

List<Iris> training = DataLoader.LoadIris("iris_training.txt");
List<Iris> test = DataLoader.LoadIris("iris_test.txt");

Console.Write("Podaj k: ");
int k = int.Parse(Console.ReadLine());

KMeans kmeans = new KMeans(k, training);
kmeans.Run();