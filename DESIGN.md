# Дизайн (Шалгах цэг 1)

**Хувилбар B:** Queue (linked list), Graph, Stack. **Нэмэлт:** №7 Ослын нөхцөл, №6 Оргил ачаалал.

## Класс диаграм

```mermaid
classDiagram
    class LinkedQueue~T~ {
        -Node head
        -Node tail
        -int count
        +Enqueue(T)
        +Dequeue() T
        +Peek() T
        +IndexOf(Predicate) int
    }
    class ArrayStack~T~ {
        -T[] items
        -int top
        +Push(T)
        +Pop() T
        +Peek() T
        +Search(Predicate) int
    }
    class Graph {
        -Edge[] adj
        +AddEdge(u,v,w) bool
        +RemoveEdge(u,v) bool
        +SetBlocked(u,v,bool) bool
        +ShortestPath(from,to) int[]
    }
    class RoadNetwork {
        +Graph Graph
        +IsClosed(d) bool
        +Close(d)
        +Open(d)
        +RouteFromCenter(d) int[]
    }
    class TrafficLight {
        +LightState State
        +int Current
        +int Remaining
        +Tick()
        +EffectiveGreen(d) int
        +OnDirectionClosed(d)
    }
    class AccidentManager {
        -ArrayStack~Accident~ active
        +Create(dir,step,dur) bool
        +ClearLast() Accident
        +ClearExpired(step) int
    }
    class Simulator {
        +LinkedQueue~Car~[4] Queues
        +StepOnce()
        +AddCar(origin,turn,manual) Car
        -PassCars(green)
        -ChooseDetourQueue(d) int
    }
    class Statistics
    class PeakProfile {
        +double[3,4] Prob
        +PeriodOf(step) int
    }
    class Car

    Simulator --> "4" LinkedQueue~T~ : машины дараалал
    Simulator --> RoadNetwork
    Simulator --> TrafficLight
    Simulator --> AccidentManager
    Simulator --> Statistics
    Simulator --> PeakProfile
    RoadNetwork --> Graph
    Graph ..> LinkedQueue~T~ : BFS
    Graph ..> ArrayStack~T~ : зам сэргээх
    AccidentManager --> ArrayStack~T~ : идэвхтэй ослууд
    AccidentManager --> RoadNetwork : ирмэг хаах/нээх
    AccidentManager --> TrafficLight : мэдэгдэх
    TrafficLight ..> RoadNetwork : IsClosed
    LinkedQueue~T~ o-- Car
```

## Бүтэц сонгосон үндэслэл

| Асуудал | Бүтэц | Үндэслэл |
|---|---|---|
| Уулзварт ирсэн машинууд дарааллаараа гарах | Queue (linked list) | FIFO, Enqueue/Dequeue O(1), хэмжээ хязгааргүй |
| Замын сүлжээ, осолоор хаагдсан замыг тойрох | Graph (хөршийн жагсаалт) | Зам = ирмэг, осол = хаалттай ирмэг, тойруу зам = BFS |
| Сүүлийн ослыг арилгах, BFS-ийн замыг эргүүлэх | Stack (массив) | Хоёулаа LIFO |

## Үндсэн алгоритм (алхам бүрт)

```
t = t + 1
Accidents.ClearExpired(t)                       // хугацаа дууссан ослыг Pop хийж замыг нээнэ
for d in 0..3:
    if rnd.NextDouble() < p(d, t):              // p нь оргил ачааллын үеэс хамаарна
        car = new Car(...)
        if d хаалттай: d' = богино дараалалтай нээлттэй хөрш (граф)
        Queues[d'].Enqueue(car)
Light.Tick()                                    // хаалттай чиглэлийг алгасна
g = Light.GreenDirection
repeat FlowPerStep:
    car = Queues[g].Peek()
    route = BFS(Уулзвар → car.Destination)      // хаалттай бол тойруу
    Queues[g].Dequeue(); Stats.RecordPass(car)
Stats.Update(t)
```
