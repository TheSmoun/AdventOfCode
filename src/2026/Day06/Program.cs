Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var lights = new Dictionary<int, Light>();

foreach (var line in lines)
{
    var parts = line.Split('-');
    var lightId = int.Parse(parts[0]);
    var connectedLightIds = parts[1].Split(',').Select(int.Parse).ToList();

    var connectedLights = new HashSet<Light>();
    foreach (var connectedLightId in connectedLightIds)
    {
        if (lights.TryGetValue(connectedLightId, out var connectedLight))
        {
            connectedLights.Add(connectedLight);
        }
        else
        {
            connectedLight = new Light(connectedLightId, []);
            lights.Add(connectedLightId, connectedLight);
            connectedLights.Add(connectedLight);
        }
    }
    
    if (!lights.TryGetValue(lightId, out var value))
    {
        lights.Add(lightId, new Light(lightId, connectedLights));
    }
    else
    {
        value.ConnectedLights.UnionWith(connectedLights);
    }

    var light = lights[lightId];

    foreach (var connectedLightId in connectedLightIds)
    {
        var connectedLight = lights[connectedLightId];
        connectedLight.ConnectedLights.Add(light);
    }
}

var width = 1;
var edgeLight = lights.First(l => l.Value.ConnectedLights.Count == 2).Value;
var seenEdgeLights = new HashSet<Light> { edgeLight };

while (true)
{
    var nextEdgeLight = lights[edgeLight.Id].ConnectedLights.FirstOrDefault(l => lights[l.Id].ConnectedLights.Count == 3 && !seenEdgeLights.Contains(l));
    if (nextEdgeLight is null)
        break;
    
    seenEdgeLights.Add(nextEdgeLight);
    edgeLight = nextEdgeLight;
    width++;
}

width++;

var grid = new Light?[width, width];
var cornerLight = lights.First(l => l.Value.ConnectedLights.Count == 2).Value;
cornerLight.X = 0;
cornerLight.Y = 0;
grid[0, 0] = cornerLight;

var queue = new Queue<Light>();
foreach (var light in cornerLight.ConnectedLights)
{
    queue.Enqueue(light);
}

while (queue.Count > 0)
{
    var light = queue.Dequeue();
    if (light.X > -1)
        continue;
    
    foreach (var connectedLight in light.ConnectedLights.Where(l => l.X == -1))
    {
        queue.Enqueue(connectedLight);
    }

    light.X = light.ConnectedLights.Max(l => l.X);
    light.Y = light.ConnectedLights.Max(l => l.Y);

    if (grid[light.X, light.Y] is not null)
    {
        if (grid[light.X + 1, light.Y] is null)
        {
            light.X++;
        }
        else
        {
            light.Y++;
        }
    }
    
    grid[light.X, light.Y] = light;
}

Console.WriteLine($"Part 1: {grid[width / 2, width / 2]!.Id}");

var sourceP1 = lights[1].Position;
var sourceP2 = lights[2].Position;
var sourceP3 = lights[3].Position;
var source = new Mat2X2(sourceP2 - sourceP1, sourceP3 - sourceP1);

var targetP1 = new Vec2(47, 30);
var targetP2 = new Vec2(29, 59);
var targetP3 = new Vec2(56, 35);
var target = new Mat2X2(targetP2 - targetP1, targetP3 - targetP1);

var a = target * source.Invert();
var t = targetP1 - a * sourceP1;

var part2 = a * lights[2026].Position + t;
Console.WriteLine($"Part 2: {part2.X},{part2.Y}");

internal class Light(int id, HashSet<Light> connectedLights) : IEquatable<Light>
{
    public int Id { get; } = id;
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;
    public HashSet<Light> ConnectedLights { get; } = connectedLights;
    
    public Vec2 Position => new(X, Y);
    
    public override int GetHashCode()
    {
        return Id;
    }

    public bool Equals(Light? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Light)obj);
    }

    public override string ToString()
    {
        return $"{Id} <{X},{Y}> -> {string.Join(",", ConnectedLights.Select(l => l.Id))}";
    }
}

internal readonly record struct Vec2(double X, double Y)
{
    public static Vec2 operator +(Vec2 left, Vec2 right)
    {
        return new Vec2(left.X + right.X, left.Y + right.Y);
    }
    
    public static Vec2 operator -(Vec2 left, Vec2 right)
    {
        return new Vec2(left.X - right.X, left.Y - right.Y);
    }
    
    public override string ToString() => $"({X},{Y})";
}

internal readonly record struct Mat2X2(double A, double B, double C, double D)
{
    public Mat2X2(Vec2 a, Vec2 b) : this(a.X, b.X, a.Y, b.Y) { }
    
    public static Vec2 operator *(Mat2X2 mat, Vec2 vec)
    {
        return new Vec2(mat.A * vec.X + mat.B * vec.Y, mat.C * vec.X + mat.D * vec.Y);
    }
    
    public static Mat2X2 operator *(Mat2X2 left, Mat2X2 right)
    {
        return new Mat2X2(left.A * right.A + left.B * right.C, left.A * right.B + left.B * right.D,
            left.C * right.A + left.D * right.C, left.C * right.B + left.D * right.D);
    }
    
    public static Mat2X2 operator *(double d, Mat2X2 mat)
    {
        return new Mat2X2(d * mat.A, d * mat.B, d * mat.C, d * mat.D);
    }

    public Mat2X2 Invert()
    {
        return 1 / (A * D - B * C) * new Mat2X2(D, -B, -C, A);
    }
}
