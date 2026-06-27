class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven() => 40;

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int pintMinutesPassed) => ExpectedMinutesInOven() - pintMinutesPassed;

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int pintLayers) => pintLayers * 2;
    
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int pintLayers, int pintMinutesPassed) => PreparationTimeInMinutes(pintLayers) + pintMinutesPassed;
    
}
