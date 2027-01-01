using System.Collections.Generic;
using UnityEngine;

public class TrafficGenerator : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private CarController[] carPrefabs;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private PlayerController player;
    [SerializeField] private CarController barrierPrefab;

    [Header("Vagues de voitures")]
    //Distance à laquelle les voitures apparaissent
    [SerializeField] private float spawnDistance;
    //Temps entre deux vagues
    [SerializeField] private float waveIntervalMin;
    [SerializeField] private float waveIntervalMax;
    //Nombre maximum de voies occupées par une vague
    [SerializeField] private int maxBlockedLanes;
    //Décalage aléatoire de l'arrivée des voitures d'une même vague
    [SerializeField] private float arrivalJitter;
    //Écart minimum entre deux voitures d'une même voie
    [SerializeField] private float minSameLaneGap;
    //Valeurs atteintes quand le monde est à sa vitesse maximale
    [SerializeField] private float fastWaveIntervalMin = 0.3f;
    [SerializeField] private float fastWaveIntervalMax = 0.6f;
    [SerializeField] private float fastSameLaneGap = 0.5f;
    [SerializeField] private float fastSafeLanePeriod = 3.0f;

    [Header("Voie libre")]
    //Durée avant que la voie libre change
    [SerializeField] private float safeLanePeriod;
    //Temps pendant lequel les deux voies restent libres autour d'un changement
    [SerializeField] private float safeLaneMargin;    

    [Header("Barrières")]
    //Distance devant le joueur à laquelle la barrière apparaît
    [SerializeField] private float barrierDistance = 60.0f;
    //Délai au hasard entre deux barrières
    [SerializeField] private float barrierDelayMin = 2.0f;
    [SerializeField] private float barrierDelayMax = 6.0f;
    //Vitesse du monde à partir de laquelle les barrières apparaissent
    [SerializeField] private float barrierMinWorldSpeed = 25.0f;

    //Temps de génération à l'avance
    private const float planificationTime = 12.0f;
    //Écart minimum entre une barrière et une voiture de la même voie
    private const float barrierGap = 1.0f;
    private float startSpeed;

    //Voiture prévue mais pas forcément encore apparue
    private class PlannedCar
    {
        public CarController prefab;
        public int lane;
        //Heure à laquelle elle arrive au niveau du joueur
        public float arrival;
        public float spawnTime;
        //Début et fin de son passage devant le joueur
        public float tStart;
        public float tEnd;
        public bool spawned;
        public float speed;
    }

    private WorldScroller worldScroller;
    private float playerRadius;
    //Heure de fin de chaque période
    private readonly List<float> periodEnds = new List<float>();
    //Voitures prévues
    private readonly List<PlannedCar> plan = new List<PlannedCar>();
    //La voie libre de chaque période, dans l'ordre
    private readonly List<int> safeLanes = new List<int>();
    private float nextWaveTime;
    private float nextBarrierTime;

    private void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        playerRadius = player.GetComponent<CharacterController>().radius;
        periodEnds.Add(Time.time + safeLanePeriod);
        //Le joueur commence dans la voie 1
        safeLanes.Add(1);
        nextWaveTime = Time.time;
        nextBarrierTime = Time.time + Random.Range(barrierDelayMin, barrierDelayMax);
    }

    private void Start()
    {
        startSpeed = worldScroller._worldSpeed;
    }

    //Vaut 0 à la vitesse de départ et 1 à la vitesse maximale
    private float SpeedProgress()
    {
        return Mathf.InverseLerp(startSpeed, worldScroller._maxSpeed, worldScroller._worldSpeed);
    }

    private void Update()
    {
        //Prévoit les prochaines vagues
        while (nextWaveTime < Time.time + planificationTime)
        {
            PlanWave(nextWaveTime);
            float progress = SpeedProgress();
            float min = Mathf.Lerp(waveIntervalMin, fastWaveIntervalMin, progress);
            float max = Mathf.Lerp(waveIntervalMax, fastWaveIntervalMax, progress);
            nextWaveTime += Random.Range(min, max);
        }

        //Spawn des voitures prévues et nettoyage de celles déjà passées
        foreach (PlannedCar car in plan)
        {
            if (!car.spawned && car.spawnTime <= Time.time) Spawn(car);
        }
        plan.RemoveAll(c => c.spawned && c.tEnd < Time.time - 1.0f);

        UpdateBarrier();
    }

    //Prévoit une vague de voitures qui arrivent à peu près en même temps
    private void PlanWave(float arrival)
    {
        //Choisit les voies bloquées par la vague
        List<int> freeLanes = new List<int>();
        for (int i = 0; i < laneConfig._laneCount; i++) freeLanes.Add(i);
        freeLanes.Remove(SafeLaneAt(arrival));

        int blocked = Random.Range(1, Mathf.Min(maxBlockedLanes, freeLanes.Count) + 1);
        List<PlannedCar> wave = new List<PlannedCar>();

        for (int i = 0; i < blocked; i++)
        {
            int pick = Random.Range(0, freeLanes.Count);
            int lane = freeLanes[pick];
            freeLanes.RemoveAt(pick);

            float carArrival = arrival + Random.Range(-arrivalJitter, arrivalJitter);
            PlannedCar car = BuildCar(PickPrefab(), lane, carArrival);
            if (!BlocksSafeLane(car) && IsLaneAvailable(car)) wave.Add(car);
        }

        plan.AddRange(wave);
    }

    //Tirage d'un prefab selon son poids de spawn
    private CarController PickPrefab()
    {
        float total = 0.0f;
        foreach (CarController c in carPrefabs) total += c._spawnWeight;

        float roll = Random.Range(0.0f, total);
        foreach (CarController c in carPrefabs)
        {
            if (roll < c._spawnWeight) return c;
            roll -= c._spawnWeight;
        }
        return carPrefabs[0];
    }

    //Calcule quand la voiture doit apparaître pour arriver à l'heure voulue
    private PlannedCar BuildCar(CarController prefab, int lane, float arrival)
    {
        float carSpeed = Random.Range(prefab._minSpeed, prefab._maxSpeed);
        float distance = spawnDistance - player.transform.position.z;

        //Deux calculs car le monde accélère pendant le trajet
        float travel = distance / (worldScroller._worldSpeed + carSpeed);
        float speed = ApproachSpeed(carSpeed, arrival, travel);
        travel = distance / speed;

        float half = (prefab._length * 0.5f + playerRadius) / speed;

        PlannedCar car = new PlannedCar();
        car.prefab = prefab;
        car.lane = lane;
        car.speed = carSpeed;
        car.arrival = arrival;
        car.spawnTime = arrival - travel;
        car.tStart = arrival - half;
        car.tEnd = arrival + half;
        return car;
    }

    //Vitesse moyenne de la voiture pendant son trajet
    private float ApproachSpeed(float carSpeed, float arrival, float travel)
    {
        float elapsed = Mathf.Max(0.0f, arrival - travel * 0.5f - Time.time);
        float world = Mathf.MoveTowards(worldScroller._worldSpeed, worldScroller._maxSpeed, worldScroller._accel * elapsed);
        return world + carSpeed;
    }

    //Vérifie que la voiture peut apparaître sans traverser une autre
    private bool IsLaneAvailable(PlannedCar car)
    {
        if (car.spawnTime < Time.time) return false;

        foreach (PlannedCar other in plan)
        {
            if (other.lane != car.lane) continue;

            float arrivalDiff = car.arrival - other.arrival;
            float spawnDiff = car.spawnTime - other.spawnTime;

            //Empêche deux voitures de se traverser ou d'être trop collées
            if (arrivalDiff * spawnDiff <= 0.0f) return false;
            float gap = Mathf.Lerp(minSameLaneGap, fastSameLaneGap, SpeedProgress());
            if (Mathf.Abs(arrivalDiff) < gap || Mathf.Abs(spawnDiff) < gap) return false;
        }
        return true;
    }

    //Fait apparaître une voiture du plan
    private void Spawn(PlannedCar car)
    {
        Vector3 pos = new Vector3(laneConfig.LaneToPosition(car.lane), 0.0f, spawnDistance);
        CarController vehicle = Instantiate(car.prefab, pos, car.prefab.transform.rotation);
        vehicle.Initialize(worldScroller, car.speed);
        car.spawned = true;
    }

    //Numéro de la période dans laquelle se trouve un instant
    private int PeriodAt(float time)
    {
        while (time >= periodEnds[periodEnds.Count - 1])
        {
            float duration = Mathf.Lerp(safeLanePeriod, fastSafeLanePeriod, SpeedProgress());
            periodEnds.Add(periodEnds[periodEnds.Count - 1] + duration);
        }
        return periodEnds.FindIndex(end => time < end);
    }

    //Voie libre d'une période, les périodes manquantes sont tirées au passage
    private int SafeLane(int period)
    {
        while (safeLanes.Count <= period)
        {
            int last = safeLanes[safeLanes.Count - 1];
            int next = Random.value < 0.5f ? last - 1 : last + 1;

            //Au bord de la route, on repart vers l'intérieur
            if (next < 0) next = 1;
            if (next >= laneConfig._laneCount) next = laneConfig._laneCount - 2;

            safeLanes.Add(next);
        }
        return safeLanes[period];
    }

    //Voie libre à un instant donné
    private int SafeLaneAt(float time)
    {
        return SafeLane(PeriodAt(time));
    }

    //Vrai si la voiture passe dans une voie qui doit être libre à ce moment-là
    private bool BlocksSafeLane(PlannedCar car)
    {
        int first = PeriodAt(car.tStart - safeLaneMargin);
        int last = PeriodAt(car.tEnd + safeLaneMargin);

        for (int period = first; period <= last; period++)
        {
            if (SafeLane(period) == car.lane) return true;
        }
        return false;
    }

    //Spawn des barrières dans les espaces libres
    private void UpdateBarrier()
    {
        //Rien si le monde est arrêté
        if (worldScroller._worldSpeed <= 0.0f) return;
        //Rien avant que la vitesse minimum du monde pour que les barrières apparaissent soit atteinte
        if (worldScroller._worldSpeed < barrierMinWorldSpeed) return;
        if (Time.time < nextBarrierTime) return;

        nextBarrierTime = Time.time + Random.Range(barrierDelayMin, barrierDelayMax);

        float arrival = Time.time + barrierDistance / worldScroller._worldSpeed;
        int lane = SafeLaneAt(arrival);
        if (!CanPlaceBarrier(lane, arrival)) return;

        float x = laneConfig.LaneToPosition(lane);
        Vector3 pos = new Vector3(x, 0.0f, player.transform.position.z + barrierDistance);
        CarController barrier = Instantiate(barrierPrefab, pos, barrierPrefab.transform.rotation);
        barrier.Initialize(worldScroller, 0.0f);
    }

    //Vérifie que la barrière ne gêne aucune voiture de sa voie
    private bool CanPlaceBarrier(int lane, float arrival)
    {
        foreach (PlannedCar car in plan)
        {
            if (car.lane != lane) continue;

            //Voiture trop proche de la barrière
            if (Mathf.Abs(car.arrival - arrival) < barrierGap) return false;

            //Voiture encore derrière la barrière mais qui arriverait avant elle
            float carTravel = barrierDistance / (worldScroller._worldSpeed + car.speed);
            if (car.arrival < arrival && car.arrival - carTravel > Time.time) return false;
        }
        return true;
    }

    //Réserve une place dans le plan pour la voiture de livraison
    public bool TryAddDeliveryCar(CarController prefab, int lane)
    {
        float distance = spawnDistance - player.transform.position.z;
        float estimate = Time.time + distance / (worldScroller._worldSpeed + prefab._minSpeed);
        PlannedCar car = BuildCar(prefab, lane, estimate);

        float delay = car.spawnTime - Time.time;
        car.spawnTime = Time.time;
        car.arrival -= delay;
        car.tStart -= delay;
        car.tEnd -= delay;

        //Elle prend la voie qui sera libre quand elle arrivera au niveau du joueur
        if (lane != SafeLaneAt(car.arrival)) return false;
        if (!IsLaneAvailable(car)) return false;

        //Le spawn est fait par le DeliverySpawner
        car.spawned = true;
        plan.Add(car);
        return true;
    }
}